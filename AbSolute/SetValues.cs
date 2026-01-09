using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.IO;
using Excel = Microsoft.Office.Interop.Excel;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;



namespace AbSolute
{
    class SetValues
    {
        public string[] arrBCfw = new string[12];
        public string[] arrBCrv = new string[8];
        public string[] plateName = new string[0];
        public string[] plateBarcode = new string[0];

        public List<string> revPrimers = new List<string>();
        public List<GeneRec> geneRecList = new List<GeneRec>();
        public List<GeneRec> isoRecList = new List<GeneRec>();

        public List<GeneRec> heavyRecList = new List<GeneRec>();
        public List<GeneRec> kappaRecList = new List<GeneRec>();
        public List<GeneRec> lambdaRecList = new List<GeneRec>();


        public class GeneRec
        {
            public string geneName;               //Gene name
            public string geneRecSeq;             //Gene recognition sequence
            public int distCDR3;                  //Distance to CDR3

            public GeneRec(string Gene, string recSeq, int dCDR3)
            {
                geneName = Gene;
                geneRecSeq = recSeq;
                distCDR3 = dCDR3;
            }
        }


        public static void GetUserSpeciesListAndPlateNum(ref List<string> speciesList, ref int plateNum, ref string settingError)
        {
            Excel.Application xlApp = new Excel.Application();                     //Launch Excel App
            xlApp.Visible = false;

            if (xlApp == null)                                                     //Check Excel App
            {
                settingError = "Excel is not properly installed!!";
                return;
            }

            string currentDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);    //Program location
            string setFile = currentDirectory + "\\AbSolute_AddOn\\User_Defined_Settings.xlsx";

            Excel.Workbook setWB = xlApp.Workbooks.Open(setFile);                 //Open settings excel file
            object misValue = System.Reflection.Missing.Value;

            Excel.Worksheet speciesSheet = setWB.Worksheets["Species"];

            int row = 1;
            speciesList.Clear();
            while (speciesSheet.Cells[row, 1].Value != null)
            {
                string species = speciesSheet.Cells[row, 1].Value;
                speciesList.Add(species);

                bool found = false;
                foreach (Excel.Worksheet sheet in setWB.Sheets)
                {
                    if (sheet.Name == species)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    Program.KillZombieExcelProcess();
                    settingError = "Wrong User-Defined Setting File. No Setting Sheet for species " + species;
                    return;
                }

                row++;
            }

            if (speciesList.Count == 0)
            {
                Program.KillZombieExcelProcess();
                settingError = "Wrong User-Defined Setting File. No species in the list!";
                return;
            }

            //Get maximal plate number

            Excel.Worksheet bcSheet = setWB.Worksheets["Barcodes"];

            row = 21;
            while (bcSheet.Cells[row, 1].Value != null && bcSheet.Cells[row, 2].Value != null)
                row++;

            plateNum = row - 21;

            if (plateNum == 0)
            {
                Program.KillZombieExcelProcess();
                settingError = "Wrong User-Defined Setting File. No plate barcode in the list!";
                return;
            }


            setWB.Close(true, misValue, misValue);
            xlApp.Quit();

            Marshal.ReleaseComObject(speciesSheet);
            Marshal.ReleaseComObject(bcSheet);
            Marshal.ReleaseComObject(setWB);
            Marshal.ReleaseComObject(xlApp);

            speciesSheet = null;
            setWB = null;
            xlApp = null;

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }


        public SetValues(int runMode, string species, int plateNum, bool defaultSet)
        {
            Excel.Application xlApp = new Excel.Application();                     //Launch Excel App
            xlApp.Visible = false;

            string setFile = "";
            if (defaultSet)
            {
                setFile = Path.GetTempFileName();                                        //Get temp file path and name
                IOM.WriteResourceToFile("AbSolute.DefaultSettings.xlsx", setFile);       //Write default settings excel file to temp file
            }
            else                                                                  //Otherwise, use user-defined settings
            {
                string currentDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);    //Program location
                setFile = currentDirectory + "\\AbSolute_AddOn\\User_Defined_Settings.xlsx";                                      
            }

            Excel.Workbook setWB = xlApp.Workbooks.Open(setFile);                 //Open settings excel file
            object misValue = System.Reflection.Missing.Value;


            
            if (runMode == 1 || runMode == 2)
                PlateBC(setWB, plateNum, ref plateName, ref plateBarcode);                         //Get Plate barcode settings

            if (runMode == 1 || runMode == 3)
            {
                WellBC(setWB, ref arrBCfw, ref arrBCrv);                          //Get Well barcode settings
                revPrimers = RevPrimers(setWB, species);                          //Get reverse primer sequences
                geneRecList = GeneRecSeq(setWB, species);                         //Get Genotyping settings
                isoRecList = IsoRecSeq(setWB, species);                           //Get Isotyping settings

                SubRecList(geneRecList, ref heavyRecList, ref kappaRecList, ref lambdaRecList);
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            setWB.Close(true, misValue, misValue);
            xlApp.Quit();

            if (defaultSet) File.Delete(setFile);           //Delete temp file

            Marshal.ReleaseComObject(setWB);
            Marshal.ReleaseComObject(xlApp);

        }

        // Methods: Get well barcode sequences

        public static void PlateBC(Excel.Workbook setWB, int numPlate, ref string[] plateName, ref string[] plateBarcode)
        {
            plateName = new string[numPlate];
            plateBarcode = new string[numPlate];

            Excel.Worksheet bcSheet = setWB.Worksheets["Barcodes"];

            for (int i = 0; i < numPlate; i++)
            {
                plateName[i] = bcSheet.Cells[i + 21, 1].Value;
                plateBarcode[i] = bcSheet.Cells[i + 21, 2].Value;
            }
        }


        // Methods: Get well barcode sequences

        private void WellBC(Excel.Workbook setWB, ref string[] arrBCfw, ref string[] arrBCrv)
        {
            Excel.Worksheet bcSheet = setWB.Worksheets["Barcodes"];

            arrBCfw = new string[12];
            for (int columnID = 0; columnID < 12; columnID++)
                arrBCfw[columnID] = bcSheet.Cells[columnID + 1, 2].Value;

            arrBCrv = new string[8];
            for (int rowID = 0; rowID < 8; rowID++)
                arrBCrv[rowID] = RevCompSeq(bcSheet.Cells[rowID + 13, 2].Value);

        }


        // Method: Get reverse primer sequences

        private List<string> RevPrimers(Excel.Workbook setWB, string species)
        {
            List<string> revPrimers = new List<string>();

            string sheetName = species;

            Excel.Worksheet geneSheet = setWB.Worksheets[sheetName];

            int rowID = 2;
            while (geneSheet.Cells[rowID, 1].Value != null)
            {
                string revPrimer = geneSheet.Cells[rowID, 2].Value;
                string first10bp = revPrimer.Substring(0, 10);
                revPrimers.Add(RevCompSeq(first10bp));
                rowID++;
            }

            return revPrimers;
        }


        // Method: Get gene recognition sequences

        private List<GeneRec> GeneRecSeq(Excel.Workbook setWB, string species)
        {
            List<GeneRec> geneRecList = new List<GeneRec>();

            string sheetName = species;

            Excel.Worksheet geneSheet = setWB.Worksheets[sheetName];

            int rowID = 2;
            while (geneSheet.Cells[rowID, 5].Value != null)
            {
                string geneName = geneSheet.Cells[rowID, 5].Value;
                string recSeq = geneSheet.Cells[rowID, 6].Value;
                int lengthC = (int) geneSheet.Cells[rowID, 7].Value;
                int distCDR3 = lengthC + 30;                               //For IgK and IgL, FR4 length is 30 bp
                if (geneName == "IgG") distCDR3 += 3;                      //For IgG, FR4 length is 33 bp
                geneRecList.Add(new GeneRec(geneName, recSeq, distCDR3));

                rowID++;
            }

            return geneRecList;
        }

        private List<GeneRec> IsoRecSeq(Excel.Workbook setWB, string species)
        {
            List<GeneRec> isoRecList = new List<GeneRec>();

            string sheetName = species;

            Excel.Worksheet isoSheet = setWB.Worksheets[sheetName];

            int rowID = 2;
            while (isoSheet.Cells[rowID, 10].Value != null)
            {
                string isoName = isoSheet.Cells[rowID, 10].Value;
                string recSeq = isoSheet.Cells[rowID, 11].Value;
                isoRecList.Add(new GeneRec(isoName, recSeq, 0));

                rowID++;
            }

            return isoRecList;
        }



        // Method: Reverse complement sequence

        public static string RevCompSeq(string currSeq)
        {
            string rcSeq = "";
            for (int i = (currSeq.Length - 1); i >= 0; i--)
            {
                char t = currSeq[i];

                switch (t)
                {
                    case 'C':
                        rcSeq += "G";
                        break;
                    case 'G':
                        rcSeq += "C";
                        break;
                    case 'T':
                        rcSeq += "A";
                        break;
                    case 'A':
                        rcSeq += "T";
                        break;
                }
            }
            return rcSeq;
        }


        //Method: Sublists of recognition sequences

        private void SubRecList(List<SetValues.GeneRec> geneRecList, ref List<SetValues.GeneRec> heavyRecList, ref List<SetValues.GeneRec> kappaRecList, ref List<SetValues.GeneRec> lambdaRecList)
        {
            for (int i = 0; i < geneRecList.Count; i++)
            {
                string geneName = geneRecList[i].geneName;
                switch (geneName)
                {
                    case "IgK":
                        kappaRecList.Add(geneRecList[i]);
                        break;
                    case "IgL":
                        lambdaRecList.Add(geneRecList[i]);
                        break;
                    default:
                        heavyRecList.Add(geneRecList[i]);
                        break;
                }
            }
        }

    }
}

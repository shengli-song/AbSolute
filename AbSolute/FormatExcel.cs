using System;
using Excel = Microsoft.Office.Interop.Excel;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Reflection;
using System.IO;



namespace AbSolute
{
    public static class FormatExcel
    {

        public static void CreateOutputTemplate()
        {
            Excel.Application xlApp = new Excel.Application();                     //Launch Excel App

            if (xlApp == null)                                                     //Check Excel App
            {
                MessageBox.Show("Excel is not properly installed!!");
                return;
            }

            Excel.Workbook nWB;
            object misValue = System.Reflection.Missing.Value;
            nWB = xlApp.Workbooks.Add(misValue);                            //Create Workbook

            string[] frontSheets =
            {
                "Instructions",
                "Summary",
                "Well_Index",
                "IgH_Cons",
                "IgH_Neat",
                "IgK_Cons",
                "IgK_Neat",
                "IgL_Cons",
                "IgL_Neat",
                "Error"
            };

            string[] summaryItems =
            {
                "Category",
                "Total Number of CCS Reads",
                "# QC-passed IgH CCS Reads",
                "# QC-passed IgK CCS Reads",
                "# QC-passed IgL CCS Reads",
                "# Reads with Naming Error",
                "# Reads with Sequence Length Error",
                "# Reads with Barcoding Error",
                "# Reads with Genotyping Error"
            };


            //Delect extra worksheets
            while (nWB.Worksheets.Count > 1)
            {
                int n = nWB.Worksheets.Count;
                nWB.Worksheets[n].Delete();
            }

            Console.WriteLine("Create and format front worksheets ................");

            //Create front worksheets
            nWB.Worksheets[1].Name = frontSheets[0];
            for (int sN = 1; sN < frontSheets.Length; sN++)
            {
                int count = nWB.Worksheets.Count;
                Excel.Worksheet addedSheet = nWB.Worksheets.Add(misValue, nWB.Worksheets[count], misValue, misValue);
                addedSheet.Name = frontSheets[sN];
            }

            //Create individual well worksheets
            string[] gene = { "IgH", "IgK", "IgL" };
            for (int rowN = 1; rowN <= 8; rowN++)
            {
                for (int columnN = 1; columnN <= 12; columnN++)
                {
                    string makeUp = "";
                    if (columnN < 10) makeUp = "0";       //A01, A02, ... A09, A10, A11, A12

                    for (int geneID = 0; geneID < gene.Length; geneID++)
                    {
                        int count = nWB.Worksheets.Count;
                        Excel.Worksheet addedSheet = nWB.Worksheets.Add(misValue, nWB.Worksheets[count], misValue, misValue);
                        addedSheet.Name = ((char)(rowN + 64)).ToString() + makeUp + columnN.ToString() + "_" + gene[geneID];              //ASCII: 'A' = 65
                    }

                }
            }
            

            //Initialization of Instruction worksheet
            Excel.Worksheet instrSheet = nWB.Worksheets["Instructions"];
            instrSheet.Range["A1", "A28"].Style.Font.Name = "Calibri";
            instrSheet.Cells[1, 1] = "Sheets “IgH-Cons”, “IgK-Cons” and “IgL-Cons” display consensus sequences";
            instrSheet.Cells[2, 1] = "Column A shows internal names";
            instrSheet.Cells[3, 1] = "Example: A01-1-IgG-N20_MK-K";
            instrSheet.Cells[4, 1] = "A01, Well position";
            instrSheet.Cells[5, 1] = "1, CDR3 group";
            instrSheet.Cells[6, 1] = "IgG, Ab gene name";
            instrSheet.Cells[7, 1] = "N20, the number of CCS reads used to generate consensus sequence";
            instrSheet.Cells[8, 1] = "MK-K, the same consensus alignment sequences obtained with MUSCLE and Kalign programs, the results with Kalign were shown";
            instrSheet.Cells[9, 1] = "Disputing consensus alignment sequences with different programs are highlighted in yellow";

            instrSheet.Cells[12, 1] = "Column D shows consensus sequences in a FASTA format with quality score";
            instrSheet.Cells[13, 1] = "Row 1: Sequences name = “Experimental Info” - “Sample Name” in the plate map loaded";
            instrSheet.Cells[14, 1] = "Row 2: Consensus sequence";
            instrSheet.Cells[15, 1] = "Row 3: Quality score at each position";
            instrSheet.Cells[16, 1] = "“-” stands for 100% identical throughout all sequences analyzed";
            instrSheet.Cells[17, 1] = "Numbers indicates percent of identity (9: 90-99%, 8: 80-89%, and so on)";
            instrSheet.Cells[18, 1] = "You may select this column to copy all consensus sequences and save as an FASTA file for downstream analysis";
            instrSheet.Cells[19, 1] = "Numbers and “-”s in quality score row won’t interfere with downstream analysis";

            instrSheet.Cells[22, 1] = "Sheets “IgH-Neat”, “IgK-Neat” and “IgL-Neat” display consensus sequences without “-” and quality scores";

            instrSheet.Cells[25, 1] = "There are (96 × 3) wellSheets (96 wells, 3 genes)";
            instrSheet.Cells[26, 1] = "Column A shows randomly selected CCS reads to generate consensus sequences";
            instrSheet.Cells[27, 1] = "Column J shows all CCS reads of this gene type in this well";
            instrSheet.Cells[28, 1] = "Again, you may select the column to copy all sequences in FASTA format for any other analysis";

            //Initialization of Summary worksheet
            Excel.Worksheet summarySheet = nWB.Worksheets["Summary"];

            for (int item = 0; item < summaryItems.Length; item++)
                summarySheet.Cells[item + 1, 1] = summaryItems[item];
            summarySheet.Cells[1, 2] = "Counts";
            summarySheet.Cells[1, 3] = "Percent of total";
            summarySheet.Range["A1", "C" + summaryItems.Length.ToString()].Style.Font.Name = "Courier New";
            summarySheet.Columns.AutoFit();


            //Initialization of Well Index worksheet
            Excel.Worksheet indexSheet = nWB.Worksheets["Well_Index"];
            IndexMap(indexSheet);


            Console.Write("Format well worksheets ");

            //Initialization of individual well worksheets
            nWB.Activate();
            int sheetCount = 0;
            for (int sheetN = frontSheets.Length + 1; sheetN < frontSheets.Length + 289; sheetN++)
            {
                sheetCount++;
                if (sheetCount % 3 == 0) Console.Write(".");

                Excel.Worksheet wellSheet = nWB.Worksheets[sheetN];

                wellSheet.Cells[1, 2] = "0";
                wellSheet.Cells[1, 3] = "CCS Analyzed";
                wellSheet.Cells[1, 4] = "CDR3 Group";
                wellSheet.Cells[1, 6] = "#Mutations";
                wellSheet.Cells[1, 7] = "#Insertions";
                wellSheet.Cells[1, 8] = "#Deletions";
                wellSheet.Cells[1, 9] = "Back to Well Index";

                wellSheet.Cells[1, 11] = "0";
                wellSheet.Cells[1, 12] = "CCS in this well";
                wellSheet.Cells[1, 13] = "CDR3 Group";

                if (sheetCount % 3 == 1)                  //IgH wellSheet only
                {
                    wellSheet.Cells[1, 5] = "Isotype";
                    wellSheet.Cells[1, 14] = "Isotype";
                    wellSheet.Range["N1"].Interior.Color = Excel.XlRgbColor.rgbLightGrey;
                }

                wellSheet.Columns.AutoFit();
                wellSheet.Columns[2].ColumnWidth = 6;
                wellSheet.Columns[11].ColumnWidth = 6;

                wellSheet.Range["B1", "C1"].Interior.Color = Excel.XlRgbColor.rgbYellow;
                wellSheet.Range["D1", "H1"].Interior.Color = Excel.XlRgbColor.rgbLightGrey;
                wellSheet.Range["K1", "L1"].Interior.Color = Excel.XlRgbColor.rgbYellow;
                wellSheet.Range["M1"].Interior.Color = Excel.XlRgbColor.rgbLightGrey;
                Excel.Range hyperLink = wellSheet.Range["I1"];
                hyperLink.Interior.Color = Excel.XlRgbColor.rgbYellow;
                wellSheet.Hyperlinks.Add(hyperLink, "", "Well_Index!A1", "");

                FreezeTopRow(wellSheet);
            }
            Console.WriteLine();

            string currentDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);    //Program location

            string filePathName = currentDirectory + "\\OutputTemplate.xlsx";
            nWB.Worksheets[1].Select();
            nWB.SaveAs(filePathName, Excel.XlFileFormat.xlOpenXMLWorkbook, misValue, misValue, false, false, Excel.XlSaveAsAccessMode.xlNoChange, Excel.XlSaveConflictResolution.xlUserResolution, true, misValue, misValue, misValue);
            nWB.Close(true, misValue, misValue);
            xlApp.Quit();

            Marshal.ReleaseComObject(nWB);
            Marshal.ReleaseComObject(xlApp);
        }


        private static void IndexMap(Excel.Worksheet mapSheet)
        {
            for (int rowN = 1; rowN <= 8; rowN++)
            {
                mapSheet.Cells[rowN + 1, 1] = ((char)(rowN + 64)).ToString();
                mapSheet.Cells[rowN + 12, 1] = ((char)(rowN + 64)).ToString();
                mapSheet.Cells[rowN + 23, 1] = ((char)(rowN + 64)).ToString();
                mapSheet.Cells[rowN + 1, 1].Interior.Color = Excel.XlRgbColor.rgbLightGrey;
                mapSheet.Cells[rowN + 12, 1].Interior.Color = Excel.XlRgbColor.rgbLightGrey;
                mapSheet.Cells[rowN + 23, 1].Interior.Color = Excel.XlRgbColor.rgbLightGrey;
            }

            for (int columnN = 1; columnN <= 12; columnN++)
            {
                mapSheet.Cells[1, columnN + 1] = columnN.ToString();
                mapSheet.Cells[12, columnN + 1] = columnN.ToString();
                mapSheet.Cells[23, columnN + 1] = columnN.ToString();
                mapSheet.Cells[1, columnN + 1].Interior.Color = Excel.XlRgbColor.rgbLightGrey;
                mapSheet.Cells[12, columnN + 1].Interior.Color = Excel.XlRgbColor.rgbLightGrey;
                mapSheet.Cells[23, columnN + 1].Interior.Color = Excel.XlRgbColor.rgbLightGrey;
            }

            mapSheet.Cells[1, 1] = "IgH";
            mapSheet.Cells[12, 1] = "IgK";
            mapSheet.Cells[23, 1] = "IgL";
            mapSheet.Cells[1, 1].Interior.Color = Excel.XlRgbColor.rgbYellow;
            mapSheet.Cells[12, 1].Interior.Color = Excel.XlRgbColor.rgbYellow;
            mapSheet.Cells[23, 1].Interior.Color = Excel.XlRgbColor.rgbYellow;
        }


        public static void FreezeTopRow(Excel.Worksheet mySheet)                  //Freeze top row
        {
            mySheet.Activate();
            mySheet.Application.ActiveWindow.SplitRow = 1;
            mySheet.Application.ActiveWindow.FreezePanes = true;
        }

    }
}

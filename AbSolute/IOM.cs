using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Excel = Microsoft.Office.Interop.Excel;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Reflection;
using System.IO;
using System.Threading;

namespace AbSolute
{
    class IOM            //Input and Output Methods
    {
        public static string FilePathFull()
        {
            OpenFileDialog flog = new OpenFileDialog();
            DialogResult result = flog.ShowDialog();
            if (result == DialogResult.OK)
            {
                return flog.FileName;
            }
            else
            {
                return "";
            }
        }


        public static void WriteResourceToFile(string resourceName, string fileName)
        {
            using (var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                using (var file = new FileStream(fileName, FileMode.Create, FileAccess.Write))
                {
                    resource.CopyTo(file);
                }
            }
        }


        public static void OutputPlateCCS(List<DemultiPlate.ActiPlate> actiPlate, string filePath, string fileName)
        {
            Console.WriteLine("    Output demultiplexed CCS reads for each plate...");
            int numActPlate = actiPlate.Count;

            Thread[] threads = new Thread[numActPlate];

            for (int i = 0; i < numActPlate; i++)
            {
                int y = i;            //To avoid overflow

                threads[y] = new Thread(() => OutputPlate(y));
                threads[y].Start();
                threads[y].IsBackground = true;
            }

            for (int i = 0; i < numActPlate; i++)
            {
                int y = i;
                threads[y].Join();
                threads[y] = null;
            }


            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();


            void OutputPlate(int y)
            {
                File.WriteAllLines(filePath + "\\" + fileName + "_" + actiPlate[y].plateName + ".fasta", actiPlate[y].plateCCS);
            }
        }


        public static void OutputSummary(Excel.Worksheet sheetSummary, int[] countCCS)
        {
            countCCS[4] -= 1;                           //Correct a systemic error
            for (int i = 0; i < countCCS.Length; i++)
            {
                sheetSummary.Cells[i + 2, 2] = countCCS[i];
                if (countCCS[0] > 0)
                {
                    double percent = (double)countCCS[i] * 100 / countCCS[0];
                    sheetSummary.Cells[i + 2, 3] = Math.Round(percent, 1);
                }
            }
        }

        public static void OutputWellCCS(Excel.Workbook outWB, string geneName, List<DemultiWell.GoodCCS>[] geneCCS,
                                            int[][][] indexSelected96, Consensus.InfoSelected[][][] infoSelected96)
        {
            Excel.Worksheet indexSheet = outWB.Worksheets["Well_Index"];

            int startRow = 0;
            switch (geneName)
            {
                case "IgH": startRow = 1; break;
                case "IgK": startRow = 12; break;
                case "IgL": startRow = 23; break;
            }

            for (int w = 0; w < 96; w++)
            {


                string wellName = FormAbSolute.wellName[w];
                int wellCount = geneCCS[w].Count;

                int numRow = w / 12 + 1;                                                                     //Row A = 1, Row B = 2
                int numColumn = w % 12 + 1;                                                                  //Column 1 = 1, Column 2 = 2
                Excel.Range indexWell = indexSheet.Cells[numRow + startRow, numColumn + 1];
                indexWell.Value = wellCount;                                                                 //Output CCS count in indexSheet
                if (wellCount != 0) indexSheet.Hyperlinks.Add(indexWell, "", "'" + wellName + "_" + geneName + "'!A1", "");      //Add a hyperlink to corresponding wellSheet

                Excel.Worksheet wellSheet = outWB.Worksheets[wellName + "_" + geneName];
                wellSheet.Cells[1, 11] = wellCount;

                int rows = wellCount * 2;
                int columns = 5;

                var wellData = new object[rows, columns];

                for (int i = 0; i < wellCount; i++)
                {
                    wellData[i * 2, 0] = ">" + geneCCS[w][i].seqName;                  //Output sequence name
                    wellData[i * 2 + 1, 0] = geneCCS[w][i].seqCCS;                     //Output CCS sequence
                    wellData[i * 2, 3] = geneCCS[w][i].groupCDR3;                      //Output CDR3 group
                    if (geneName == "IgH")
                        wellData[i * 2, 4] = geneCCS[w][i].geneGroup;           //Output gene group or isotype

                }

                WriteArray(wellData, 2, 10, wellSheet);


                ///////////////////////////////// Output selected CCS ////////////////////////////



                int selCount = 0;
                for (int g = 0; g < indexSelected96[w].Length; g++)
                    selCount += indexSelected96[w][g].Length;

                wellSheet.Cells[1, 2] = selCount;      //Number of CCS analyzed

                rows = selCount * 2;
                columns = 8;

                var selData = new object[rows, columns];

                int countCCS = 0;

                for (int g = 0; g < indexSelected96[w].Length; g++)
                    for (int c = 0; c < indexSelected96[w][g].Length; c++)
                    {
                        int i = indexSelected96[w][g][c];
                        selData[countCCS * 2, 0] = ">" + geneCCS[w][i].seqName;
                        selData[countCCS * 2 + 1, 0] = geneCCS[w][i].seqCCS;
                        selData[countCCS * 2, 3] = geneCCS[w][i].groupCDR3;
                        if (geneName == "IgH")
                            selData[countCCS * 2, 4] = geneCCS[w][i].geneGroup;
                        selData[countCCS * 2, 5] = infoSelected96[w][g][c].countMut;
                        selData[countCCS * 2, 6] = infoSelected96[w][g][c].countIns;
                        selData[countCCS * 2, 7] = infoSelected96[w][g][c].countDel;
                        countCCS++;
                    }

                WriteArray(selData, 2, 1, wellSheet);
            }
        }


        public static void OutputConsensus(Excel.Workbook outWB, string geneName, List<Consensus.ConsensusCCS> consCCSList, List<List<int>> indexConsCCS)
        {
            Excel.Worksheet consSheet = outWB.Worksheets[geneName + "_Cons"];

            int rows = consCCSList.Count * 3;

            var conData = new object[rows, 4];
            for (int i = 0; i < consCCSList.Count; i++)
            {
                conData[i * 3, 0] = consCCSList[i].intlName;
                conData[i * 3, 3] = consCCSList[i].conName;
                conData[i * 3 + 1, 3] = consCCSList[i].conCCS;
                conData[i * 3 + 2, 3] = consCCSList[i].strQuality;
            }

            WriteArray(conData, 1, 1, consSheet);

            HighlightDisputes(consSheet, indexConsCCS);
        }


        private static void HighlightDisputes(Excel.Worksheet workSheet, List<List<int>> indexConsCCS)
        {
            for (int i = 0; i < indexConsCCS.Count; i++)
            {
                if (indexConsCCS[i].Count > 1)
                {
                    for (int j = 0; j < indexConsCCS[i].Count; j++)
                        workSheet.Cells[indexConsCCS[i][j] * 3 + 1, 1].Interior.Color = Excel.XlRgbColor.rgbYellow;
                }
            }
        }


        public static void OutputNeat(Excel.Workbook outWB, string geneName, List<Consensus.ConsensusCCS> conCCSList, List<List<int>> indexConsCCS)
        {
            Excel.Worksheet neatSheet = outWB.Worksheets[geneName + "_Neat"];

            int rows = conCCSList.Count * 3;

            var intlName = new object[rows, 1];
            var neatDNA = new object[rows, 1];

            for (int i = 0; i < conCCSList.Count; i++)
            {
                intlName[i * 3, 0] = conCCSList[i].intlName;
                neatDNA[i * 3, 0] = conCCSList[i].conName;
                neatDNA[i * 3 + 1, 0] = conCCSList[i].neatConCCS;
            }

            WriteArray(intlName, 1, 1, neatSheet);
            WriteArray(neatDNA, 1, 4, neatSheet);

            HighlightDisputes(neatSheet, indexConsCCS);
        }



        public static void OutputProductive(Excel.Workbook outWB, string geneName, List<Consensus.ConsensusCCS> conCCSList, List<List<int>> indexConsCCS)
        {
            Excel.Worksheet prodSheet = outWB.Worksheets[geneName + "_Prod"];

            int rows = conCCSList.Count * 3;

            var intlName = new object[rows, 1];
            var prodDNA = new object[rows, 1];
            var prodAA = new object[rows, 1];
            var errorData = new object[rows, 1];

            for (int i = 0; i < conCCSList.Count; i++)
            {
                intlName[i * 3, 0] = conCCSList[i].intlName;

                if (conCCSList[i].peptide != "")
                {
                    prodDNA[i * 3, 0] = conCCSList[i].conName;
                    prodDNA[i * 3 + 1, 0] = conCCSList[i].neatConCCS;

                    prodAA[i * 3, 0] = conCCSList[i].conName;
                    prodAA[i * 3 + 1, 0] = conCCSList[i].peptide;
                }
                else
                {
                    errorData[i * 3, 0] = conCCSList[i].conName;
                    errorData[i * 3 + 1, 0] = conCCSList[i].transError;
                }
            }

            WriteArray(intlName, 1, 1, prodSheet);
            WriteArray(prodDNA, 1, 4, prodSheet);
            WriteArray(prodAA, 1, 8, prodSheet);
            WriteArray(errorData, 1, 12, prodSheet);

            for (int i = 0; i < conCCSList.Count; i++)
            {
                if (conCCSList[i].peptide == "")
                {
                    Excel.Range errorWell = prodSheet.Cells[i * 3 + 1, 12];
                    string wellSheetName = conCCSList[i].wellSheetName;
                    prodSheet.Hyperlinks.Add(errorWell, "", "'" + wellSheetName + "'!A1", "");      //Add a hyperlink to corresponding wellSheet
                }
            }

            HighlightDisputes(prodSheet, indexConsCCS);
        }


        public static void OutputError(Excel.Workbook outWB, List<DemultiWell.BadCCS> errorCCS)
        {
            Excel.Worksheet errorSheet = outWB.Worksheets["Error"];

            int rows = errorCCS.Count;
            int columns = 2;

            var errorData = new object[rows, columns];
            for (int i = 0; i < rows; i++)
            {
                errorData[i, 0] = ">" + errorCCS[i].seqName;
                errorData[i, 1] = errorCCS[i].errorMsg;
            }

            WriteArray(errorData, 1, 1, errorSheet);
        }


        public static void WriteArray(object[,] data, int startRow, int startColumn, Excel.Worksheet worksheet)
        {
            int rows = data.GetLength(0);
            int columns = data.GetLength(1);

            if (rows != 0)
            {
                var startCell = (Excel.Range)worksheet.Cells[startRow, startColumn];
                var endCell = (Excel.Range)worksheet.Cells[startRow + rows - 1, startColumn + columns - 1];
                var writeRange = worksheet.Range[startCell, endCell];

                writeRange.Value2 = data;
            }
        }
    }
}

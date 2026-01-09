using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;
using Excel = Microsoft.Office.Interop.Excel;
using System.Threading;
using System.Text;
using System.Collections.Generic;
using System.Reflection;
using System.Media;
using System.Diagnostics;
using System.IO.Compression;
using static System.Random;




namespace AbSolute
{


    public partial class FormAbSolute : Form
    {
        public int runMode = 1;                         //Default: Run mode = 1 = DemultiPlate-DemultiWell-Consensus; Change when clicked: 2 = DemultiPlate, 3 = DemultiWell-Consensus
        public static string errorMsg = "";

        public static string settingError = "";
        public List<string> defaultSpeciesList = new List<string> {"Human", "Rhesus", "Mouse", "Rhesus_V1", "Rhesus_V2" };
        public List<string> userSpeciesList = new List<string>();
        public static int defaultPlateNum = 20;
        public static int userPlateNum = 0;

        public string species = "Rhesus";                                                        //Default: species = Rhesus
        public static int xSpecies = 1;                                                          //Default: species = Rhesus
        public static int plateNum;                                                              //Count of valid plate name and plate barcode in setting file

        public static bool defaultSettings = true;             //Default: Use default settings
        public static bool isotypeIgG = false;          //Default: Disable Isotyping of IgG
        public static int minCCS = 5;                   //Threshold for minimal CCS number to carry out consensus analysis
        public static int maxCCS = 20;                  //Threshold for maxmal CCS reads selected for consensus analysis

        public static int numThread = Environment.ProcessorCount;       //Default number of threads

        public string filePath = "";
        public static string[] sampleName = new string[96];
        public static string[] wellName = new string[96];

        public int[] plateSelected = new int[0];

        public static bool useMUSCLE = true;
        public static bool useKalign = true;
        public static bool useExternal = false;

        public static string argMUSCLE = "-in InputFile -out OutputFile";
        public static string argKalign = "-i InputFile -o OutputFile";
        public static string fileNameExternal = "";
        public static string argExternal = "";

        string[] mainSettings = new string[8];

        public FormAbSolute()
        {
            InitializeComponent();
            CheckAddOns();
            SetThreadNum();
            GetUserSpeciesListAndPlateNum();
            LoadMainSettings();
            SetSpeciesListAndPlateNum();

            LoadAlignSettings();
            Ready2Run();
        }


        private void LoadMainSettings()
        {
            StreamReader setFile = new StreamReader("AbSolute_AddOn\\MainSettings");

            try
            {
                for (int i = 0; i < mainSettings.Length; i++)
                    mainSettings[i] = setFile.ReadLine();

                checkMUSCLE.Checked = Convert.ToBoolean(mainSettings[0]);
                checkKalign.Checked = Convert.ToBoolean(mainSettings[1]);
                checkExternal.Checked = Convert.ToBoolean(mainSettings[2]);
                radioDefaultSettings.Checked = Convert.ToBoolean(mainSettings[3]);
                radioUserDefined.Checked = !Convert.ToBoolean(mainSettings[3]);
                xSpecies = Convert.ToInt32(mainSettings[4]);

                radioIsoEnable.Checked = Convert.ToBoolean(mainSettings[5]);
                radioIsoDisable.Checked = !Convert.ToBoolean(mainSettings[5]);
                textMinCCS.Text = mainSettings[6];
                textMaxCCS.Text = mainSettings[7];
            }
            catch               //If exception happens, load default Main Settings
            {
                setFile.Close();
                IOM.WriteResourceToFile("AbSolute.MainSettings.txt", "AbSolute_AddOn\\MainSettings");
                LoadMainSettings();
            }
            finally
            {
                setFile.Close();
            }
        }


        public static void SaveMainSettings()
        {
            string[] mainSettings = new string[8]
            {
                useMUSCLE.ToString(),
                useKalign.ToString(),
                useExternal.ToString(),
                defaultSettings.ToString(),
                xSpecies.ToString(),
                isotypeIgG.ToString(),
                minCCS.ToString(),
                maxCCS.ToString()
            };

            File.WriteAllLines("AbSolute_AddOn\\MainSettings", mainSettings);
        }

        private void LoadAlignSettings()
        {
            StreamReader setFile = new StreamReader("AbSolute_AddOn\\AlignmentSettings");

            string[] alignSettings = new string[6];

            try
            {
                for (int i = 0; i < alignSettings.Length; i++)
                    alignSettings[i] = setFile.ReadLine();

                argMUSCLE = alignSettings[0];
                argKalign = alignSettings[1];
                fileNameExternal = alignSettings[2];
                argExternal = alignSettings[3];
            }
            catch               //If exception happens, load default Alignment Settings
            {
                setFile.Close();
                IOM.WriteResourceToFile("AbSolute.AlignmentSettings.txt", "AbSolute_AddOn\\AlignmentSettings");
                LoadAlignSettings();
            }
            finally
            {
                setFile.Close();
            }

        }


        private void CheckAddOns()
        {
            if (!Directory.Exists("AbSolute_AddOn"))
                Directory.CreateDirectory("AbSolute_AddOn");

            if (!File.Exists("AbSolute_AddOn\\MainSettings"))
                IOM.WriteResourceToFile("AbSolute.MainSettings.txt", "AbSolute_AddOn\\MainSettings");                         //Write default settings file as active setting file
            if (!File.Exists("AbSolute_AddOn\\AlignmentSettings"))
                IOM.WriteResourceToFile("AbSolute.AlignmentSettings.txt", "AbSolute_AddOn\\AlignmentSettings");               //Write default settings file as active setting file
            if (!File.Exists("AbSolute_AddOn\\User_Defined_Settings.xlsx"))
                IOM.WriteResourceToFile("AbSolute.DefaultSettings.xlsx", "AbSolute_AddOn\\User_Defined_Settings.xlsx");       //Write default settings excel file as user-defined setting file
            if (!File.Exists("AbSolute_AddOn\\muscle.exe"))
                IOM.WriteResourceToFile("AbSolute.muscle.exe", "AbSolute_AddOn\\muscle.exe");    
            if (!File.Exists("AbSolute_AddOn\\kalign.exe"))
                IOM.WriteResourceToFile("AbSolute.kalign.exe", "AbSolute_AddOn\\kalign.exe");    
        }


        private void SetThreadNum()
        {
            int maxThreadNum = Environment.ProcessorCount;
            comboThreads.Items.Clear();

            for (int i = maxThreadNum; i > 0; i--)
                comboThreads.Items.Add(i);
            comboThreads.SelectedIndex = 0;
        }


        private void GetUserSpeciesListAndPlateNum()
        {
            settingError = "";
            SetValues.GetUserSpeciesListAndPlateNum(ref userSpeciesList, ref userPlateNum, ref settingError);

            if (settingError != "")
            {
                Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! ERROR !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                Console.WriteLine(settingError);
                Console.WriteLine();
            }
        }


        private void SetSpeciesListAndPlateNum()
        {
            List<string> speciesList = new List<string>();

            if (!defaultSettings && settingError != "")                //Load Default Settings in case of error in User-Defined Settings
            {
                Console.WriteLine("Only Default Settings are applicable.");
                Console.WriteLine("Please correct errors in User-Defined Settings as needed.");
                Console.WriteLine();
                defaultSettings = true;
                radioDefaultSettings.Checked = true;
            }

            if (defaultSettings)
            {
                speciesList = defaultSpeciesList;
                plateNum = defaultPlateNum;
            }
            else
            {
                speciesList = userSpeciesList;
                plateNum = userPlateNum;
            }

            comboSpecies.Items.Clear();
            for (int i = 0; i < speciesList.Count; i++)
                comboSpecies.Items.Add(speciesList[i]);
            if (xSpecies >= speciesList.Count)
                xSpecies = 0;
            comboSpecies.SelectedIndex = xSpecies;
            species = comboSpecies.SelectedItem.ToString();
        }



        private void radioDefaultSettings_CheckedChanged(object sender, EventArgs e)
        {
            if (radioDefaultSettings.Checked)
            {
                defaultSettings = true;
                SetSpeciesListAndPlateNum();
                Ready2Run();
            }
        }


        private void radioUserDefined_CheckedChanged(object sender, EventArgs e)
        {
            if (radioUserDefined.Checked)
            {
                defaultSettings = false;
                GetUserSpeciesListAndPlateNum();
                SetSpeciesListAndPlateNum();
                Ready2Run();
            }
        }


        private void Ready2Run()                                              //Control the Run button availability
        {
            string inputCCS = textInputCCS.Text.Trim();
            string plateMap = textPlateMap.Text.Trim();
            CheckAlignMethods();

            bool ready2Run = true;

            if (inputCCS.Equals("") || !File.Exists(inputCCS)) ready2Run = false;

            if (radioDeA.Checked || radioDeDeA.Checked)
            {
                if (plateMap.Equals("") || !File.Exists(plateMap))
                    ready2Run = false;
                if (!useMUSCLE && !useKalign && !useExternal)
                    ready2Run = false;
            }

            if (comboSpecies.Items.Count == 0) ready2Run = false;

            buttonRun.Enabled = ready2Run;
        }


        private void CheckAlignMethods()
        {
            useMUSCLE = checkMUSCLE.Checked;
            useKalign = checkKalign.Checked;
            useExternal = checkExternal.Checked;

            if (fileNameExternal == "" || argExternal == "")
                useExternal = false;
        }


        private void TestAlignMethod()
        {
            errorMsg = "";

            string inputFile = Path.GetTempPath() + Guid.NewGuid().ToString() + ".txt";          //Get temp inputFile (.txt)
            IOM.WriteResourceToFile("AbSolute.AlignTest.txt", inputFile);

            if (useMUSCLE)
            {
                string outputFileM = Path.GetTempPath() + Guid.NewGuid().ToString() + ".txt";         //Get temp outputFile (.txt)
                string fileName = "AbSolute_AddOn\\muscle.exe";
                string arguments = argMUSCLE.Replace("InputFile", inputFile);
                arguments = arguments.Replace("OutputFile", outputFileM);

                Consensus.AlignWithProgram(fileName, arguments, inputFile, outputFileM, ref errorMsg);

                if (!File.Exists(outputFileM) || errorMsg != "")
                {
                    errorMsg = "MUSCLE Program: Arguments error";
                    return;
                }
                else File.Delete(outputFileM);
            }

            if (useKalign)
            {
                string outputFileK = Path.GetTempPath() + Guid.NewGuid().ToString() + ".txt";         //Get temp outputFile (.txt)
                string fileName = "AbSolute_AddOn\\kalign.exe";
                string arguments = argKalign.Replace("InputFile", inputFile);
                arguments = arguments.Replace("OutputFile", outputFileK);

                Consensus.AlignWithProgram(fileName, arguments, inputFile, outputFileK, ref errorMsg);

                if (!File.Exists(outputFileK) || errorMsg != "")
                {
                    errorMsg = "Kalign Program: Arguments error";
                    return;
                }
                else File.Delete(outputFileK);
            }

            if (useExternal)
            {
                string outputFileE = Path.GetTempPath() + Guid.NewGuid().ToString() + ".txt";         //Get temp outputFile (.txt)
                string fileName = fileNameExternal;
                string arguments = argExternal.Replace("InputFile", inputFile);
                arguments = arguments.Replace("OutputFile", outputFileE);
            
                Consensus.AlignWithProgram(fileName, arguments, inputFile, outputFileE, ref errorMsg);
            
                if (!File.Exists(outputFileE) || errorMsg != "")
                {
                    errorMsg = "External Program: Program or arguments error";
                    return;
                }
                else File.Delete(outputFileE);
            }

            File.Delete(inputFile);
        }

        private void UIThread(MethodInvoker code)         //Cross-thread control of UI
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(code);
                return;
            }
            this.Invoke(code);
        }


        private void buttonRun_Click(object sender, EventArgs e)
        {
            ThreadPool.QueueUserWorkItem(DoWork);
        }


        private void DoWork(object state)
        {
            Program.KillZombieExcelProcess();
            EnableInputs(false);
            EnableOutput(false);

            try
            {
                minCCS = Convert.ToInt32(textMinCCS.Text);
                maxCCS = Convert.ToInt32(textMaxCCS.Text);
            }
            catch(Exception ex)
            {
                errorMsg = "CCS for Consensus Error: " + ex.Message.ToString();
                goto ErrorAbort;
            }


            if (runMode == 1 || runMode == 3)
                TestAlignMethod();

            if (errorMsg != "")
                goto ErrorAbort;


            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "  Start");
            Console.WriteLine("    Input bulk CCS file...");

            string inputFile = textInputCCS.Text;
            string bulkCCS = "";

            filePath = Path.GetDirectoryName(inputFile);
            string fileName = Path.GetFileNameWithoutExtension(inputFile);

            SetValues setValues = new SetValues(runMode, species, plateNum, defaultSettings);

            List<string> plateNames = new List<string>();


            if (runMode == 1 || runMode == 2)
            {
                List<string> bulkCCSBatch = new List<string>();
                string errorMsg = string.Empty;
                int BatchSize = 10000;

                void ProcessBatch(List<string> batch, string filePath1, string fileName1, SetValues setValues1)
                {
                    string bulkCCS1 = string.Join("\n", batch); 
                    DemultiPlate DP = new DemultiPlate(bulkCCS1, setValues1.plateBarcode, setValues1.plateName);
                    IOM.OutputPlateCCS(DP.actiPlate, filePath1, fileName1);

                    for (int i = 0; i < DP.actiPlate.Count; i++)
                        plateNames.Add(DP.actiPlate[i].plateName);

                    bulkCCS1 = null;
                    DP.plateCCSList = null;
                    DP.actiPlate = null;
                }

                try
                {
                    FileStream fs = new FileStream(inputFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    using (StreamReader sr = new StreamReader(fs, Encoding.GetEncoding("GB2312")))
                    {
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            bulkCCSBatch.Add(line);
                            if (bulkCCSBatch.Count >= BatchSize)
                            {
                                ProcessBatch(bulkCCSBatch, filePath, fileName, setValues);
                                bulkCCSBatch.Clear(); // Clear the batch after processing
                            }
                        }

                        // Process the final batch if there are remaining lines
                        if (bulkCCSBatch.Count > 0)
                        {
                            ProcessBatch(bulkCCSBatch, filePath, fileName, setValues);
                        }
                    }
                }
                catch (Exception ex)
                {
                    errorMsg = "Input Bulk CCS File Error: " + ex.Message.ToString();
                    goto ErrorAbort;
                }

            }


            if (runMode == 3)
            {

                try
                {
                    FileStream fs = new FileStream(inputFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    StreamReader sr = new StreamReader(fs, Encoding.GetEncoding("GB2312"));
                    bulkCCS = sr.ReadToEnd();
                    sr.Close();
                }
                catch (Exception ex)
                {
                    errorMsg = "Input Bulk CCS File Error: " + ex.Message.ToString();
                    goto ErrorAbort;
                }

                GetWellName();
                int xPlateName = fileName.LastIndexOf("_") + 1;
                string plateName = fileName.Substring(xPlateName);

                GetSampleName(plateName, ref errorMsg);
                if (errorMsg != "")
                    goto ErrorAbort;

                DemuliWellConsensus(bulkCCS, setValues, filePath, fileName, plateName, ref errorMsg);
                if (errorMsg != "")
                    goto ErrorAbort;

                bulkCCS = null;
            }


            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();


            if (runMode == 1)
            {
                GetWellName();

                for (int i = 0; i < plateNames.Count; i++)
                {
                    string plateName = plateNames[i];

                    Console.WriteLine();
                    Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "  Start analysis of " + plateName);

                    inputFile = filePath + "\\" + fileName + "_" + plateName + ".fasta";

                    try
                    {
                        FileStream fs1 = new FileStream(inputFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                        StreamReader sr1 = new StreamReader(fs1, Encoding.GetEncoding("GB2312"));
                        bulkCCS = sr1.ReadToEnd();
                        sr1.Close();
                    }
                    catch (Exception ex)
                    {
                        errorMsg = "Load " + plateName + " CCS Error: " + ex.Message.ToString();

                        Console.WriteLine();
                        Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! ERROR !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                        Console.WriteLine(errorMsg);
                        errorMsg = "";
                        continue;
                    }

                    GetSampleName(plateName, ref errorMsg);
                    if (errorMsg != "")
                    {
                        Console.WriteLine();
                        Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! ERROR !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                        Console.WriteLine(errorMsg);
                        errorMsg = "";
                        continue;
                    }

                    DemuliWellConsensus(bulkCCS, setValues, filePath, fileName, plateName, ref errorMsg);
                    if (errorMsg != "")
                    {
                        Console.WriteLine();
                        Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! ERROR !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                        Console.WriteLine(errorMsg);
                        errorMsg = "";
                        continue;
                    }

                    bulkCCS = null;
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                }

            }

            Console.WriteLine();
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "  All done. Click the yellow button to Open Output Folder.");
            Console.WriteLine();

            EnableInputs(true);
            EnableOutput(true);
            EnableGroups(runMode);
            SystemSounds.Hand.Play();

            ErrorAbort:                               /////////////////////////////////// In case of Error

            if (errorMsg != "")
            {
                Console.WriteLine();
                Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! ERROR !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                Console.WriteLine(errorMsg);

                if (errorMsg.IndexOf("OutOfMemory") > 0)
                {
                    Console.WriteLine("To run in Mode 1, you will need to upgrade your PC with larger memory.");
                    Console.WriteLine("Alternatively, run Mode 2 first to DemultiPlate, then run Mode 3 for each plate.");
                }
                Console.WriteLine();

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                EnableInputs(true);
                EnableOutput(false);
                EnableGroups(runMode);
                SystemSounds.Hand.Play();
            }

        }


        private void EnableInputs(bool enable)
        {
            UIThread(delegate
            {
                groupMode.Enabled = enable;
                groupThreads.Enabled = enable;
                groupInputCCS.Enabled = enable;
                groupBarcode.Enabled = enable;
                groupIsotype.Enabled = enable;
                groupThresholds.Enabled = enable;
                groupPlateMap.Enabled = enable;
                groupAlign.Enabled = enable;
                groupResources.Enabled = enable;
                buttonRun.Enabled = enable;
            });
        }

        private void EnableOutput(bool enable)
        {
            UIThread(delegate
            {
                buttonOutputFolder.Enabled = enable;
                if (enable) buttonOutputFolder.BackColor = Color.Yellow;
                if (!enable) buttonOutputFolder.BackColor = Color.LightGray;
            });
        }

        private void GetWellName()
        {
            for (int i = 0; i < 96; i++)
            {
                int numRow = i / 12 + 1;                      //Row A = 1, Row B = 2
                int numColumn = i % 12 + 1;                   //Column 1 = 1, Column 2 = 2

                string makeUp = "";
                if (numColumn < 10) makeUp = "0";             //A01, A02, ... A09, A10, A11, A12

                wellName[i] = ((char)(numRow + 64)).ToString() + makeUp + numColumn.ToString();
            }
        }


        private void GetSampleName(string sheetName, ref string errorMsg)
        {
            Excel.Application xlApp = new Excel.Application();                     //Launch Excel App
            xlApp.Visible = false;
            object misValue = System.Reflection.Missing.Value;


            try
            {
                Excel.Workbook wbMap = xlApp.Workbooks.Open(textPlateMap.Text);                 //Open map excel file
                Excel.Worksheet mapSheet = wbMap.Worksheets[sheetName];

                string expName = mapSheet.Cells[5, 3].Value;
                if (expName != null && expName != "") expName = expName + "-";

                for (int i = 0; i < 96; i++)
                {
                    int rowMap = i / 12 + 9;
                    int colMap = i % 12 + 2;
                    sampleName[i] = expName + mapSheet.Cells[rowMap, colMap].Value;
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                wbMap.Close(true, misValue, misValue);
                xlApp.Quit();
                Marshal.ReleaseComObject(mapSheet);
                Marshal.ReleaseComObject(wbMap);
                Marshal.ReleaseComObject(xlApp);
            }

            catch (Exception ex)
            {
                errorMsg = "Input Plate Map File Error: " + ex.Message.ToString();
            }

        }



        private void DemuliWellConsensus(string bulkCCS, SetValues setValues, string filePath, string fileName, string plateName, ref string errorMsg)
        {

            DemultiWell DW = new DemultiWell(bulkCCS, setValues.arrBCfw, setValues.arrBCrv, setValues.revPrimers, setValues.geneRecList, setValues.isoRecList, ref errorMsg);          // DemultiWell

            if (errorMsg != "")
                goto ErrorAbort;

            Console.WriteLine("    Grouping...");

            Grouping IgH = new Grouping(DW.heavyCCS, setValues.heavyRecList, ref errorMsg);           // Grouping of IgH
            Grouping IgK = new Grouping(DW.kappaCCS, setValues.kappaRecList, ref errorMsg);           // Grouping of IgK
            Grouping IgL = new Grouping(DW.lambdaCCS, setValues.lambdaRecList, ref errorMsg);         // Grouping of IgL

            if (errorMsg == "NNN")
            {
                errorMsg = "No valid sequences in this plate.";
                goto ErrorAbort;
            }

            Console.WriteLine("    Consensus analysis...");
            errorMsg = "";

            //Console.WriteLine(DateTime.Now.ToString("HH:mm:ss"));

            Console.WriteLine("    0 ................................................................................................ 100%");
            Console.Write("    0 ");

            Consensus ConIgH = new Consensus(DW.heavyCCS, IgH.indexSelected96, setValues.heavyRecList, ref errorMsg);
            if (errorMsg != "")
                goto ErrorAbort;

            Consensus ConIgK = new Consensus(DW.kappaCCS, IgK.indexSelected96, setValues.kappaRecList, ref errorMsg);
            if (errorMsg != "")
                goto ErrorAbort;

            Consensus ConIgL = new Consensus(DW.lambdaCCS, IgL.indexSelected96, setValues.lambdaRecList, ref errorMsg);
            if (errorMsg != "")
                goto ErrorAbort;

            Console.WriteLine(" 100%");

            //Console.WriteLine(DateTime.Now.ToString("HH:mm:ss"));


            ////////////////////////// Start output to Excel ///////////////////////////////////////////////////////////

            Console.WriteLine("    Export results to an Excel file. Please wait...");
            Console.WriteLine("    During this process, please don't open any NEW Excel file");

            Excel.Application xlApp = new Excel.Application();                     //Launch Excel App
            xlApp.Visible = false;
            object misValue = System.Reflection.Missing.Value;

            string tempFile = Path.GetTempFileName();                                     //Get temp file path and name

            IOM.WriteResourceToFile("AbSolute.OutputTemplate.xlsx", tempFile);         //Write OutputTemplate excel file to temp file

            Excel.Workbook wbTemp = xlApp.Workbooks.Open(tempFile);                      //Open temp file
            Excel.Workbook wbMap = xlApp.Workbooks.Open(textPlateMap.Text);                //Open plate map Excel file

            IOM.OutputSummary(wbTemp.Worksheets["Summary"], DemultiWell.countCCS);       //Output summary (CCS counts)

            string mapName = plateName;

            wbMap.Worksheets[mapName].Copy(wbTemp.Worksheets[2]);                                //Output plate map
            wbMap.Close(true, misValue, misValue);
            Marshal.FinalReleaseComObject(wbMap);


            IOM.OutputConsensus(wbTemp, "IgH", ConIgH.consCCSList, ConIgH.indexConsCCS);
            IOM.OutputConsensus(wbTemp, "IgK", ConIgK.consCCSList, ConIgK.indexConsCCS);
            IOM.OutputConsensus(wbTemp, "IgL", ConIgL.consCCSList, ConIgL.indexConsCCS);

            IOM.OutputNeat(wbTemp, "IgH", ConIgH.consCCSList, ConIgH.indexConsCCS);
            IOM.OutputNeat(wbTemp, "IgK", ConIgK.consCCSList, ConIgK.indexConsCCS);
            IOM.OutputNeat(wbTemp, "IgL", ConIgL.consCCSList, ConIgL.indexConsCCS);


            IOM.OutputError(wbTemp, DW.errorCCS);

            IOM.OutputWellCCS(wbTemp, "IgH", DW.heavyCCS, IgH.indexSelected96, ConIgH.infoSelected96);
            IOM.OutputWellCCS(wbTemp, "IgK", DW.kappaCCS, IgK.indexSelected96, ConIgK.infoSelected96);
            IOM.OutputWellCCS(wbTemp, "IgL", DW.lambdaCCS, IgL.indexSelected96, ConIgL.infoSelected96);

            Random rand = new Random();
            int num = rand.Next(100000);

            wbTemp.Worksheets[1].Activate();
            wbTemp.Save();
            if (plateName != "") plateName = "_" + plateName;
            wbTemp.SaveAs(filePath + "\\" + fileName + plateName + "_Results-" + num.ToString() + ".xlsx", Excel.XlFileFormat.xlOpenXMLWorkbook, misValue, misValue, false, false, Excel.XlSaveAsAccessMode.xlNoChange, Excel.XlSaveConflictResolution.xlUserResolution, true, misValue, misValue, misValue);

            bulkCCS = null;
            DW.heavyCCS = null;
            DW.kappaCCS = null;
            DW.lambdaCCS = null;
            ConIgH.consCCSList = null;
            ConIgK.consCCSList = null;
            ConIgL.consCCSList = null;

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            wbTemp.Close(true, misValue, misValue);
            xlApp.Quit();
            File.Delete(tempFile);
            Marshal.FinalReleaseComObject(wbTemp);
            Marshal.FinalReleaseComObject(xlApp);

            ErrorAbort:
            return;
        }


        TextWriter _writer = null;
        private void Form1_Load(object sender, EventArgs e)
        {
            _writer = new TextBoxStreamWriter(txtConsole);
            Console.SetOut(_writer);
        }


        private void buttonInputCCS_Click(object sender, EventArgs e)
        {
            textInputCCS.Text = IOM.FilePathFull();
            Ready2Run();
        }


        private void buttonPlateMap_Click(object sender, EventArgs e)
        {
            textPlateMap.Text = IOM.FilePathFull();
            Ready2Run();
        }



        private void radioDeDeA_CheckedChanged(object sender, EventArgs e)
        {
            runMode = 1;
            EnableGroups(runMode);
            Ready2Run();
        }

        private void radioDemultiPlate_CheckedChanged(object sender, EventArgs e)
        {
            runMode = 2;
            EnableGroups(runMode);
            Ready2Run();
        }

        private void radioDeA_CheckedChanged(object sender, EventArgs e)
        {
            runMode = 3;
            EnableGroups(runMode);
            Ready2Run();
        }

        private void EnableGroups(int runMode)
        {
            UIThread(delegate
            {
                switch (runMode)
                {
                    case 1:
                        groupThresholds.Enabled = true;
                        groupBarcode.Enabled = true;
                        groupIsotype.Enabled = true;
                        groupAlign.Enabled = true;
                        groupPlateMap.Enabled = true;
                        break;
                    case 2:
                        groupThresholds.Enabled = false;
                        groupBarcode.Enabled = false;
                        groupIsotype.Enabled = false;
                        groupAlign.Enabled = false;
                        groupPlateMap.Enabled = false;
                        break;
                    case 3:
                        groupThresholds.Enabled = true;
                        groupBarcode.Enabled = true;
                        groupIsotype.Enabled = true;
                        groupAlign.Enabled = true;
                        groupPlateMap.Enabled = true;
                        break;
                }
            });
        }


        private void buttonOutputFolder_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = filePath,
                UseShellExecute = true,
                Verb = "open"
            });
        }

        private void comboSpecies_SelectedIndexChanged(object sender, EventArgs e)
        {
            species = comboSpecies.SelectedItem.ToString();
            xSpecies = comboSpecies.SelectedIndex;
        }



        private void radioIsoEnable_CheckedChanged(object sender, EventArgs e)
        {
            isotypeIgG = true;
        }

        private void radioIsoDisable_CheckedChanged(object sender, EventArgs e)
        {
            isotypeIgG = false;
        }

        private void buttonReviewDefault_Click(object sender, EventArgs e)
        {
            Excel.Application xlApp = new Excel.Application();                      //Launch Excel App
            xlApp.Visible = true;

            string tempFile = Path.GetTempFileName();                               //Get temp file path and name
            IOM.WriteResourceToFile("AbSolute.DefaultSettings.xlsx", tempFile);    //Write default settings excel file to temp file

            Excel.Workbook setWB = xlApp.Workbooks.Open(tempFile);                  //Open settings excel file
        }


        private void buttonUserDefinedSettings_Click(object sender, EventArgs e)
        {
            Excel.Application xlApp = new Excel.Application();                                             //Launch Excel App
            xlApp.Visible = true;

            string currentDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);         //Program location
            string setFile = currentDirectory + "\\AbSolute_AddOn\\User_Defined_Settings.xlsx";

            Excel.Workbook setWB = xlApp.Workbooks.Open(setFile);                                          //Open settings excel file
        }


        private void buttonMapTemplate_Click(object sender, EventArgs e)
        {
            Excel.Application xlApp = new Excel.Application();                      //Launch Excel App
            xlApp.Visible = true;

            string tempFile = Path.GetTempFileName();                               //Get temp file path and name
            IOM.WriteResourceToFile("AbSolute.MultiPlateMapTemplate.xlsx", tempFile);    //Write default settings excel file to temp file

            Excel.Workbook setWB = xlApp.Workbooks.Open(tempFile);                  //Open settings excel file
        }


        private void buttonResetMain_Click(object sender, EventArgs e)
        {
            IOM.WriteResourceToFile("AbSolute.MainSettings.txt", "AbSolute_AddOn\\MainSettings");
            LoadMainSettings();
            comboSpecies.SelectedIndex = xSpecies;
            species = comboSpecies.SelectedItem.ToString();
        }


        private void comboThreads_SelectedIndexChanged(object sender, EventArgs e)
        {
            numThread = Convert.ToInt32(comboThreads.SelectedItem);
        }

        private void checkMUSCLE_CheckedChanged(object sender, EventArgs e)
        {
            useMUSCLE = checkMUSCLE.Checked;
            Ready2Run();
        }

        private void checkKalign_CheckedChanged(object sender, EventArgs e)
        {
            useKalign = checkKalign.Checked;
            Ready2Run();
        }

        private void checkExternal_CheckedChanged(object sender, EventArgs e)
        {
            useExternal = checkExternal.Checked;
            Ready2Run();
        }

        private void buttonAlignSettings_Click(object sender, EventArgs e)
        {
            AlignSettings settingForm = new AlignSettings();
            settingForm.FormClosed += new FormClosedEventHandler(settingForm_FormClosed);
            settingForm.ShowDialog();
        }

        public void settingForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            LoadAlignSettings();
            Ready2Run();
        }

        private void txtConsole_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


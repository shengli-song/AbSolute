using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using System.Reflection;


namespace AbSolute
{
    class Consensus
    {
        public InfoSelected[][][] infoSelected96 = new InfoSelected[96][][];  //Array of 96 wells, then array of CDR3 groups in each well, then array of selected CCS from each group

        public class InfoSelected
        {
            public int countMut;           //Counts of mutations
            public int countIns;           //Counts of Insertions
            public int countDel;           //Counts of Deletions

            public InfoSelected(int cMut, int cIns, int cDel)
            {
                countMut = cMut;
                countIns = cIns;
                countDel = cDel;
            }
        }

        public List<List<int>> indexConsCCS = new List<List<int>>();

        public List<ConsensusCCS> consCCSList = new List<ConsensusCCS>();
        public class ConsensusCCS
        {
            public string conName;           //Consensus CCS name, with experimental information, e.g., >RM6708-48WPI-B16-P3E7
            public string intlName;          //Internal name, e.g., B06-1-IgG_N10
            public string conCCS;            //Consensus CCS sequence
            public string neatConCCS;        //Consensus CCS sequence without "-", for translation
            public string strQuality;        //Quality scores: 3-9, "-" means 100% identical among all sequences analyzed
            public string peptide;           //Amino acid sequences
            public string transError;        //Translation error
            public string wellSheetName;     //Hyperlink to corresponding wellsheet

            public ConsensusCCS(string cName, string iName, string cCCS, string ncCCS, string sQuality, string pept, string tErr, string wellSheet)
            {
                conName = cName;
                intlName = iName;
                conCCS = cCCS;
                neatConCCS = ncCCS;
                strQuality = sQuality;
                peptide = pept;
                transError = tErr;
                wellSheetName = wellSheet;
            }
        }



        public Consensus(List<DemultiWell.GoodCCS>[] geneCCS, int[][][] indexSelected96, List<SetValues.GeneRec> subRecList, ref string errorMsg)
        {
            string errorMsg1 = "";

            List<int> activeWell = new List<int>();
            for (int w = 0; w < 96; w++)
            {
                if (indexSelected96[w] == null)
                    return;

                bool active = false;
                int numGroup = indexSelected96[w].Length;

                for (int g = 0; g < numGroup; g++)
                {
                    int numCCS = indexSelected96[w][g].Length;
                    if (numCCS >= FormAbSolute.minCCS)            //Threshold for minimal CCS number to carry out consensus analysis ///////////
                    {
                        active = true;
                        break;
                    }
                }

                if (active)
                    activeWell.Add(w);
            }

            int numActive = activeWell.Count;

            InfoSelected[][][] infoSelected96M = new InfoSelected[96][][];
            InfoSelected[][][] infoSelected96K = new InfoSelected[96][][];
            InfoSelected[][][] infoSelected96E = new InfoSelected[96][][];
            List<ConsensusCCS>[] consList = new List<ConsensusCCS>[1];


            if (numActive == 0)
            {
                ConsensusWell(0, 0, 95);
            }

            else
            {
                int numThread = FormAbSolute.numThread;                                       //Number of threads set by user
                int maxThreadAllowed = (int)Math.Floor((double)numActive / 5);                //Maximum number of threads allowed by the system
                if (maxThreadAllowed < numThread)
                    numThread = maxThreadAllowed;
                if (numThread == 0)
                    numThread = 1;


                int portionSize = numActive / numThread;
                int[] indexEnd = new int[numThread];
                int[] indexStart = new int[numThread];

                Thread[] threads = new Thread[numThread];

                consList = new List<ConsensusCCS>[numThread];


                for (int i = 0; i < numThread; i++)
                {
                    consList[i] = new List<ConsensusCCS>();

                    indexEnd[i] = activeWell[portionSize * (i + 1) - 1];

                    if (i == numThread - 1) indexEnd[i] = 95;

                    if (i == 0)
                        indexStart[i] = 0;
                    else indexStart[i] = indexEnd[i - 1] + 1;

                    int y = i;                                           //To avoid overflow
                    threads[y] = new Thread(() => ConsensusWell(y, indexStart[y], indexEnd[y]));
                    threads[y].Start();
                    threads[y].IsBackground = true;
                }

                for (int i = 0; i < numThread; i++)
                {
                    int y = i;
                    threads[y].Join();
                    threads[y] = null;
                }

                if (errorMsg1 != "")
                {
                    errorMsg = errorMsg1;
                    return;
                }

                for (int i = 0; i < numThread; i++)                   // Combine consLists
                {
                    consCCSList.AddRange(consList[i]);
                    consList[i].Clear();
                }
            }

            string previousName = "";
            for (int i = 0; i < consCCSList.Count; i++)           // Find disputing consCCS records with different methods
            {
                string currName = consCCSList[i].intlName;
                currName = currName.Substring(0, currName.IndexOf("_"));

                if (currName == previousName)
                    indexConsCCS[indexConsCCS.Count - 1].Add(i);
                else
                    indexConsCCS.Add(new List<int>() { i });

                previousName = currName;
            }


            void ConsensusWell(int y, int xStart, int xEnd)
            {
                for (int w = xStart; w <= xEnd; w++)
                {
                    int numGroup = indexSelected96[w].Length;
                    infoSelected96[w] = new InfoSelected[numGroup][];
                    infoSelected96M[w] = new InfoSelected[numGroup][];
                    infoSelected96K[w] = new InfoSelected[numGroup][];
                    infoSelected96E[w] = new InfoSelected[numGroup][];

                    string sampleName = FormAbSolute.sampleName[w];
                    string wellName = FormAbSolute.wellName[w];
                    int countCons = 0;                               //Count consensus sequences in this well

                    for (int g = 0; g < numGroup; g++)
                    {
                        int numCCS = indexSelected96[w][g].Length;

                        if (numCCS == 0) continue;

                        infoSelected96[w][g] = new InfoSelected[numCCS];
                        infoSelected96M[w][g] = new InfoSelected[numCCS];
                        infoSelected96K[w][g] = new InfoSelected[numCCS];
                        infoSelected96E[w][g] = new InfoSelected[numCCS];

                        for (int i = 0; i < numCCS; i++)
                        {
                            infoSelected96[w][g][i] = new InfoSelected(0, 0, 0);
                            infoSelected96M[w][g][i] = new InfoSelected(0, 0, 0);
                            infoSelected96K[w][g][i] = new InfoSelected(0, 0, 0);
                            infoSelected96E[w][g][i] = new InfoSelected(0, 0, 0);
                        }


                        string consName = ">" + sampleName;                  //>RM6708-48WPI-B16-P3E7
                        string intlName = "";
                        string consCCS = "";
                        string neatConsCCS = "";
                        string strQuality = "";
                        string peptide = "";
                        string transError = "";

                        int firstIndex = indexSelected96[w][g][0];

                        string nameCDR3group = geneCCS[w][firstIndex].groupCDR3.ToString();
                        string nameGeneGroup = geneCCS[w][firstIndex].geneGroup;
                        string nameCDR3andGene = wellName + "-" + nameCDR3group + "-" + nameGeneGroup;       //B05-1-IgG1

                        string geneName = nameGeneGroup;
                        if (geneName != "IgK" && geneName != "IgL") geneName = "IgH";
                        string wellSheetName = wellName + "_" + geneName;

                        if (numCCS < FormAbSolute.minCCS)            //Threshold for minimal CCS number to carry out consensus analysis ///////////
                            continue;


                        if (numCCS == 1)
                        {
                            int indexCCS = indexSelected96[w][g][0];
                            if (countCons != 0) consName = consName + "-" + countCons.ToString();     //>RM6708-48WPI-B16-P3E7-1
                            intlName = nameCDR3andGene + "_N1";                                   //B05-1-IgG1_N1
                            consCCS = geneCCS[w][indexCCS].seqCCS;
                            neatConsCCS = consCCS;
                            Translate(neatConsCCS, subRecList, ref peptide, ref transError);
                            consList[y].Add(new ConsensusCCS(consName, intlName, consCCS, neatConsCCS, strQuality, peptide, transError, wellSheetName));       //Add to consensus CCS list for the whole plate
                            countCons++;
                        }

                        if (numCCS == 2)
                        {
                            int indexCCS1 = indexSelected96[w][g][0];
                            int indexCCS2 = indexSelected96[w][g][1];
                            string conCCS1 = geneCCS[w][indexCCS1].seqCCS;
                            string conCCS2 = geneCCS[w][indexCCS2].seqCCS;

                            if (conCCS1 == conCCS2)
                            {
                                if (countCons != 0) consName = consName + "-" + countCons.ToString();     
                                intlName = nameCDR3andGene + "_N2";                             
                                consCCS = conCCS1;
                                neatConsCCS = consCCS;
                                Translate(neatConsCCS, subRecList, ref peptide, ref transError);
                                consList[y].Add(new ConsensusCCS(consName, intlName, consCCS, neatConsCCS, strQuality, peptide, transError, wellSheetName));
                                countCons++;
                            }

                            else
                            {
                                if (countCons != 0) consName = consName + "-" + countCons.ToString();
                                intlName = nameCDR3andGene + "_N1A";
                                consCCS = conCCS1;
                                neatConsCCS = consCCS;
                                Translate(neatConsCCS, subRecList, ref peptide, ref transError);
                                consList[y].Add(new ConsensusCCS(consName, intlName, consCCS, neatConsCCS, strQuality, peptide, transError, wellSheetName));
                                countCons++;

                                if (countCons != 0) consName = consName + "-" + countCons.ToString();
                                intlName = nameCDR3andGene + "_N1B";
                                consCCS = conCCS2;
                                neatConsCCS = consCCS;
                                Translate(neatConsCCS, subRecList, ref peptide, ref transError);
                                consList[y].Add(new ConsensusCCS(consName, intlName, consCCS, neatConsCCS, strQuality, peptide, transError, wellSheetName));
                                countCons++;
                            }
                        }

                        if (numCCS >= 3)               //Threshold for maxmal CCS reads selected for consensus analysis //////////////////
                        {
                            if (countCons != 0) consName = consName + "-" + countCons.ToString();
                            intlName = nameCDR3andGene + "_N" + numCCS.ToString();

                            string[] groupCCS = new string[numCCS];
                            string inputFile = Path.GetTempPath() + Guid.NewGuid().ToString() + ".txt";          //Get temp inputFile (.txt)

                            string consMUSCLE = "";
                            string qltMUSCLE = "";
                            string consKalign = "";
                            string qltKalign = "";
                            string consExternal = "";
                            string qltExternal = "";

                            if (FormAbSolute.useMUSCLE || FormAbSolute.useKalign || FormAbSolute.useExternal)
                                PrepareInputFile(geneCCS[w], indexSelected96[w][g], inputFile, ref groupCCS);

                            List<string> neatConsCCSList = new List<string>();
                            List<string> alignMethod = new List<string>();
                            List<int> countMID = new List<int>();
                            

                            if (FormAbSolute.useMUSCLE)
                            {
                                string outputFileM = Path.GetTempPath() + Guid.NewGuid().ToString() + ".txt";         //Get temp outputFile (.txt)
                                string fileName = "AbSolute_AddOn\\muscle.exe";
                                string arguments = FormAbSolute.argMUSCLE.Replace("InputFile", inputFile);
                                arguments = arguments.Replace("OutputFile", outputFileM);
                                int countMutInDelM = 0;

                                AlignWithProgram(fileName, arguments, inputFile, outputFileM, ref errorMsg1);

                                if (!File.Exists(outputFileM) || errorMsg1 != "")
                                {
                                    errorMsg1 = "MUSCLE Program: Arguments error";
                                    return;
                                }

                                OutputStringArray(outputFileM, ref groupCCS);
                                GenerateConsensus(groupCCS, w, g, ref consMUSCLE, ref qltMUSCLE, ref infoSelected96M, ref countMutInDelM);
                                File.Delete(outputFileM);

                                if (consMUSCLE != "")
                                {
                                    neatConsCCSList.Add(consMUSCLE.Replace("-", ""));
                                    alignMethod.Add("M");
                                    countMID.Add(countMutInDelM);
                                }
                            }


                            if (FormAbSolute.useKalign)
                            {
                                string outputFileK = Path.GetTempPath() + Guid.NewGuid().ToString() + ".txt";         //Get temp outputFile (.txt)
                                string fileName = "AbSolute_AddOn\\kalign.exe";
                                string arguments = FormAbSolute.argKalign.Replace("InputFile", inputFile);
                                arguments = arguments.Replace("OutputFile", outputFileK);
                                int countMutInDelK = 0;

                                AlignWithProgram(fileName, arguments, inputFile, outputFileK, ref errorMsg1);

                                if (!File.Exists(outputFileK) || errorMsg1 != "")
                                {
                                    errorMsg1 = "Kalign Program: Arguments error";
                                    return;
                                }

                                OutputStringArray(outputFileK, ref groupCCS);
                                GenerateConsensus(groupCCS, w, g, ref consKalign, ref qltKalign, ref infoSelected96K, ref countMutInDelK);
                                File.Delete(outputFileK);

                                if (consKalign != "")
                                {
                                    neatConsCCSList.Add(consKalign.Replace("-", ""));
                                    alignMethod.Add("K");
                                    countMID.Add(countMutInDelK);
                                }
                            }

                            if (FormAbSolute.useExternal)
                            {
                                string outputFileE = Path.GetTempPath() + Guid.NewGuid().ToString() + ".txt";         //Get temp outputFile (.txt)
                                string fileName = FormAbSolute.fileNameExternal;
                                string arguments = FormAbSolute.argExternal.Replace("InputFile", inputFile);
                                arguments = arguments.Replace("OutputFile", outputFileE);
                                int countMutInDelE = 0;

                                AlignWithProgram(fileName, arguments, inputFile, outputFileE, ref errorMsg1);

                                if (!File.Exists(outputFileE) || errorMsg1 != "")
                                {
                                    errorMsg1 = "External Program: Program or arguments error";
                                    return;
                                }

                                OutputStringArray(outputFileE, ref groupCCS);
                                GenerateConsensus(groupCCS, w, g, ref consExternal, ref qltExternal, ref infoSelected96E, ref countMutInDelE);
                                File.Delete(outputFileE);

                                if (consExternal != "")
                                {
                                    neatConsCCSList.Add(consExternal.Replace("-", ""));
                                    alignMethod.Add("E");
                                    countMID.Add(countMutInDelE);
                                }
                            }

                            File.Delete(inputFile);
                            if (neatConsCCSList.Count != 0) AddToConsList();

                            void AddToConsList()
                            {
                                int numCons = neatConsCCSList.Count;

                                List<string> uniqueCons = new List<string>();
                                List<string> uniqueMethod = new List<string>();
                                List<int> leastCountMID = new List<int>();
                                List<string> optimalM = new List<string>();

                                uniqueCons.Add(neatConsCCSList[0]);
                                uniqueMethod.Add(alignMethod[0]);
                                leastCountMID.Add(countMID[0]);
                                optimalM.Add(alignMethod[0]);

                                for (int i = 1; i < numCons; i++)
                                {
                                    bool sameCons = false;
                                    for (int j = 0; j < uniqueCons.Count; j++)
                                    {
                                        int xQueryATG = neatConsCCSList[i].IndexOf("ATG", 60);
                                        int xRecordATG = uniqueCons[j].IndexOf("ATG", 60);
                                        string queryConsCCS = neatConsCCSList[i].Substring(xQueryATG, neatConsCCSList[i].Length - xQueryATG - 24);
                                        string recordConsCCS = uniqueCons[j].Substring(xRecordATG, uniqueCons[j].Length - xRecordATG - 24);
                                        if (queryConsCCS == recordConsCCS)
                                        {
                                            uniqueMethod[j] += alignMethod[i];
                                            if (countMID[i] < leastCountMID[j])
                                            {
                                                leastCountMID[j] = countMID[i];
                                                optimalM[j] = alignMethod[i];
                                            }
                                            sameCons = true;
                                        }
                                    }

                                    if (!sameCons)
                                    {
                                        uniqueCons.Add(neatConsCCSList[i]);
                                        uniqueMethod.Add(alignMethod[i]);
                                        leastCountMID.Add(countMID[i]);
                                        optimalM.Add(alignMethod[i]);
                                    }
                                }

                                for (int i = 0; i < uniqueMethod.Count; i++)
                                {
                                    string sufConsName = "";

                                    string optimalMethod = optimalM[i];
                                    string sufIntlName = "_" + uniqueMethod[i] + "-" + optimalMethod;

                                    if (uniqueMethod.Count > 1)
                                        sufConsName = "_" + uniqueMethod[i];

                                    ExportMethod(optimalMethod, sufConsName, sufIntlName);
                                }
                            }


                            void ExportMethod(string optimalMethod, string sufConsName, string sufIntlName)
                            {
                                switch (optimalMethod)
                                {
                                    case "M":
                                        consCCS = consMUSCLE;
                                        strQuality = qltMUSCLE;
                                        infoSelected96[w][g] = infoSelected96M[w][g];
                                        break;
                                    case "K":
                                        consCCS = consKalign;
                                        strQuality = qltKalign;
                                        infoSelected96[w][g] = infoSelected96K[w][g];
                                        break;
                                    case "E":
                                        consCCS = consExternal;
                                        strQuality = qltExternal;
                                        infoSelected96[w][g] = infoSelected96E[w][g];
                                        break;
                                }

                                string consName1 = consName + sufConsName;
                                string intlName1 = intlName + sufIntlName;
                                neatConsCCS = consCCS.Replace("-", "");                    // Remove "-" from conCCS
                                if (neatConsCCS != "") Translate(neatConsCCS, subRecList, ref peptide, ref transError);

                                consList[y].Add(new ConsensusCCS(consName1, intlName1, consCCS, neatConsCCS, strQuality, peptide, transError, wellSheetName));
                                countCons++;
                            }
                        }
                    }

                    if (w % 3 == 0) Console.Write("-");        // Display the progress of consensus analysis

                }

            }

        }



        private void Translate(string neatConCCS, List<SetValues.GeneRec> subRecList, ref string peptide, ref string transError)
        {
            int indexATG = neatConCCS.IndexOf("ATG", 60);     //Start searching for ATG at 60-bp
            int indexCDR3 = 0;

            peptide = "";
            transError = "";

            for (int i = 0; i <subRecList.Count; i++)
            {
                string geneRecSeq = subRecList[i].geneRecSeq;
                int indexRec = neatConCCS.IndexOf(geneRecSeq);
                if (indexRec > 0)
                {
                    int distCDR3 = subRecList[i].distCDR3;
                    indexCDR3 = indexRec - distCDR3;
                    break;
                }
            }

            if (indexCDR3 == 0) transError = "C-Region Recognition Error";
            else if ((indexCDR3 - indexATG) % 3 != 0) transError = "Frameshift";
            else
            {
                string DNA = neatConCCS.Substring(indexATG, neatConCCS.Length - indexATG - 20);
                string AA = Peptide(DNA);

                int stopCodon = AA.IndexOf('*');
                if (stopCodon > 0) transError = "Stop Codon at NT " + (stopCodon * 3 + indexATG).ToString();
                else peptide = AA;
            }

        }


        private void PrepareInputFile(List<DemultiWell.GoodCCS> wellCCS, int[] indexSelected, string inputFile, ref string[] groupCCS)
        {
            int numCCS = indexSelected.Length;
            groupCCS = new string[numCCS];
            for (int i = 0; i < numCCS; i++)
                groupCCS[i] = wellCCS[indexSelected[i]].seqCCS;

            StringBuilder concatGroupCCS = new StringBuilder();

            for (int i = 0; i < numCCS; i++)
            {
                concatGroupCCS.Append(">" + i.ToString() + "&" + Environment.NewLine);    // Temporary sequence name, e.g., >0&
                concatGroupCCS.Append(groupCCS[i]);
                concatGroupCCS.Append(Environment.NewLine);
            }

            string gCCS = concatGroupCCS.ToString();
            File.WriteAllText(inputFile, gCCS);
        }


        public static void AlignWithProgram(string fileName, string arguments, string inputFile, string outputFile, ref string errorMsg)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = fileName;
            startInfo.Arguments = arguments;
            startInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
            Process process = new Process();
            process.StartInfo = startInfo;

            try
            {
                process.Start();
                process.WaitForExit();
                process.Close();
            }
            catch
            {
                errorMsg = "File failed";
            }
        }

            private void OutputStringArray(string outputFile, ref string[] groupCCS)
        {
            FileStream fs = new FileStream(outputFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            StreamReader sr = new StreamReader(fs, System.Text.Encoding.GetEncoding("GB2312"));
            string bulkCCS = sr.ReadToEnd();
            sr.Close();

            bulkCCS = bulkCCS.Replace(Environment.NewLine, "");
            bulkCCS = bulkCCS.Replace(" ", "");
            bulkCCS = bulkCCS.Replace("\n", "");
            bulkCCS = bulkCCS.Replace("\t", "");
            bulkCCS = bulkCCS.Replace("\r", "");

            groupCCS = bulkCCS.Split('>');
            groupCCS = groupCCS.Skip(1).ToArray();               // After Split, first item is null, so just skip it

            for (int i = 0; i < groupCCS.Length; i++)            // Remove temporary sequence name
            {
                int indexName = groupCCS[i].IndexOf("&");
                groupCCS[i] = groupCCS[i].Substring(indexName + 1);
            }
        }


        private void GenerateConsensus(string[] groupCCS, int w, int g, ref string conCCS, ref string strQuality, ref InfoSelected[][][] infoSelected96, ref int countMutInDel)
        {
            int lengthCCS = groupCCS[0].Length;
            int numCCS = groupCCS.Length;

            for (int xNT = 0; xNT < lengthCCS; xNT++)                         //Generate consensus sequence conCCS
            {
                string[] currNT = new string[numCCS];
                for (int xCCS = 0; xCCS < numCCS; xCCS++)
                    currNT[xCCS] = groupCCS[xCCS].Substring(xNT, 1);

                string conNT = "";
                int NTrepeat = 0;
                ConsensusNT(currNT, ref conNT, ref NTrepeat);                 //Get consensus NT and times of repeats

                conCCS += conNT;                                              //Append to Consensus Sequence string conSeq

                int qualityScore = (NTrepeat * 10) / numCCS;                  //Quality score: 3 - 10
                string qScore = qualityScore.ToString("X");                   //Transform to hexadecimal string (10 => "A"), append to Sequence Quality string strQuality
                if (qScore == "A") qScore = "-";                              //"-" for quality score = 10

                strQuality += qScore;

                if (conNT == "-")
                    for (int xCCS = 0; xCCS < numCCS; xCCS++)
                        if (currNT[xCCS] != conNT)
                            infoSelected96[w][g][xCCS].countIns++;            //Insertion

                if (conNT != "-")
                    for (int xCCS = 0; xCCS < numCCS; xCCS++)
                    {
                        if (currNT[xCCS] == "-")
                            infoSelected96[w][g][xCCS].countDel++;            //Deletion
                        else if (currNT[xCCS] != conNT)
                            infoSelected96[w][g][xCCS].countMut++;            //Mutation
                    }

                for (int xCCS = 0; xCCS < numCCS; xCCS++)
                    countMutInDel = infoSelected96[w][g][xCCS].countMut
                        + infoSelected96[w][g][xCCS].countIns
                        + infoSelected96[w][g][xCCS].countDel;
            }

        }


        private void ConsensusNT(string[] currNT, ref string conNT, ref int NTrepeat)
        {
            string[] NT = { "A", "C", "G", "T" , "-"};
            int[] NTcounts = new int[NT.Length];

            for (int i = 0; i < currNT.Length; i++)
            {
                switch (currNT[i])
                {
                    case "A":
                        NTcounts[0]++;
                        break;
                    case "C":
                        NTcounts[1]++;
                        break;
                    case "G":
                        NTcounts[2]++;
                        break;
                    case "T":
                        NTcounts[3]++;
                        break;
                    case "-":
                        NTcounts[4]++;
                        break;
                }
            }

            conNT = "";
            NTrepeat = 0;

            for (int i = 0; i < NTcounts.Length; i++)
            {
                if (NTcounts[i] > NTrepeat)
                {
                    conNT = NT[i];
                    NTrepeat = NTcounts[i];
                }
                else if (NTcounts[i] == NTrepeat)
                    conNT += NT[i];
            }

            conNT = AmbigiousNT(conNT);
        }



        private string AmbigiousNT(string conNT)
        {
            switch (conNT)
            {
                case "AC": conNT = "M"; break;
                case "AG": conNT = "R"; break;
                case "AT": conNT = "W"; break;
                case "CG": conNT = "S"; break;
                case "CT": conNT = "Y"; break;
                case "GT": conNT = "K"; break;
                case "ACG": conNT = "V"; break;
                case "ACT": conNT = "H"; break;
                case "AGT": conNT = "D"; break;
                case "CGT": conNT = "B"; break;
                case "ACGT": conNT = "N"; break;

                case "A-": conNT = "A"; break;
                case "C-": conNT = "C"; break;
                case "G-": conNT = "G"; break;
                case "T-": conNT = "T"; break;

                case "AC-": conNT = "M"; break;
                case "AG-": conNT = "R"; break;
                case "AT-": conNT = "W"; break;
                case "CG-": conNT = "S"; break;
                case "CT-": conNT = "Y"; break;
                case "GT-": conNT = "K"; break;
                case "ACG-": conNT = "V"; break;
                case "ACT-": conNT = "H"; break;
                case "AGT-": conNT = "D"; break;
                case "CGT-": conNT = "B"; break;
                case "ACGT-": conNT = "N"; break;
            }
            return conNT;
        }


        private string Peptide(string DNA)
        {
            string peptide = "";
            for (int i = 0; i < DNA.Length - 2; i += 3)
            {
                switch (DNA.Substring(i, 3))
                {
                    case "TTT":
                        peptide += "F";
                        break;
                    case "TTA":
                        peptide += "L";
                        break;
                    case "TTC":
                        peptide += "F";
                        break;
                    case "TTG":
                        peptide += "L";
                        break;
                    case "CTT":
                        peptide += "L";
                        break;
                    case "CTC":
                        peptide += "L";
                        break;
                    case "CTA":
                        peptide += "L";
                        break;
                    case "CTG":
                        peptide += "L";
                        break;
                    case "ATT":
                        peptide += "I";
                        break;
                    case "ATC":
                        peptide += "I";
                        break;
                    case "ATA":
                        peptide += "I";
                        break;
                    case "ATG":
                        peptide += "M";
                        break;
                    case "GTT":
                        peptide += "V";
                        break;
                    case "GTC":
                        peptide += "V";
                        break;
                    case "GTA":
                        peptide += "V";
                        break;
                    case "GTG":
                        peptide += "V";
                        break;
                    case "TCT":
                        peptide += "S";
                        break;
                    case "TCC":
                        peptide += "S";
                        break;
                    case "TCA":
                        peptide += "S";
                        break;
                    case "TCG":
                        peptide += "S";
                        break;
                    case "CCT":
                        peptide += "P";
                        break;
                    case "CCC":
                        peptide += "P";
                        break;
                    case "CCA":
                        peptide += "P";
                        break;
                    case "CCG":
                        peptide += "P";
                        break;
                    case "ACT":
                        peptide += "T";
                        break;
                    case "ACC":
                        peptide += "T";
                        break;
                    case "ACA":
                        peptide += "T";
                        break;
                    case "ACG":
                        peptide += "T";
                        break;
                    case "GCT":
                        peptide += "A";
                        break;
                    case "GCC":
                        peptide += "A";
                        break;
                    case "GCA":
                        peptide += "A";
                        break;
                    case "GCG":
                        peptide += "A";
                        break;
                    case "TAT":
                        peptide += "Y";
                        break;
                    case "TAC":
                        peptide += "Y";
                        break;
                    case "TAA":
                        peptide += "*";
                        break;
                    case "TAG":
                        peptide += "*";
                        break;
                    case "CAT":
                        peptide += "H";
                        break;
                    case "CAC":
                        peptide += "H";
                        break;
                    case "CAA":
                        peptide += "Q";
                        break;
                    case "CAG":
                        peptide += "Q";
                        break;
                    case "AAT":
                        peptide += "N";
                        break;
                    case "AAC":
                        peptide += "N";
                        break;
                    case "AAA":
                        peptide += "K";
                        break;
                    case "AAG":
                        peptide += "K";
                        break;
                    case "GAT":
                        peptide += "D";
                        break;
                    case "GAC":
                        peptide += "D";
                        break;
                    case "GAA":
                        peptide += "E";
                        break;
                    case "GAG":
                        peptide += "E";
                        break;
                    case "TGT":
                        peptide += "C";
                        break;
                    case "TGC":
                        peptide += "C";
                        break;
                    case "TGA":
                        peptide += "*";
                        break;
                    case "TGG":
                        peptide += "W";
                        break;
                    case "CGT":
                        peptide += "R";
                        break;
                    case "CGC":
                        peptide += "R";
                        break;
                    case "CGA":
                        peptide += "R";
                        break;
                    case "CGG":
                        peptide += "R";
                        break;
                    case "AGT":
                        peptide += "S";
                        break;
                    case "AGC":
                        peptide += "S";
                        break;
                    case "AGA":
                        peptide += "R";
                        break;
                    case "AGG":
                        peptide += "R";
                        break;
                    case "GGT":
                        peptide += "G";
                        break;
                    case "GGC":
                        peptide += "G";
                        break;
                    case "GGA":
                        peptide += "G";
                        break;
                    case "GGG":
                        peptide += "G";
                        break;
                    default:
                        peptide += "X";          // Unknown AA
                        break;
                }
            }
            return peptide;
        }

    }
}

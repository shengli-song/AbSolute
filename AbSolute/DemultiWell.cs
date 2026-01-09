using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Threading;
using System.IO;
using Write = System.IO.TextWriter;
using System.Windows.Forms;
using System.Diagnostics;




namespace AbSolute
{
    class DemultiWell
    {
        public static int[] countCCS = new int[8];

        public List<BadCCS> errorCCS = new List<BadCCS>();
        public class BadCCS
        {
            public string seqName;              //Sequence name
            public string errorMsg;             //Error message

            public BadCCS(string sName, string errorM)
            {
                seqName = sName;
                errorMsg = errorM;
            }
        }


        public List<GoodCCS>[] heavyCCS = new List<GoodCCS>[96];            
        public List<GoodCCS>[] kappaCCS = new List<GoodCCS>[96];
        public List<GoodCCS>[] lambdaCCS = new List<GoodCCS>[96];
        public class GoodCCS
        {
            public string seqName;              //Sequence name
            public string seqCCS;               //DNA seqeunce
            public string geneGroup;            //Gene group: IgG (and isotypes), IgK, IgL, IgM, IgD, IgA, IgE
            public int groupCDR3;               //CDR3 group: groups of CDR3 sequences within each well

            public GoodCCS(string sName, string sCCS, string gGene, int gCDR3)
            {
                seqName = sName;
                seqCCS = sCCS;
                geneGroup = gGene;
                groupCDR3 = gCDR3;
            }
        }




        public DemultiWell(string bulkCCS, string[] arrBCfw, string[] arrBCrv, List<string> revPrimers, List<SetValues.GeneRec> geneRecList, List<SetValues.GeneRec> isoRecList, ref string errorMsg)
        {

            for (int i = 0; i < 8; i++)
                countCCS[i] = 0;

            for (int i = 0; i < 96; i++)
            {
                heavyCCS[i] = new List<GoodCCS>();
                kappaCCS[i] = new List<GoodCCS>();
                lambdaCCS[i] = new List<GoodCCS>();
            }

            string[] eachCCS = new string[0];
            
            SplitBulkCCS(bulkCCS, ref eachCCS, ref errorMsg);
            if (errorMsg != "")
                return;

            int numCCS = eachCCS.Length;
            countCCS[0] = numCCS - 1;                                                 //Count total CCS reads. After split, first item is null, so -1

            Console.WriteLine("    Total CCS reads in this plate: " + (numCCS - 1).ToString());

            //////////////////////////// Start analyzing CCS reads one by one ////////////////////////////

            Console.WriteLine("    DemultiWell...");


            int numThread = FormAbSolute.numThread;                                          //Number of threads set by user
            int maxThreadAllowed = (int)Math.Floor((double)(numCCS - 1) / 5);                //Maximum number of threads allowed by the system
            if (maxThreadAllowed < numThread)
                numThread = maxThreadAllowed;
            if (numThread == 0)
                numThread = 1;


            Thread[] threads = new Thread[numThread];
            int portionSize = numCCS / numThread;
            int[] indexEnd = new int[numThread];
            int[] indexStart = new int[numThread];

            for (int i = 0; i < numThread; i++)
            {
                indexEnd[i] = portionSize * (i + 1);
                if (i == numThread - 1) indexEnd[i] = numCCS;
                if (i == 0) indexStart[i] = 0;
                else indexStart[i] = indexEnd[i - 1];

                int y = i;                                           //To avoid overflow
                threads[y] = new Thread(() => AnalyzeCCS(indexStart[y], indexEnd[y]));
                threads[y].Start();
                threads[y].IsBackground = true;
            }

            for (int i = 0; i < numThread; i++)
            {
                int y = i;
                threads[y].Join();
                threads[y] = null;
            }

            errorCCS.Sort((g1, g2) => { return String.Compare(g1.errorMsg, g2.errorMsg); });      // Sort the list by errorMsg alphabetically <<<<<<<<<<<<<<<<<<<<<<<<<<<<<


            void AnalyzeCCS (int xStart, int xEnd)
            {
                for (int indexCCS = xStart; indexCCS < xEnd; indexCCS++)
                {
                    string sName = "";
                    string errorM = "";
                    string gGene = "";
                    int indexWell = -1;
                    int gCDR3 = 0;

                    string currCCS = eachCCS[indexCCS];

                    int indexC = currCCS.IndexOf("/ccs");
                    int indexS = currCCS.IndexOf('/');
                    if (indexC < 0 || indexS < 0 || indexC <= indexS)                    //Checkpoint 1: FASTA format and naming
                    {
                        lock (this)
                        {
                            countCCS[4]++;                 //Count CCS with this error
                            continue;
                        }             
                    }

                    sName = currCCS.Substring(indexS + 1, indexC - indexS - 1);          //Naming

                    currCCS = currCCS.Substring(indexC + 4);                             //DNA sequence

                    /////////////////// Length check

                    if (currCCS.Length <= 600 || currCCS.Length >= 800)                  //Checkpoint 2: Length range (600-800 bp)
                    {
                        errorM = "Sequence Length Error";
                        lock (this)
                        {
                            errorCCS.Add(new BadCCS(sName, errorM));
                            countCCS[5]++;                                  //Count CCS with this error
                            continue;
                        }
                    }

                    /////////////////// Well indexing


                    indexWell = WellIndex(ref currCCS, arrBCfw, arrBCrv, revPrimers);                //Return indexWell and trimmed currCCS

                    if (indexWell == -1)                                                 //Checkpoint 3: Unique forward and reverse barcodes
                    {
                        errorM = "Barcoding Error";
                        lock (this)
                        {
                            errorCCS.Add(new BadCCS(sName, errorM));
                            countCCS[6]++;                                               //Count CCS with this error
                            continue;
                        }
                    }

                    /////////////////// Genotyping


                    gGene = Genotyping(currCCS, geneRecList);

                    if (gGene == "")                                                      //Checkpoint 4: Ig constant region
                    {
                        errorM = "Genotyping Error";
                        lock (this)
                        {
                            errorCCS.Add(new BadCCS(sName, errorM));
                            countCCS[7]++;                                 //Count CCS with this error
                            continue;
                        }
                    }

                    if (gGene == "IgG" && FormAbSolute.isotypeIgG)                                  //Isotyping of IgG
                    {
                        gGene = Genotyping(currCCS, isoRecList);
                        if (gGene == "")                                 //In case isotyping failed
                            gGene = "IgG";
                    }


                    ////////////////// Add into corresponding List in a 96-well Array

                    switch (gGene)
                    {
                        case "IgK":
                            lock (this)
                            {
                                kappaCCS[indexWell].Add(new GoodCCS(sName, currCCS, gGene, gCDR3));
                                countCCS[2]++;                              //Count of IgK CCS reads
                                break;
                            }
                        case "IgL":
                            lock (this)
                            {
                                lambdaCCS[indexWell].Add(new GoodCCS(sName, currCCS, gGene, gCDR3));
                                countCCS[3]++;                              //Count of IgL CCS reads
                                break;
                            }
                        default:
                            lock (this)
                            {
                                heavyCCS[indexWell].Add(new GoodCCS(sName, currCCS, gGene, gCDR3));
                                countCCS[1]++;                              //Count of IgH CCS reads
                                break;
                            }
                    }

                }

            }

        }


        private void SplitBulkCCS(string bulkCCS, ref string[] eachCCS, ref string errorMsg)
        {
            eachCCS = new string[0];

            try
            {
                bulkCCS = bulkCCS.Replace(Environment.NewLine, "");
                bulkCCS = bulkCCS.Replace(" ", "");
                bulkCCS = bulkCCS.Replace("\n", "");
                bulkCCS = bulkCCS.Replace("\t", "");
                bulkCCS = bulkCCS.Replace("\r", "");

                eachCCS = bulkCCS.Split('>');
            }

            catch (Exception ex)
            {
                errorMsg = ex.Message.ToString();
            }
        }


        //Method: Well indexing

        private int WellIndex(ref string currCCS, string[] arrBCfw, string[] arrBCrv, List<string> revPrimers)
        {
            int indexWell = -1;

            int indexFW = UniqueBarcode(currCCS, arrBCfw);

            if (indexFW != -1)                                                     //Only when forward barcode is unique
            {
                for (int i = 0; i < revPrimers.Count; i++)
                {
                    string[] longBCrv = new string[arrBCrv.Length];

                    for (int j = 0; j < arrBCrv.Length; j++)
                        longBCrv[j] = revPrimers[i] + arrBCrv[j];

                    int indexRV = UniqueBarcode(currCCS, longBCrv);

                    if (indexRV != -1)                                                 //Only when reverse barcode is unique
                    {
                        string bcFW = arrBCfw[indexFW];                                //Sequence of unique barcode
                        string bcRV = longBCrv[indexRV];
                        int indexCCSfw = currCCS.IndexOf(bcFW);                        //Index in current CCS
                        int indexCCSrv = currCCS.IndexOf(bcRV);

                        if (indexCCSfw < indexCCSrv)                                   //Only when in correct order
                        {
                            indexWell = indexRV * 12 + indexFW;                        // A1 = 0, A2 = 1, B1 = 12, B2 = 13
                            currCCS = currCCS.Substring(currCCS.IndexOf(bcFW), currCCS.IndexOf(bcRV) - currCCS.IndexOf(bcFW) + bcRV.Length);         //Trimming of CCS
                        }

                        break;
                    }

                }

            }

            return indexWell;
        }


        //Method: Unique barcode

        private int UniqueBarcode(string currCCS, string[] arrBC)
        {
            int uniqueBC = -1;
            int countBC = 0;

            for (int indexBC = 0; indexBC < arrBC.Length; indexBC++)
            {
                string currBC = arrBC[indexBC];                          //Current barcode
                int numBC = Regex.Matches(currCCS, currBC).Count;        //Number of current barcode
                if (numBC == 1)
                    uniqueBC = indexBC;                                  //Index of CURRENT unique barcode =  index of current barcode
                countBC += numBC;                                        //Accumulated counts of all barcodes
            }

            if (countBC != 1)      // No barcode or multiple barcodes
                uniqueBC = -1;

            return uniqueBC;
        }

        //Method: Genotyping

        private string Genotyping(string currCCS, List<SetValues.GeneRec> recSeqList)
        {
            string Gene = "";

            for (int geneID = 0; geneID < recSeqList.Count; geneID++)
            {
                string currGene = recSeqList[geneID].geneName;
                string currRecSeq = recSeqList[geneID].geneRecSeq;

                if (currCCS.IndexOf(currRecSeq) >= 1)                       // With normal VDJ length
                {
                    Gene = currGene;
                    break;
                }
            }

            return Gene;
        }


    }
}

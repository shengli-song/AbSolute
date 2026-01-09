using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Threading;

namespace AbSolute
{
    class Grouping
    {
        public int[][][] indexSelected96 = new int[96][][];          


        public Grouping(List<DemultiWell.GoodCCS>[] geneCCS, List<SetValues.GeneRec> subRecList, ref string errorMsg)
        {
            List<int> activeWell = new List<int>();
            for (int w = 0; w < 96; w++)
            {
                if (geneCCS[w].Count > 0)
                    activeWell.Add(w);
            }

            int numActive = activeWell.Count;

            if (numActive == 0)
            {
                GroupWell(0, 95);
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

                for (int i = 0; i < numThread; i++)
                {
                    indexEnd[i] = activeWell[portionSize * (i + 1) - 1];

                    if (i == numThread - 1) indexEnd[i] = 95;

                    if (i == 0)
                        indexStart[i] = 0;
                    else indexStart[i] = indexEnd[i - 1] + 1;

                    int y = i;                                           //To avoid overflow
                    threads[y] = new Thread(() => GroupWell(indexStart[y], indexEnd[y]));
                    threads[y].Start();
                    threads[y].IsBackground = true;
                }

                for (int i = 0; i < numThread; i++)
                {
                    int y = i;
                    threads[y].Join();
                    threads[y] = null;
                }

            }


            void GroupWell(int xStart, int xEnd)
            {
                for (int i = xStart; i <= xEnd; i++)
                {
                    int[][] indexSelected = new int[0][];

                    WellGroup(ref geneCCS[i], subRecList, ref indexSelected);
                    lock (this) { indexSelected96[i] = indexSelected; }
                }
            }


        }


        private void WellGroup(ref List<DemultiWell.GoodCCS> wellCCS, List<SetValues.GeneRec> subRecList, ref int[][] indexSelected)
        {
            int countCCS = wellCCS.Count;
            int[] countCDR3Group = new int[0];                           //Array of CCS counts in each group <<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<
            indexSelected = new int[0][];                                //Array of CDR3 groups in each well, then array of selected indexes from each group

            for (int i = 0; i < countCCS; i++)
            {
                if (wellCCS[i].seqCCS.Length <= 600 || wellCCS[i].seqCCS.Length >= 800)
                    wellCCS[i].groupCDR3 = -1;
            }

            if (countCCS == 1)
            {
                indexSelected = new int[1][];
                lock (this) { wellCCS[0].groupCDR3 = 1; }
                indexSelected[0] = new int[] { 0 };
                countCDR3Group = countCDR3Group.Concat(new int[] { 1 }).ToArray();        
            }

            if (countCCS > 1)
            {
                int currGroup = 1;
                int indexCurrCCS = 0;

                while (indexCurrCCS < countCCS)
                {
                    string queryCCS = "";
                    int countInGroup = 0;                                //Counts of group members

                    for (int i = indexCurrCCS; i < countCCS; i++)        //Find the first ungrouped CCS and assign as query
                    {
                        if (wellCCS[i].groupCDR3 == 0)
                        {
                            queryCCS = wellCCS[i].seqCCS;
                            indexCurrCCS = i;                                    //New index of starting point of query
                            break;
                        }
                    }


                    for (int i = indexCurrCCS; i < countCCS; i++)        //Group according to CDR3 similiarity
                    {
                        if (wellCCS[i].groupCDR3 == 0)
                        {
                            string currCCS = wellCCS[i].seqCCS;
                            int numSameFrag = SameFragment(currCCS, queryCCS, subRecList);

                            if (numSameFrag == -1)
                                lock (this) { wellCCS[i].groupCDR3 = -1; }            // In case of abnormal CCS read, assign CDR3 group = -1

                            if (numSameFrag >= 7)                                     // Threshold: 7/10 fragments identical, allowing for mutations/indels in both query and target CCS reads
                            {
                                lock (this) { wellCCS[i].groupCDR3 = currGroup; }     // Assign CDR3 group
                                countInGroup++;                                       // Counts of group members
                            }
                        }
                    }

                    countCDR3Group = countCDR3Group.Concat(new int[] { countInGroup }).ToArray();        // Add a new record into the array


                    bool allGrouped = true;
                    for (int i = indexCurrCCS; i < countCCS; i++)                     // Check whether all grouped
                        if (wellCCS[i].groupCDR3 == 0)
                        {
                            allGrouped = false;
                            break;
                        }

                    if (allGrouped) break;

                    currGroup++;
                }


                /////////// Change the groupCDR3 in decending order of number of group members

                int[] sortedCDR3Group = countCDR3Group.OrderByDescending(c => c).ToArray();
                int[] indexCDR3Group = new int[countCDR3Group.Length];

                for (int i = 0; i < countCDR3Group.Length; i++)
                {
                    indexCDR3Group[i] = Array.IndexOf(countCDR3Group, sortedCDR3Group[i]);
                    if (i > 0)
                        if (sortedCDR3Group[i] == sortedCDR3Group[i-1])
                            indexCDR3Group[i] = Array.IndexOf(countCDR3Group, sortedCDR3Group[i], indexCDR3Group[i-1] + 1);       //Index of the next same number
                }
                
                for (int i = 0; i < countCCS; i++)
                    lock (this) { wellCCS[i].groupCDR3 = Array.IndexOf(indexCDR3Group, wellCCS[i].groupCDR3 - 1) + 1; }           // Update groupCDR3

                countCDR3Group = sortedCDR3Group;                                                                                 // Update countCDR3Group


                /////////////////////////// Split each CDR3 group by gene groups /////////////////////////////////////

                //wellCCS.Sort((g1, g2) => { return String.Compare(g1.geneGroup, g2.geneGroup); });      // Sort the list by geneGroup alphabetically <<<<<<<<<<<<<<<<<<<<<<<<<<<<<
                //wellCCS.Sort((g1, g2) => { return g1.groupCDR3 - g2.groupCDR3; });                     // Sort the list by groupCDR3 <<<<<<<<<<<<<<<<<<<<<<<<<<<<<


                lock (this) { wellCCS = wellCCS.OrderBy(a => a.groupCDR3).ThenBy(a => a.geneGroup).ToList(); }        // Sort the list by groupCDR3, THEN by geneGroup alphabetically


                int indexThisGroup = 0;
                int indexNextGroup = 0;
                int[] countGeneGroup = new int[0];

                for (int i = 0; i < countCDR3Group.Length; i++)
                {
                    indexThisGroup = indexNextGroup;
                    indexNextGroup += countCDR3Group[i];
                    countGeneGroup = countGeneGroup.Concat(new int[] { 0 }).ToArray();              //New item for each CDR3 group
                    string currGeneGroup = wellCCS[indexThisGroup].geneGroup;

                    for (int j = indexThisGroup; j < indexNextGroup; j++)
                    {
                        int indexCurrGeneGroup = countGeneGroup.Length - 1;
                        if (wellCCS[j].geneGroup == currGeneGroup)
                            countGeneGroup[indexCurrGeneGroup]++;                                   //Same gene group
                        else
                        {
                            countGeneGroup = countGeneGroup.Concat(new int[] { 1 }).ToArray();      //A new gene group found
                            currGeneGroup = wellCCS[j].geneGroup;                                   //New current gene group
                        }
                    }
                }

                /////////////////////////// Select <= maxCCS CCS reads from EACH CDR3/Gene group for consensus analysis ///////////////////////////////


                indexThisGroup = 0;
                indexNextGroup = 0;
                indexSelected = new int[countGeneGroup.Length][];

                int maxCCS = FormAbSolute.maxCCS;            //Threshold for maximal number of CCS reads selected for consensus analysis

                for (int i = 0; i < countGeneGroup.Length; i++)                   
                {
                    indexThisGroup = indexNextGroup;
                    indexNextGroup += countGeneGroup[i];
                    indexSelected[i] = new int[0];

                    if (countGeneGroup[i] > maxCCS)
                    {
                        int medianLength = 0;
                        List<int> lengthCCS = new List<int>();
                        for (int j = indexThisGroup; j < indexNextGroup; j++)
                            lengthCCS.Add(wellCCS[j].seqCCS.Length);
                        lengthCCS.Sort();
                        medianLength = lengthCCS[lengthCCS.Count / 2];

                        int eligibleCCS = 0;                                        //Eligible CCS, length variation +/- 50 bp
                        for (int j = 0; j < lengthCCS.Count; j++)
                        {
                            if (Math.Abs(lengthCCS[j] - medianLength) < 50)
                                eligibleCCS++;
                        }

                        if (maxCCS > eligibleCCS) maxCCS = eligibleCCS;          // In case there are not enought eligible CCS

                        while (indexSelected[i].Length < maxCCS)
                        {
                            int indexNew = NextInt(indexThisGroup, indexNextGroup);
                            int lengthVary = Math.Abs(wellCCS[indexNew].seqCCS.Length - medianLength);

                            if (Array.IndexOf(indexSelected[i], indexNew) < 0 && lengthVary < 50)
                                indexSelected[i] = indexSelected[i].Concat(new int[] { indexNew }).ToArray();
                        }
                    }
                    else
                        for (int indexCurr = indexThisGroup; indexCurr < indexNextGroup; indexCurr++)
                            indexSelected[i] = indexSelected[i].Concat(new int[] { indexCurr }).ToArray();

                }
            }
        }


        private static int NextInt(int min, int max)
        {
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            byte[] buffer = new byte[4];

            rng.GetBytes(buffer);
            int result = BitConverter.ToInt32(buffer, 0);

            return new Random(result).Next(min, max);
        }


        private int SameFragment(string currCCS, string queryCCS, List<SetValues.GeneRec> subRecList)
        {
            int numSameFrag = 0;

            int indexQueryCCS = IndexCDR3(queryCCS, subRecList);
            int indexCurrCCS = IndexCDR3(currCCS, subRecList);

            if (indexQueryCCS < 10 || indexCurrCCS < 10)                               // In case of abnormal CCS reads
            {
                numSameFrag = -1;
                return numSameFrag;
            }

            for (int i = 0; i < 10; i++)                                               // 10 fragments
            {
                string queryFrag = queryCCS.Substring(indexQueryCCS + i * 3, 6);       // 6-bp fragment, 3-bp walking
                if (currCCS.IndexOf(queryFrag, indexCurrCCS - 10, 53) > 0)             // Query region: +/- 10 bp of the same 33-bp region, allowing for indels in both CCS reads
                    numSameFrag++;
            }

            return numSameFrag;
        }



        private int IndexCDR3(string currCCS, List<SetValues.GeneRec> subRecList)
        {
            int indexCDR3 = -1;

            for (int i = 0; i < subRecList.Count; i++)
            {
                int indexRec = currCCS.IndexOf(subRecList[i].geneRecSeq);
                int distCDR3 = subRecList[i].distCDR3;
                indexCDR3 = indexRec - distCDR3 - 33;           // 33 bp from the 3'-terminal of CDR3 region

                if (indexCDR3 < 0) continue;
                else break;
            }

            return indexCDR3;
        }
    }

}

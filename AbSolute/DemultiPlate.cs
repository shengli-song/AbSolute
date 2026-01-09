using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Linq;

namespace AbSolute
{
    public static class Extensions
    {
        public static List<List<T>> partition<T>(this List<T> values, int chunkSize)
        {
            return values.Select((x, i) => new { Index = i, Value = x })
                .GroupBy(x => x.Index / chunkSize)
                .Select(x => x.Select(v => v.Value).ToList())
                .ToList();
        }
    }

    class DemultiPlate
    {

        public List<string>[] plateCCSList = new List<string>[0];


        public List<ActiPlate> actiPlate = new List<ActiPlate>();            //Active plate
        public class ActiPlate
        {
            public string plateName;                  //Plate name
            public List<string> plateCCS;             //Plate CCS List

            public ActiPlate(string pName, List<string> pCCS)
            {
                plateName = pName;
                plateCCS = pCCS;
            }
        }

        public DemultiPlate(string multiPlateCCS, string[] plateBarcode, string[] plateName)
        {
            int numPlate = plateBarcode.Length;

            string[] plateBarcodeRC = new string[numPlate];

            for (int p = 0; p < numPlate; p++)
                plateBarcodeRC[p] = SetValues.RevCompSeq(plateBarcode[p]);


            plateCCSList = new List<string>[numPlate];
            for (int p = 0; p < numPlate; p++)
                plateCCSList[p] = new List<string>();

            int count = multiPlateCCS.Count(f => f == '>');          //Count the number of ">"

            int splitN = count / 100000;                             //Number of splits

            string[] parts = new string[splitN + 1];                 //Number of parts = splits + 1 (the last part)

            for (int s = 0; s < splitN; s++)
            {
                int nStart = s * 100000 + 1;
                int nEnd = (s + 1) * 100000 + 1;

                int xStart = IndexOfOccurence(multiPlateCCS, ">", nStart);
                int xEnd = IndexOfOccurence(multiPlateCCS, ">", nEnd);

                parts[s] = multiPlateCCS.Substring(xStart, xEnd - 1 - xStart);

                if (s == splitN - 1)
                    parts[splitN] = multiPlateCCS.Substring(xEnd);         //The last part
            }

            // multiPlateCCS = "";


            string[][] splitted = new string[parts.Length][];

            string[] arrIndivCCS = new string[0];

            for (int p = 0; p < parts.Length; p++)
            {
                splitted[p] = parts[p].Split('>');
                parts[p] = "";

                arrIndivCCS = arrIndivCCS.Concat(splitted[p]).ToArray();
                splitted[p] = null;

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }

            int numCCS = arrIndivCCS.Length;

            Console.WriteLine("    Total CCS reads: " + (numCCS - 1).ToString());
            Console.WriteLine("    DemultiPlate start. Please wait...");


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
                threads[y] = new Thread(() => SortPlate(indexStart[y], indexEnd[y]));
                threads[y].Start();
                threads[y].IsBackground = true;
            }

            for (int i = 0; i < numThread; i++)
            {
                int y = i;
                threads[y].Join();
                threads[y] = null;
            }

            arrIndivCCS = null;

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();



            for (int i = 0; i < numPlate; i++)
            {
                if (plateCCSList[i].Count > 0)
                {
                    Console.WriteLine("    CCS reads in  " + plateName[i] + ": " + plateCCSList[i].Count.ToString());

                    string pName = plateName[i];

                    List<string> pCCS = plateCCSList[i];

                    actiPlate.Add(new ActiPlate(pName, pCCS));
                }
            }


            void SortPlate(int xStart, int xEnd)
            {
                for (int indexCCS = xStart; indexCCS < xEnd; indexCCS++)
                {
                    string currCCS = arrIndivCCS[indexCCS];

                    if (currCCS.IndexOf("/ccs") < 0 || currCCS.IndexOf("/") == currCCS.IndexOf("/ccs"))       // Wrong name format
                        continue;

                    for (int xPlate = 0; xPlate < numPlate; xPlate++)
                    {
                        string currBarcode = plateBarcode[xPlate];
                        string currBarcodeRC = plateBarcodeRC[xPlate];

                        if (currCCS.IndexOf(currBarcode) >= 0)
                        {
                            string currCCSplus = ('>' + currCCS + Environment.NewLine);
                            lock (this) { plateCCSList[xPlate].Add(currCCSplus); }
                            break;
                        }

                        else if (currCCS.IndexOf(currBarcodeRC) >= 0)
                        {
                            int nameLength = currCCS.IndexOf("/ccs") + 4;
                            string currName = currCCS.Substring(0, nameLength);
                            string currCCSminus = currCCS.Substring(nameLength, currCCS.Length - nameLength);
                            string currCCSplus = ('>' + currName + Environment.NewLine + SetValues.RevCompSeq(currCCSminus) + Environment.NewLine);       //Reverse complement sequence
                            lock (this) { plateCCSList[xPlate].Add(currCCSplus); }
                            break;
                        }

                    }
                }
            }

        }

        private int IndexOfOccurence(string s, string match, int occurence)
        {
            int i = 1;
            int index = 0;

            while (i <= occurence && (index = s.IndexOf(match, index + 1)) != -1)
            {
                if (i == occurence)
                    return index;

                i++;
            }

            return -1;
        }

    }
}

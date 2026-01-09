using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.CodeDom.Compiler;
using System.Media;
using System.Diagnostics;

namespace AbSolute
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormAbSolute());

            AppDomain.CurrentDomain.ProcessExit += new EventHandler(OnProcessExit);
        }

        static void OnProcessExit(object sender, EventArgs e)
        {
            FormAbSolute.SaveMainSettings();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            KillZombieExcelProcess();
            SystemSounds.Beep.Play();
        }

        public static void KillZombieExcelProcess()
        {
            var processes = from p in Process.GetProcessesByName("EXCEL")
                            select p;

            foreach (var process in processes)
            {
                if (process.MainWindowTitle == "")
                    process.Kill();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using Excel = Microsoft.Office.Interop.Excel;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;


namespace AbSolute
{
    public partial class AlignSettings : Form
    {

        public AlignSettings()
        {
            InitializeComponent();
            LoadSettings();
        }


        private void LoadSettings()
        {
            textMuscleArg.Text = FormAbSolute.argMUSCLE;
            textKalignArg.Text = FormAbSolute.argKalign;
            textExternalProgram.Text = FormAbSolute.fileNameExternal;
            textExternalArg.Text = FormAbSolute.argExternal;
        }

        private void buttonSaveExit_Click(object sender, EventArgs e)
        {
            string[] alignSettings = new string[4]
            {
                textMuscleArg.Text,
                textKalignArg.Text,
                textExternalProgram.Text,
                textExternalArg.Text
            };

            File.WriteAllLines("AbSolute_AddOn\\AlignmentSettings", alignSettings);

            this.Close();
        }

        private void buttonExternal_Click(object sender, EventArgs e)
        {
            textExternalProgram.Text = IOM.FilePathFull();
        }

        private void buttonHelpMuscle_Click(object sender, EventArgs e)
        {
            ShowHelp("/K AbSolute_AddOn\\muscle.exe");

        }
        
        private void buttonHelpKalign_Click(object sender, EventArgs e)
        {
            ShowHelp("/K AbSolute_AddOn\\kalign.exe --help");
        }

        private void ShowHelp(string arguments)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = "CMD.exe";
            startInfo.Arguments = arguments;

            startInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Normal;
            Process process = new Process();
            process.StartInfo = startInfo;

            process.Start();
            process.WaitForExit();
            process.Close();
        }


        private void buttonReset_Click(object sender, EventArgs e)
        {
            textMuscleArg.Text = "-in InputFile -out OutputFile";
            textKalignArg.Text = "-i InputFile -o OutputFile";
            textExternalProgram.Text = "";
            textExternalArg.Text = "";
        }

        private void AlignSettings_Load(object sender, EventArgs e)
        {

        }

    }
}

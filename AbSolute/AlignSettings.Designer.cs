namespace AbSolute
{
    partial class AlignSettings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AlignSettings));
            this.groupMuscle = new System.Windows.Forms.GroupBox();
            this.buttonHelpMuscle = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.textMuscleArg = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.buttonSaveExit = new System.Windows.Forms.Button();
            this.groupExternal = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonExternal = new System.Windows.Forms.Button();
            this.textExternalProgram = new System.Windows.Forms.TextBox();
            this.textExternalArg = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupKalign = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.buttonHelpKalign = new System.Windows.Forms.Button();
            this.textKalignArg = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.buttonReset = new System.Windows.Forms.Button();
            this.groupMuscle.SuspendLayout();
            this.groupExternal.SuspendLayout();
            this.groupKalign.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupMuscle
            // 
            this.groupMuscle.Controls.Add(this.buttonHelpMuscle);
            this.groupMuscle.Controls.Add(this.label7);
            this.groupMuscle.Controls.Add(this.textMuscleArg);
            this.groupMuscle.Controls.Add(this.label5);
            this.groupMuscle.Location = new System.Drawing.Point(19, 15);
            this.groupMuscle.Name = "groupMuscle";
            this.groupMuscle.Size = new System.Drawing.Size(425, 101);
            this.groupMuscle.TabIndex = 1;
            this.groupMuscle.TabStop = false;
            this.groupMuscle.Text = "MUSCLE Settings";
            // 
            // buttonHelpMuscle
            // 
            this.buttonHelpMuscle.Location = new System.Drawing.Point(349, 62);
            this.buttonHelpMuscle.Name = "buttonHelpMuscle";
            this.buttonHelpMuscle.Size = new System.Drawing.Size(59, 23);
            this.buttonHelpMuscle.TabIndex = 11;
            this.buttonHelpMuscle.Text = "Help";
            this.buttonHelpMuscle.UseVisualStyleBackColor = true;
            this.buttonHelpMuscle.Click += new System.EventHandler(this.buttonHelpMuscle_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(74, 52);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(242, 13);
            this.label7.TabIndex = 9;
            this.label7.Text = "\"InputFile\" for input file, \"OutputFile\" for output file";
            // 
            // textMuscleArg
            // 
            this.textMuscleArg.Location = new System.Drawing.Point(77, 29);
            this.textMuscleArg.Name = "textMuscleArg";
            this.textMuscleArg.Size = new System.Drawing.Size(330, 20);
            this.textMuscleArg.TabIndex = 5;
            this.textMuscleArg.Text = "-in InputFile -out OutputFile";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 32);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "Arguments";
            // 
            // buttonSaveExit
            // 
            this.buttonSaveExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSaveExit.Location = new System.Drawing.Point(289, 393);
            this.buttonSaveExit.Name = "buttonSaveExit";
            this.buttonSaveExit.Size = new System.Drawing.Size(135, 36);
            this.buttonSaveExit.TabIndex = 3;
            this.buttonSaveExit.Text = "Save and Exit";
            this.buttonSaveExit.UseVisualStyleBackColor = true;
            this.buttonSaveExit.Click += new System.EventHandler(this.buttonSaveExit_Click);
            // 
            // groupExternal
            // 
            this.groupExternal.Controls.Add(this.label4);
            this.groupExternal.Controls.Add(this.buttonExternal);
            this.groupExternal.Controls.Add(this.textExternalProgram);
            this.groupExternal.Controls.Add(this.textExternalArg);
            this.groupExternal.Controls.Add(this.label3);
            this.groupExternal.Location = new System.Drawing.Point(19, 251);
            this.groupExternal.Name = "groupExternal";
            this.groupExternal.Size = new System.Drawing.Size(425, 121);
            this.groupExternal.TabIndex = 3;
            this.groupExternal.TabStop = false;
            this.groupExternal.Text = "External Program";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(74, 83);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(242, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "\"InputFile\" for input file, \"OutputFile\" for output file";
            // 
            // buttonExternal
            // 
            this.buttonExternal.Location = new System.Drawing.Point(16, 26);
            this.buttonExternal.Name = "buttonExternal";
            this.buttonExternal.Size = new System.Drawing.Size(50, 20);
            this.buttonExternal.TabIndex = 6;
            this.buttonExternal.Text = "Select";
            this.buttonExternal.UseVisualStyleBackColor = true;
            this.buttonExternal.Click += new System.EventHandler(this.buttonExternal_Click);
            // 
            // textExternalProgram
            // 
            this.textExternalProgram.Location = new System.Drawing.Point(77, 27);
            this.textExternalProgram.Name = "textExternalProgram";
            this.textExternalProgram.Size = new System.Drawing.Size(330, 20);
            this.textExternalProgram.TabIndex = 5;
            // 
            // textExternalArg
            // 
            this.textExternalArg.Location = new System.Drawing.Point(77, 60);
            this.textExternalArg.Name = "textExternalArg";
            this.textExternalArg.Size = new System.Drawing.Size(330, 20);
            this.textExternalArg.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Arguments";
            // 
            // groupKalign
            // 
            this.groupKalign.Controls.Add(this.label8);
            this.groupKalign.Controls.Add(this.buttonHelpKalign);
            this.groupKalign.Controls.Add(this.textKalignArg);
            this.groupKalign.Controls.Add(this.label6);
            this.groupKalign.Location = new System.Drawing.Point(19, 132);
            this.groupKalign.Name = "groupKalign";
            this.groupKalign.Size = new System.Drawing.Size(425, 101);
            this.groupKalign.TabIndex = 9;
            this.groupKalign.TabStop = false;
            this.groupKalign.Text = "Kalign Settings";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(74, 52);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(242, 13);
            this.label8.TabIndex = 10;
            this.label8.Text = "\"InputFile\" for input file, \"OutputFile\" for output file";
            // 
            // buttonHelpKalign
            // 
            this.buttonHelpKalign.Location = new System.Drawing.Point(348, 61);
            this.buttonHelpKalign.Name = "buttonHelpKalign";
            this.buttonHelpKalign.Size = new System.Drawing.Size(59, 23);
            this.buttonHelpKalign.TabIndex = 8;
            this.buttonHelpKalign.Text = "Help";
            this.buttonHelpKalign.UseVisualStyleBackColor = true;
            this.buttonHelpKalign.Click += new System.EventHandler(this.buttonHelpKalign_Click);
            // 
            // textKalignArg
            // 
            this.textKalignArg.Location = new System.Drawing.Point(77, 29);
            this.textKalignArg.Name = "textKalignArg";
            this.textKalignArg.Size = new System.Drawing.Size(330, 20);
            this.textKalignArg.TabIndex = 5;
            this.textKalignArg.Text = "-i InputFile -o OutputFile";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 32);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 13);
            this.label6.TabIndex = 6;
            this.label6.Text = "Arguments";
            // 
            // buttonReset
            // 
            this.buttonReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonReset.Location = new System.Drawing.Point(37, 393);
            this.buttonReset.Name = "buttonReset";
            this.buttonReset.Size = new System.Drawing.Size(135, 36);
            this.buttonReset.TabIndex = 10;
            this.buttonReset.Text = "Reset";
            this.buttonReset.UseVisualStyleBackColor = true;
            this.buttonReset.Click += new System.EventHandler(this.buttonReset_Click);
            // 
            // AlignSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(463, 453);
            this.ControlBox = false;
            this.Controls.Add(this.buttonReset);
            this.Controls.Add(this.groupKalign);
            this.Controls.Add(this.groupExternal);
            this.Controls.Add(this.buttonSaveExit);
            this.Controls.Add(this.groupMuscle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AlignSettings";
            this.Text = "Alignment Settings";
            this.Load += new System.EventHandler(this.AlignSettings_Load);
            this.groupMuscle.ResumeLayout(false);
            this.groupMuscle.PerformLayout();
            this.groupExternal.ResumeLayout(false);
            this.groupExternal.PerformLayout();
            this.groupKalign.ResumeLayout(false);
            this.groupKalign.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupMuscle;
        private System.Windows.Forms.Button buttonSaveExit;
        private System.Windows.Forms.GroupBox groupExternal;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonExternal;
        private System.Windows.Forms.TextBox textExternalProgram;
        private System.Windows.Forms.TextBox textExternalArg;
        private System.Windows.Forms.TextBox textMuscleArg;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupKalign;
        private System.Windows.Forms.Button buttonHelpKalign;
        private System.Windows.Forms.TextBox textKalignArg;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button buttonReset;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button buttonHelpMuscle;
    }
}
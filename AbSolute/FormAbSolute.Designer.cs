namespace AbSolute
{
    partial class FormAbSolute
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbSolute));
            this.txtConsole = new System.Windows.Forms.TextBox();
            this.textInputCCS = new System.Windows.Forms.TextBox();
            this.buttonInputCCS = new System.Windows.Forms.Button();
            this.groupBarcode = new System.Windows.Forms.GroupBox();
            this.radioUserDefined = new System.Windows.Forms.RadioButton();
            this.labelSpecies = new System.Windows.Forms.Label();
            this.comboSpecies = new System.Windows.Forms.ComboBox();
            this.radioDefaultSettings = new System.Windows.Forms.RadioButton();
            this.buttonReviewDefault = new System.Windows.Forms.Button();
            this.buttonPlateMap = new System.Windows.Forms.Button();
            this.textPlateMap = new System.Windows.Forms.TextBox();
            this.buttonRun = new System.Windows.Forms.Button();
            this.groupMode = new System.Windows.Forms.GroupBox();
            this.radioDeA = new System.Windows.Forms.RadioButton();
            this.radioDemultiPlate = new System.Windows.Forms.RadioButton();
            this.radioDeDeA = new System.Windows.Forms.RadioButton();
            this.groupResources = new System.Windows.Forms.GroupBox();
            this.buttonMapTemplate = new System.Windows.Forms.Button();
            this.buttonResetMain = new System.Windows.Forms.Button();
            this.buttonUserDefinedSettings = new System.Windows.Forms.Button();
            this.groupIsotype = new System.Windows.Forms.GroupBox();
            this.radioIsoDisable = new System.Windows.Forms.RadioButton();
            this.radioIsoEnable = new System.Windows.Forms.RadioButton();
            this.groupInputCCS = new System.Windows.Forms.GroupBox();
            this.groupPlateMap = new System.Windows.Forms.GroupBox();
            this.buttonOutputFolder = new System.Windows.Forms.Button();
            this.groupThresholds = new System.Windows.Forms.GroupBox();
            this.textMaxCCS = new System.Windows.Forms.TextBox();
            this.textMinCCS = new System.Windows.Forms.TextBox();
            this.labelMax = new System.Windows.Forms.Label();
            this.labelMin = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.groupThreads = new System.Windows.Forms.GroupBox();
            this.comboThreads = new System.Windows.Forms.ComboBox();
            this.buttonAlignSettings = new System.Windows.Forms.Button();
            this.groupAlign = new System.Windows.Forms.GroupBox();
            this.checkExternal = new System.Windows.Forms.CheckBox();
            this.checkMUSCLE = new System.Windows.Forms.CheckBox();
            this.checkKalign = new System.Windows.Forms.CheckBox();
            this.groupBarcode.SuspendLayout();
            this.groupMode.SuspendLayout();
            this.groupResources.SuspendLayout();
            this.groupIsotype.SuspendLayout();
            this.groupInputCCS.SuspendLayout();
            this.groupPlateMap.SuspendLayout();
            this.groupThresholds.SuspendLayout();
            this.groupThreads.SuspendLayout();
            this.groupAlign.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtConsole
            // 
            this.txtConsole.CausesValidation = false;
            this.txtConsole.Location = new System.Drawing.Point(616, 18);
            this.txtConsole.Multiline = true;
            this.txtConsole.Name = "txtConsole";
            this.txtConsole.ReadOnly = true;
            this.txtConsole.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtConsole.ShortcutsEnabled = false;
            this.txtConsole.Size = new System.Drawing.Size(398, 503);
            this.txtConsole.TabIndex = 2;
            this.txtConsole.Text = resources.GetString("txtConsole.Text");
            this.txtConsole.TextChanged += new System.EventHandler(this.txtConsole_TextChanged);
            // 
            // textInputCCS
            // 
            this.textInputCCS.Location = new System.Drawing.Point(22, 22);
            this.textInputCCS.Name = "textInputCCS";
            this.textInputCCS.Size = new System.Drawing.Size(403, 20);
            this.textInputCCS.TabIndex = 17;
            // 
            // buttonInputCCS
            // 
            this.buttonInputCCS.Location = new System.Drawing.Point(447, 19);
            this.buttonInputCCS.Name = "buttonInputCCS";
            this.buttonInputCCS.Size = new System.Drawing.Size(92, 23);
            this.buttonInputCCS.TabIndex = 4;
            this.buttonInputCCS.Text = "Select File";
            this.toolTip1.SetToolTip(this.buttonInputCCS, "Select bulk CCS file\r\nMulti-plate for 1st and 2nd Modes\r\nSingle-plate for 3rd Mod" +
        "e\r\nSingle-plate filename should end with \"_P01\", \"_P02\", etc.");
            this.buttonInputCCS.UseVisualStyleBackColor = true;
            this.buttonInputCCS.Click += new System.EventHandler(this.buttonInputCCS_Click);
            // 
            // groupBarcode
            // 
            this.groupBarcode.Controls.Add(this.radioUserDefined);
            this.groupBarcode.Controls.Add(this.labelSpecies);
            this.groupBarcode.Controls.Add(this.comboSpecies);
            this.groupBarcode.Controls.Add(this.radioDefaultSettings);
            this.groupBarcode.Location = new System.Drawing.Point(25, 297);
            this.groupBarcode.Name = "groupBarcode";
            this.groupBarcode.Size = new System.Drawing.Size(228, 100);
            this.groupBarcode.TabIndex = 10;
            this.groupBarcode.TabStop = false;
            this.groupBarcode.Text = "Barcode, Genotyping and Species";
            this.toolTip1.SetToolTip(this.groupBarcode, "Select Default or User-defined settings, including \r\ninterplate barcodes, intrapl" +
        "ate barcodes, species list, \r\nand species-specific genotyping sequences\r\nThen se" +
        "lect species for current sample");
            // 
            // radioUserDefined
            // 
            this.radioUserDefined.AutoSize = true;
            this.radioUserDefined.Location = new System.Drawing.Point(112, 30);
            this.radioUserDefined.Name = "radioUserDefined";
            this.radioUserDefined.Size = new System.Drawing.Size(85, 17);
            this.radioUserDefined.TabIndex = 23;
            this.radioUserDefined.TabStop = true;
            this.radioUserDefined.Text = "User-defined";
            this.radioUserDefined.UseVisualStyleBackColor = true;
            this.radioUserDefined.CheckedChanged += new System.EventHandler(this.radioUserDefined_CheckedChanged);
            // 
            // labelSpecies
            // 
            this.labelSpecies.AutoSize = true;
            this.labelSpecies.Location = new System.Drawing.Point(22, 67);
            this.labelSpecies.Name = "labelSpecies";
            this.labelSpecies.Size = new System.Drawing.Size(45, 13);
            this.labelSpecies.TabIndex = 22;
            this.labelSpecies.Text = "Species";
            // 
            // comboSpecies
            // 
            this.comboSpecies.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboSpecies.FormattingEnabled = true;
            this.comboSpecies.Location = new System.Drawing.Point(73, 65);
            this.comboSpecies.Name = "comboSpecies";
            this.comboSpecies.Size = new System.Drawing.Size(125, 21);
            this.comboSpecies.TabIndex = 0;
            this.comboSpecies.SelectedIndexChanged += new System.EventHandler(this.comboSpecies_SelectedIndexChanged);
            // 
            // radioDefaultSettings
            // 
            this.radioDefaultSettings.AutoSize = true;
            this.radioDefaultSettings.Checked = true;
            this.radioDefaultSettings.Location = new System.Drawing.Point(23, 30);
            this.radioDefaultSettings.Name = "radioDefaultSettings";
            this.radioDefaultSettings.Size = new System.Drawing.Size(59, 17);
            this.radioDefaultSettings.TabIndex = 1;
            this.radioDefaultSettings.TabStop = true;
            this.radioDefaultSettings.Text = "Default";
            this.radioDefaultSettings.UseVisualStyleBackColor = true;
            this.radioDefaultSettings.CheckedChanged += new System.EventHandler(this.radioDefaultSettings_CheckedChanged);
            // 
            // buttonReviewDefault
            // 
            this.buttonReviewDefault.Location = new System.Drawing.Point(25, 26);
            this.buttonReviewDefault.Name = "buttonReviewDefault";
            this.buttonReviewDefault.Size = new System.Drawing.Size(141, 23);
            this.buttonReviewDefault.TabIndex = 3;
            this.buttonReviewDefault.Text = "Default Settings";
            this.toolTip1.SetToolTip(this.buttonReviewDefault, "Review Default Settings, uneditable\r\nYou may Save As another Excel file for recor" +
        "d");
            this.buttonReviewDefault.UseVisualStyleBackColor = true;
            this.buttonReviewDefault.Click += new System.EventHandler(this.buttonReviewDefault_Click);
            // 
            // buttonPlateMap
            // 
            this.buttonPlateMap.Location = new System.Drawing.Point(447, 20);
            this.buttonPlateMap.Name = "buttonPlateMap";
            this.buttonPlateMap.Size = new System.Drawing.Size(92, 23);
            this.buttonPlateMap.TabIndex = 12;
            this.buttonPlateMap.Text = "Select File";
            this.toolTip1.SetToolTip(this.buttonPlateMap, "Select plate map file\r\nUse Template from Resources below");
            this.buttonPlateMap.UseVisualStyleBackColor = true;
            this.buttonPlateMap.Click += new System.EventHandler(this.buttonPlateMap_Click);
            // 
            // textPlateMap
            // 
            this.textPlateMap.Location = new System.Drawing.Point(25, 22);
            this.textPlateMap.Name = "textPlateMap";
            this.textPlateMap.Size = new System.Drawing.Size(400, 20);
            this.textPlateMap.TabIndex = 11;
            // 
            // buttonRun
            // 
            this.buttonRun.BackColor = System.Drawing.Color.Transparent;
            this.buttonRun.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRun.Location = new System.Drawing.Point(436, 426);
            this.buttonRun.Name = "buttonRun";
            this.buttonRun.Size = new System.Drawing.Size(128, 45);
            this.buttonRun.TabIndex = 14;
            this.buttonRun.Text = "Run";
            this.buttonRun.UseVisualStyleBackColor = false;
            this.buttonRun.Click += new System.EventHandler(this.buttonRun_Click);
            // 
            // groupMode
            // 
            this.groupMode.Controls.Add(this.radioDeA);
            this.groupMode.Controls.Add(this.radioDemultiPlate);
            this.groupMode.Controls.Add(this.radioDeDeA);
            this.groupMode.Location = new System.Drawing.Point(25, 13);
            this.groupMode.Name = "groupMode";
            this.groupMode.Size = new System.Drawing.Size(425, 53);
            this.groupMode.TabIndex = 1;
            this.groupMode.TabStop = false;
            this.groupMode.Text = "Mode";
            // 
            // radioDeA
            // 
            this.radioDeA.AutoSize = true;
            this.radioDeA.Location = new System.Drawing.Point(264, 20);
            this.radioDeA.Name = "radioDeA";
            this.radioDeA.Size = new System.Drawing.Size(136, 17);
            this.radioDeA.TabIndex = 2;
            this.radioDeA.Text = "DemultiWell-Consensus";
            this.toolTip1.SetToolTip(this.radioDeA, "1) Demultiplex single-plate CCS reads into each well/gene\r\n2) Generate consensus " +
        "sequence for each well/gene");
            this.radioDeA.UseVisualStyleBackColor = true;
            this.radioDeA.CheckedChanged += new System.EventHandler(this.radioDeA_CheckedChanged);
            // 
            // radioDemultiPlate
            // 
            this.radioDemultiPlate.AutoSize = true;
            this.radioDemultiPlate.Location = new System.Drawing.Point(156, 20);
            this.radioDemultiPlate.Name = "radioDemultiPlate";
            this.radioDemultiPlate.Size = new System.Drawing.Size(84, 17);
            this.radioDemultiPlate.TabIndex = 1;
            this.radioDemultiPlate.Text = "DemultiPlate";
            this.toolTip1.SetToolTip(this.radioDemultiPlate, "Demultiplex multi-plate CCS reads into each plate");
            this.radioDemultiPlate.UseVisualStyleBackColor = true;
            this.radioDemultiPlate.CheckedChanged += new System.EventHandler(this.radioDemultiPlate_CheckedChanged);
            // 
            // radioDeDeA
            // 
            this.radioDeDeA.AutoSize = true;
            this.radioDeDeA.Checked = true;
            this.radioDeDeA.Location = new System.Drawing.Point(22, 20);
            this.radioDeDeA.Name = "radioDeDeA";
            this.radioDeDeA.Size = new System.Drawing.Size(111, 17);
            this.radioDeDeA.TabIndex = 0;
            this.radioDeDeA.TabStop = true;
            this.radioDeDeA.Text = "One-Run-All-Done";
            this.toolTip1.SetToolTip(this.radioDeDeA, resources.GetString("radioDeDeA.ToolTip"));
            this.radioDeDeA.UseVisualStyleBackColor = true;
            this.radioDeDeA.CheckedChanged += new System.EventHandler(this.radioDeDeA_CheckedChanged);
            // 
            // groupResources
            // 
            this.groupResources.Controls.Add(this.buttonMapTemplate);
            this.groupResources.Controls.Add(this.buttonResetMain);
            this.groupResources.Controls.Add(this.buttonUserDefinedSettings);
            this.groupResources.Controls.Add(this.buttonReviewDefault);
            this.groupResources.Location = new System.Drawing.Point(25, 412);
            this.groupResources.Name = "groupResources";
            this.groupResources.Size = new System.Drawing.Size(359, 109);
            this.groupResources.TabIndex = 18;
            this.groupResources.TabStop = false;
            this.groupResources.Text = "Resources";
            // 
            // buttonMapTemplate
            // 
            this.buttonMapTemplate.Location = new System.Drawing.Point(192, 26);
            this.buttonMapTemplate.Name = "buttonMapTemplate";
            this.buttonMapTemplate.Size = new System.Drawing.Size(141, 23);
            this.buttonMapTemplate.TabIndex = 9;
            this.buttonMapTemplate.Text = "Plate Map Template";
            this.toolTip1.SetToolTip(this.buttonMapTemplate, resources.GetString("buttonMapTemplate.ToolTip"));
            this.buttonMapTemplate.UseVisualStyleBackColor = true;
            this.buttonMapTemplate.Click += new System.EventHandler(this.buttonMapTemplate_Click);
            // 
            // buttonResetMain
            // 
            this.buttonResetMain.Location = new System.Drawing.Point(192, 64);
            this.buttonResetMain.Name = "buttonResetMain";
            this.buttonResetMain.Size = new System.Drawing.Size(141, 23);
            this.buttonResetMain.TabIndex = 8;
            this.buttonResetMain.Text = "Reset Main Settings";
            this.toolTip1.SetToolTip(this.buttonResetMain, "Reset main control settings");
            this.buttonResetMain.UseVisualStyleBackColor = true;
            this.buttonResetMain.Click += new System.EventHandler(this.buttonResetMain_Click);
            // 
            // buttonUserDefinedSettings
            // 
            this.buttonUserDefinedSettings.Location = new System.Drawing.Point(25, 64);
            this.buttonUserDefinedSettings.Name = "buttonUserDefinedSettings";
            this.buttonUserDefinedSettings.Size = new System.Drawing.Size(141, 23);
            this.buttonUserDefinedSettings.TabIndex = 7;
            this.buttonUserDefinedSettings.Text = "User-defined Settings";
            this.toolTip1.SetToolTip(this.buttonUserDefinedSettings, "User-definded Settings\r\nLocated in the folder \"AbSolute_AddOn\"\r\nYou may custom an" +
        "d save the settings for later use\r\nDo follow the same format as Default Settings" +
        "");
            this.buttonUserDefinedSettings.UseVisualStyleBackColor = true;
            this.buttonUserDefinedSettings.Click += new System.EventHandler(this.buttonUserDefinedSettings_Click);
            // 
            // groupIsotype
            // 
            this.groupIsotype.Controls.Add(this.radioIsoDisable);
            this.groupIsotype.Controls.Add(this.radioIsoEnable);
            this.groupIsotype.Location = new System.Drawing.Point(280, 297);
            this.groupIsotype.Name = "groupIsotype";
            this.groupIsotype.Size = new System.Drawing.Size(103, 100);
            this.groupIsotype.TabIndex = 19;
            this.groupIsotype.TabStop = false;
            this.groupIsotype.Text = "IgG Isotyping";
            this.toolTip1.SetToolTip(this.groupIsotype, "Enable or Disable isotyping with IgG CCS reads");
            // 
            // radioIsoDisable
            // 
            this.radioIsoDisable.AutoSize = true;
            this.radioIsoDisable.Checked = true;
            this.radioIsoDisable.Location = new System.Drawing.Point(23, 65);
            this.radioIsoDisable.Name = "radioIsoDisable";
            this.radioIsoDisable.Size = new System.Drawing.Size(60, 17);
            this.radioIsoDisable.TabIndex = 1;
            this.radioIsoDisable.TabStop = true;
            this.radioIsoDisable.Text = "Disable";
            this.radioIsoDisable.UseVisualStyleBackColor = true;
            this.radioIsoDisable.CheckedChanged += new System.EventHandler(this.radioIsoDisable_CheckedChanged);
            // 
            // radioIsoEnable
            // 
            this.radioIsoEnable.AutoSize = true;
            this.radioIsoEnable.Location = new System.Drawing.Point(23, 30);
            this.radioIsoEnable.Name = "radioIsoEnable";
            this.radioIsoEnable.Size = new System.Drawing.Size(58, 17);
            this.radioIsoEnable.TabIndex = 0;
            this.radioIsoEnable.Text = "Enable";
            this.radioIsoEnable.UseVisualStyleBackColor = true;
            this.radioIsoEnable.CheckedChanged += new System.EventHandler(this.radioIsoEnable_CheckedChanged);
            // 
            // groupInputCCS
            // 
            this.groupInputCCS.Controls.Add(this.textInputCCS);
            this.groupInputCCS.Controls.Add(this.buttonInputCCS);
            this.groupInputCCS.Location = new System.Drawing.Point(25, 81);
            this.groupInputCCS.Name = "groupInputCCS";
            this.groupInputCCS.Size = new System.Drawing.Size(566, 60);
            this.groupInputCCS.TabIndex = 20;
            this.groupInputCCS.TabStop = false;
            this.groupInputCCS.Text = "Input Bulk CCS File";
            this.toolTip1.SetToolTip(this.groupInputCCS, "Select bulk CCS file\r\nMulti-plate for 1st and 2nd Modes\r\nSingle-plate for 3rd Mod" +
        "e\r\nSingle-plate filename should end with \"_P01\", \"_P02\", etc.");
            // 
            // groupPlateMap
            // 
            this.groupPlateMap.Controls.Add(this.textPlateMap);
            this.groupPlateMap.Controls.Add(this.buttonPlateMap);
            this.groupPlateMap.Location = new System.Drawing.Point(25, 156);
            this.groupPlateMap.Name = "groupPlateMap";
            this.groupPlateMap.Size = new System.Drawing.Size(566, 60);
            this.groupPlateMap.TabIndex = 21;
            this.groupPlateMap.TabStop = false;
            this.groupPlateMap.Text = "Input Plate Map File";
            this.toolTip1.SetToolTip(this.groupPlateMap, "Select plate map file\r\nUse Template from Resources below");
            // 
            // buttonOutputFolder
            // 
            this.buttonOutputFolder.Enabled = false;
            this.buttonOutputFolder.Location = new System.Drawing.Point(436, 487);
            this.buttonOutputFolder.Name = "buttonOutputFolder";
            this.buttonOutputFolder.Size = new System.Drawing.Size(128, 23);
            this.buttonOutputFolder.TabIndex = 7;
            this.buttonOutputFolder.Text = "Open Output Folder";
            this.buttonOutputFolder.UseVisualStyleBackColor = true;
            this.buttonOutputFolder.Click += new System.EventHandler(this.buttonOutputFolder_Click);
            // 
            // groupThresholds
            // 
            this.groupThresholds.Controls.Add(this.textMaxCCS);
            this.groupThresholds.Controls.Add(this.textMinCCS);
            this.groupThresholds.Controls.Add(this.labelMax);
            this.groupThresholds.Controls.Add(this.labelMin);
            this.groupThresholds.Location = new System.Drawing.Point(411, 299);
            this.groupThresholds.Name = "groupThresholds";
            this.groupThresholds.Size = new System.Drawing.Size(180, 98);
            this.groupThresholds.TabIndex = 22;
            this.groupThresholds.TabStop = false;
            this.groupThresholds.Text = "CCS for Consensus";
            this.toolTip1.SetToolTip(this.groupThresholds, "Minimal and maximal CCS read numbers \r\nto generate consensus sequence");
            // 
            // textMaxCCS
            // 
            this.textMaxCCS.Location = new System.Drawing.Point(115, 63);
            this.textMaxCCS.Name = "textMaxCCS";
            this.textMaxCCS.Size = new System.Drawing.Size(47, 20);
            this.textMaxCCS.TabIndex = 2;
            this.textMaxCCS.Text = "20";
            this.textMaxCCS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textMinCCS
            // 
            this.textMinCCS.Location = new System.Drawing.Point(115, 29);
            this.textMinCCS.Name = "textMinCCS";
            this.textMinCCS.Size = new System.Drawing.Size(47, 20);
            this.textMinCCS.TabIndex = 2;
            this.textMinCCS.Text = "5";
            this.textMinCCS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelMax
            // 
            this.labelMax.AutoSize = true;
            this.labelMax.Location = new System.Drawing.Point(17, 65);
            this.labelMax.Name = "labelMax";
            this.labelMax.Size = new System.Drawing.Size(92, 13);
            this.labelMax.TabIndex = 1;
            this.labelMax.Text = "Maximal reads no.";
            // 
            // labelMin
            // 
            this.labelMin.AutoSize = true;
            this.labelMin.Location = new System.Drawing.Point(17, 32);
            this.labelMin.Name = "labelMin";
            this.labelMin.Size = new System.Drawing.Size(89, 13);
            this.labelMin.TabIndex = 0;
            this.labelMin.Text = "Minimal reads no.";
            // 
            // toolTip1
            // 
            this.toolTip1.AutoPopDelay = 10000;
            this.toolTip1.InitialDelay = 500;
            this.toolTip1.ReshowDelay = 100;
            // 
            // groupThreads
            // 
            this.groupThreads.Controls.Add(this.comboThreads);
            this.groupThreads.Location = new System.Drawing.Point(472, 13);
            this.groupThreads.Name = "groupThreads";
            this.groupThreads.Size = new System.Drawing.Size(119, 53);
            this.groupThreads.TabIndex = 24;
            this.groupThreads.TabStop = false;
            this.groupThreads.Text = "Threads";
            this.toolTip1.SetToolTip(this.groupThreads, resources.GetString("groupThreads.ToolTip"));
            // 
            // comboThreads
            // 
            this.comboThreads.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboThreads.FormattingEnabled = true;
            this.comboThreads.Location = new System.Drawing.Point(25, 20);
            this.comboThreads.Name = "comboThreads";
            this.comboThreads.Size = new System.Drawing.Size(67, 21);
            this.comboThreads.TabIndex = 1;
            this.toolTip1.SetToolTip(this.comboThreads, resources.GetString("comboThreads.ToolTip"));
            this.comboThreads.SelectedIndexChanged += new System.EventHandler(this.comboThreads_SelectedIndexChanged);
            // 
            // buttonAlignSettings
            // 
            this.buttonAlignSettings.Location = new System.Drawing.Point(447, 19);
            this.buttonAlignSettings.Name = "buttonAlignSettings";
            this.buttonAlignSettings.Size = new System.Drawing.Size(92, 23);
            this.buttonAlignSettings.TabIndex = 5;
            this.buttonAlignSettings.Text = "Settings";
            this.toolTip1.SetToolTip(this.buttonAlignSettings, "Detailed settings for MSA methods");
            this.buttonAlignSettings.UseVisualStyleBackColor = true;
            this.buttonAlignSettings.Click += new System.EventHandler(this.buttonAlignSettings_Click);
            // 
            // groupAlign
            // 
            this.groupAlign.Controls.Add(this.checkExternal);
            this.groupAlign.Controls.Add(this.checkMUSCLE);
            this.groupAlign.Controls.Add(this.buttonAlignSettings);
            this.groupAlign.Controls.Add(this.checkKalign);
            this.groupAlign.Location = new System.Drawing.Point(25, 231);
            this.groupAlign.Name = "groupAlign";
            this.groupAlign.Size = new System.Drawing.Size(566, 53);
            this.groupAlign.TabIndex = 3;
            this.groupAlign.TabStop = false;
            this.groupAlign.Text = "Alignment Method";
            this.toolTip1.SetToolTip(this.groupAlign, "Multiple sequence alignment (MSA) methods\r\nTo generate consensus sequence from se" +
        "lected CCS\r\nreads in each well for each gene");
            // 
            // checkExternal
            // 
            this.checkExternal.AutoSize = true;
            this.checkExternal.Location = new System.Drawing.Point(264, 23);
            this.checkExternal.Name = "checkExternal";
            this.checkExternal.Size = new System.Drawing.Size(64, 17);
            this.checkExternal.TabIndex = 8;
            this.checkExternal.Text = "External";
            this.checkExternal.UseVisualStyleBackColor = true;
            this.checkExternal.CheckedChanged += new System.EventHandler(this.checkExternal_CheckedChanged);
            // 
            // checkMUSCLE
            // 
            this.checkMUSCLE.AutoSize = true;
            this.checkMUSCLE.Checked = true;
            this.checkMUSCLE.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkMUSCLE.Location = new System.Drawing.Point(22, 23);
            this.checkMUSCLE.Name = "checkMUSCLE";
            this.checkMUSCLE.Size = new System.Drawing.Size(70, 17);
            this.checkMUSCLE.TabIndex = 7;
            this.checkMUSCLE.Text = "MUSCLE";
            this.checkMUSCLE.UseVisualStyleBackColor = true;
            this.checkMUSCLE.CheckedChanged += new System.EventHandler(this.checkMUSCLE_CheckedChanged);
            // 
            // checkKalign
            // 
            this.checkKalign.AutoSize = true;
            this.checkKalign.Checked = true;
            this.checkKalign.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkKalign.Location = new System.Drawing.Point(156, 23);
            this.checkKalign.Name = "checkKalign";
            this.checkKalign.Size = new System.Drawing.Size(55, 17);
            this.checkKalign.TabIndex = 2;
            this.checkKalign.Text = "Kalign";
            this.checkKalign.UseVisualStyleBackColor = true;
            this.checkKalign.CheckedChanged += new System.EventHandler(this.checkKalign_CheckedChanged);
            // 
            // FormAbSolute
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1033, 538);
            this.Controls.Add(this.groupAlign);
            this.Controls.Add(this.groupThreads);
            this.Controls.Add(this.groupThresholds);
            this.Controls.Add(this.buttonOutputFolder);
            this.Controls.Add(this.groupPlateMap);
            this.Controls.Add(this.groupInputCCS);
            this.Controls.Add(this.groupIsotype);
            this.Controls.Add(this.groupResources);
            this.Controls.Add(this.groupMode);
            this.Controls.Add(this.txtConsole);
            this.Controls.Add(this.buttonRun);
            this.Controls.Add(this.groupBarcode);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FormAbSolute";
            this.Text = "AbSolute";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBarcode.ResumeLayout(false);
            this.groupBarcode.PerformLayout();
            this.groupMode.ResumeLayout(false);
            this.groupMode.PerformLayout();
            this.groupResources.ResumeLayout(false);
            this.groupIsotype.ResumeLayout(false);
            this.groupIsotype.PerformLayout();
            this.groupInputCCS.ResumeLayout(false);
            this.groupInputCCS.PerformLayout();
            this.groupPlateMap.ResumeLayout(false);
            this.groupPlateMap.PerformLayout();
            this.groupThresholds.ResumeLayout(false);
            this.groupThresholds.PerformLayout();
            this.groupThreads.ResumeLayout(false);
            this.groupAlign.ResumeLayout(false);
            this.groupAlign.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtConsole;
        private System.Windows.Forms.TextBox textInputCCS;
        private System.Windows.Forms.Button buttonInputCCS;
        private System.Windows.Forms.GroupBox groupBarcode;
        private System.Windows.Forms.RadioButton radioDefaultSettings;
        private System.Windows.Forms.Button buttonRun;
        private System.Windows.Forms.Button buttonPlateMap;
        private System.Windows.Forms.TextBox textPlateMap;
        private System.Windows.Forms.Button buttonReviewDefault;
        private System.Windows.Forms.GroupBox groupMode;
        private System.Windows.Forms.RadioButton radioDeA;
        private System.Windows.Forms.RadioButton radioDemultiPlate;
        private System.Windows.Forms.RadioButton radioDeDeA;
        private System.Windows.Forms.GroupBox groupResources;
        private System.Windows.Forms.GroupBox groupIsotype;
        private System.Windows.Forms.RadioButton radioIsoDisable;
        private System.Windows.Forms.RadioButton radioIsoEnable;
        private System.Windows.Forms.GroupBox groupInputCCS;
        private System.Windows.Forms.GroupBox groupPlateMap;
        private System.Windows.Forms.Button buttonOutputFolder;
        private System.Windows.Forms.Label labelSpecies;
        private System.Windows.Forms.ComboBox comboSpecies;
        private System.Windows.Forms.GroupBox groupThresholds;
        private System.Windows.Forms.TextBox textMaxCCS;
        private System.Windows.Forms.TextBox textMinCCS;
        private System.Windows.Forms.Label labelMax;
        private System.Windows.Forms.Label labelMin;
        private System.Windows.Forms.RadioButton radioUserDefined;
        private System.Windows.Forms.Button buttonUserDefinedSettings;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ComboBox comboThreads;
        private System.Windows.Forms.GroupBox groupThreads;
        private System.Windows.Forms.Button buttonAlignSettings;
        private System.Windows.Forms.CheckBox checkKalign;
        private System.Windows.Forms.CheckBox checkMUSCLE;
        private System.Windows.Forms.GroupBox groupAlign;
        private System.Windows.Forms.Button buttonMapTemplate;
        private System.Windows.Forms.Button buttonResetMain;
        private System.Windows.Forms.CheckBox checkExternal;
    }
}


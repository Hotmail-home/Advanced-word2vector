namespace TextAnalysisSystem
{
    partial class MainForm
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
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPageHome = new System.Windows.Forms.TabPage();
            this.groupBoxCorpus = new System.Windows.Forms.GroupBox();
            this.buttonLoadCorpus = new System.Windows.Forms.Button();
            this.labelCorpusStats = new System.Windows.Forms.Label();
            this.groupBoxTraining = new System.Windows.Forms.GroupBox();
            this.buttonTrainModel = new System.Windows.Forms.Button();
            this.progressBarTraining = new System.Windows.Forms.ProgressBar();
            this.labelVectorSize = new System.Windows.Forms.Label();
            this.comboBoxVectorSize = new System.Windows.Forms.ComboBox();
            this.labelWindowSize = new System.Windows.Forms.Label();
            this.comboBoxWindowSize = new System.Windows.Forms.ComboBox();
            this.labelModelType = new System.Windows.Forms.Label();
            this.comboBoxModelType = new System.Windows.Forms.ComboBox();
            this.labelLearningRate = new System.Windows.Forms.Label();
            this.textBoxLearningRate = new System.Windows.Forms.TextBox();
            this.labelIterations = new System.Windows.Forms.Label();
            this.textBoxIterations = new System.Windows.Forms.TextBox();
            this.groupBoxOptions = new System.Windows.Forms.GroupBox();
            this.checkBoxMultilingual = new System.Windows.Forms.CheckBox();
            this.checkBoxDiacritics = new System.Windows.Forms.CheckBox();
            this.checkBoxNumbers = new System.Windows.Forms.CheckBox();
            this.checkBoxSymbols = new System.Windows.Forms.CheckBox();
            this.checkBoxEmojis = new System.Windows.Forms.CheckBox();
            this.checkBoxConvertNumbers = new System.Windows.Forms.CheckBox();
            this.groupBoxActions = new System.Windows.Forms.GroupBox();
            this.buttonWordSimilarity = new System.Windows.Forms.Button();
            this.buttonWordAnalogy = new System.Windows.Forms.Button();
            this.buttonAdvancedAnalysis = new System.Windows.Forms.Button();
            this.buttonTestMultilingual = new System.Windows.Forms.Button();
            this.buttonSaveVectors = new System.Windows.Forms.Button();
            this.buttonLoadVectors = new System.Windows.Forms.Button();
            this.tabPageSimilarity = new System.Windows.Forms.TabPage();
            this.groupBoxSimilaritySearch = new System.Windows.Forms.GroupBox();
            this.buttonFindSimilar = new System.Windows.Forms.Button();
            this.textBoxSimilarityWord = new System.Windows.Forms.TextBox();
            this.labelSimilarityWord = new System.Windows.Forms.Label();
            this.numericUpDownResults = new System.Windows.Forms.NumericUpDown();
            this.labelResultsCount = new System.Windows.Forms.Label();
            this.groupBoxSimilarityResults = new System.Windows.Forms.GroupBox();
            this.dataGridViewSimilarity = new System.Windows.Forms.DataGridView();
            this.labelSimilarityStatus = new System.Windows.Forms.Label();
            this.tabPageAnalogy = new System.Windows.Forms.TabPage();
            this.groupBoxAnalogyInput = new System.Windows.Forms.GroupBox();
            this.buttonCalculateAnalogy = new System.Windows.Forms.Button();
            this.textBoxAnalogy1 = new System.Windows.Forms.TextBox();
            this.textBoxAnalogy2 = new System.Windows.Forms.TextBox();
            this.textBoxAnalogy3 = new System.Windows.Forms.TextBox();
            this.labelAnalogy1 = new System.Windows.Forms.Label();
            this.labelAnalogy2 = new System.Windows.Forms.Label();
            this.labelAnalogy3 = new System.Windows.Forms.Label();
            this.groupBoxAnalogyResults = new System.Windows.Forms.GroupBox();
            this.dataGridViewAnalogy = new System.Windows.Forms.DataGridView();
            this.labelAnalogyStatus = new System.Windows.Forms.Label();
            this.tabPageAdvanced = new System.Windows.Forms.TabPage();
            this.groupBoxNumbers = new System.Windows.Forms.GroupBox();
            this.labelNumbersAnalysis = new System.Windows.Forms.Label();
            this.labelNumbersList = new System.Windows.Forms.Label();
            this.buttonConvertNumbers = new System.Windows.Forms.Button();
            this.groupBoxSymbols = new System.Windows.Forms.GroupBox();
            this.labelSymbolsAnalysis = new System.Windows.Forms.Label();
            this.labelSymbolsList = new System.Windows.Forms.Label();
            this.buttonCleanSymbols = new System.Windows.Forms.Button();
            this.groupBoxDiacritics = new System.Windows.Forms.GroupBox();
            this.labelWithDiacritics = new System.Windows.Forms.Label();
            this.labelWithoutDiacritics = new System.Windows.Forms.Label();
            this.labelDiacriticsInfo = new System.Windows.Forms.Label();
            this.groupBoxMixed = new System.Windows.Forms.GroupBox();
            this.panelMixedContent = new System.Windows.Forms.Panel();
            this.labelMixedAnalysis = new System.Windows.Forms.Label();
            this.tabPageTesting = new System.Windows.Forms.TabPage();
            this.groupBoxTesting = new System.Windows.Forms.GroupBox();
            this.buttonRunTests = new System.Windows.Forms.Button();
            this.richTextBoxTestResults = new System.Windows.Forms.RichTextBox();
            this.tabPageCorpus = new System.Windows.Forms.TabPage();
            this.richTextBoxCorpus = new System.Windows.Forms.RichTextBox();
            this.tabPageLog = new System.Windows.Forms.TabPage();
            this.buttonClearLog = new System.Windows.Forms.Button();
            this.richTextBoxLog = new System.Windows.Forms.RichTextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadCorpusToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveVectorsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadVectorsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.wordSimilarityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.wordAnalogyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.advancedAnalysisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.multilingualTestingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.labelStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tableLayoutPanelMain = new System.Windows.Forms.TableLayoutPanel();
            this.groupBoxCorpusLayout = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownResults)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSimilarity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAnalogy)).BeginInit();
            this.tabControlMain.SuspendLayout();
            this.tabPageHome.SuspendLayout();
            this.groupBoxCorpus.SuspendLayout();
            this.groupBoxTraining.SuspendLayout();
            this.groupBoxOptions.SuspendLayout();
            this.groupBoxActions.SuspendLayout();
            this.tabPageSimilarity.SuspendLayout();
            this.groupBoxSimilaritySearch.SuspendLayout();
            this.groupBoxSimilarityResults.SuspendLayout();
            this.tabPageAnalogy.SuspendLayout();
            this.groupBoxAnalogyInput.SuspendLayout();
            this.groupBoxAnalogyResults.SuspendLayout();
            this.tabPageAdvanced.SuspendLayout();
            this.groupBoxNumbers.SuspendLayout();
            this.groupBoxSymbols.SuspendLayout();
            this.groupBoxDiacritics.SuspendLayout();
            this.groupBoxMixed.SuspendLayout();
            this.panelMixedContent.SuspendLayout();
            this.tabPageTesting.SuspendLayout();
            this.groupBoxTesting.SuspendLayout();
            this.tabPageCorpus.SuspendLayout();
            this.tabPageLog.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.tableLayoutPanelMain.SuspendLayout();
            this.groupBoxCorpusLayout.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanelMain
            // 
            this.tableLayoutPanelMain.ColumnCount = 1;
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMain.Controls.Add(this.menuStrip1, 0, 0);
            this.tableLayoutPanelMain.Controls.Add(this.tabControlMain, 0, 1);
            this.tableLayoutPanelMain.Controls.Add(this.statusStrip1, 0, 2);
            this.tableLayoutPanelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelMain.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            this.tableLayoutPanelMain.RowCount = 3;
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanelMain.Size = new System.Drawing.Size(1200, 800);
            this.tableLayoutPanelMain.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1200, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loadCorpusToolStripMenuItem,
            this.saveVectorsToolStripMenuItem,
            this.loadVectorsToolStripMenuItem,
            this.toolStripSeparator1,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // loadCorpusToolStripMenuItem
            // 
            this.loadCorpusToolStripMenuItem.Name = "loadCorpusToolStripMenuItem";
            this.loadCorpusToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.loadCorpusToolStripMenuItem.Text = "Load Corpus";
            this.loadCorpusToolStripMenuItem.Click += new System.EventHandler(this.ButtonLoadCorpus_Click);
            // 
            // saveVectorsToolStripMenuItem
            // 
            this.saveVectorsToolStripMenuItem.Name = "saveVectorsToolStripMenuItem";
            this.saveVectorsToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.saveVectorsToolStripMenuItem.Text = "Save Vectors";
            this.saveVectorsToolStripMenuItem.Click += new System.EventHandler(this.ButtonSaveVectors_Click);
            // 
            // loadVectorsToolStripMenuItem
            // 
            this.loadVectorsToolStripMenuItem.Name = "loadVectorsToolStripMenuItem";
            this.loadVectorsToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.loadVectorsToolStripMenuItem.Text = "Load Vectors";
            this.loadVectorsToolStripMenuItem.Click += new System.EventHandler(this.ButtonLoadVectors_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(157, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(160, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.ButtonExit_Click);
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.wordSimilarityToolStripMenuItem,
            this.wordAnalogyToolStripMenuItem,
            this.advancedAnalysisToolStripMenuItem,
            this.multilingualTestingToolStripMenuItem});
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.toolsToolStripMenuItem.Text = "Tools";
            // 
            // wordSimilarityToolStripMenuItem
            // 
            this.wordSimilarityToolStripMenuItem.Name = "wordSimilarityToolStripMenuItem";
            this.wordSimilarityToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.wordSimilarityToolStripMenuItem.Text = "Word Similarity";
            this.wordSimilarityToolStripMenuItem.Click += new System.EventHandler(this.ButtonWordSimilarity_Click);
            // 
            // wordAnalogyToolStripMenuItem
            // 
            this.wordAnalogyToolStripMenuItem.Name = "wordAnalogyToolStripMenuItem";
            this.wordAnalogyToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.wordAnalogyToolStripMenuItem.Text = "Word Analogy";
            this.wordAnalogyToolStripMenuItem.Click += new System.EventHandler(this.ButtonWordAnalogy_Click);
            // 
            // advancedAnalysisToolStripMenuItem
            // 
            this.advancedAnalysisToolStripMenuItem.Name = "advancedAnalysisToolStripMenuItem";
            this.advancedAnalysisToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.advancedAnalysisToolStripMenuItem.Text = "Advanced Analysis";
            this.advancedAnalysisToolStripMenuItem.Click += new System.EventHandler(this.ButtonAdvancedAnalysis_Click);
            // 
            // multilingualTestingToolStripMenuItem
            // 
            this.multilingualTestingToolStripMenuItem.Name = "multilingualTestingToolStripMenuItem";
            this.multilingualTestingToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.multilingualTestingToolStripMenuItem.Text = "Multilingual Testing";
            this.multilingualTestingToolStripMenuItem.Click += new System.EventHandler(this.ButtonTestMultilingual_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(107, 22);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.ButtonAbout_Click);
            // 
            // tabControlMain
            // 
            this.tabControlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControlMain.Controls.Add(this.tabPageHome);
            this.tabControlMain.Controls.Add(this.tabPageSimilarity);
            this.tabControlMain.Controls.Add(this.tabPageAnalogy);
            this.tabControlMain.Controls.Add(this.tabPageAdvanced);
            this.tabControlMain.Controls.Add(this.tabPageTesting);
            this.tabControlMain.Controls.Add(this.tabPageCorpus);
            this.tabControlMain.Controls.Add(this.tabPageLog);
            this.tabControlMain.Location = new System.Drawing.Point(3, 27);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1194, 747);
            this.tabControlMain.TabIndex = 1;
            // 
            // tabPageHome
            // 
            this.tabPageHome.Controls.Add(this.groupBoxCorpus);
            this.tabPageHome.Controls.Add(this.groupBoxTraining);
            this.tabPageHome.Controls.Add(this.groupBoxOptions);
            this.tabPageHome.Controls.Add(this.groupBoxActions);
            this.tabPageHome.Location = new System.Drawing.Point(4, 22);
            this.tabPageHome.Name = "tabPageHome";
            this.tabPageHome.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageHome.Size = new System.Drawing.Size(1186, 721);
            this.tabPageHome.TabIndex = 0;
            this.tabPageHome.Text = "Home";
            this.tabPageHome.UseVisualStyleBackColor = true;
            // 
            // groupBoxCorpus
            // 
            this.groupBoxCorpus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxCorpus.Controls.Add(this.groupBoxCorpusLayout);
            this.groupBoxCorpus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxCorpus.Location = new System.Drawing.Point(13, 13);
            this.groupBoxCorpus.Name = "groupBoxCorpus";
            this.groupBoxCorpus.Size = new System.Drawing.Size(1160, 120);
            this.groupBoxCorpus.TabIndex = 0;
            this.groupBoxCorpus.TabStop = false;
            this.groupBoxCorpus.Text = "📁 Corpus Management";
            // 
            // groupBoxCorpusLayout
            // 
            this.groupBoxCorpusLayout.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxCorpusLayout.ColumnCount = 2;
            this.groupBoxCorpusLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.groupBoxCorpusLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.groupBoxCorpusLayout.Controls.Add(this.buttonLoadCorpus, 0, 0);
            this.groupBoxCorpusLayout.Controls.Add(this.labelCorpusStats, 1, 0);
            this.groupBoxCorpusLayout.Location = new System.Drawing.Point(10, 20);
            this.groupBoxCorpusLayout.Name = "groupBoxCorpusLayout";
            this.groupBoxCorpusLayout.RowCount = 1;
            this.groupBoxCorpusLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.groupBoxCorpusLayout.Size = new System.Drawing.Size(1140, 85);
            this.groupBoxCorpusLayout.TabIndex = 0;
            // 
            // buttonLoadCorpus
            // 
            this.buttonLoadCorpus.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonLoadCorpus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.buttonLoadCorpus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonLoadCorpus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonLoadCorpus.ForeColor = System.Drawing.Color.White;
            this.buttonLoadCorpus.Location = new System.Drawing.Point(3, 3);
            this.buttonLoadCorpus.Name = "buttonLoadCorpus";
            this.buttonLoadCorpus.Size = new System.Drawing.Size(564, 79);
            this.buttonLoadCorpus.TabIndex = 0;
            this.buttonLoadCorpus.Text = "📂 Load Corpus File";
            this.buttonLoadCorpus.UseVisualStyleBackColor = false;
            this.buttonLoadCorpus.Click += new System.EventHandler(this.ButtonLoadCorpus_Click);
            // 
            // labelCorpusStats
            // 
            this.labelCorpusStats.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelCorpusStats.BackColor = System.Drawing.Color.LightYellow;
            this.labelCorpusStats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelCorpusStats.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelCorpusStats.Location = new System.Drawing.Point(573, 3);
            this.labelCorpusStats.Name = "labelCorpusStats";
            this.labelCorpusStats.Size = new System.Drawing.Size(564, 79);
            this.labelCorpusStats.TabIndex = 1;
            this.labelCorpusStats.Text = "No corpus loaded";
            // 
            // groupBoxTraining
            // 
            this.groupBoxTraining.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxTraining.Controls.Add(this.buttonTrainModel);
            this.groupBoxTraining.Controls.Add(this.progressBarTraining);
            this.groupBoxTraining.Controls.Add(this.labelVectorSize);
            this.groupBoxTraining.Controls.Add(this.comboBoxVectorSize);
            this.groupBoxTraining.Controls.Add(this.labelWindowSize);
            this.groupBoxTraining.Controls.Add(this.comboBoxWindowSize);
            this.groupBoxTraining.Controls.Add(this.labelModelType);
            this.groupBoxTraining.Controls.Add(this.comboBoxModelType);
            this.groupBoxTraining.Controls.Add(this.labelLearningRate);
            this.groupBoxTraining.Controls.Add(this.textBoxLearningRate);
            this.groupBoxTraining.Controls.Add(this.labelIterations);
            this.groupBoxTraining.Controls.Add(this.textBoxIterations);
            this.groupBoxTraining.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxTraining.Location = new System.Drawing.Point(13, 139);
            this.groupBoxTraining.Name = "groupBoxTraining";
            this.groupBoxTraining.Size = new System.Drawing.Size(1160, 150);
            this.groupBoxTraining.TabIndex = 1;
            this.groupBoxTraining.TabStop = false;
            this.groupBoxTraining.Text = "🧠 Model Training Configuration";
            // 
            // buttonTrainModel
            // 
            this.buttonTrainModel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonTrainModel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(0)))));
            this.buttonTrainModel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTrainModel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonTrainModel.ForeColor = System.Drawing.Color.White;
            this.buttonTrainModel.Location = new System.Drawing.Point(950, 20);
            this.buttonTrainModel.Name = "buttonTrainModel";
            this.buttonTrainModel.Size = new System.Drawing.Size(200, 50);
            this.buttonTrainModel.TabIndex = 10;
            this.buttonTrainModel.Text = "🚀 Train Model";
            this.buttonTrainModel.UseVisualStyleBackColor = false;
            this.buttonTrainModel.Click += new System.EventHandler(this.ButtonTrainModel_Click);
            // 
            // progressBarTraining
            // 
            this.progressBarTraining.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBarTraining.Location = new System.Drawing.Point(20, 110);
            this.progressBarTraining.Name = "progressBarTraining";
            this.progressBarTraining.Size = new System.Drawing.Size(1130, 25);
            this.progressBarTraining.TabIndex = 9;
            this.progressBarTraining.Visible = false;
            // 
            // labelVectorSize
            // 
            this.labelVectorSize.AutoSize = true;
            this.labelVectorSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelVectorSize.Location = new System.Drawing.Point(20, 30);
            this.labelVectorSize.Name = "labelVectorSize";
            this.labelVectorSize.Size = new System.Drawing.Size(65, 15);
            this.labelVectorSize.TabIndex = 0;
            this.labelVectorSize.Text = "Vector Size:";
            // 
            // comboBoxVectorSize
            // 
            this.comboBoxVectorSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxVectorSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.comboBoxVectorSize.FormattingEnabled = true;
            this.comboBoxVectorSize.Items.AddRange(new object[] {
            "50",
            "100",
            "200",
            "300"});
            this.comboBoxVectorSize.Location = new System.Drawing.Point(90, 27);
            this.comboBoxVectorSize.Name = "comboBoxVectorSize";
            this.comboBoxVectorSize.Size = new System.Drawing.Size(80, 23);
            this.comboBoxVectorSize.TabIndex = 1;
            // 
            // labelWindowSize
            // 
            this.labelWindowSize.AutoSize = true;
            this.labelWindowSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelWindowSize.Location = new System.Drawing.Point(180, 30);
            this.labelWindowSize.Name = "labelWindowSize";
            this.labelWindowSize.Size = new System.Drawing.Size(74, 15);
            this.labelWindowSize.TabIndex = 2;
            this.labelWindowSize.Text = "Window Size:";
            // 
            // comboBoxWindowSize
            // 
            this.comboBoxWindowSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxWindowSize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.comboBoxWindowSize.FormattingEnabled = true;
            this.comboBoxWindowSize.Items.AddRange(new object[] {
            "3",
            "5",
            "7",
            "10"});
            this.comboBoxWindowSize.Location = new System.Drawing.Point(260, 27);
            this.comboBoxWindowSize.Name = "comboBoxWindowSize";
            this.comboBoxWindowSize.Size = new System.Drawing.Size(80, 23);
            this.comboBoxWindowSize.TabIndex = 3;
            // 
            // labelModelType
            // 
            this.labelModelType.AutoSize = true;
            this.labelModelType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelModelType.Location = new System.Drawing.Point(350, 30);
            this.labelModelType.Name = "labelModelType";
            this.labelModelType.Size = new System.Drawing.Size(70, 15);
            this.labelModelType.TabIndex = 4;
            this.labelModelType.Text = "Model Type:";
            // 
            // comboBoxModelType
            // 
            this.comboBoxModelType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxModelType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.comboBoxModelType.FormattingEnabled = true;
            this.comboBoxModelType.Items.AddRange(new object[] {
            "CBOW",
            "Skip-Gram"});
            this.comboBoxModelType.Location = new System.Drawing.Point(425, 27);
            this.comboBoxModelType.Name = "comboBoxModelType";
            this.comboBoxModelType.Size = new System.Drawing.Size(100, 23);
            this.comboBoxModelType.TabIndex = 5;
            // 
            // labelLearningRate
            // 
            this.labelLearningRate.AutoSize = true;
            this.labelLearningRate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelLearningRate.Location = new System.Drawing.Point(20, 65);
            this.labelLearningRate.Name = "labelLearningRate";
            this.labelLearningRate.Size = new System.Drawing.Size(82, 15);
            this.labelLearningRate.TabIndex = 6;
            this.labelLearningRate.Text = "Learning Rate:";
            // 
            // textBoxLearningRate
            // 
            this.textBoxLearningRate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxLearningRate.Location = new System.Drawing.Point(108, 62);
            this.textBoxLearningRate.Name = "textBoxLearningRate";
            this.textBoxLearningRate.Size = new System.Drawing.Size(60, 23);
            this.textBoxLearningRate.TabIndex = 7;
            this.textBoxLearningRate.Text = "0.05";
            // 
            // labelIterations
            // 
            this.labelIterations.AutoSize = true;
            this.labelIterations.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelIterations.Location = new System.Drawing.Point(180, 65);
            this.labelIterations.Name = "labelIterations";
            this.labelIterations.Size = new System.Drawing.Size(56, 15);
            this.labelIterations.TabIndex = 8;
            this.labelIterations.Text = "Iterations:";
            // 
            // textBoxIterations
            // 
            this.textBoxIterations.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxIterations.Location = new System.Drawing.Point(242, 62);
            this.textBoxIterations.Name = "textBoxIterations";
            this.textBoxIterations.Size = new System.Drawing.Size(60, 23);
            this.textBoxIterations.TabIndex = 9;
            this.textBoxIterations.Text = "10";
            // 
            // groupBoxOptions
            // 
            this.groupBoxOptions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxOptions.Controls.Add(this.checkBoxMultilingual);
            this.groupBoxOptions.Controls.Add(this.checkBoxDiacritics);
            this.groupBoxOptions.Controls.Add(this.checkBoxNumbers);
            this.groupBoxOptions.Controls.Add(this.checkBoxSymbols);
            this.groupBoxOptions.Controls.Add(this.checkBoxEmojis);
            this.groupBoxOptions.Controls.Add(this.checkBoxConvertNumbers);
            this.groupBoxOptions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxOptions.Location = new System.Drawing.Point(13, 295);
            this.groupBoxOptions.Name = "groupBoxOptions";
            this.groupBoxOptions.Size = new System.Drawing.Size(570, 140);
            this.groupBoxOptions.TabIndex = 2;
            this.groupBoxOptions.TabStop = false;
            this.groupBoxOptions.Text = "⚙️ Processing Options";
            // 
            // checkBoxMultilingual
            // 
            this.checkBoxMultilingual.AutoSize = true;
            this.checkBoxMultilingual.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.checkBoxMultilingual.Location = new System.Drawing.Point(20, 30);
            this.checkBoxMultilingual.Name = "checkBoxMultilingual";
            this.checkBoxMultilingual.Size = new System.Drawing.Size(150, 19);
            this.checkBoxMultilingual.TabIndex = 0;
            this.checkBoxMultilingual.Text = "Enable Multilingual";
            this.checkBoxMultilingual.UseVisualStyleBackColor = true;
            this.checkBoxMultilingual.CheckedChanged += new System.EventHandler(this.CheckBoxMultilingual_CheckedChanged);
            // 
            // checkBoxDiacritics
            // 
            this.checkBoxDiacritics.AutoSize = true;
            this.checkBoxDiacritics.Enabled = false;
            this.checkBoxDiacritics.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.checkBoxDiacritics.Location = new System.Drawing.Point(20, 55);
            this.checkBoxDiacritics.Name = "checkBoxDiacritics";
            this.checkBoxDiacritics.Size = new System.Drawing.Size(140, 19);
            this.checkBoxDiacritics.TabIndex = 1;
            this.checkBoxDiacritics.Text = "Preserve Diacritics";
            this.checkBoxDiacritics.UseVisualStyleBackColor = true;
            // 
            // checkBoxNumbers
            // 
            this.checkBoxNumbers.AutoSize = true;
            this.checkBoxNumbers.Checked = true;
            this.checkBoxNumbers.Enabled = false;
            this.checkBoxNumbers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.checkBoxNumbers.Location = new System.Drawing.Point(20, 80);
            this.checkBoxNumbers.Name = "checkBoxNumbers";
            this.checkBoxNumbers.Size = new System.Drawing.Size(120, 19);
            this.checkBoxNumbers.TabIndex = 2;
            this.checkBoxNumbers.Text = "Preserve Numbers";
            this.checkBoxNumbers.UseVisualStyleBackColor = true;
            // 
            // checkBoxSymbols
            // 
            this.checkBoxSymbols.AutoSize = true;
            this.checkBoxSymbols.Enabled = false;
            this.checkBoxSymbols.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.checkBoxSymbols.Location = new System.Drawing.Point(200, 30);
            this.checkBoxSymbols.Name = "checkBoxSymbols";
            this.checkBoxSymbols.Size = new System.Drawing.Size(120, 19);
            this.checkBoxSymbols.TabIndex = 3;
            this.checkBoxSymbols.Text = "Preserve Symbols";
            this.checkBoxSymbols.UseVisualStyleBackColor = true;
            // 
            // checkBoxEmojis
            // 
            this.checkBoxEmojis.AutoSize = true;
            this.checkBoxEmojis.Enabled = false;
            this.checkBoxEmojis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.checkBoxEmojis.Location = new System.Drawing.Point(200, 55);
            this.checkBoxEmojis.Name = "checkBoxEmojis";
            this.checkBoxEmojis.Size = new System.Drawing.Size(120, 19);
            this.checkBoxEmojis.TabIndex = 4;
            this.checkBoxEmojis.Text = "Preserve Emojis";
            this.checkBoxEmojis.UseVisualStyleBackColor = true;
            // 
            // checkBoxConvertNumbers
            // 
            this.checkBoxConvertNumbers.AutoSize = true;
            this.checkBoxConvertNumbers.Enabled = false;
            this.checkBoxConvertNumbers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.checkBoxConvertNumbers.Location = new System.Drawing.Point(200, 80);
            this.checkBoxConvertNumbers.Name = "checkBoxConvertNumbers";
            this.checkBoxConvertNumbers.Size = new System.Drawing.Size(140, 19);
            this.checkBoxConvertNumbers.TabIndex = 5;
            this.checkBoxConvertNumbers.Text = "Convert Arabic Numbers";
            this.checkBoxConvertNumbers.UseVisualStyleBackColor = true;
            // 
            // groupBoxActions
            // 
            this.groupBoxActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxActions.Controls.Add(this.buttonWordSimilarity);
            this.groupBoxActions.Controls.Add(this.buttonWordAnalogy);
            this.groupBoxActions.Controls.Add(this.buttonAdvancedAnalysis);
            this.groupBoxActions.Controls.Add(this.buttonTestMultilingual);
            this.groupBoxActions.Controls.Add(this.buttonSaveVectors);
            this.groupBoxActions.Controls.Add(this.buttonLoadVectors);
            this.groupBoxActions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxActions.Location = new System.Drawing.Point(600, 295);
            this.groupBoxActions.Name = "groupBoxActions";
            this.groupBoxActions.Size = new System.Drawing.Size(570, 140);
            this.groupBoxActions.TabIndex = 3;
            this.groupBoxActions.TabStop = false;
            this.groupBoxActions.Text = "🛠️ Analysis Tools";
            // 
            // buttonWordSimilarity
            // 
            this.buttonWordSimilarity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.buttonWordSimilarity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonWordSimilarity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonWordSimilarity.ForeColor = System.Drawing.Color.White;
            this.buttonWordSimilarity.Location = new System.Drawing.Point(20, 30);
            this.buttonWordSimilarity.Name = "buttonWordSimilarity";
            this.buttonWordSimilarity.Size = new System.Drawing.Size(160, 35);
            this.buttonWordSimilarity.TabIndex = 0;
            this.buttonWordSimilarity.Text = "🔍 Word Similarity";
            this.buttonWordSimilarity.UseVisualStyleBackColor = false;
            this.buttonWordSimilarity.Click += new System.EventHandler(this.ButtonWordSimilarity_Click);
            // 
            // buttonWordAnalogy
            // 
            this.buttonWordAnalogy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.buttonWordAnalogy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonWordAnalogy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonWordAnalogy.ForeColor = System.Drawing.Color.White;
            this.buttonWordAnalogy.Location = new System.Drawing.Point(200, 30);
            this.buttonWordAnalogy.Name = "buttonWordAnalogy";
            this.buttonWordAnalogy.Size = new System.Drawing.Size(160, 35);
            this.buttonWordAnalogy.TabIndex = 1;
            this.buttonWordAnalogy.Text = "🧮 Word Analogy";
            this.buttonWordAnalogy.UseVisualStyleBackColor = false;
            this.buttonWordAnalogy.Click += new System.EventHandler(this.ButtonWordAnalogy_Click);
            // 
            // buttonAdvancedAnalysis
            // 
            this.buttonAdvancedAnalysis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.buttonAdvancedAnalysis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonAdvancedAnalysis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonAdvancedAnalysis.ForeColor = System.Drawing.Color.White;
            this.buttonAdvancedAnalysis.Location = new System.Drawing.Point(380, 30);
            this.buttonAdvancedAnalysis.Name = "buttonAdvancedAnalysis";
            this.buttonAdvancedAnalysis.Size = new System.Drawing.Size(160, 35);
            this.buttonAdvancedAnalysis.TabIndex = 2;
            this.buttonAdvancedAnalysis.Text = "📊 Advanced Analysis";
            this.buttonAdvancedAnalysis.UseVisualStyleBackColor = false;
            this.buttonAdvancedAnalysis.Click += new System.EventHandler(this.ButtonAdvancedAnalysis_Click);
            // 
            // buttonTestMultilingual
            // 
            this.buttonTestMultilingual.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.buttonTestMultilingual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTestMultilingual.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonTestMultilingual.ForeColor = System.Drawing.Color.White;
            this.buttonTestMultilingual.Location = new System.Drawing.Point(20, 80);
            this.buttonTestMultilingual.Name = "buttonTestMultilingual";
            this.buttonTestMultilingual.Size = new System.Drawing.Size(160, 35);
            this.buttonTestMultilingual.TabIndex = 3;
            this.buttonTestMultilingual.Text = "🌍 Multilingual Test";
            this.buttonTestMultilingual.UseVisualStyleBackColor = false;
            this.buttonTestMultilingual.Click += new System.EventHandler(this.ButtonTestMultilingual_Click);
            // 
            // buttonSaveVectors
            // 
            this.buttonSaveVectors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.buttonSaveVectors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSaveVectors.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonSaveVectors.ForeColor = System.Drawing.Color.White;
            this.buttonSaveVectors.Location = new System.Drawing.Point(200, 80);
            this.buttonSaveVectors.Name = "buttonSaveVectors";
            this.buttonSaveVectors.Size = new System.Drawing.Size(160, 35);
            this.buttonSaveVectors.TabIndex = 4;
            this.buttonSaveVectors.Text = "💾 Save Vectors";
            this.buttonSaveVectors.UseVisualStyleBackColor = false;
            this.buttonSaveVectors.Click += new System.EventHandler(this.ButtonSaveVectors_Click);
            // 
            // buttonLoadVectors
            // 
            this.buttonLoadVectors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.buttonLoadVectors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonLoadVectors.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonLoadVectors.ForeColor = System.Drawing.Color.White;
            this.buttonLoadVectors.Location = new System.Drawing.Point(380, 80);
            this.buttonLoadVectors.Name = "buttonLoadVectors";
            this.buttonLoadVectors.Size = new System.Drawing.Size(160, 35);
            this.buttonLoadVectors.TabIndex = 5;
            this.buttonLoadVectors.Text = "📁 Load Vectors";
            this.buttonLoadVectors.UseVisualStyleBackColor = false;
            this.buttonLoadVectors.Click += new System.EventHandler(this.ButtonLoadVectors_Click);
            // 
            // tabPageSimilarity
            // 
            this.tabPageSimilarity.Controls.Add(this.groupBoxSimilaritySearch);
            this.tabPageSimilarity.Controls.Add(this.groupBoxSimilarityResults);
            this.tabPageSimilarity.Location = new System.Drawing.Point(4, 22);
            this.tabPageSimilarity.Name = "tabPageSimilarity";
            this.tabPageSimilarity.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageSimilarity.Size = new System.Drawing.Size(1186, 721);
            this.tabPageSimilarity.TabIndex = 1;
            this.tabPageSimilarity.Text = "Word Similarity";
            this.tabPageSimilarity.UseVisualStyleBackColor = true;
            // 
            // groupBoxSimilaritySearch
            // 
            this.groupBoxSimilaritySearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxSimilaritySearch.Controls.Add(this.buttonFindSimilar);
            this.groupBoxSimilaritySearch.Controls.Add(this.textBoxSimilarityWord);
            this.groupBoxSimilaritySearch.Controls.Add(this.labelSimilarityWord);
            this.groupBoxSimilaritySearch.Controls.Add(this.numericUpDownResults);
            this.groupBoxSimilaritySearch.Controls.Add(this.labelResultsCount);
            this.groupBoxSimilaritySearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxSimilaritySearch.Location = new System.Drawing.Point(13, 13);
            this.groupBoxSimilaritySearch.Name = "groupBoxSimilaritySearch";
            this.groupBoxSimilaritySearch.Size = new System.Drawing.Size(1160, 120);
            this.groupBoxSimilaritySearch.TabIndex = 0;
            this.groupBoxSimilaritySearch.TabStop = false;
            this.groupBoxSimilaritySearch.Text = "🔍 Search Similar Words";
            // 
            // buttonFindSimilar
            // 
            this.buttonFindSimilar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonFindSimilar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.buttonFindSimilar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonFindSimilar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonFindSimilar.ForeColor = System.Drawing.Color.White;
            this.buttonFindSimilar.Location = new System.Drawing.Point(950, 40);
            this.buttonFindSimilar.Name = "buttonFindSimilar";
            this.buttonFindSimilar.Size = new System.Drawing.Size(180, 45);
            this.buttonFindSimilar.TabIndex = 4;
            this.buttonFindSimilar.Text = "🔍 Find Similar";
            this.buttonFindSimilar.UseVisualStyleBackColor = false;
            this.buttonFindSimilar.Click += new System.EventHandler(this.ButtonFindSimilar_Click);
            // 
            // textBoxSimilarityWord
            // 
            this.textBoxSimilarityWord.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxSimilarityWord.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxSimilarityWord.Location = new System.Drawing.Point(150, 40);
            this.textBoxSimilarityWord.Name = "textBoxSimilarityWord";
            this.textBoxSimilarityWord.Size = new System.Drawing.Size(400, 30);
            this.textBoxSimilarityWord.TabIndex = 1;
            // 
            // labelSimilarityWord
            // 
            this.labelSimilarityWord.AutoSize = true;
            this.labelSimilarityWord.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelSimilarityWord.Location = new System.Drawing.Point(20, 45);
            this.labelSimilarityWord.Name = "labelSimilarityWord";
            this.labelSimilarityWord.Size = new System.Drawing.Size(124, 21);
            this.labelSimilarityWord.TabIndex = 0;
            this.labelSimilarityWord.Text = "Enter word:";
            // 
            // numericUpDownResults
            // 
            this.numericUpDownResults.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numericUpDownResults.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.numericUpDownResults.Location = new System.Drawing.Point(650, 40);
            this.numericUpDownResults.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numericUpDownResults.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownResults.Name = "numericUpDownResults";
            this.numericUpDownResults.Size = new System.Drawing.Size(80, 30);
            this.numericUpDownResults.TabIndex = 2;
            this.numericUpDownResults.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // labelResultsCount
            // 
            this.labelResultsCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelResultsCount.AutoSize = true;
            this.labelResultsCount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelResultsCount.Location = new System.Drawing.Point(740, 45);
            this.labelResultsCount.Name = "labelResultsCount";
            this.labelResultsCount.Size = new System.Drawing.Size(155, 21);
            this.labelResultsCount.TabIndex = 3;
            this.labelResultsCount.Text = "Results count:";
            // 
            // groupBoxSimilarityResults
            // 
            this.groupBoxSimilarityResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxSimilarityResults.Controls.Add(this.dataGridViewSimilarity);
            this.groupBoxSimilarityResults.Controls.Add(this.labelSimilarityStatus);
            this.groupBoxSimilarityResults.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxSimilarityResults.Location = new System.Drawing.Point(13, 139);
            this.groupBoxSimilarityResults.Name = "groupBoxSimilarityResults";
            this.groupBoxSimilarityResults.Size = new System.Drawing.Size(1160, 560);
            this.groupBoxSimilarityResults.TabIndex = 1;
            this.groupBoxSimilarityResults.TabStop = false;
            this.groupBoxSimilarityResults.Text = "📊 Similarity Results";
            // 
            // dataGridViewSimilarity
            // 
            this.dataGridViewSimilarity.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewSimilarity.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewSimilarity.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewSimilarity.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridViewSimilarity.ColumnHeadersHeight = 30;
            this.dataGridViewSimilarity.Location = new System.Drawing.Point(20, 50);
            this.dataGridViewSimilarity.Name = "dataGridViewSimilarity";
            this.dataGridViewSimilarity.RowHeadersWidth = 51;
            this.dataGridViewSimilarity.RowTemplate.Height = 24;
            this.dataGridViewSimilarity.Size = new System.Drawing.Size(1120, 480);
            this.dataGridViewSimilarity.TabIndex = 0;
            // 
            // labelSimilarityStatus
            // 
            this.labelSimilarityStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSimilarityStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelSimilarityStatus.Location = new System.Drawing.Point(20, 20);
            this.labelSimilarityStatus.Name = "labelSimilarityStatus";
            this.labelSimilarityStatus.Size = new System.Drawing.Size(1120, 25);
            this.labelSimilarityStatus.TabIndex = 1;
            this.labelSimilarityStatus.Text = "Enter a word to find similar words";
            // 
            // tabPageAnalogy
            // 
            this.tabPageAnalogy.Controls.Add(this.groupBoxAnalogyInput);
            this.tabPageAnalogy.Controls.Add(this.groupBoxAnalogyResults);
            this.tabPageAnalogy.Location = new System.Drawing.Point(4, 22);
            this.tabPageAnalogy.Name = "tabPageAnalogy";
            this.tabPageAnalogy.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageAnalogy.Size = new System.Drawing.Size(1186, 721);
            this.tabPageAnalogy.TabIndex = 2;
            this.tabPageAnalogy.Text = "Word Analogy";
            this.tabPageAnalogy.UseVisualStyleBackColor = true;
            // 
            // groupBoxAnalogyInput
            // 
            this.groupBoxAnalogyInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxAnalogyInput.Controls.Add(this.buttonCalculateAnalogy);
            this.groupBoxAnalogyInput.Controls.Add(this.textBoxAnalogy1);
            this.groupBoxAnalogyInput.Controls.Add(this.textBoxAnalogy2);
            this.groupBoxAnalogyInput.Controls.Add(this.textBoxAnalogy3);
            this.groupBoxAnalogyInput.Controls.Add(this.labelAnalogy1);
            this.groupBoxAnalogyInput.Controls.Add(this.labelAnalogy2);
            this.groupBoxAnalogyInput.Controls.Add(this.labelAnalogy3);
            this.groupBoxAnalogyInput.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxAnalogyInput.Location = new System.Drawing.Point(13, 13);
            this.groupBoxAnalogyInput.Name = "groupBoxAnalogyInput";
            this.groupBoxAnalogyInput.Size = new System.Drawing.Size(1160, 120);
            this.groupBoxAnalogyInput.TabIndex = 0;
            this.groupBoxAnalogyInput.TabStop = false;
            this.groupBoxAnalogyInput.Text = "🧮 Word Analogy Calculation";
            // 
            // buttonCalculateAnalogy
            // 
            this.buttonCalculateAnalogy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCalculateAnalogy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.buttonCalculateAnalogy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCalculateAnalogy.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonCalculateAnalogy.ForeColor = System.Drawing.Color.White;
            this.buttonCalculateAnalogy.Location = new System.Drawing.Point(950, 40);
            this.buttonCalculateAnalogy.Name = "buttonCalculateAnalogy";
            this.buttonCalculateAnalogy.Size = new System.Drawing.Size(180, 45);
            this.buttonCalculateAnalogy.TabIndex = 6;
            this.buttonCalculateAnalogy.Text = "🧮 Calculate";
            this.buttonCalculateAnalogy.UseVisualStyleBackColor = false;
            this.buttonCalculateAnalogy.Click += new System.EventHandler(this.ButtonCalculateAnalogy_Click);
            // 
            // textBoxAnalogy1
            // 
            this.textBoxAnalogy1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxAnalogy1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxAnalogy1.Location = new System.Drawing.Point(100, 40);
            this.textBoxAnalogy1.Name = "textBoxAnalogy1";
            this.textBoxAnalogy1.Size = new System.Drawing.Size(200, 30);
            this.textBoxAnalogy1.TabIndex = 1;
            // 
            // textBoxAnalogy2
            // 
            this.textBoxAnalogy2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxAnalogy2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxAnalogy2.Location = new System.Drawing.Point(350, 40);
            this.textBoxAnalogy2.Name = "textBoxAnalogy2";
            this.textBoxAnalogy2.Size = new System.Drawing.Size(200, 30);
            this.textBoxAnalogy2.TabIndex = 3;
            // 
            // textBoxAnalogy3
            // 
            this.textBoxAnalogy3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxAnalogy3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxAnalogy3.Location = new System.Drawing.Point(600, 40);
            this.textBoxAnalogy3.Name = "textBoxAnalogy3";
            this.textBoxAnalogy3.Size = new System.Drawing.Size(200, 30);
            this.textBoxAnalogy3.TabIndex = 5;
            // 
            // labelAnalogy1
            // 
            this.labelAnalogy1.AutoSize = true;
            this.labelAnalogy1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelAnalogy1.Location = new System.Drawing.Point(20, 45);
            this.labelAnalogy1.Name = "labelAnalogy1";
            this.labelAnalogy1.Size = new System.Drawing.Size(74, 21);
            this.labelAnalogy1.TabIndex = 0;
            this.labelAnalogy1.Text = "Word 1:";
            // 
            // labelAnalogy2
            // 
            this.labelAnalogy2.AutoSize = true;
            this.labelAnalogy2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelAnalogy2.Location = new System.Drawing.Point(310, 45);
            this.labelAnalogy2.Name = "labelAnalogy2";
            this.labelAnalogy2.Size = new System.Drawing.Size(74, 21);
            this.labelAnalogy2.TabIndex = 2;
            this.labelAnalogy2.Text = "Word 2:";
            // 
            // labelAnalogy3
            // 
            this.labelAnalogy3.AutoSize = true;
            this.labelAnalogy3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelAnalogy3.Location = new System.Drawing.Point(560, 45);
            this.labelAnalogy3.Name = "labelAnalogy3";
            this.labelAnalogy3.Size = new System.Drawing.Size(74, 21);
            this.labelAnalogy3.TabIndex = 4;
            this.labelAnalogy3.Text = "Word 3:";
            // 
            // groupBoxAnalogyResults
            // 
            this.groupBoxAnalogyResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxAnalogyResults.Controls.Add(this.dataGridViewAnalogy);
            this.groupBoxAnalogyResults.Controls.Add(this.labelAnalogyStatus);
            this.groupBoxAnalogyResults.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxAnalogyResults.Location = new System.Drawing.Point(13, 139);
            this.groupBoxAnalogyResults.Name = "groupBoxAnalogyResults";
            this.groupBoxAnalogyResults.Size = new System.Drawing.Size(1160, 560);
            this.groupBoxAnalogyResults.TabIndex = 1;
            this.groupBoxAnalogyResults.TabStop = false;
            this.groupBoxAnalogyResults.Text = "📊 Analogy Results";
            // 
            // dataGridViewAnalogy
            // 
            this.dataGridViewAnalogy.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewAnalogy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewAnalogy.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewAnalogy.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridViewAnalogy.ColumnHeadersHeight = 30;
            this.dataGridViewAnalogy.Location = new System.Drawing.Point(20, 50);
            this.dataGridViewAnalogy.Name = "dataGridViewAnalogy";
            this.dataGridViewAnalogy.RowHeadersWidth = 51;
            this.dataGridViewAnalogy.RowTemplate.Height = 24;
            this.dataGridViewAnalogy.Size = new System.Drawing.Size(1120, 480);
            this.dataGridViewAnalogy.TabIndex = 0;
            // 
            // labelAnalogyStatus
            // 
            this.labelAnalogyStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelAnalogyStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelAnalogyStatus.Location = new System.Drawing.Point(20, 20);
            this.labelAnalogyStatus.Name = "labelAnalogyStatus";
            this.labelAnalogyStatus.Size = new System.Drawing.Size(1120, 25);
            this.labelAnalogyStatus.TabIndex = 1;
            this.labelAnalogyStatus.Text = "Enter three words to calculate analogy (word1 - word2 + word3)";
            // 
            // tabPageAdvanced
            // 
            this.tabPageAdvanced.AutoScroll = true;
            this.tabPageAdvanced.Controls.Add(this.groupBoxNumbers);
            this.tabPageAdvanced.Controls.Add(this.groupBoxSymbols);
            this.tabPageAdvanced.Controls.Add(this.groupBoxDiacritics);
            this.tabPageAdvanced.Controls.Add(this.groupBoxMixed);
            this.tabPageAdvanced.Location = new System.Drawing.Point(4, 22);
            this.tabPageAdvanced.Name = "tabPageAdvanced";
            this.tabPageAdvanced.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageAdvanced.Size = new System.Drawing.Size(1186, 721);
            this.tabPageAdvanced.TabIndex = 3;
            this.tabPageAdvanced.Text = "Advanced Analysis";
            this.tabPageAdvanced.UseVisualStyleBackColor = true;
            // 
            // groupBoxNumbers
            // 
            this.groupBoxNumbers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxNumbers.Controls.Add(this.labelNumbersAnalysis);
            this.groupBoxNumbers.Controls.Add(this.labelNumbersList);
            this.groupBoxNumbers.Controls.Add(this.buttonConvertNumbers);
            this.groupBoxNumbers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxNumbers.Location = new System.Drawing.Point(13, 13);
            this.groupBoxNumbers.Name = "groupBoxNumbers";
            this.groupBoxNumbers.Size = new System.Drawing.Size(570, 200);
            this.groupBoxNumbers.TabIndex = 0;
            this.groupBoxNumbers.TabStop = false;
            this.groupBoxNumbers.Text = "🔢 Number Analysis";
            // 
            // labelNumbersAnalysis
            // 
            this.labelNumbersAnalysis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelNumbersAnalysis.BackColor = System.Drawing.Color.LightYellow;
            this.labelNumbersAnalysis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelNumbersAnalysis.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelNumbersAnalysis.Location = new System.Drawing.Point(20, 30);
            this.labelNumbersAnalysis.Name = "labelNumbersAnalysis";
            this.labelNumbersAnalysis.Size = new System.Drawing.Size(530, 60);
            this.labelNumbersAnalysis.TabIndex = 0;
            // 
            // labelNumbersList
            // 
            this.labelNumbersList.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelNumbersList.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelNumbersList.Location = new System.Drawing.Point(20, 100);
            this.labelNumbersList.Name = "labelNumbersList";
            this.labelNumbersList.Size = new System.Drawing.Size(420, 40);
            this.labelNumbersList.TabIndex = 1;
            // 
            // buttonConvertNumbers
            // 
            this.buttonConvertNumbers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonConvertNumbers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.buttonConvertNumbers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonConvertNumbers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonConvertNumbers.ForeColor = System.Drawing.Color.White;
            this.buttonConvertNumbers.Location = new System.Drawing.Point(450, 100);
            this.buttonConvertNumbers.Name = "buttonConvertNumbers";
            this.buttonConvertNumbers.Size = new System.Drawing.Size(100, 40);
            this.buttonConvertNumbers.TabIndex = 2;
            this.buttonConvertNumbers.Text = "🔄 Convert";
            this.buttonConvertNumbers.UseVisualStyleBackColor = false;
            this.buttonConvertNumbers.Click += new System.EventHandler(this.ButtonConvertNumbers_Click);
            // 
            // groupBoxSymbols
            // 
            this.groupBoxSymbols.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxSymbols.Controls.Add(this.labelSymbolsAnalysis);
            this.groupBoxSymbols.Controls.Add(this.labelSymbolsList);
            this.groupBoxSymbols.Controls.Add(this.buttonCleanSymbols);
            this.groupBoxSymbols.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxSymbols.Location = new System.Drawing.Point(600, 13);
            this.groupBoxSymbols.Name = "groupBoxSymbols";
            this.groupBoxSymbols.Size = new System.Drawing.Size(570, 200);
            this.groupBoxSymbols.TabIndex = 1;
            this.groupBoxSymbols.TabStop = false;
            this.groupBoxSymbols.Text = "🔣 Symbol Analysis";
            // 
            // labelSymbolsAnalysis
            // 
            this.labelSymbolsAnalysis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSymbolsAnalysis.BackColor = System.Drawing.Color.LightYellow;
            this.labelSymbolsAnalysis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelSymbolsAnalysis.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelSymbolsAnalysis.Location = new System.Drawing.Point(20, 30);
            this.labelSymbolsAnalysis.Name = "labelSymbolsAnalysis";
            this.labelSymbolsAnalysis.Size = new System.Drawing.Size(530, 60);
            this.labelSymbolsAnalysis.TabIndex = 0;
            // 
            // labelSymbolsList
            // 
            this.labelSymbolsList.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSymbolsList.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelSymbolsList.Location = new System.Drawing.Point(20, 100);
            this.labelSymbolsList.Name = "labelSymbolsList";
            this.labelSymbolsList.Size = new System.Drawing.Size(420, 40);
            this.labelSymbolsList.TabIndex = 1;
            // 
            // buttonCleanSymbols
            // 
            this.buttonCleanSymbols.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCleanSymbols.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.buttonCleanSymbols.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCleanSymbols.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonCleanSymbols.ForeColor = System.Drawing.Color.White;
            this.buttonCleanSymbols.Location = new System.Drawing.Point(450, 100);
            this.buttonCleanSymbols.Name = "buttonCleanSymbols";
            this.buttonCleanSymbols.Size = new System.Drawing.Size(100, 40);
            this.buttonCleanSymbols.TabIndex = 2;
            this.buttonCleanSymbols.Text = "🧹 Clean";
            this.buttonCleanSymbols.UseVisualStyleBackColor = false;
            this.buttonCleanSymbols.Click += new System.EventHandler(this.ButtonCleanSymbols_Click);
            // 
            // groupBoxDiacritics
            // 
            this.groupBoxDiacritics.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxDiacritics.Controls.Add(this.labelWithDiacritics);
            this.groupBoxDiacritics.Controls.Add(this.labelWithoutDiacritics);
            this.groupBoxDiacritics.Controls.Add(this.labelDiacriticsInfo);
            this.groupBoxDiacritics.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxDiacritics.Location = new System.Drawing.Point(13, 220);
            this.groupBoxDiacritics.Name = "groupBoxDiacritics";
            this.groupBoxDiacritics.Size = new System.Drawing.Size(570, 250);
            this.groupBoxDiacritics.TabIndex = 2;
            this.groupBoxDiacritics.TabStop = false;
            this.groupBoxDiacritics.Text = "📝 Diacritics Analysis";
            // 
            // labelWithDiacritics
            // 
            this.labelWithDiacritics.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelWithDiacritics.BackColor = System.Drawing.Color.LightYellow;
            this.labelWithDiacritics.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelWithDiacritics.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelWithDiacritics.Location = new System.Drawing.Point(20, 30);
            this.labelWithDiacritics.Name = "labelWithDiacritics";
            this.labelWithDiacritics.Size = new System.Drawing.Size(530, 30);
            this.labelWithDiacritics.TabIndex = 0;
            // 
            // labelWithoutDiacritics
            // 
            this.labelWithoutDiacritics.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelWithoutDiacritics.BackColor = System.Drawing.Color.LightYellow;
            this.labelWithoutDiacritics.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelWithoutDiacritics.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelWithoutDiacritics.Location = new System.Drawing.Point(20, 70);
            this.labelWithoutDiacritics.Name = "labelWithoutDiacritics";
            this.labelWithoutDiacritics.Size = new System.Drawing.Size(530, 30);
            this.labelWithoutDiacritics.TabIndex = 1;
            // 
            // labelDiacriticsInfo
            // 
            this.labelDiacriticsInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelDiacriticsInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelDiacriticsInfo.Location = new System.Drawing.Point(20, 110);
            this.labelDiacriticsInfo.Name = "labelDiacriticsInfo";
            this.labelDiacriticsInfo.Size = new System.Drawing.Size(530, 120);
            this.labelDiacriticsInfo.TabIndex = 2;
            // 
            // groupBoxMixed
            // 
            this.groupBoxMixed.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxMixed.Controls.Add(this.panelMixedContent);
            this.groupBoxMixed.Controls.Add(this.labelMixedAnalysis);
            this.groupBoxMixed.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxMixed.Location = new System.Drawing.Point(600, 220);
            this.groupBoxMixed.Name = "groupBoxMixed";
            this.groupBoxMixed.Size = new System.Drawing.Size(570, 450);
            this.groupBoxMixed.TabIndex = 3;
            this.groupBoxMixed.TabStop = false;
            this.groupBoxMixed.Text = "🌍 Mixed Content Analysis";
            // 
            // panelMixedContent
            // 
            this.panelMixedContent.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelMixedContent.AutoScroll = true;
            this.panelMixedContent.BackColor = System.Drawing.Color.White;
            this.panelMixedContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMixedContent.Location = new System.Drawing.Point(20, 30);
            this.panelMixedContent.Name = "panelMixedContent";
            this.panelMixedContent.Size = new System.Drawing.Size(530, 250);
            this.panelMixedContent.TabIndex = 0;
            // 
            // labelMixedAnalysis
            // 
            this.labelMixedAnalysis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelMixedAnalysis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.labelMixedAnalysis.Location = new System.Drawing.Point(20, 290);
            this.labelMixedAnalysis.Name = "labelMixedAnalysis";
            this.labelMixedAnalysis.Size = new System.Drawing.Size(530, 140);
            this.labelMixedAnalysis.TabIndex = 1;
            // 
            // tabPageTesting
            // 
            this.tabPageTesting.Controls.Add(this.groupBoxTesting);
            this.tabPageTesting.Location = new System.Drawing.Point(4, 22);
            this.tabPageTesting.Name = "tabPageTesting";
            this.tabPageTesting.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageTesting.Size = new System.Drawing.Size(1186, 721);
            this.tabPageTesting.TabIndex = 4;
            this.tabPageTesting.Text = "Multilingual Testing";
            this.tabPageTesting.UseVisualStyleBackColor = true;
            // 
            // groupBoxTesting
            // 
            this.groupBoxTesting.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxTesting.Controls.Add(this.buttonRunTests);
            this.groupBoxTesting.Controls.Add(this.richTextBoxTestResults);
            this.groupBoxTesting.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxTesting.Location = new System.Drawing.Point(13, 13);
            this.groupBoxTesting.Name = "groupBoxTesting";
            this.groupBoxTesting.Size = new System.Drawing.Size(1160, 690);
            this.groupBoxTesting.TabIndex = 0;
            this.groupBoxTesting.TabStop = false;
            this.groupBoxTesting.Text = "🧪 Multilingual Support Testing";
            // 
            // buttonRunTests
            // 
            this.buttonRunTests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.buttonRunTests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonRunTests.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonRunTests.ForeColor = System.Drawing.Color.White;
            this.buttonRunTests.Location = new System.Drawing.Point(20, 30);
            this.buttonRunTests.Name = "buttonRunTests";
            this.buttonRunTests.Size = new System.Drawing.Size(200, 45);
            this.buttonRunTests.TabIndex = 0;
            this.buttonRunTests.Text = "🧪 Run Tests";
            this.buttonRunTests.UseVisualStyleBackColor = false;
            this.buttonRunTests.Click += new System.EventHandler(this.ButtonTestMultilingual_Click);
            // 
            // richTextBoxTestResults
            // 
            this.richTextBoxTestResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richTextBoxTestResults.BackColor = System.Drawing.Color.White;
            this.richTextBoxTestResults.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.richTextBoxTestResults.Location = new System.Drawing.Point(20, 90);
            this.richTextBoxTestResults.Name = "richTextBoxTestResults";
            this.richTextBoxTestResults.ReadOnly = true;
            this.richTextBoxTestResults.Size = new System.Drawing.Size(1120, 580);
            this.richTextBoxTestResults.TabIndex = 1;
            this.richTextBoxTestResults.Text = "";
            // 
            // tabPageCorpus
            // 
            this.tabPageCorpus.Controls.Add(this.richTextBoxCorpus);
            this.tabPageCorpus.Location = new System.Drawing.Point(4, 22);
            this.tabPageCorpus.Name = "tabPageCorpus";
            this.tabPageCorpus.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageCorpus.Size = new System.Drawing.Size(1186, 721);
            this.tabPageCorpus.TabIndex = 5;
            this.tabPageCorpus.Text = "Corpus Viewer";
            this.tabPageCorpus.UseVisualStyleBackColor = true;
            // 
            // richTextBoxCorpus
            // 
            this.richTextBoxCorpus.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richTextBoxCorpus.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.richTextBoxCorpus.Location = new System.Drawing.Point(13, 13);
            this.richTextBoxCorpus.Name = "richTextBoxCorpus";
            this.richTextBoxCorpus.Size = new System.Drawing.Size(1160, 695);
            this.richTextBoxCorpus.TabIndex = 0;
            this.richTextBoxCorpus.Text = "";
            // 
            // tabPageLog
            // 
            this.tabPageLog.Controls.Add(this.buttonClearLog);
            this.tabPageLog.Controls.Add(this.richTextBoxLog);
            this.tabPageLog.Location = new System.Drawing.Point(4, 22);
            this.tabPageLog.Name = "tabPageLog";
            this.tabPageLog.Padding = new System.Windows.Forms.Padding(10);
            this.tabPageLog.Size = new System.Drawing.Size(1186, 721);
            this.tabPageLog.TabIndex = 6;
            this.tabPageLog.Text = "Activity Log";
            this.tabPageLog.UseVisualStyleBackColor = true;
            // 
            // buttonClearLog
            // 
            this.buttonClearLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClearLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.buttonClearLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonClearLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonClearLog.ForeColor = System.Drawing.Color.White;
            this.buttonClearLog.Location = new System.Drawing.Point(1070, 13);
            this.buttonClearLog.Name = "buttonClearLog";
            this.buttonClearLog.Size = new System.Drawing.Size(100, 35);
            this.buttonClearLog.TabIndex = 1;
            this.buttonClearLog.Text = "🗑️ Clear";
            this.buttonClearLog.UseVisualStyleBackColor = false;
            this.buttonClearLog.Click += new System.EventHandler(this.ButtonClearLog_Click);
            // 
            // richTextBoxLog
            // 
            this.richTextBoxLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richTextBoxLog.BackColor = System.Drawing.Color.Black;
            this.richTextBoxLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.richTextBoxLog.ForeColor = System.Drawing.Color.Lime;
            this.richTextBoxLog.Location = new System.Drawing.Point(13, 13);
            this.richTextBoxLog.Name = "richTextBoxLog";
            this.richTextBoxLog.ReadOnly = true;
            this.richTextBoxLog.Size = new System.Drawing.Size(1050, 695);
            this.richTextBoxLog.TabIndex = 0;
            this.richTextBoxLog.Text = "";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.labelStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 775);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1200, 25);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // labelStatus
            // 
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(100, 20);
            this.labelStatus.Text = "Ready";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.tableLayoutPanelMain);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "🌍 Text Analysis System - Unified Edition";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownResults)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSimilarity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAnalogy)).EndInit();
            this.tabControlMain.ResumeLayout(false);
            this.tabPageHome.ResumeLayout(false);
            this.groupBoxCorpus.ResumeLayout(false);
            this.groupBoxCorpusLayout.ResumeLayout(false);
            this.groupBoxTraining.ResumeLayout(false);
            this.groupBoxTraining.PerformLayout();
            this.groupBoxOptions.ResumeLayout(false);
            this.groupBoxOptions.PerformLayout();
            this.groupBoxActions.ResumeLayout(false);
            this.tabPageSimilarity.ResumeLayout(false);
            this.groupBoxSimilaritySearch.ResumeLayout(false);
            this.groupBoxSimilaritySearch.PerformLayout();
            this.groupBoxSimilarityResults.ResumeLayout(false);
            this.tabPageAnalogy.ResumeLayout(false);
            this.groupBoxAnalogyInput.ResumeLayout(false);
            this.groupBoxAnalogyInput.PerformLayout();
            this.groupBoxAnalogyResults.ResumeLayout(false);
            this.tabPageAdvanced.ResumeLayout(false);
            this.groupBoxNumbers.ResumeLayout(false);
            this.groupBoxSymbols.ResumeLayout(false);
            this.groupBoxDiacritics.ResumeLayout(false);
            this.groupBoxMixed.ResumeLayout(false);
            this.panelMixedContent.ResumeLayout(false);
            this.tabPageTesting.ResumeLayout(false);
            this.groupBoxTesting.ResumeLayout(false);
            this.tabPageCorpus.ResumeLayout(false);
            this.tabPageLog.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.tableLayoutPanelMain.ResumeLayout(false);
            this.tableLayoutPanelMain.PerformLayout();
            this.groupBoxCorpusLayout.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMain;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loadCorpusToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveVectorsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loadVectorsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem wordSimilarityToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem wordAnalogyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem advancedAnalysisToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem multilingualTestingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel labelStatus;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPageHome;
        private System.Windows.Forms.TabPage tabPageSimilarity;
        private System.Windows.Forms.TabPage tabPageAnalogy;
        private System.Windows.Forms.TabPage tabPageAdvanced;
        private System.Windows.Forms.TabPage tabPageTesting;
        private System.Windows.Forms.TabPage tabPageCorpus;
        private System.Windows.Forms.TabPage tabPageLog;
        private System.Windows.Forms.GroupBox groupBoxCorpus;
        private System.Windows.Forms.GroupBox groupBoxTraining;
        private System.Windows.Forms.GroupBox groupBoxOptions;
        private System.Windows.Forms.GroupBox groupBoxActions;
        private System.Windows.Forms.GroupBox groupBoxSimilaritySearch;
        private System.Windows.Forms.GroupBox groupBoxSimilarityResults;
        private System.Windows.Forms.GroupBox groupBoxAnalogyInput;
        private System.Windows.Forms.GroupBox groupBoxAnalogyResults;
        private System.Windows.Forms.GroupBox groupBoxNumbers;
        private System.Windows.Forms.GroupBox groupBoxSymbols;
        private System.Windows.Forms.GroupBox groupBoxDiacritics;
        private System.Windows.Forms.GroupBox groupBoxMixed;
        private System.Windows.Forms.GroupBox groupBoxTesting;
        private System.Windows.Forms.TableLayoutPanel groupBoxCorpusLayout;
        private System.Windows.Forms.Button buttonLoadCorpus;
        private System.Windows.Forms.Label labelCorpusStats;
        private System.Windows.Forms.Button buttonTrainModel;
        private System.Windows.Forms.ProgressBar progressBarTraining;
        private System.Windows.Forms.Label labelVectorSize;
        private System.Windows.Forms.ComboBox comboBoxVectorSize;
        private System.Windows.Forms.Label labelWindowSize;
        private System.Windows.Forms.ComboBox comboBoxWindowSize;
        private System.Windows.Forms.Label labelModelType;
        private System.Windows.Forms.ComboBox comboBoxModelType;
        private System.Windows.Forms.Label labelLearningRate;
        private System.Windows.Forms.TextBox textBoxLearningRate;
        private System.Windows.Forms.Label labelIterations;
        private System.Windows.Forms.TextBox textBoxIterations;
        private System.Windows.Forms.CheckBox checkBoxMultilingual;
        private System.Windows.Forms.CheckBox checkBoxDiacritics;
        private System.Windows.Forms.CheckBox checkBoxNumbers;
        private System.Windows.Forms.CheckBox checkBoxSymbols;
        private System.Windows.Forms.CheckBox checkBoxEmojis;
        private System.Windows.Forms.CheckBox checkBoxConvertNumbers;
        private System.Windows.Forms.Button buttonWordSimilarity;
        private System.Windows.Forms.Button buttonWordAnalogy;
        private System.Windows.Forms.Button buttonAdvancedAnalysis;
        private System.Windows.Forms.Button buttonTestMultilingual;
        private System.Windows.Forms.Button buttonSaveVectors;
        private System.Windows.Forms.Button buttonLoadVectors;
        private System.Windows.Forms.Button buttonFindSimilar;
        private System.Windows.Forms.TextBox textBoxSimilarityWord;
        private System.Windows.Forms.Label labelSimilarityWord;
        private System.Windows.Forms.NumericUpDown numericUpDownResults;
        private System.Windows.Forms.Label labelResultsCount;
        private System.Windows.Forms.DataGridView dataGridViewSimilarity;
        private System.Windows.Forms.Label labelSimilarityStatus;
        private System.Windows.Forms.Button buttonCalculateAnalogy;
        private System.Windows.Forms.TextBox textBoxAnalogy1;
        private System.Windows.Forms.TextBox textBoxAnalogy2;
        private System.Windows.Forms.TextBox textBoxAnalogy3;
        private System.Windows.Forms.Label labelAnalogy1;
        private System.Windows.Forms.Label labelAnalogy2;
        private System.Windows.Forms.Label labelAnalogy3;
        private System.Windows.Forms.DataGridView dataGridViewAnalogy;
        private System.Windows.Forms.Label labelAnalogyStatus;
        private System.Windows.Forms.Label labelNumbersAnalysis;
        private System.Windows.Forms.Label labelNumbersList;
        private System.Windows.Forms.Button buttonConvertNumbers;
        private System.Windows.Forms.Label labelSymbolsAnalysis;
        private System.Windows.Forms.Label labelSymbolsList;
        private System.Windows.Forms.Button buttonCleanSymbols;
        private System.Windows.Forms.Label labelWithDiacritics;
        private System.Windows.Forms.Label labelWithoutDiacritics;
        private System.Windows.Forms.Label labelDiacriticsInfo;
        private System.Windows.Forms.Panel panelMixedContent;
        private System.Windows.Forms.Label labelMixedAnalysis;
        private System.Windows.Forms.Button buttonRunTests;
        private System.Windows.Forms.RichTextBox richTextBoxTestResults;
        private System.Windows.Forms.RichTextBox richTextBoxCorpus;
        private System.Windows.Forms.Button buttonClearLog;
        private System.Windows.Forms.RichTextBox richTextBoxLog;
    }
}
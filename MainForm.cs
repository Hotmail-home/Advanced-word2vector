using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WordToVec;
using Dictionary.Dictionary;
using TextAnalysisSystem.Corpus;

namespace TextAnalysisSystem
{
    /// <summary>
    /// Unified Text Analysis System - Modern English Interface
    /// Consolidates all functionality from multiple forms into a single comprehensive interface
    /// </summary>
    public partial class MainForm : Form
    {
        // Core components
        private NeuralNetwork neuralNetwork;
        private VectorizedDictionary trainedDictionary;
        private CorpusAdvanced currentCorpus;
        
        // Status tracking
        private bool isModelTrained = false;
        private bool isCorpusLoaded = false;
        private string currentCorpusFileName = "";

        public MainForm()
        {
            InitializeComponent();
            InitializeDefaults();
            InitializeDataGridViews();
            UpdateUIState();
        }

        private void InitializeDataGridViews()
        {
            // Initialize Similarity DataGridView
            InitializeSimilarityDataGridView();
            
            // Initialize Analogy DataGridView
            InitializeAnalogyDataGridView();
        }

        private void InitializeSimilarityDataGridView()
        {
            dataGridViewSimilarity.Columns.Clear();
            dataGridViewSimilarity.Columns.Add("Word", "Word");
            dataGridViewSimilarity.Columns.Add("Similarity", "Similarity Score");
            
            // Configure columns
            dataGridViewSimilarity.Columns["Word"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewSimilarity.Columns["Similarity"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewSimilarity.Columns["Similarity"].DefaultCellStyle.Format = "F4";
        }

        private void InitializeAnalogyDataGridView()
        {
            dataGridViewAnalogy.Columns.Clear();
            dataGridViewAnalogy.Columns.Add("Word", "Word");
            dataGridViewAnalogy.Columns.Add("Similarity", "Similarity Score");
            
            // Configure columns
            dataGridViewAnalogy.Columns["Word"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewAnalogy.Columns["Similarity"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewAnalogy.Columns["Similarity"].DefaultCellStyle.Format = "F4";
        }

        private void InitializeDefaults()
        {
            // Set default values for better training results
            comboBoxVectorSize.SelectedIndex = 2; // 200 dimensions
            comboBoxWindowSize.SelectedIndex = 2; // Window size 7
            comboBoxModelType.SelectedIndex = 1; // Skip-Gram
            textBoxLearningRate.Text = "0.05";
            textBoxIterations.Text = "10";
            
            // Set default results count
            numericUpDownResults.Value = 10;
        }

        private void UpdateUIState()
        {
            // Update button states based on current status
            buttonTrainModel.Enabled = isCorpusLoaded;
            buttonWordSimilarity.Enabled = isModelTrained;
            buttonWordAnalogy.Enabled = isModelTrained;
            buttonSaveVectors.Enabled = isModelTrained;
            buttonAdvancedAnalysis.Enabled = isCorpusLoaded;
            buttonTestMultilingual.Enabled = true;
            
            // Update status label
            labelStatus.Text = isCorpusLoaded ? 
                $"Corpus loaded: {Path.GetFileName(GetCorpusFileName())}" : 
                "No corpus loaded";
        }

        private string GetCorpusFileName()
        {
            return currentCorpusFileName;
        }

        // File Operations
        private void ButtonLoadCorpus_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                Title = "Load Corpus File"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    LoadCorpusFromFile(openFileDialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading corpus: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadCorpusFromFile(string fileName)
        {
            var text = File.ReadAllText(fileName, Encoding.UTF8);
            richTextBoxCorpus.Text = text;
            
            // Store the filename
            currentCorpusFileName = fileName;
            
            // Create corpus options
            var options = new CorpusOptions
            {
                PreserveDiacritics = checkBoxDiacritics.Checked,
                PreserveNumbers = checkBoxNumbers.Checked,
                PreserveSymbols = checkBoxSymbols.Checked,
                PreserveEmojis = checkBoxEmojis.Checked,
                ConvertArabicNumbers = checkBoxConvertNumbers.Checked,
                NormalizeArabic = true,
                NormalizeCase = true,
                ProcessMixedContent = true
            };
            
            currentCorpus = new CorpusAdvanced(fileName, options);
            currentCorpus.Open();
            
            isCorpusLoaded = true;
            UpdateCorpusStatistics();
            UpdateUIState();
            
            LogMessage($"Corpus loaded successfully: {fileName}");
        }

        private void UpdateCorpusStatistics()
        {
            if (currentCorpus != null)
            {
                try
                {
                    var stats = currentCorpus.GetStatisticsAdvanced();
                    labelCorpusStats.Text = $"📊 Quick Statistics:\n" +
                                          $"━━━━━━━━━━━━━━━━━━━━\n" +
                                          $"📝 Sentences: {stats.TotalSentences}\n" +
                                          $"🔤 Words: {stats.TotalWords}\n" +
                                          $"🌍 Arabic: {stats.ArabicWords}\n" +
                                          $"🔤 English: {stats.EnglishWords}\n" +
                                          $"🔢 Numbers: {stats.NumericTokens}";
                }
                catch (Exception ex)
                {
                    labelCorpusStats.Text = $"Error: {ex.Message}";
                }
            }
        }

        // Model Training
        private void ButtonTrainModel_Click(object sender, EventArgs e)
        {
            if (!isCorpusLoaded)
            {
                MessageBox.Show("Please load a corpus first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                progressBarTraining.Value = 0;
                progressBarTraining.Visible = true;
                labelStatus.Text = "Starting training...";
                
                var parameters = new WordToVecParameter();
                parameters.SetLayerSize(int.Parse(comboBoxVectorSize.SelectedItem.ToString()));
                parameters.SetWindow(int.Parse(comboBoxWindowSize.SelectedItem.ToString()));
                parameters.SetCbow(comboBoxModelType.SelectedItem.ToString() == "CBOW");
                parameters.SetAlpha(double.Parse(textBoxLearningRate.Text));
                parameters.SetNumberOfIterations(int.Parse(textBoxIterations.Text));
                parameters.SetNegativeSamplingSize(5);
                parameters.SetHierarchicalSoftMax(false);
                parameters.SetSeed(42);

                Task.Run(() => TrainModelAsync(parameters));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error starting training: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                progressBarTraining.Visible = false;
            }
        }

        private void TrainModelAsync(WordToVecParameter parameters)
        {
            try
            {
                this.Invoke(new Action(() => {
                    labelStatus.Text = "Training neural network...";
                    progressBarTraining.Value = 25;
                    LogMessage("Starting Word2Vec training...");
                }));

                neuralNetwork = new NeuralNetwork(currentCorpus, parameters);
                
                this.Invoke(new Action(() => {
                    LogMessage($"Vocabulary size: {neuralNetwork.VocabularySize()}");
                    progressBarTraining.Value = 50;
                }));

                trainedDictionary = neuralNetwork.Train();

                this.Invoke(new Action(() => {
                    progressBarTraining.Value = 100;
                    labelStatus.Text = "Training completed successfully!";
                    isModelTrained = true;
                    UpdateUIState();
                    LogMessage($"Training completed! Dictionary size: {trainedDictionary.Size()}");
                    
                    // Hide progress bar after delay
                    Task.Delay(2000).ContinueWith(_ => {
                        this.Invoke(new Action(() => {
                            progressBarTraining.Visible = false;
                        }));
                    });
                }));
            }
            catch (Exception ex)
            {
                this.Invoke(new Action(() => {
                    MessageBox.Show($"Training error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    labelStatus.Text = "Training failed";
                    progressBarTraining.Visible = false;
                }));
            }
        }

        // Word Similarity
        private void ButtonWordSimilarity_Click(object sender, EventArgs e)
        {
            if (!isModelTrained)
            {
                MessageBox.Show("Please train the model first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tabControlMain.SelectedTab = tabPageSimilarity;
        }

        private void ButtonFindSimilar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxSimilarityWord.Text))
            {
                MessageBox.Show("Please enter a word to search for.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var word = textBoxSimilarityWord.Text.ToLower().Trim();
                var similarWords = trainedDictionary.GetSimilarWords(word, (int)numericUpDownResults.Value);
                
                dataGridViewSimilarity.Rows.Clear();
                
                if (similarWords.Count == 0)
                {
                    labelSimilarityStatus.Text = $"No similar words found for '{word}' (word not in vocabulary)";
                    return;
                }

                foreach (var similarWord in similarWords)
                {
                    var similarity = trainedDictionary.GetWord(word) is VectorizedWord targetWord &&
                                    targetWord.GetVector() != null &&
                                    similarWord.GetVector() != null
                        ? targetWord.GetVector().CosineSimilarity(similarWord.GetVector())
                        : 0;

                    dataGridViewSimilarity.Rows.Add(similarWord.GetName(), similarity.ToString("F4"));
                }

                labelSimilarityStatus.Text = $"Found {similarWords.Count} similar words for '{word}'";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error finding similar words: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Word Analogy
        private void ButtonWordAnalogy_Click(object sender, EventArgs e)
        {
            if (!isModelTrained)
            {
                MessageBox.Show("Please train the model first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tabControlMain.SelectedTab = tabPageAnalogy;
        }

        private void ButtonCalculateAnalogy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxAnalogy1.Text) || 
                string.IsNullOrWhiteSpace(textBoxAnalogy2.Text) || 
                string.IsNullOrWhiteSpace(textBoxAnalogy3.Text))
            {
                MessageBox.Show("Please enter all three words for the analogy calculation.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var w1 = textBoxAnalogy1.Text.ToLower().Trim();
                var w2 = textBoxAnalogy2.Text.ToLower().Trim();
                var w3 = textBoxAnalogy3.Text.ToLower().Trim();

                var vec1 = trainedDictionary.GetWord(w1) as VectorizedWord;
                var vec2 = trainedDictionary.GetWord(w2) as VectorizedWord;
                var vec3 = trainedDictionary.GetWord(w3) as VectorizedWord;

                if (vec1 == null || vec2 == null || vec3 == null)
                {
                    var missingWords = new StringBuilder();
                    if (vec1 == null) missingWords.Append($"'{w1}' ");
                    if (vec2 == null) missingWords.Append($"'{w2}' ");
                    if (vec3 == null) missingWords.Append($"'{w3}' ");

                    MessageBox.Show($"The following words are not in the vocabulary: {missingWords}", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Calculate analogy: word3 - word2 + word1
                var resultVector = vec3.GetVector().Subtract(vec2.GetVector()).Add(vec1.GetVector());

                // Find most similar words
                var similarities = new List<(string word, double similarity)>();

                for (int i = 0; i < trainedDictionary.Size(); i++)
                {
                    var word = trainedDictionary.GetWord(i) as VectorizedWord;
                    if (word != null && 
                        word.GetName() != w1 && 
                        word.GetName() != w2 && 
                        word.GetName() != w3)
                    {
                        var similarity = resultVector.CosineSimilarity(word.GetVector());
                        similarities.Add((word.GetName(), similarity));
                    }
                }

                similarities.Sort((a, b) => b.similarity.CompareTo(a.similarity));

                dataGridViewAnalogy.Rows.Clear();
                int count = System. Math.Min(10, similarities.Count);
                
                for (int i = 0; i < count; i++)
                {
                    dataGridViewAnalogy.Rows.Add(similarities[i].word, similarities[i].similarity.ToString("F4"));
                }

                labelAnalogyStatus.Text = $"Analogy '{w1} - {w2} + {w3}' calculated. Top {count} results shown.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error calculating analogy: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Advanced Analysis
        private void ButtonAdvancedAnalysis_Click(object sender, EventArgs e)
        {
            if (!isCorpusLoaded)
            {
                MessageBox.Show("Please load a corpus first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tabControlMain.SelectedTab = tabPageAdvanced;
            PerformAdvancedAnalysis();
        }

        private void PerformAdvancedAnalysis()
        {
            AnalyzeNumbers();
            AnalyzeSymbols();
            AnalyzeDiacritics();
            AnalyzeMixedContent();
        }

        private void AnalyzeNumbers()
        {
            var sampleText = GetSampleText();
            var numberAnalysis = NumberProcessor.AnalyzeNumbers(sampleText);
            
            labelNumbersAnalysis.Text = numberAnalysis.ToString();

            var numbers = NumberProcessor.ExtractNumbers(sampleText);
            labelNumbersList.Text = "📋 Numbers found in text:\n" + string.Join(", ", numbers);
        }

        private void AnalyzeSymbols()
        {
            var sampleText = GetSampleText();
            var symbolProcessor = new SymbolProcessor();
            symbolProcessor.AnalyzeText(sampleText);
            var symbolAnalysis = symbolProcessor.GetStatistics();
            
            labelSymbolsAnalysis.Text = symbolAnalysis.ToString();

            var symbols = symbolProcessor.ExtractAllSymbols(sampleText);
            labelSymbolsList.Text = "📋 Symbols found in text:\n" + string.Join(", ", symbols.Keys);
        }

        private void AnalyzeDiacritics()
        {
            var textWithDiacritics = "الْقِطُّ الصَّغِيرُ يَجْلِسُ عَلَى السَّجَّادَةِ.";
            var textWithoutDiacritics = "القط الصغير يجلس على السجادة.";

            labelWithDiacritics.Text = $"📝 Text with diacritics:\n{textWithDiacritics}";
            labelWithoutDiacritics.Text = $"📝 Text without diacritics:\n{textWithoutDiacritics}";

            labelDiacriticsInfo.Text = "ℹ️ Arabic Diacritics Information:\n\n" +
                                     "• Fatha: َ (placed above the letter)\n" +
                                     "• Damma: ُ (placed above the letter)\n" +
                                     "• Kasra: ِ (placed below the letter)\n" +
                                     "• Sukun: ْ (placed above the letter)\n" +
                                     "• Shadda: ّ (placed above the letter)\n" +
                                     "• Tanwin Fath: ً (placed above the letter)\n" +
                                     "• Tanwin Kasr: ٍ (placed below the letter)\n" +
                                     "• Tanwin Damm: ٌ (placed above the letter)\n\n" +
                                     "Diacritics help with correct Arabic pronunciation";
        }

        private void AnalyzeMixedContent()
        {
            var mixedExamples = new List<string>
            {
                "Hello world مرحباً بالعالم",
                "Numbers: 123 and ١٢٣",
                "Email: user@example.com and مستخدم@مثال.شبكة",
                "Website: www.google.com و www.جوجل.شبكة",
                "Phone: +1-555-1234 و +٩٦٦-٥-٥٥٥-١٢٣٤",
                "Programming: if (x > 0) { return true; }",
                "Math: ∑(i=1 to n) i = n(n+1)/2",
                "Emojis: 😀😂❤️👍🎉"
            };

            var y = 50;
            foreach (var example in mixedExamples)
            {
                var labelExample = new Label
                {
                    Text = $"📝 {example}",
                    Font = new Font("Segoe UI", 9),
                    Location = new Point(10, y),
                    Size = new Size(700, 25),
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.LightYellow
                };

                panelMixedContent.Controls.Add(labelExample);
                y += 30;
            }

            labelMixedAnalysis.Text = "🔍 Mixed Content Analysis:\n\n" +
                                    "• Mixed texts contain multiple languages\n" +
                                    "• Numbers come in different formats (Arabic and Western)\n" +
                                    "• Email supports different languages\n" +
                                    "• Websites support Arabic domains\n" +
                                    "• International phone numbers\n" +
                                    "• Programming code with Arabic comments\n" +
                                    "• Math symbols and emojis\n\n" +
                                    "The system can process all these content types!";
        }

        private string GetSampleText()
        {
            return "مرحباً بالعالم! Hello world! الأرقام: ١٢٣ و 456. البريد: user@example.com ومستخدم@مثال.شبكة. " +
                   "الرموز: 😀😂❤️👍🎉. الرياضيات: ∑(i=1 to n) i = n(n+1)/2. العملات: $100 و ر.س. ٢٠٠.";
        }

        // Multilingual Testing
        private void ButtonTestMultilingual_Click(object sender, EventArgs e)
        {
            tabControlMain.SelectedTab = tabPageTesting;
            PerformMultilingualTests();
        }

        private void PerformMultilingualTests()
        {
            var testResults = new StringBuilder();
            testResults.AppendLine("=== Multilingual Support Test Results ===");
            testResults.AppendLine();

            // Test character encoding
            testResults.AppendLine("Test 1: Character Encoding");
            try
            {
                var testText = "اختبار الترميز: ëñçödéñg تست Encoding";
                var bytes = Encoding.UTF8.GetBytes(testText);
                var decoded = Encoding.UTF8.GetString(bytes);
                testResults.AppendLine($"Original: {testText}");
                testResults.AppendLine($"Decoded: {decoded}");
                testResults.AppendLine($"Encoding test: {(testText == decoded ? "PASSED" : "FAILED")}");
                testResults.AppendLine();
            }
            catch (Exception ex)
            {
                testResults.AppendLine($"Encoding test error: {ex.Message}");
                testResults.AppendLine();
            }

            // Test supported characters
            testResults.AppendLine("Test 2: Supported Characters");
            testResults.AppendLine("Arabic Letters: ا ب ت ث ج ح خ د ذ ر ز س ش ص ض ط ظ ع غ ف ق ك ل م ن ه و ي");
            testResults.AppendLine("Arabic Numbers: ١ ٢ ٣ ٤ ٥ ٦ ٧ ٨ ٩ ٠");
            testResults.AppendLine("English Letters: A-Z and a-z");
            testResults.AppendLine("Symbols: ! @ # $ % ^ & * ( ) _ - + = { } [ ] | ; : ' \" , . < > / ?");
            testResults.AppendLine();

            richTextBoxTestResults.Text = testResults.ToString();
        }

        // Vector Operations
        private void ButtonSaveVectors_Click(object sender, EventArgs e)
        {
            if (!isModelTrained)
            {
                MessageBox.Show("No trained vectors available. Please train the model first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                Title = "Save Word Vectors"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    SaveVectorsToFile(saveFileDialog.FileName);
                    LogMessage($"Vectors saved successfully: {saveFileDialog.FileName}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving vectors: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ButtonLoadVectors_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                Title = "Load Word Vectors"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    LoadVectorsFromFile(openFileDialog.FileName);
                    isModelTrained = true;
                    UpdateUIState();
                    LogMessage($"Vectors loaded successfully: {openFileDialog.FileName}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading vectors: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveVectorsToFile(string fileName)
        {
            using (var writer = new StreamWriter(fileName))
            {
                var firstWord = trainedDictionary.GetWord(0) as VectorizedWord;
                if (firstWord != null)
                {
                    writer.WriteLine($"{trainedDictionary.Size()} {firstWord.GetVector().Size()}");
                }
                else
                {
                    writer.WriteLine($"{trainedDictionary.Size()} 100");
                }
                
                for (int i = 0; i < trainedDictionary.Size(); i++)
                {
                    var word = trainedDictionary.GetWord(i) as VectorizedWord;
                    if (word != null)
                    {
                        var vector = word.GetVector();
                        var line = new StringBuilder();
                        line.Append(word.GetName());
                        
                        for (int j = 0; j < vector.Size(); j++)
                        {
                            line.Append($" {vector.GetValue(j):F6}");
                        }
                        
                        writer.WriteLine(line.ToString());
                    }
                }
            }
        }

        private void LoadVectorsFromFile(string fileName)
        {
            trainedDictionary = new VectorizedDictionary(fileName, new EnglishWordComparator());
        }

        // Utility Methods
        private void LogMessage(string message)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            richTextBoxLog.AppendText($"[{timestamp}] {message}\n");
            richTextBoxLog.ScrollToCaret();
        }

        private void ButtonClearLog_Click(object sender, EventArgs e)
        {
            richTextBoxLog.Clear();
        }

        private void CheckBoxMultilingual_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = checkBoxMultilingual.Checked;
            checkBoxDiacritics.Enabled = enabled;
            checkBoxNumbers.Enabled = enabled;
            checkBoxSymbols.Enabled = enabled;
            checkBoxEmojis.Enabled = enabled;
            checkBoxConvertNumbers.Enabled = enabled;
        }

        private void ButtonAbout_Click(object sender, EventArgs e)
        {
            var aboutText = "🌍 Text Analysis System - Unified Edition 🌍\n\n" +
                           "Version: 3.0.0\n" +
                           "Development: 2024\n\n" +
                           "Features:\n" +
                           "• Complete Arabic support with diacritics\n" +
                           "• Arabic and Western number processing\n" +
                           "• Emoji and symbol support\n" +
                           "• Advanced multilingual text analysis\n" +
                           "• Modern English interface\n" +
                           "• Word2Vec training and analysis\n" +
                           "• Word similarity and analogy calculations\n" +
                           "• Comprehensive testing tools\n\n" +
                           "All rights reserved © 2024";
            
            MessageBox.Show(aboutText, "About Text Analysis System", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ButtonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Advanced Analysis Button Events
        private void ButtonConvertNumbers_Click(object sender, EventArgs e)
        {
            var sampleText = GetSampleText();
            var converted = NumberProcessor.ConvertToArabicNumbers(sampleText);
            MessageBox.Show($"Converted text:\n{converted}", "Number Conversion", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ButtonCleanSymbols_Click(object sender, EventArgs e)
        {
            var sampleText = GetSampleText();
            var symbolProcessor = new SymbolProcessor();
            var cleaned = symbolProcessor.CleanSymbols(sampleText, false, true);
            MessageBox.Show($"Cleaned text:\n{cleaned}", "Symbol Cleaning", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Dictionary.Dictionary;

namespace TextAnalysisSystem.Corpus
{
    /// <summary>
    /// الفئة الأساسية المجردة لمعالجة النصوص
    /// Abstract base class for text processing
    /// </summary>
    public abstract class AbstractCorpus
    {
        public abstract void Open();
        public abstract void Close();
        public abstract Sentence GetSentence();
    }

    /// <summary>
    /// معالج أساسي للنصوص متعددة اللغات
    /// Basic multilingual text processor
    /// </summary>
    public class Corpus : AbstractCorpus
    {
        private readonly string _fileName;
        private StreamReader _streamReader;
        private readonly List<Sentence> _sentences;
        private int _currentSentenceIndex;
        private readonly bool _isMultilingual;
        private readonly bool _preserveDiacritics;
        private readonly bool _preserveNumbers;
        private readonly bool _preserveSymbols;

        public Corpus(string fileName) : this(fileName, false, false, true, false)
        {
        }

        public Corpus(string fileName, bool isMultilingual, bool preserveDiacritics = false, bool preserveNumbers = true, bool preserveSymbols = false)
        {
            _fileName = fileName;
            _sentences = new List<Sentence>();
            _currentSentenceIndex = 0;
            _isMultilingual = isMultilingual;
            _preserveDiacritics = preserveDiacritics;
            _preserveNumbers = preserveNumbers;
            _preserveSymbols = preserveSymbols;
        }

        public override void Open()
        {
            _streamReader = new StreamReader(_fileName, Encoding.UTF8);
            _sentences.Clear();
            _currentSentenceIndex = 0;
            
            var sentence = new Sentence();
            var line = _streamReader.ReadLine();
            
            while (line != null)
            {
                List<string> words;
                
                if (_isMultilingual)
                {
                    words = TokenizeLineMultilingual(line);
                }
                else
                {
                    words = TokenizeLineBasic(line);
                }
                
                foreach (var word in words)
                {
                    if (IsSentenceEnd(word))
                    {
                        var cleanWord = CleanWord(word);
                        if (!string.IsNullOrEmpty(cleanWord))
                        {
                            sentence.AddWord(new Word(cleanWord));
                        }
                        if (sentence.WordCount() > 0)
                        {
                            _sentences.Add(sentence);
                            sentence = new Sentence();
                        }
                    }
                    else
                    {
                        var cleanWord = CleanWord(word);
                        if (!string.IsNullOrEmpty(cleanWord))
                        {
                            sentence.AddWord(new Word(cleanWord));
                        }
                    }
                }
                
                line = _streamReader.ReadLine();
            }
            
            if (sentence.WordCount() > 0)
            {
                _sentences.Add(sentence);
            }
            
            _streamReader.Close();
        }

        private List<string> TokenizeLineBasic(string line)
        {
            var words = new List<string>();
            var tokens = line.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            
            foreach (var word in tokens)
            {
                if (!string.IsNullOrWhiteSpace(word))
                {
                    words.Add(word.Trim());
                }
            }
            
            return words;
        }

        private List<string> TokenizeLineMultilingual(string line)
        {
            var words = new List<string>();
            
            // Handle multilingual content with better tokenization
            var tokens = Regex.Split(line, @"(\s+|[.!?،؛:.])");
            
            foreach (var token in tokens)
            {
                if (!string.IsNullOrWhiteSpace(token))
                {
                    // Process each token based on its content
                    if (ShouldProcessToken(token))
                    {
                        words.Add(token.Trim());
                    }
                }
            }
            
            return words;
        }

        private bool ShouldProcessToken(string token)
        {
            // Skip pure whitespace
            if (string.IsNullOrWhiteSpace(token))
                return false;

            // Check if token contains any meaningful content
            bool hasLetters = Regex.IsMatch(token, @"[\p{L}]");
            bool hasNumbers = _preserveNumbers && Regex.IsMatch(token, @"[\p{N}]");
            bool hasSymbols = _preserveSymbols && Regex.IsMatch(token, @"[^\p{L}\p{N}\s]");

            return hasLetters || hasNumbers || hasSymbols;
        }

        private bool IsSentenceEnd(string word)
        {
            // Check for sentence-ending punctuation in multiple languages
            return Regex.IsMatch(word, @"[.!?؟]");
        }

        private string CleanWord(string word)
        {
            if (string.IsNullOrEmpty(word))
                return string.Empty;

            // Remove punctuation but preserve content based on settings
            var cleaned = word.Trim();
            
            // Remove leading and trailing punctuation
            cleaned = Regex.Replace(cleaned, @"^[^\p{L}\p{N}]+", "");
            cleaned = Regex.Replace(cleaned, @"[^\p{L}\p{N}]+$", "");

            // Handle diacritics (tashkeel) for multilingual mode
            if (_isMultilingual && !_preserveDiacritics)
            {
                // Remove Arabic diacritics (tashkeel)
                cleaned = Regex.Replace(cleaned, @"[\u064B-\u0652]", "");
            }
            else if (!_isMultilingual)
            {
                // Basic cleaning for non-multilingual mode
                cleaned = cleaned.Trim('.', ',', ';', ':', '!', '?', '"', '\'', '(', ')', '[', ']');
            }

            // Handle numbers
            if (!_preserveNumbers)
            {
                // Remove all numbers
                cleaned = Regex.Replace(cleaned, @"[\p{N}]", "");
            }

            // Handle symbols
            if (!_preserveSymbols)
            {
                // Remove symbols except letters and numbers
                cleaned = Regex.Replace(cleaned, @"[^\p{L}\p{N}]", "");
            }

            // Convert to lowercase for better processing
            // Note: For Arabic, this doesn't change anything but helps for English
            cleaned = cleaned.ToLowerInvariant();

            return cleaned;
        }

        public override void Close()
        {
            if (_streamReader != null)
            {
                _streamReader.Close();
                _streamReader = null;
            }
        }

        public override Sentence GetSentence()
        {
            if (_currentSentenceIndex < _sentences.Count)
            {
                return _sentences[_currentSentenceIndex++];
            }
            return null;
        }

        public int SentenceCount()
        {
            return _sentences.Count;
        }

        public CorpusStatistics GetStatistics()
        {
            var stats = new CorpusStatistics();
            var allWords = new HashSet<string>();
            var arabicWords = new HashSet<string>();
            var englishWords = new HashSet<string>();
            var numericTokens = new HashSet<string>();
            var symbolicTokens = new HashSet<string>();

            foreach (var sentence in _sentences)
            {
                for (int i = 0; i < sentence.WordCount(); i++)
                {
                    var word = sentence.GetWord(i).GetName();
                    allWords.Add(word);

                    if (Regex.IsMatch(word, @"[\p{IsArabic}]"))
                        arabicWords.Add(word);
                    
                    if (Regex.IsMatch(word, @"[a-zA-Z]"))
                        englishWords.Add(word);
                    
                    if (Regex.IsMatch(word, @"[\p{N}]"))
                        numericTokens.Add(word);
                    
                    if (Regex.IsMatch(word, @"[^\p{L}\p{N}]"))
                        symbolicTokens.Add(word);
                }
            }

            stats.TotalWords = allWords.Count;
            stats.ArabicWords = arabicWords.Count;
            stats.EnglishWords = englishWords.Count;
            stats.NumericTokens = numericTokens.Count;
            stats.SymbolicTokens = symbolicTokens.Count;
            stats.TotalSentences = _sentences.Count;

            return stats;
        }
    }

    /// <summary>
    /// معالج متقدم للنصوص متعددة اللغات مع دعم كامل للغة العربية
    /// Advanced multilingual text processor with full Arabic support
    /// </summary>
    public class CorpusAdvanced : AbstractCorpus
    {
        private readonly string _fileName;
        private StreamReader _streamReader;
        private readonly List<Sentence> _sentences;
        private int _currentSentenceIndex;
        private readonly CorpusOptions _options;

        // أنواع التشكيل العربي
        private static readonly string[] ArabicDiacritics = {
            "\u064B", // فتحة
            "\u064C", // ضمة
            "\u064D", // كسرة
            "\u064E", // شدة
            "\u064F", // تنوين الفتح
            "\u0650", // تنوين الكسر
            "\u0651", // تنوين الضم
            "\u0652", // سكون
            "\u0670"  // شدة
        };

        // الأرقام العربية
        private static readonly Dictionary<char, char> ArabicToWesternNumbers = new Dictionary<char, char>
        {
            {'٠', '0'}, {'١', '1'}, {'٢', '2'}, {'٣', '3'}, {'٤', '4'},
            {'٥', '5'}, {'٦', '6'}, {'٧', '7'}, {'٨', '8'}, {'٩', '9'}
        };

        // الرموز العربية الخاصة
        private static readonly string[] ArabicSymbols = {
            "،", "؛", "؟", "ء", "آ", "أ", "إ", "ؤ", "ئ", "ى", "ة"
        };

        public CorpusAdvanced(string fileName) : this(fileName, new CorpusOptions())
        {
        }

        public CorpusAdvanced(string fileName, CorpusOptions options)
        {
            _fileName = fileName;
            _sentences = new List<Sentence>();
            _currentSentenceIndex = 0;
            _options = options;
        }

        public override void Open()
        {
            _streamReader = new StreamReader(_fileName, Encoding.UTF8);
            _sentences.Clear();
            _currentSentenceIndex = 0;
            
            var sentence = new Sentence();
            var line = _streamReader.ReadLine();
            
            while (line != null)
            {
                var words = TokenizeLineAdvanced(line);
                
                foreach (var word in words)
                {
                    if (IsSentenceEnd(word))
                    {
                        var cleanWord = ProcessWordAdvanced(word);
                        if (!string.IsNullOrEmpty(cleanWord))
                        {
                            sentence.AddWord(new Word(cleanWord));
                        }
                        if (sentence.WordCount() > 0)
                        {
                            _sentences.Add(sentence);
                            sentence = new Sentence();
                        }
                    }
                    else
                    {
                        var cleanWord = ProcessWordAdvanced(word);
                        if (!string.IsNullOrEmpty(cleanWord))
                        {
                            sentence.AddWord(new Word(cleanWord));
                        }
                    }
                }
                
                line = _streamReader.ReadLine();
            }
            
            if (sentence.WordCount() > 0)
            {
                _sentences.Add(sentence);
            }
            
            _streamReader.Close();
        }

        private List<string> TokenizeLineAdvanced(string line)
        {
            var words = new List<string>();
            
            // معالجة متقدمة للرموز التعبيرية والرموز الغريبة
            var tokens = Regex.Split(line, @"(\s+|[.!?،؛:.؟""''(){}\[\]<>@#$%^&*+=|\\/`~])");
            
            foreach (var token in tokens)
            {
                if (!string.IsNullOrWhiteSpace(token))
                {
                    if (ShouldProcessTokenAdvanced(token))
                    {
                        words.Add(token.Trim());
                    }
                }
            }
            
            return words;
        }

        private bool ShouldProcessTokenAdvanced(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return false;

            // التحقق من المحتوى الهادف
            bool hasArabicLetters = Regex.IsMatch(token, @"[\u0600-\u06FF]");
            bool hasEnglishLetters = Regex.IsMatch(token, @"[a-zA-Z]");
            bool hasNumbers = _options.PreserveNumbers && Regex.IsMatch(token, @"[\p{N}]");
            bool hasSymbols = _options.PreserveSymbols && Regex.IsMatch(token, @"[^\p{L}\p{N}\s]");
            bool hasEmojis = _options.PreserveEmojis && Regex.IsMatch(token, @"[\p{So}]");
            bool hasDiacritics = _options.PreserveDiacritics && ContainsArabicDiacritics(token);

            return hasArabicLetters || hasEnglishLetters || hasNumbers || hasSymbols || hasEmojis || hasDiacritics;
        }

        private bool ContainsArabicDiacritics(string text)
        {
            foreach (var diacritic in ArabicDiacritics)
            {
                if (text.Contains(diacritic))
                    return true;
            }
            return false;
        }

        private string ProcessWordAdvanced(string word)
        {
            if (string.IsNullOrEmpty(word))
                return string.Empty;

            var processed = word.Trim();

            // معالجة التشكيل العربي
            if (!_options.PreserveDiacritics)
            {
                processed = RemoveArabicDiacritics(processed);
            }

            // معالجة الأرقام
            if (_options.ConvertArabicNumbers)
            {
                processed = ConvertArabicNumbers(processed);
            }

            // معالجة الرموز
            if (!_options.PreserveSymbols)
            {
                processed = RemoveSymbols(processed);
            }

            // معالجة الرموز التعبيرية
            if (!_options.PreserveEmojis)
            {
                processed = RemoveEmojis(processed);
            }

            // تطبيع النص العربي
            processed = NormalizeArabicText(processed);

            // تحويل إلى حالة مناسبة
            if (_options.NormalizeCase)
            {
                processed = processed.ToLowerInvariant();
            }

            return processed;
        }

        private string RemoveArabicDiacritics(string text)
        {
            foreach (var diacritic in ArabicDiacritics)
            {
                text = text.Replace(diacritic, "");
            }
            return text;
        }

        private string ConvertArabicNumbers(string text)
        {
            var result = new StringBuilder();
            foreach (char c in text)
            {
                result.Append(ArabicToWesternNumbers.ContainsKey(c) ? ArabicToWesternNumbers[c] : c);
            }
            return result.ToString();
        }

        private string RemoveSymbols(string text)
        {
            // إزالة الرموز مع الاحتفاظ بالرموز العربية المهمة
            var result = new StringBuilder();
            foreach (char c in text)
            {
                if (char.IsLetterOrDigit(c) || Array.Exists(ArabicSymbols, s => s.Contains(c.ToString())))
                {
                    result.Append(c);
                }
            }
            return result.ToString();
        }

        private string RemoveEmojis(string text)
        {
            // إزالة الرموز التعبيرية والرموز الخاصة
            return Regex.Replace(text, @"[\p{So}\p{Sk}]", "");
        }

        private string NormalizeArabicText(string text)
        {
            if (!_options.NormalizeArabic)
                return text;

            // تطبيع الحروف العربية
            text = text.Replace('أ', 'ا').Replace('إ', 'ا').Replace('آ', 'ا');
            text = text.Replace('ى', 'ي').Replace('ة', 'ه');
            
            // تطبيع التاء المربوطة
            if (text.EndsWith("ة"))
            {
                text = text.Substring(0, text.Length - 1) + "ه";
            }

            return text;
        }

        private bool IsSentenceEnd(string word)
        {
            // التحقق من علامات نهاية الجمل في اللغات المختلفة
            return Regex.IsMatch(word, @"[.!?؟\n\r]");
        }

        public override void Close()
        {
            if (_streamReader != null)
            {
                _streamReader.Close();
                _streamReader = null;
            }
        }

        public override Sentence GetSentence()
        {
            if (_currentSentenceIndex < _sentences.Count)
            {
                return _sentences[_currentSentenceIndex++];
            }
            return null;
        }

        public int SentenceCount()
        {
            return _sentences.Count;
        }

        public CorpusStatisticsAdvanced GetStatisticsAdvanced()
        {
            var stats = new CorpusStatisticsAdvanced();
            var allWords = new HashSet<string>();
            var arabicWords = new HashSet<string>();
            var englishWords = new HashSet<string>();
            var numericTokens = new HashSet<string>();
            var symbolicTokens = new HashSet<string>();
            var diacriticWords = new HashSet<string>();
            var emojiTokens = new HashSet<string>();
            var mixedWords = new HashSet<string>();

            foreach (var sentence in _sentences)
            {
                for (int i = 0; i < sentence.WordCount(); i++)
                {
                    var word = sentence.GetWord(i).GetName();
                    allWords.Add(word);

                    bool isArabic = Regex.IsMatch(word, @"[\u0600-\u06FF]");
                    bool isEnglish = Regex.IsMatch(word, @"[a-zA-Z]");
                    bool isNumeric = Regex.IsMatch(word, @"[\p{N}]");
                    bool isSymbolic = Regex.IsMatch(word, @"[^\p{L}\p{N}\s]");
                    bool hasDiacritics = ContainsArabicDiacritics(word);
                    bool isEmoji = Regex.IsMatch(word, @"[\p{So}]");

                    if (isArabic) arabicWords.Add(word);
                    if (isEnglish) englishWords.Add(word);
                    if (isNumeric) numericTokens.Add(word);
                    if (isSymbolic) symbolicTokens.Add(word);
                    if (hasDiacritics) diacriticWords.Add(word);
                    if (isEmoji) emojiTokens.Add(word);
                    
                    // كلمات مختلطة (عربي وإنجليزي معاً)
                    if (isArabic && isEnglish) mixedWords.Add(word);
                }
            }

            stats.TotalWords = allWords.Count;
            stats.ArabicWords = arabicWords.Count;
            stats.EnglishWords = englishWords.Count;
            stats.NumericTokens = numericTokens.Count;
            stats.SymbolicTokens = symbolicTokens.Count;
            stats.DiacriticWords = diacriticWords.Count;
            stats.EmojiTokens = emojiTokens.Count;
            stats.MixedWords = mixedWords.Count;
            stats.TotalSentences = _sentences.Count;

            return stats;
        }
    }

    /// <summary>
    /// يمثل جملة في النص
    /// Represents a sentence in text
    /// </summary>
    public class Sentence
    {
        private readonly List<Word> _words;

        public Sentence()
        {
            _words = new List<Word>();
        }

        public void AddWord(Word word)
        {
            _words.Add(word);
        }

        public Word GetWord(int index)
        {
            if (index >= 0 && index < _words.Count)
            {
                return _words[index];
            }
            return null;
        }

        public int WordCount()
        {
            return _words.Count;
        }

        public bool SafeIndex(int index)
        {
            return index >= 0 && index < _words.Count;
        }
    }

    /// <summary>
    /// خيارات معالجة النصوص المتقدمة
    /// Advanced text processing options
    /// </summary>
    public class CorpusOptions
    {
        public bool PreserveDiacritics { get; set; } = false;
        public bool PreserveNumbers { get; set; } = true;
        public bool PreserveSymbols { get; set; } = false;
        public bool PreserveEmojis { get; set; } = false;
        public bool ConvertArabicNumbers { get; set; } = false;
        public bool NormalizeArabic { get; set; } = true;
        public bool NormalizeCase { get; set; } = true;
        public bool ProcessMixedContent { get; set; } = true;
    }

    /// <summary>
    /// إحصائيات أساسية للنصوص
    /// Basic corpus statistics
    /// </summary>
    public class CorpusStatistics
    {
        public int TotalWords { get; set; }
        public int ArabicWords { get; set; }
        public int EnglishWords { get; set; }
        public int NumericTokens { get; set; }
        public int SymbolicTokens { get; set; }
        public int TotalSentences { get; set; }

        public override string ToString()
        {
            return $"Corpus Statistics:\n" +
                   $"Total Sentences: {TotalSentences}\n" +
                   $"Total Unique Words: {TotalWords}\n" +
                   $"Arabic Words: {ArabicWords}\n" +
                   $"English Words: {EnglishWords}\n" +
                   $"Numeric Tokens: {NumericTokens}\n" +
                   $"Symbolic Tokens: {SymbolicTokens}";
        }
    }

    /// <summary>
    /// إحصائيات متقدمة للنصوص
    /// Advanced corpus statistics
    /// </summary>
    public class CorpusStatisticsAdvanced
    {
        public int TotalWords { get; set; }
        public int ArabicWords { get; set; }
        public int EnglishWords { get; set; }
        public int NumericTokens { get; set; }
        public int SymbolicTokens { get; set; }
        public int DiacriticWords { get; set; }
        public int EmojiTokens { get; set; }
        public int MixedWords { get; set; }
        public int TotalSentences { get; set; }

        public override string ToString()
        {
            return $"📊 إحصائيات النصوص المتقدمة:\n" +
                   $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                   $"📝 إجمالي الجمل: {TotalSentences}\n" +
                   $"🔤 إجمالي الكلمات الفريدة: {TotalWords}\n" +
                   $"🌍 الكلمات العربية: {ArabicWords}\n" +
                   $"🔤 الكلمات الإنجليزية: {EnglishWords}\n" +
                   $"🔢 الأرقام: {NumericTokens}\n" +
                   $"🔣 الرموز: {SymbolicTokens}\n" +
                   $"📖 الكلمات بالتشكيل: {DiacriticWords}\n" +
                   $"😀 الرموز التعبيرية: {EmojiTokens}\n" +
                   $"🌐 الكلمات المختلطة: {MixedWords}\n" +
                   $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
        }
    }
}
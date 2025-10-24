using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Linq;

namespace TextAnalysisSystem.Corpus
{
    /// <summary>
    /// معالج شامل للرموز والإيموجيز والنصوص الخاصة
    /// Comprehensive processor for symbols, emojis, and special text
    /// </summary>
    public class SymbolProcessor
    {
        #region Constants and Categories

        // Emojis Categories
        private static readonly string[] FACE_EMOJIS = {
            "😀", "😃", "😄", "😁", "😆", "😅", "😂", "🤣", "😊", "😇",
            "🙂", "🙃", "😉", "😌", "😍", "🥰", "😘", "😗", "😙", "😚",
            "😋", "😛", "😜", "🤪", "😝", "🤑", "🤗", "🤭", "🤫", "🤔",
            "😐", "😑", "😶", "🙄", "😏", "😣", "😥", "😮", "🤐", "😯",
            "😪", "😫", "😴", "😌", "😛", "😜", "😝", "🤤", "😒", "😓",
            "😔", "😕", "🙃", "🤑", "😲", "☹️", "🙁", "😖", "😞", "😟",
            "😤", "😢", "😭", "😦", "😧", "😨", "😩", "🤯", "😬", "😰",
            "😱", "😳", "🥵", "🥶", "😶‍🌫️", "😱", "😨", "😰", "😥", "😓"
        };

        private static readonly string[] ANIMAL_EMOJIS = {
            "🐱", "🐈", "🐈‍⬛", "🐶", "🐕", "🦮", "🐕‍🦺", "🐩", "🐺", "🦊",
            "🦝", "🐻", "🐻‍❄️", "🐼", "🦘", "🦡", "🐨", "🐯", "🦁", "🐮",
            "🐷", "🐖", "🐗", "🐽", "🐸", "🐵", "🙈", "🙉", "🙊", "🐒",
            "🐔", "🐓", "🐣", "🐤", "🐥", "🐦", "🐧", "🕊️", "🦅", "🦆",
            "🦢", "🦉", "🦤", "🪶", "🦩", "🦚", "🦜", "🐢", "🐍", "🦎",
            "🦖", "🦕", "🐙", "🦑", "🦐", "🦞", "🦀", "🦡", "🐡", "🐠"
        };

        private static readonly string[] FOOD_EMOJIS = {
            "🍎", "🍏", "🍊", "🍋", "🍌", "🍉", "🍇", "🍓", "🫐", "🍈",
            "🍒", "🍑", "🥭", "🍍", "🥥", "🥝", "🍅", "🍆", "🥑", "🥦",
            "🥬", "🥒", "🌶️", "🫑", "🌽", "🥕", "🫒", "🧄", "🧅", "🥔",
            "🍠", "🥐", "🥯", "🍞", "🥖", "🥨", "🧀", "🥚", "🍳", "🧈",
            "🥞", "🧇", "🥓", "🥩", "🍗", "🍖", "🦴", "🌭", "🍔", "🍟",
            "🍕", "🥪", "🥙", "🧆", "🌮", "🌯", "🫔", "🥗", "🥘", "🫕"
        };

        private static readonly string[] TRANSPORT_EMOJIS = {
            "🚗", "🚕", "🚙", "🚌", "🚎", "🏎️", "🚓", "🚑", "🚒", "🚐",
            "🛻", "🚚", "🚛", "🚜", "🏍️", "🛵", "🚲", "🛴", "🛹", "🛼",
            "🚁", "🛸", "🚀", "✈️", "🛩️", "🛫", "🛬", "🪂", "⛵", "🚤",
            "🛥️", "🛳️", "⛴️", "🚢", "⚓", "🪝", "⛽", "🚧", "🚨", "🚥",
            "🚦", "🚏", "🗺️", "🗿", "🗽", "🗼", "🏰", "🏯", "🏟️", "🎡"
        };

        // Mathematical Symbols
        private static readonly string[] MATH_SYMBOLS = {
            "+", "-", "×", "÷", "=", "≠", "≈", "≡", "≤", "≥",
            "<", ">", "∈", "∉", "⊂", "⊃", "⊆", "⊇", "∪", "∩",
            "∧", "∨", "¬", "→", "↔", "⇒", "⇔", "∀", "∃", "∄",
            "∅", "∆", "∇", "∑", "∏", "∫", "∞", "π", "√", "∛",
            "∜", "∂", "±", "∓", "‰", "′", "″", "‴", "‵", "‶"
        };

        // Currency Symbols
        private static readonly string[] CURRENCY_SYMBOLS = {
            "$", "€", "£", "¥", "₹", "₽", "₺", "₩", "₪", "₫",
            "₡", "₦", "₨", "₱", "₴", "₸", "₼", "₾", "₿", "¢",
            "د.إ.", "د.ك.", "د.ج.", "ر.س.", "ر.ق.", "ر.ع.", "ر.ي.", "ل.س.",
            "ل.ل.", "د.ت.", "د.م.", "م.د.", "ج.م.", "ل.د.", "س.ق.", "ب.د.",
            "ر.ع.د.", "ر.ي.ع.", "ر.ي.س.", "ر.ي.ق.", "ر.ي.ك.", "ر.ي.ل.", "ر.ي.م."
        };

        // Arabic Punctuation
        private static readonly string[] ARABIC_PUNCTUATION = {
            "،", "؛", "؟", "«", "»", "‹", "›", "'", """, """, "—", "–", "…", "•"
        };

        // Technical Symbols
        private static readonly string[] TECHNICAL_SYMBOLS = {
            "@", "#", "$", "%", "^", "&", "*", "(", ")", "_", "-", "+", "=",
            "{", "}", "[", "]", "|", "\\", ":", ";", "\"", "'", "<", ">", ",", ".", "?", "/",
            "~", "`", "!", "€", "£", "¥", "₹", "₽", "₺", "₩", "₪", "₫", "₡", "₦", "₨", "₱", "₴", "₸"
        };

        #endregion

        #region Properties

        public Dictionary<string, int> SymbolCounts { get; private set; }
        public Dictionary<string, int> EmojiCounts { get; private set; }
        public Dictionary<string, int> PunctuationCounts { get; private set; }
        public Dictionary<string, int> MathSymbolCounts { get; private set; }
        public Dictionary<string, int> CurrencyCounts { get; private set; }
        public Dictionary<string, int> TechnicalSymbolCounts { get; private set; }

        #endregion

        #region Constructor

        public SymbolProcessor()
        {
            InitializeCounters();
        }

        private void InitializeCounters()
        {
            SymbolCounts = new Dictionary<string, int>();
            EmojiCounts = new Dictionary<string, int>();
            PunctuationCounts = new Dictionary<string, int>();
            MathSymbolCounts = new Dictionary<string, int>();
            CurrencyCounts = new Dictionary<string, int>();
            TechnicalSymbolCounts = new Dictionary<string, int>();
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// تحليل النص بالكامل واستخراج جميع الرموز
        /// Analyze text completely and extract all symbols
        /// </summary>
        public void AnalyzeText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return;

            InitializeCounters();

            // Extract and count different types of symbols
            ExtractEmojis(text);
            ExtractMathSymbols(text);
            ExtractCurrencySymbols(text);
            ExtractArabicPunctuation(text);
            ExtractTechnicalSymbols(text);
            ExtractAllSymbols(text);
        }

        /// <summary>
        /// استخراج الإيموجيز من النص
        /// Extract emojis from text
        /// </summary>
        public List<string> ExtractEmojis(string text)
        {
            var emojis = new List<string>();
            if (string.IsNullOrEmpty(text))
                return emojis;

            // Unicode range for emojis
            var emojiRegex = new Regex(@"[\u1F600-\u1F64F]|[\u1F300-\u1F5FF]|[\u1F680-\u1F6FF]|[\u1F1E0-\u1F1FF]|[\u2600-\u26FF]|[\u2700-\u27BF]");
            var matches = emojiRegex.Matches(text);

            foreach (Match match in matches)
            {
                string emoji = match.Value;
                emojis.Add(emoji);
                
                // Count by category
                if (FACE_EMOJIS.Contains(emoji))
                    IncrementCount(EmojiCounts, "Faces");
                else if (ANIMAL_EMOJIS.Contains(emoji))
                    IncrementCount(EmojiCounts, "Animals");
                else if (FOOD_EMOJIS.Contains(emoji))
                    IncrementCount(EmojiCounts, "Food");
                else if (TRANSPORT_EMOJIS.Contains(emoji))
                    IncrementCount(EmojiCounts, "Transport");
                else
                    IncrementCount(EmojiCounts, "Other");

                IncrementCount(EmojiCounts, emoji);
            }

            return emojis;
        }

        /// <summary>
        /// استخراج الرموز الرياضية
        /// Extract mathematical symbols
        /// </summary>
        public List<string> ExtractMathSymbols(string text)
        {
            var symbols = new List<string>();
            if (string.IsNullOrEmpty(text))
                return symbols;

            foreach (string symbol in MATH_SYMBOLS)
            {
                int count = CountOccurrences(text, symbol);
                if (count > 0)
                {
                    symbols.Add(symbol);
                    MathSymbolCounts[symbol] = count;
                }
            }

            return symbols;
        }

        /// <summary>
        /// استخراج رموز العملات
        /// Extract currency symbols
        /// </summary>
        public List<string> ExtractCurrencySymbols(string text)
        {
            var symbols = new List<string>();
            if (string.IsNullOrEmpty(text))
                return symbols;

            foreach (string symbol in CURRENCY_SYMBOLS)
            {
                int count = CountOccurrences(text, symbol);
                if (count > 0)
                {
                    symbols.Add(symbol);
                    CurrencyCounts[symbol] = count;
                }
            }

            return symbols;
        }

        /// <summary>
        /// استخراج علامات الترقيم العربية
        /// Extract Arabic punctuation
        /// </summary>
        public List<string> ExtractArabicPunctuation(string text)
        {
            var punctuation = new List<string>();
            if (string.IsNullOrEmpty(text))
                return punctuation;

            foreach (string punct in ARABIC_PUNCTUATION)
            {
                int count = CountOccurrences(text, punct);
                if (count > 0)
                {
                    punctuation.Add(punct);
                    PunctuationCounts[punct] = count;
                }
            }

            return punctuation;
        }

        /// <summary>
        /// استخراج الرموز التقنية
        /// Extract technical symbols
        /// </summary>
        public List<string> ExtractTechnicalSymbols(string text)
        {
            var symbols = new List<string>();
            if (string.IsNullOrEmpty(text))
                return symbols;

            foreach (string symbol in TECHNICAL_SYMBOLS)
            {
                int count = CountOccurrences(text, symbol);
                if (count > 0)
                {
                    symbols.Add(symbol);
                    TechnicalSymbolCounts[symbol] = count;
                }
            }

            return symbols;
        }

        /// <summary>
        /// استخراج جميع الرموز من النص
        /// Extract all symbols from text
        /// </summary>
        public Dictionary<string, int> ExtractAllSymbols(string text)
        {
            var allSymbols = new Dictionary<string, int>();
            if (string.IsNullOrEmpty(text))
                return allSymbols;

            // Extract all non-alphanumeric characters
            var symbolRegex = new Regex(@"[^\w\s\u0600-\u06FF]");
            var matches = symbolRegex.Matches(text);

            foreach (Match match in matches)
            {
                string symbol = match.Value;
                IncrementCount(allSymbols, symbol);
                IncrementCount(SymbolCounts, symbol);
            }

            return allSymbols;
        }

        /// <summary>
        /// تنظيف الرموز من النص
        /// Clean symbols from text
        /// </summary>
        public string CleanSymbols(string text, bool keepEmojis = false, bool keepPunctuation = false)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            string result = text;

            if (!keepEmojis)
            {
                // Remove emojis
                var emojiRegex = new Regex(@"[\u1F600-\u1F64F]|[\u1F300-\u1F5FF]|[\u1F680-\u1F6FF]|[\u1F1E0-\u1F1FF]|[\u2600-\u26FF]|[\u2700-\u27BF]");
                result = emojiRegex.Replace(result, "");
            }

            if (!keepPunctuation)
            {
                // Remove punctuation
                var punctuationRegex = new Regex(@"[^\w\s\u0600-\u06FF]");
                result = punctuationRegex.Replace(result, " ");
            }

            // Clean up multiple spaces
            result = Regex.Replace(result, @"\s+", " ").Trim();

            return result;
        }

        /// <summary>
        /// استبدال الرموز ببدائل نصية
        /// Replace symbols with text alternatives
        /// </summary>
        public string ReplaceSymbolsWithText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            var replacements = new Dictionary<string, string>
            {
                { "&", "and" },
                { "@", "at" },
                { "#", "hash" },
                { "$", "dollar" },
                { "%", "percent" },
                { "*", "star" },
                { "+", "plus" },
                { "=", "equals" },
                { "<", "less than" },
                { ">", "greater than" },
                { "€", "euro" },
                { "£", "pound" },
                { "¥", "yen" },
                { "₹", "rupee" },
                { "،", "comma_arabic" },
                { "؛", "semicolon_arabic" },
                { "؟", "question_arabic" }
            };

            string result = text;
            foreach (var replacement in replacements)
            {
                result = result.Replace(replacement.Key, $" {replacement.Value} ");
            }

            // Clean up multiple spaces
            result = Regex.Replace(result, @"\s+", " ").Trim();

            return result;
        }

        /// <summary>
        /// الحصول على إحصائيات الرموز
        /// Get symbol statistics
        /// </summary>
        public SymbolStatistics GetStatistics()
        {
            return new SymbolStatistics
            {
                TotalSymbols = SymbolCounts.Values.Sum(),
                TotalEmojis = EmojiCounts.Where(kvp => !IsCategoryKey(kvp.Key)).Sum(kvp => kvp.Value),
                TotalMathSymbols = MathSymbolCounts.Values.Sum(),
                TotalCurrencySymbols = CurrencyCounts.Values.Sum(),
                TotalPunctuation = PunctuationCounts.Values.Sum(),
                TotalTechnicalSymbols = TechnicalSymbolCounts.Values.Sum(),
                UniqueSymbols = SymbolCounts.Count,
                UniqueEmojis = EmojiCounts.Count(kvp => !IsCategoryKey(kvp.Key)),
                MostCommonSymbol = GetMostCommonSymbol(),
                EmojiCategories = GetEmojiCategories()
            };
        }

        /// <summary>
        /// تصدير النتائج إلى نص
        /// Export results to text
        /// </summary>
        public string ExportResults()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== Symbol Processing Results ===");
            sb.AppendLine("=== نتائج معالجة الرموز ===");
            sb.AppendLine();

            // Overall statistics
            var stats = GetStatistics();
            sb.AppendLine("Overall Statistics / الإحصائيات العامة:");
            sb.AppendLine($"Total Symbols / إجمالي الرموز: {stats.TotalSymbols}");
            sb.AppendLine($"Total Emojis / إجمالي الإيموجيز: {stats.TotalEmojis}");
            sb.AppendLine($"Total Math Symbols / إجمالي الرموز الرياضية: {stats.TotalMathSymbols}");
            sb.AppendLine($"Total Currency Symbols / إجمالي رموز العملات: {stats.TotalCurrencySymbols}");
            sb.AppendLine($"Total Punctuation / إجمالي علامات الترقيم: {stats.TotalPunctuation}");
            sb.AppendLine($"Total Technical Symbols / إجمالي الرموز التقنية: {stats.TotalTechnicalSymbols}");
            sb.AppendLine();

            // Emoji categories
            sb.AppendLine("Emoji Categories / فئات الإيموجيز:");
            foreach (var category in stats.EmojiCategories)
            {
                sb.AppendLine($"  {category.Key}: {category.Value}");
            }
            sb.AppendLine();

            // Most common symbols
            if (!string.IsNullOrEmpty(stats.MostCommonSymbol))
            {
                sb.AppendLine($"Most Common Symbol / الرمز الأكثر شيوعاً: {stats.MostCommonSymbol} ({SymbolCounts[stats.MostCommonSymbol]} times)");
                sb.AppendLine();
            }

            // Detailed symbol counts
            if (SymbolCounts.Any())
            {
                sb.AppendLine("Symbol Details / تفاصيل الرموز:");
                foreach (var symbol in SymbolCounts.OrderByDescending(kvp => kvp.Value).Take(20))
                {
                    sb.AppendLine($"  {symbol.Key}: {symbol.Value}");
                }
                sb.AppendLine();
            }

            // Currency symbols
            if (CurrencyCounts.Any())
            {
                sb.AppendLine("Currency Symbols / رموز العملات:");
                foreach (var currency in CurrencyCounts.OrderByDescending(kvp => kvp.Value))
                {
                    sb.AppendLine($"  {currency.Key}: {currency.Value}");
                }
                sb.AppendLine();
            }

            // Math symbols
            if (MathSymbolCounts.Any())
            {
                sb.AppendLine("Mathematical Symbols / الرموز الرياضية:");
                foreach (var math in MathSymbolCounts.OrderByDescending(kvp => kvp.Value))
                {
                    sb.AppendLine($"  {math.Key}: {math.Value}");
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

        #endregion

        #region Private Helper Methods

        private int CountOccurrences(string text, string symbol)
        {
            int count = 0;
            int index = 0;
            
            while ((index = text.IndexOf(symbol, index, StringComparison.Ordinal)) != -1)
            {
                count++;
                index += symbol.Length;
            }
            
            return count;
        }

        private void IncrementCount(Dictionary<string, int> dictionary, string key)
        {
            if (dictionary.ContainsKey(key))
                dictionary[key]++;
            else
                dictionary[key] = 1;
        }

        private bool IsCategoryKey(string key)
        {
            return key == "Faces" || key == "Animals" || key == "Food" || 
                   key == "Transport" || key == "Other";
        }

        private string GetMostCommonSymbol()
        {
            return SymbolCounts.OrderByDescending(kvp => kvp.Value).FirstOrDefault().Key;
        }

        private Dictionary<string, int> GetEmojiCategories()
        {
            return EmojiCounts.Where(kvp => IsCategoryKey(kvp.Key))
                             .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }

        #endregion
    }

    /// <summary>
    /// فئة لحفظ إحصائيات الرموز
    /// Class to store symbol statistics
    /// </summary>
    public class SymbolStatistics
    {
        public int TotalSymbols { get; set; }
        public int TotalEmojis { get; set; }
        public int TotalMathSymbols { get; set; }
        public int TotalCurrencySymbols { get; set; }
        public int TotalPunctuation { get; set; }
        public int TotalTechnicalSymbols { get; set; }
        public int UniqueSymbols { get; set; }
        public int UniqueEmojis { get; set; }
        public string MostCommonSymbol { get; set; }
        public Dictionary<string, int> EmojiCategories { get; set; } = new Dictionary<string, int>();
    }
}
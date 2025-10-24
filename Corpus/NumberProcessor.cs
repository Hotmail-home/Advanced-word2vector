using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace TextAnalysisSystem.Corpus
{
    /// <summary>
    /// معالج متخصص للأرقام العربية والإنجليزية
    /// </summary>
    public class NumberProcessor
    {
        // خرائط التحويل بين الأرقام العربية والغربية
        private static readonly Dictionary<char, char> ArabicToWestern = new Dictionary<char, char>
        {
            {'٠', '0'}, {'١', '1'}, {'٢', '2'}, {'٣', '3'}, {'٤', '4'},
            {'٥', '5'}, {'٦', '6'}, {'٧', '7'}, {'٨', '8'}, {'٩', '9'}
        };

        private static readonly Dictionary<char, char> WesternToArabic = new Dictionary<char, char>
        {
            {'0', '٠'}, {'1', '١'}, {'2', '٢'}, {'3', '٣'}, {'4', '٤'},
            {'5', '٥'}, {'6', '٦'}, {'7', '٧'}, {'8', '٨'}, {'9', '٩'}
        };

        // أرقام هندية قديمة
        private static readonly Dictionary<char, char> HindiToWestern = new Dictionary<char, char>
        {
            {'०', '0'}, {'१', '1'}, {'२', '2'}, {'३', '3'}, {'४', '4'},
            {'५', '5'}, {'६', '6'}, {'७', '7'}, {'८', '8'}, {'९', '9'}
        };

        // أرقام فارسية
        private static readonly Dictionary<char, char> PersianToWestern = new Dictionary<char, char>
        {
            {'۰', '0'}, {'۱', '1'}, {'۲', '2'}, {'۳', '3'}, {'۴', '4'},
            {'۵', '5'}, {'۶', '6'}, {'۷', '7'}, {'۸', '8'}, {'۹', '9'}
        };

        /// <summary>
        /// تحويل جميع أنواع الأرقام إلى الأرقام الغربية
        /// </summary>
        public static string ConvertToWesternNumbers(string text)
        {
            var result = new StringBuilder();
            
            foreach (char c in text)
            {
                if (ArabicToWestern.ContainsKey(c))
                    result.Append(ArabicToWestern[c]);
                else if (HindiToWestern.ContainsKey(c))
                    result.Append(HindiToWestern[c]);
                else if (PersianToWestern.ContainsKey(c))
                    result.Append(PersianToWestern[c]);
                else
                    result.Append(c);
            }
            
            return result.ToString();
        }

        /// <summary>
        /// تحويل الأرقام الغربية إلى أرقام عربية
        /// </summary>
        public static string ConvertToArabicNumbers(string text)
        {
            var result = new StringBuilder();
            
            foreach (char c in text)
            {
                if (WesternToArabic.ContainsKey(c))
                    result.Append(WesternToArabic[c]);
                else
                    result.Append(c);
            }
            
            return result.ToString();
        }

        /// <summary>
        /// استخراج جميع الأرقام من النص
        /// </summary>
        public static List<string> ExtractNumbers(string text)
        {
            var numbers = new List<string>();
            var matches = Regex.Matches(text, @"[\p{N}]+");
            
            foreach (Match match in matches)
            {
                numbers.Add(match.Value);
            }
            
            return numbers;
        }

        /// <summary>
        /// التحقق مما إذا كان النص يحتوي على أرقام عربية
        /// </summary>
        public static bool ContainsArabicNumbers(string text)
        {
            foreach (char c in text)
            {
                if (ArabicToWestern.ContainsKey(c))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// التحقق مما إذا كان النص يحتوي على أرقام غربية
        /// </summary>
        public static bool ContainsWesternNumbers(string text)
        {
            return Regex.IsMatch(text, @"[0-9]");
        }

        /// <summary>
        /// تحويل الأرقام المكتوبة بالحروف إلى أرقام رقمية (عربي)
        /// </summary>
        public static int ConvertArabicWordsToNumbers(string arabicNumberWord)
        {
            var numberWords = new Dictionary<string, int>
            {
                {"صفر", 0}, {"واحد", 1}, {"اثنان", 2}, {"ثلاثة", 3}, {"أربعة", 4},
                {"خمسة", 5}, {"ستة", 6}, {"سبعة", 7}, {"ثمانية", 8}, {"تسعة", 9},
                {"عشرة", 10}, {"عشرون", 20}, {"ثلاثون", 30}, {"أربعون", 40},
                {"خمسون", 50}, {"ستون", 60}, {"سبعون", 70}, {"ثمانون", 80},
                {"تسعون", 90}, {"مئة", 100}, {"مائة", 100}, {"ألف", 1000}
            };

            var result = 0;
            var words = arabicNumberWord.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in words)
            {
                if (numberWords.ContainsKey(word))
                {
                    result += numberWords[word];
                }
            }

            return result;
        }

        /// <summary>
        /// تحويل الأرقام المكتوبة بالحروف إلى أرقام رقمية (إنجليزي)
        /// </summary>
        public static int ConvertEnglishWordsToNumbers(string englishNumberWord)
        {
            var numberWords = new Dictionary<string, int>
            {
                {"zero", 0}, {"one", 1}, {"two", 2}, {"three", 3}, {"four", 4},
                {"five", 5}, {"six", 6}, {"seven", 7}, {"eight", 8}, {"nine", 9},
                {"ten", 10}, {"eleven", 11}, {"twelve", 12}, {"thirteen", 13}, {"fourteen", 14},
                {"fifteen", 15}, {"sixteen", 16}, {"seventeen", 17}, {"eighteen", 18}, {"nineteen", 19},
                {"twenty", 20}, {"thirty", 30}, {"forty", 40}, {"fifty", 50},
                {"sixty", 60}, {"seventy", 70}, {"eighty", 80}, {"ninety", 90},
                {"hundred", 100}, {"thousand", 1000}, {"million", 1000000}
            };

            var result = 0;
            var words = englishNumberWord.ToLower().Split(new[] { ' ', '-', ',' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in words)
            {
                if (numberWords.ContainsKey(word))
                {
                    result += numberWords[word];
                }
            }

            return result;
        }

        /// <summary>
        /// تنسيق الأرقام حسب اللغة المطلوبة
        /// </summary>
        public static string FormatNumber(string number, NumberFormat format)
        {
            switch (format)
            {
                case NumberFormat.Western:
                    return ConvertToWesternNumbers(number);
                case NumberFormat.Arabic:
                    return ConvertToArabicNumbers(number);
                case NumberFormat.Mixed:
                    return ContainsArabicNumbers(number) ? number : ConvertToArabicNumbers(number);
                default:
                    return number;
            }
        }

        /// <summary>
        /// تحليل الأرقام في النص وإرجاع معلومات مفصلة
        /// </summary>
        public static NumberAnalysis AnalyzeNumbers(string text)
        {
            var analysis = new NumberAnalysis();
            var allNumbers = ExtractNumbers(text);

            foreach (var number in allNumbers)
            {
                var converted = ConvertToWesternNumbers(number);
                if (int.TryParse(converted, out int numValue))
                {
                    analysis.TotalNumbers++;
                    
                    if (ContainsArabicNumbers(number))
                        analysis.ArabicNumbers++;
                    else
                        analysis.WesternNumbers++;

                    if (numValue > 0)
                        analysis.PositiveNumbers++;
                    else if (numValue < 0)
                        analysis.NegativeNumbers++;
                    else
                        analysis.ZeroNumbers++;

                    if (numValue % 2 == 0)
                        analysis.EvenNumbers++;
                    else
                        analysis.OddNumbers++;
                }
            }

            return analysis;
        }
    }

    /// <summary>
    /// تنسيقات الأرقام المدعومة
    /// </summary>
    public enum NumberFormat
    {
        Western,
        Arabic,
        Mixed
    }

    /// <summary>
    /// تحليل الأرقام في النص
    /// </summary>
    public class NumberAnalysis
    {
        public int TotalNumbers { get; set; }
        public int ArabicNumbers { get; set; }
        public int WesternNumbers { get; set; }
        public int PositiveNumbers { get; set; }
        public int NegativeNumbers { get; set; }
        public int ZeroNumbers { get; set; }
        public int EvenNumbers { get; set; }
        public int OddNumbers { get; set; }

        public override string ToString()
        {
            return $"🔢 تحليل الأرقام:\n" +
                   $"━━━━━━━━━━━━━━━━━━━━\n" +
                   $"📊 إجمالي الأرقام: {TotalNumbers}\n" +
                   $"🌍 أرقام عربية: {ArabicNumbers}\n" +
                   $"🔤 أرقام غربية: {WesternNumbers}\n" +
                   $"➕ أرقام موجبة: {PositiveNumbers}\n" +
                   $"➖ أرقام سالبة: {NegativeNumbers}\n" +
                   $"⭕ أصفار: {ZeroNumbers}\n" +
                   $"🔢 أرقام زوجية: {EvenNumbers}\n" +
                   $"🔢 أرقام فردية: {OddNumbers}\n" +
                   $"━━━━━━━━━━━━━━━━━━━━";
        }
    }
}
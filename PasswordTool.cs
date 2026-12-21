using System;
using System.Text;
using System.Security.Cryptography;

namespace PasswordTool
{
    class Program
    {
        private static readonly string UpperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private static readonly string LowerChars = "abcdefghijklmnopqrstuvwxyz";
        private static readonly string DigitChars = "0123456789";
        private static readonly string SymbolChars = "!@#$%^&*()-_=+[]{}|;:,.<>?";

        static void Main(string[] args)
        {
            try
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.InputEncoding = Encoding.UTF8;
            }
            catch
            {
                // Fallback if encoding cannot be set
            }

            try
            {
                Console.Title = "Password Tool - Analyser & Generator";
            }
            catch
            {
                // Ignore if title cannot be set
            }

            bool running = true;
            while (running)
            {
                SafeClear();
                DrawBanner();
                DrawMainMenu();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("  Choose an option: ");
                Console.ResetColor();
                string choice = Console.ReadLine();
                if (choice == null) choice = "";
                choice = choice.Trim();

                switch (choice)
                {
                    case "1":
                        RunAnalyzer();
                        break;
                    case "2":
                        RunGenerator();
                        break;
                    case "3":
                        RunQuickGenerate();
                        break;
                    case "4":
                        running = false;
                        ExitScreen();
                        break;
                    default:
                        ShowMessage("Invalid option. Please choose 1-4.", ConsoleColor.Red);
                        Pause();
                        break;
                }
            }
        }

        static void SafeClear()
        {
            try
            {
                Console.Clear();
            }
            catch
            {
                // Console.Clear can fail when output is redirected; fall back to spacing
                Console.WriteLine();
                Console.WriteLine();
            }
        }

        static void DrawBanner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine();
            Console.WriteLine("  ╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║                                                          ║");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  ║      █▀█  ▄▀█  █▀  █▀  █ █ █  █▀█  █▀█  █▀▄             ║");
            Console.WriteLine("  ║      █▀▀  █▀█  ▄█  ▄█  ▀▄▀▄▀  █▄█  █▀▄  █▄▀             ║");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ║                                                          ║");
            Console.WriteLine("  ║           Analyser  &  Generator   [C# Console]          ║");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ║                                                          ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        static void DrawMainMenu()
        {
            DrawBox("MAIN MENU", new string[]
            {
                "  [1]  Analyse a password",
                "  [2]  Generate a custom password",
                "  [3]  Quick generate (strong, 16 chars)",
                "  [4]  Exit"
            });
            Console.WriteLine();
        }

        static void DrawBox(string title, string[] lines)
        {
            int width = 60;
            string top = "  ┌─ " + title + " " + new string('─', Math.Max(0, width - title.Length - 5)) + "┐";
            string bottom = "  └" + new string('─', width - 2) + "┘";

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(top);
            foreach (string line in lines)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("  │");
                Console.ForegroundColor = ConsoleColor.Gray;
                string padded = line;
                int visibleLen = line.Length;
                int padding = (width - 2) - visibleLen;
                if (padding < 0) padding = 0;
                Console.Write(padded + new string(' ', padding));
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("│");
            }
            Console.WriteLine(bottom);
            Console.ResetColor();
        }

        static void RunAnalyzer()
        {
            SafeClear();
            DrawBanner();
            DrawSectionHeader("PASSWORD ANALYSER");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("  Enter password to analyse: ");
            Console.ResetColor();

            string password = ReadPasswordMasked();
            Console.WriteLine();

            if (string.IsNullOrEmpty(password))
            {
                ShowMessage("No password entered.", ConsoleColor.Red);
                Pause();
                return;
            }

            Console.WriteLine();
            AnalyzeAndDisplay(password);
            Console.WriteLine();
            Pause();
        }

        static string ReadPasswordMasked()
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                while (true)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Enter)
                    {
                        Console.WriteLine();
                        break;
                    }
                    else if (key.Key == ConsoleKey.Backspace)
                    {
                        if (sb.Length > 0)
                        {
                            sb.Remove(sb.Length - 1, 1);
                            Console.Write("\b \b");
                        }
                    }
                    else if (!char.IsControl(key.KeyChar))
                    {
                        sb.Append(key.KeyChar);
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("*");
                        Console.ResetColor();
                    }
                }
            }
            catch
            {
                // Fallback for non-interactive input
                string line = Console.ReadLine();
                if (line == null) return sb.ToString();
                return line;
            }
            return sb.ToString();
        }

        static void AnalyzeAndDisplay(string password)
        {
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSymbol = false;
            bool hasSpace = false;

            for (int i = 0; i < password.Length; i++)
            {
                char c = password[i];
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else if (c == ' ') hasSpace = true;
                else hasSymbol = true;
            }

            int length = password.Length;
            int varietyCount = 0;
            if (hasUpper) varietyCount++;
            if (hasLower) varietyCount++;
            if (hasDigit) varietyCount++;
            if (hasSymbol) varietyCount++;

            int score = CalculateScore(password, hasUpper, hasLower, hasDigit, hasSymbol, hasSpace);
            string rating = GetRating(score);
            ConsoleColor ratingColor = GetRatingColor(score);

            // Summary box
            DrawBox("ANALYSIS RESULT", new string[]
            {
                string.Format("  Length         : {0} characters", length),
                string.Format("  Uppercase      : {0}", hasUpper ? "Yes" : "No"),
                string.Format("  Lowercase      : {0}", hasLower ? "Yes" : "No"),
                string.Format("  Digits         : {0}", hasDigit ? "Yes" : "No"),
                string.Format("  Symbols        : {0}", hasSymbol ? "Yes" : "No"),
                string.Format("  Character sets : {0} / 4", varietyCount)
            });

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("  Strength:  ");
            DrawStrengthBar(score);
            Console.Write("  ");
            Console.ForegroundColor = ratingColor;
            Console.Write(string.Format("{0} ({1}/100)", rating, score));
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine();

            // Feedback
            string[] tips = GetSuggestions(password, hasUpper, hasLower, hasDigit, hasSymbol);
            DrawBox("FEEDBACK", tips);

            // Crack time estimate
            Console.WriteLine();
            string crackTime = EstimateCrackTime(password, hasUpper, hasLower, hasDigit, hasSymbol);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  Estimated brute-force time (rough): ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(crackTime);
            Console.ResetColor();
        }

        static int CalculateScore(string password, bool hasUpper, bool hasLower, bool hasDigit, bool hasSymbol, bool hasSpace)
        {
            int score = 0;
            int length = password.Length;

            // Length score (up to 40)
            if (length >= 16) score += 40;
            else if (length >= 12) score += 32;
            else if (length >= 10) score += 24;
            else if (length >= 8) score += 16;
            else if (length >= 6) score += 8;
            else score += 4;

            // Variety score (up to 30)
            int variety = 0;
            if (hasUpper) variety++;
            if (hasLower) variety++;
            if (hasDigit) variety++;
            if (hasSymbol) variety++;
            score += variety * 7;
            if (variety >= 4) score += 2;

            // Bonus for mixed content (up to 15)
            if (length >= 8 && variety >= 3) score += 10;
            if (length >= 12 && variety >= 3) score += 5;

            // Uniqueness bonus (up to 10)
            int unique = CountUniqueChars(password);
            double ratio = (double)unique / (double)length;
            if (ratio > 0.85) score += 10;
            else if (ratio > 0.7) score += 7;
            else if (ratio > 0.5) score += 4;

            // Penalties
            if (HasRepeatingChars(password)) score -= 8;
            if (HasSequentialChars(password)) score -= 10;
            if (IsCommonPassword(password)) score -= 35;
            if (IsAllSameChar(password)) score -= 30;
            if (length < 6) score -= 10;
            if (hasSpace) score += 2; // small bonus, spaces can help passphrases

            if (score < 0) score = 0;
            if (score > 100) score = 100;
            return score;
        }

        static int CountUniqueChars(string password)
        {
            bool[] seen = new bool[256];
            int count = 0;
            for (int i = 0; i < password.Length; i++)
            {
                int code = (int)password[i];
                if (code >= 0 && code < 256)
                {
                    if (!seen[code])
                    {
                        seen[code] = true;
                        count++;
                    }
                }
                else
                {
                    // Non-ascii, count as unique conservatively
                    count++;
                }
            }
            return count;
        }

        static bool HasRepeatingChars(string password)
        {
            int repeatCount = 1;
            for (int i = 1; i < password.Length; i++)
            {
                if (password[i] == password[i - 1])
                {
                    repeatCount++;
                    if (repeatCount >= 3) return true;
                }
                else
                {
                    repeatCount = 1;
                }
            }
            return false;
        }

        static bool HasSequentialChars(string password)
        {
            if (password.Length < 4) return false;
            string lower = password.ToLower();
            int ascRun = 1;
            int descRun = 1;
            for (int i = 1; i < lower.Length; i++)
            {
                if ((int)lower[i] == (int)lower[i - 1] + 1)
                {
                    ascRun++;
                    descRun = 1;
                    if (ascRun >= 4) return true;
                }
                else if ((int)lower[i] == (int)lower[i - 1] - 1)
                {
                    descRun++;
                    ascRun = 1;
                    if (descRun >= 4) return true;
                }
                else
                {
                    ascRun = 1;
                    descRun = 1;
                }
            }
            return false;
        }

        static bool IsAllSameChar(string password)
        {
            if (password.Length == 0) return false;
            for (int i = 1; i < password.Length; i++)
            {
                if (password[i] != password[0]) return false;
            }
            return true;
        }

        static bool IsCommonPassword(string password)
        {
            string[] common = new string[]
            {
                "password", "123456", "12345678", "123456789", "12345",
                "qwerty", "abc123", "password1", "111111", "123123",
                "admin", "letmein", "welcome", "monkey", "dragon",
                "iloveyou", "000000", "qwerty123", "1q2w3e4r", "passw0rd"
            };
            string lower = password.ToLower();
            for (int i = 0; i < common.Length; i++)
            {
                if (lower == common[i]) return true;
            }
            // also flag if it contains a common word and is short
            if (lower.Length <= 10)
            {
                for (int i = 0; i < common.Length; i++)
                {
                    if (lower.IndexOf(common[i], StringComparison.OrdinalIgnoreCase) >= 0)
                        return true;
                }
            }
            return false;
        }

        static string GetRating(int score)
        {
            if (score >= 85) return "VERY STRONG";
            if (score >= 70) return "STRONG";
            if (score >= 50) return "FAIR";
            if (score >= 30) return "WEAK";
            return "VERY WEAK";
        }

        static ConsoleColor GetRatingColor(int score)
        {
            if (score >= 85) return ConsoleColor.Green;
            if (score >= 70) return ConsoleColor.Cyan;
            if (score >= 50) return ConsoleColor.Yellow;
            if (score >= 30) return ConsoleColor.DarkYellow;
            return ConsoleColor.Red;
        }

        static void DrawStrengthBar(int score)
        {
            int totalBlocks = 30;
            int filled = (int)Math.Round((score / 100.0) * totalBlocks);
            if (filled < 0) filled = 0;
            if (filled > totalBlocks) filled = totalBlocks;

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("[");
            for (int i = 0; i < totalBlocks; i++)
            {
                if (i < filled)
                {
                    if (score >= 85) Console.ForegroundColor = ConsoleColor.Green;
                    else if (score >= 70) Console.ForegroundColor = ConsoleColor.Cyan;
                    else if (score >= 50) Console.ForegroundColor = ConsoleColor.Yellow;
                    else if (score >= 30) Console.ForegroundColor = ConsoleColor.DarkYellow;
                    else Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("█");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("░");
                }
            }
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("]");
            Console.ResetColor();
        }

        static string[] GetSuggestions(string password, bool hasUpper, bool hasLower, bool hasDigit, bool hasSymbol)
        {
            System.Collections.Generic.List<string> tips = new System.Collections.Generic.List<string>();

            if (password.Length < 8)
                tips.Add("  - Use at least 8 characters (12+ is better).");
            else if (password.Length < 12)
                tips.Add("  - Consider using 12+ characters for stronger security.");

            if (!hasUpper) tips.Add("  - Add uppercase letters (A-Z).");
            if (!hasLower) tips.Add("  - Add lowercase letters (a-z).");
            if (!hasDigit) tips.Add("  - Add digits (0-9).");
            if (!hasSymbol) tips.Add("  - Add symbols (e.g. !@#$%).");

            if (HasRepeatingChars(password))
                tips.Add("  - Avoid repeated characters (e.g. 'aaa').");
            if (HasSequentialChars(password))
                tips.Add("  - Avoid sequences (e.g. 'abcd', '1234').");
            if (IsCommonPassword(password))
                tips.Add("  - Avoid common passwords and dictionary words.");

            if (tips.Count == 0)
            {
                tips.Add("  - Looks good! Your password has strong variety.");
                tips.Add("  - Keep it unique and don't reuse it on other sites.");
            }

            return tips.ToArray();
        }

        static string EstimateCrackTime(string password, bool hasUpper, bool hasLower, bool hasDigit, bool hasSymbol)
        {
            int pool = 0;
            if (hasLower) pool += 26;
            if (hasUpper) pool += 26;
            if (hasDigit) pool += 10;
            if (hasSymbol) pool += 32;
            if (pool == 0) pool = 1;

            // Estimate combinations as double (may overflow conceptually but fine for display)
            double combinations = Math.Pow((double)pool, (double)password.Length);
            // Assume 1 billion guesses per second (fast offline attack)
            double seconds = combinations / 1000000000.0;
            return FormatDuration(seconds);
        }

        static string FormatDuration(double seconds)
        {
            if (seconds < 1) return "Less than a second";
            if (seconds < 60) return string.Format("{0:0} seconds", seconds);
            double minutes = seconds / 60.0;
            if (minutes < 60) return string.Format("{0:0} minutes", minutes);
            double hours = minutes / 60.0;
            if (hours < 24) return string.Format("{0:0} hours", hours);
            double days = hours / 24.0;
            if (days < 30) return string.Format("{0:0} days", days);
            double months = days / 30.0;
            if (months < 12) return string.Format("{0:0} months", months);
            double years = days / 365.0;
            if (years < 1000) return string.Format("{0:0} years", years);
            if (years < 1000000) return string.Format("{0:0,.0} thousand years", years / 1000.0);
            if (years < 1000000000) return string.Format("{0:0,.0} million years", years / 1000000.0);
            return "Centuries (extremely strong)";
        }

        static void RunGenerator()
        {
            SafeClear();
            DrawBanner();
            DrawSectionHeader("PASSWORD GENERATOR");

            int length = PromptForLength();
            if (length < 4)
            {
                ShowMessage("Length too short. Minimum is 4.", ConsoleColor.Red);
                Pause();
                return;
            }
            if (length > 128)
            {
                ShowMessage("Length too large. Maximum is 128.", ConsoleColor.Red);
                Pause();
                return;
            }

            Console.WriteLine();
            bool includeUpper = PromptYesNo("  Include uppercase letters (A-Z)?", true);
            bool includeLower = PromptYesNo("  Include lowercase letters (a-z)?", true);
            bool includeDigits = PromptYesNo("  Include digits (0-9)?", true);
            bool includeSymbols = PromptYesNo("  Include symbols (!@#$...)?", true);

            if (!includeUpper && !includeLower && !includeDigits && !includeSymbols)
            {
                ShowMessage("You must select at least one character set.", ConsoleColor.Red);
                Pause();
                return;
            }

            string password = GeneratePassword(length, includeUpper, includeLower, includeDigits, includeSymbols);

            Console.WriteLine();
            DrawBox("GENERATED PASSWORD", new string[]
            {
                "",
                "  " + password,
                ""
            });

            Console.WriteLine();
            AnalyzeAndDisplay(password);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  Tip: Copy the password now and store it in a safe place.");
            Console.ResetColor();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("  Generate another with same settings? (y/n): ");
            Console.ResetColor();
            string again = Console.ReadLine();
            if (again != null && again.Trim().ToLower() == "y")
            {
                // quick loop for regeneration
                RegenerateLoop(length, includeUpper, includeLower, includeDigits, includeSymbols);
            }

            Pause();
        }

        static void RegenerateLoop(int length, bool includeUpper, bool includeLower, bool includeDigits, bool includeSymbols)
        {
            bool keepGoing = true;
            while (keepGoing)
            {
                string password = GeneratePassword(length, includeUpper, includeLower, includeDigits, includeSymbols);
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("  ──────────────────────────────────────────────────────────");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("  New password: ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(password);
                Console.ResetColor();

                int score = QuickScore(password);
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write("  Strength:     ");
                DrawStrengthBar(score);
                Console.Write("  ");
                Console.ForegroundColor = GetRatingColor(score);
                Console.WriteLine(string.Format("{0} ({1}/100)", GetRating(score), score));
                Console.ResetColor();

                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("  Generate another? (y/n): ");
                Console.ResetColor();
                string again = Console.ReadLine();
                if (again == null || again.Trim().ToLower() != "y")
                {
                    keepGoing = false;
                }
            }
        }

        static int PromptForLength()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("  Enter password length (8-64 recommended): ");
            Console.ResetColor();
            string input = Console.ReadLine();
            int length;
            if (int.TryParse(input, out length))
            {
                return length;
            }
            return 16;
        }

        static bool PromptYesNo(string prompt, bool defaultValue)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(prompt);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            if (defaultValue)
                Console.Write(" [Y/n]: ");
            else
                Console.Write(" [y/N]: ");
            Console.ResetColor();

            string input = Console.ReadLine();
            if (input == null) return defaultValue;
            input = input.Trim().ToLower();
            if (input == "") return defaultValue;
            if (input == "y" || input == "yes") return true;
            if (input == "n" || input == "no") return false;
            return defaultValue;
        }

        static string GeneratePassword(int length, bool includeUpper, bool includeLower, bool includeDigits, bool includeSymbols)
        {
            StringBuilder poolBuilder = new StringBuilder();
            System.Collections.Generic.List<string> requiredSets = new System.Collections.Generic.List<string>();

            if (includeUpper)
            {
                poolBuilder.Append(UpperChars);
                requiredSets.Add(UpperChars);
            }
            if (includeLower)
            {
                poolBuilder.Append(LowerChars);
                requiredSets.Add(LowerChars);
            }
            if (includeDigits)
            {
                poolBuilder.Append(DigitChars);
                requiredSets.Add(DigitChars);
            }
            if (includeSymbols)
            {
                poolBuilder.Append(SymbolChars);
                requiredSets.Add(SymbolChars);
            }

            string pool = poolBuilder.ToString();
            char[] result = new char[length];

            // Ensure at least one character from each selected set
            int index = 0;
            for (int i = 0; i < requiredSets.Count && index < length; i++)
            {
                result[index] = GetRandomChar(requiredSets[i]);
                index++;
            }

            // Fill the rest from the full pool
            for (int i = index; i < length; i++)
            {
                result[i] = GetRandomChar(pool);
            }

            // Shuffle (Fisher-Yates) using cryptographic randomness
            for (int i = result.Length - 1; i > 0; i--)
            {
                int j = GetRandomInt(0, i + 1);
                char temp = result[i];
                result[i] = result[j];
                result[j] = temp;
            }

            return new string(result);
        }

        static char GetRandomChar(string pool)
        {
            int idx = GetRandomInt(0, pool.Length);
            return pool[idx];
        }

        private static readonly object RngLock = new object();
        private static RNGCryptoServiceProvider _rng = null;

        static RNGCryptoServiceProvider GetRng()
        {
            if (_rng == null)
            {
                lock (RngLock)
                {
                    if (_rng == null)
                    {
                        _rng = new RNGCryptoServiceProvider();
                    }
                }
            }
            return _rng;
        }

        static int GetRandomInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive) return minInclusive;
            uint range = (uint)(maxExclusive - minInclusive);
            // Avoid modulo bias
            uint limit = uint.MaxValue - (uint.MaxValue % range);
            uint value;
            byte[] buffer = new byte[4];
            RNGCryptoServiceProvider rng = GetRng();
            do
            {
                rng.GetBytes(buffer);
                value = BitConverter.ToUInt32(buffer, 0);
            } while (value >= limit);
            return (int)(minInclusive + (value % range));
        }

        static int QuickScore(string password)
        {
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSymbol = false;
            bool hasSpace = false;
            for (int i = 0; i < password.Length; i++)
            {
                char c = password[i];
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else if (c == ' ') hasSpace = true;
                else hasSymbol = true;
            }
            return CalculateScore(password, hasUpper, hasLower, hasDigit, hasSymbol, hasSpace);
        }

        static void RunQuickGenerate()
        {
            SafeClear();
            DrawBanner();
            DrawSectionHeader("QUICK GENERATE");

            string password = GeneratePassword(16, true, true, true, true);

            DrawBox("YOUR STRONG PASSWORD", new string[]
            {
                "",
                "  " + password,
                ""
            });

            Console.WriteLine();
            AnalyzeAndDisplay(password);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("  Generate another? (y/n): ");
            Console.ResetColor();
            string again = Console.ReadLine();
            if (again != null && again.Trim().ToLower() == "y")
            {
                RegenerateLoop(16, true, true, true, true);
            }

            Pause();
        }

        static void DrawSectionHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ── " + title + " " + new string('─', Math.Max(0, 52 - title.Length)));
            Console.ResetColor();
            Console.WriteLine();
        }

        static void ShowMessage(string message, ConsoleColor color)
        {
            Console.WriteLine();
            Console.ForegroundColor = color;
            Console.WriteLine("  " + message);
            Console.ResetColor();
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  Press Enter to continue...");
            Console.ResetColor();
            Console.ReadLine();
        }

        static void ExitScreen()
        {
            SafeClear();
            DrawBanner();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  Thank you for using Password Tool.");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  Stay safe. Use strong, unique passwords.");
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}


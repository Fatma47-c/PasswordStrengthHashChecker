namespace PasswordStrengthHashChecker
{
    internal class Program
    {
        static string Mark(bool condition)
        {
            return condition ? "✓" : "✗";
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=== Password Strength + SHA256 ===");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("------------------------------------");
                Console.ResetColor();

                Console.Write("Sifre giriniz:");
                string password = Console.ReadLine() ?? "";

                PasswordAnalyzer analyzer = new PasswordAnalyzer();
                int score = analyzer.CalculateScore(password);
                string level = analyzer.GetLevel(score);
                string tips = analyzer.GetTips(password);

                Console.WriteLine("Score:" + score + "/6");

                if (level == "ZAYIF")
                    Console.ForegroundColor = ConsoleColor.Red;
                else if (level == "ORTA")
                    Console.ForegroundColor = ConsoleColor.Yellow;
                else if (level == "GUCLU")
                    Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Level:" + level);
                Console.ResetColor();

                Console.WriteLine("Tips:\n" + tips);
                bool hasLower = password.Any(char.IsLower);
                bool hasUpper = password.Any(char.IsUpper);
                bool hasDigit = password.Any(char.IsDigit);
                bool hasSymbol = !password.All(char.IsLetterOrDigit);
                bool len8 = password.Length >= 8;
                bool len12 = password.Length >= 12;
                Console.WriteLine("\n--- Kontrol Listesi ---");
                Console.WriteLine("Kucuk harf var mi?: " + Mark(hasLower));
                Console.WriteLine("Buyuk harf var mi?: " + Mark(hasUpper));
                Console.WriteLine("Rakam var mi?: " + Mark(hasDigit));
                Console.WriteLine("Ozel karakter var mi?: " + Mark(hasSymbol));
                Console.WriteLine("Uzunluk >= 8 mi?: " + Mark(len8));
                Console.WriteLine("Uzunluk >= 12 mi?: " + Mark(len12));

                string hash = HashHelper.ToSha256(password);
                Console.WriteLine("\nSHA256 Hash:");
                Console.WriteLine(hash);

                Console.Write("\nYeni bir sifre denemek ister misiniz? (E/H): ");
                string again = (Console.ReadLine() ?? "").ToUpper();

                if (again != "E")
                    break;

                Console.Clear();
            }
        }
    }
}

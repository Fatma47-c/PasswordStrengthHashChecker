using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordStrengthHashChecker
{
    internal class PasswordAnalyzer
    {
        public int CalculateScore(string password)
        {
            int score = 0;
            bool hasLower = false;
            bool hasUpper = false;
            bool hasDigit = false;
            bool hasSymbol = false;

            foreach (char c in password)
            {
                if (char.IsLower(c))
                    hasLower = true;
                else if (char.IsUpper(c))
                    hasUpper = true;
                else if (char.IsDigit(c))
                    hasDigit = true;
                else
                    hasSymbol = true;
            }

            if (hasLower) score++;
            if (hasUpper) score++;
            if (hasDigit) score++;
            if (hasSymbol) score++;

            if (password.Length >= 8)
                score++;

            if (password.Length >= 12)
                score++;

            return score;
        }

        public string GetLevel(int score)
        {
            if(score <= 2)
                return "ZAYIF";
            else if (score <= 4)
                return "ORTA";
            else
                return "GUCLU";
        }

        public string GetTips(string password)
        {
            string tips = "";

            if (password.Length < 8)
                tips += "- En az 8 karakter kullan.\n";
            if (!password.Any(char.IsLower))
                tips += "- Kucuk harf ekle.\n";
            if (!password.Any(char.IsUpper))
                tips += "- Buyuk harf ekle.\n";
            if (!password.Any(char.IsDigit))
                tips += "- Rakam ekle.\n";
            if (password.All(char.IsLetterOrDigit))
                tips += "- Ozel karakter ekle (!, ?, @ gibi).\n";
            if (tips == "")
                tips = "Harika! Sifre guclu gorunuyor.";
            return tips;
        }
    }
}

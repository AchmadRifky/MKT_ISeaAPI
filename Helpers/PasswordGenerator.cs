using System.Security.Cryptography;
using System.Text;

namespace ISeaAPI.Helpers
{
    public class PasswordGenerator
    {
        private static readonly string UpperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private static readonly string LowerCase = "abcdefghijklmnopqrstuvwxyz";
        private static readonly string Digits = "0123456789";
        private static readonly string Symbols = "!@#$%^&*()-_=+[]{}|;:,.<>?";

        public static string GenerateRandomPassword(int length = 12)
        {
            if (length < 4)
                throw new ArgumentException("Password length must be at least 4 characters.");

            string allChars = UpperCase + LowerCase + Digits + Symbols;
            StringBuilder password = new StringBuilder();
            Random random = new Random();

            password.Append(UpperCase[random.Next(UpperCase.Length)]);
            password.Append(LowerCase[random.Next(LowerCase.Length)]);
            password.Append(Digits[random.Next(Digits.Length)]);
            password.Append(Symbols[random.Next(Symbols.Length)]);

            for (int i = 4; i < length; i++)
            {
                password.Append(allChars[random.Next(allChars.Length)]);
            }

            if (SysConfig.RandomPassword == "0")
            {
                return DateTime.Now.ToString("MMMyyyy") + "!";
            }
            else
            {
                return ShuffleString(password.ToString(), random);
            }
        }

        private static string ShuffleString(string input, Random random)
        {
            char[] array = input.ToCharArray();
            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (array[i], array[j]) = (array[j], array[i]);
            }
            return new string(array);
        }

        //public static string HashPassword(string password)
        //{
        //    byte[] salt = RandomNumberGenerator.GetBytes(32);
        //    var hash = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
        //    byte[] hashBytes = hash.GetBytes(64);

        //    byte[] hashWithSalt = new byte[96];
        //    Array.Copy(salt, 0, hashWithSalt, 0, 32);
        //    Array.Copy(hashBytes, 0, hashWithSalt, 32, 64);

        //    return Convert.ToBase64String(hashWithSalt);
        //}

        private const int SaltSize = 32; // 256 bit
        private const int KeySize = 64;  // 512 bit
        private const int Iterations = 100000;

        public static string HashPassword(string password)
        {
            using var rng = RandomNumberGenerator.Create();
            byte[] salt = new byte[SaltSize];
            rng.GetBytes(salt);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(KeySize);

            return $"{Iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        }

        //public static bool VerifyPassword(string inputPassword, string storedHashBase64)
        //{
        //    byte[] hashWithSalt = Convert.FromBase64String(storedHashBase64);

        //    // Ekstrak salt (32 byte pertama)
        //    byte[] salt = new byte[32];
        //    Array.Copy(hashWithSalt, 0, salt, 0, 32);

        //    // Ekstrak hash yang disimpan (64 byte berikutnya)
        //    byte[] storedHash = new byte[64];
        //    Array.Copy(hashWithSalt, 32, storedHash, 0, 64);

        //    // Hitung ulang hash dari input password menggunakan salt yang sama
        //    var hash = new Rfc2898DeriveBytes(inputPassword, salt, 100000, HashAlgorithmName.SHA256);
        //    byte[] inputHash = hash.GetBytes(64);

        //    // Bandingkan byte per byte (gunakan time-constant comparison)
        //    return CryptographicOperations.FixedTimeEquals(inputHash, storedHash);
        //}
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            var parts = hashedPassword.Split(':');
            int iterations = int.Parse(parts[0]);
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] hash = Convert.FromBase64String(parts[2]);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
            byte[] hashToCompare = pbkdf2.GetBytes(hash.Length);

            return CryptographicOperations.FixedTimeEquals(hash, hashToCompare);
        }

        public static string IsValidPassword(string sString)
        {
            bool isLetter = false;
            bool isNumber = false;
            bool isSpecial = false;
            bool isLower = false;

            for (int i = 0; i < sString.Length; i++)
            {
                char splitchar = sString[i];

                if (char.IsUpper(splitchar))
                {
                    isLetter = true;
                }
                else if (char.IsLower(splitchar))
                {
                    isLower = true;
                }
                else if (char.IsDigit(splitchar))
                {
                    isNumber = true;
                }
                else
                {
                    // Check for special characters
                    if ((splitchar > 32 && splitchar < 48) ||
                        (splitchar > 57 && splitchar < 65) ||
                        (splitchar > 90 && splitchar < 97) ||
                        (splitchar > 122 && splitchar < 127))
                    {
                        isSpecial = true;
                    }
                }
            }

            if (isLetter && isNumber && isSpecial && isLower)
            {
                return ""; // Valid password
            }
            else
            {
                return "Password harus mengandung setidaknya 1 Huruf Besar, 1 Huruf Kecil, 1 Angka, dan 1 Simbol.";
            }
        }
    }
}

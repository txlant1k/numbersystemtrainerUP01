using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
namespace NumberSystemsTrainer.Services
{
    internal class CryptoService
    {
        // Метод для создания случайной соли
        public static string GenerateSalt()
        {
            // Создание массива под байты соли 
            byte[] saltBytes = new byte[16];

            // Генерирование случайных чисел
            using (var rng = RandomNumberGenerator.Create())
            {
                // Заполнение массива
                rng.GetBytes(saltBytes);
            }
            // Перевод в строку
            return Convert.ToBase64String(saltBytes);
        }
        public static string Hashpassword(string password, string salt)
        {
            // Декодируем строку соли
            byte[] saltBytes = Convert.FromBase64String(salt);
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 100000, HashAlgorithmName.SHA256))
            {
                // Хэширование
                byte[] hashBytes = pbkdf2.GetBytes(32);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    // Перевод в шестнадцатиричную систему счисления
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }

        }
    }
}

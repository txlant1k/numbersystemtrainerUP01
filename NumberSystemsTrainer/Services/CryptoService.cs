using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace NumberSystemsTrainer.Services
{
    /// <summary>
    /// Предоставляет криптографические методы для безопасного хранения паролей.
    /// Использует соль и алгоритм PBKDF2 с SHA256 для хеширования.
    /// </summary>
    internal class CryptoService
    {
        /// <summary>
        /// Генерирует случайную соль для усиления хеша пароля.
        /// </summary>
        /// <returns>Строка с солью в формате Base64</returns>
        public static string GenerateSalt()
        {
            // Создаем массив для хранения соли (16 байт = 128 бит)
            byte[] saltBytes = new byte[16];

            // Используем криптографически безопасный генератор случайных чисел
            using (var rng = RandomNumberGenerator.Create())
            {
                // Заполняем массив случайными байтами
                rng.GetBytes(saltBytes);
            }

            // Преобразуем байты в строку Base64 для удобного хранения
            return Convert.ToBase64String(saltBytes);
        }

        /// <summary>
        /// Вычисляет хеш пароля с использованием соли.
        /// Применяет алгоритм PBKDF2 с 100000 итераций для защиты от перебора.
        /// </summary>
        /// <param name="password">Пароль пользователя в открытом виде</param>
        /// <param name="salt">Соль в формате Base64</param>
        /// <returns>Хеш пароля в виде шестнадцатеричной строки (32 байта = 64 символа)</returns>
        public static string Hashpassword(string password, string salt)
        {
            // Декодируем соль из Base64 в байтовый массив
            byte[] saltBytes = Convert.FromBase64String(salt);

            // Создаем экземпляр PBKDF2 с указанием алгоритма SHA256 и 100000 итераций
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 100000, HashAlgorithmName.SHA256))
            {
                // Генерируем хеш длиной 32 байта (256 бит)
                byte[] hashBytes = pbkdf2.GetBytes(32);

                // Преобразуем байты в шестнадцатеричную строку (каждый байт -> 2 символа)
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    // x2 - формат в 2 шестнадцатеричных символа с ведущим нулем
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
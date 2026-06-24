using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace NumberSystemsTrainer.Models
{
    internal class User
    {
        public string email { get; set; }
        public string passwordHash { get; set; }
        public string salt { get; set; }
        public int id { get; set; }
        
        
        
        public static string StoragePath
        {
            get
            {
                string exeDir = AppDomain.CurrentDomain.BaseDirectory;
                string projectDir = Path.GetFullPath(Path.Combine(exeDir, @"..\..\"));
                string folderPath = Path.Combine(projectDir, "data");

                return Path.Combine(folderPath, "Users.json"); // Возвращаем итоговый путь
            }
        }
    }
}

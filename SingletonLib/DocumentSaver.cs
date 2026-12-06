using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonLib
{
    public class DocumentSaver
    {
        private static DocumentSaver? instance;
        private string repositoryPath;

        private DocumentSaver()
        {
            repositoryPath = Path.Combine(AppContext.BaseDirectory, "Documents");
            Directory.CreateDirectory(repositoryPath);
        }

        public static DocumentSaver GetInstance()
        {
            if (instance == null) instance = new DocumentSaver();
            return instance;
        }

        public void Save(string fileName, string text)
        {
            File.WriteAllText(Path.Combine(repositoryPath, fileName), text, Encoding.UTF8);
        }

        public string Load(string fileName)
        {
            string path = Path.Combine(repositoryPath, fileName);
            return File.Exists(path) ? File.ReadAllText(path, Encoding.UTF8) : "";
        }
    }
}

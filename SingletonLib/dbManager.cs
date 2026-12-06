using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonLib
{
    public class dbManager
    {
        private static dbManager? instance;
        private string connectionString;
        private Logger logger;

        private dbManager()
        {
            connectionString = Path.Combine(AppContext.BaseDirectory, "autopark.db.txt");
            logger = Logger.GetInstance();
        }

        public static dbManager GetInstance()
        {
            if (instance == null) instance = new dbManager();
            return instance;
        }

        private List<string> ReadAll()
        {
            return File.Exists(connectionString)
                ? File.ReadAllLines(connectionString).ToList()
                : new List<string>();
        }

        public void AddVehicle(string info)
        {
            info = info.Replace("\r", " ").Replace("\n", " ");
            List<string> lines = ReadAll();
            int id = lines.Count == 0 ? 1 : int.Parse(lines[^1].Split(';')[0]) + 1;
            lines.Add(id + ";" + info);
            File.WriteAllLines(connectionString, lines);
            logger.Log($"Додано авто #{id}: {info}");
        }

        public void RemoveVehicle(int id)
        {
            List<string> lines = ReadAll();
            int removed = lines.RemoveAll(l => l.StartsWith(id + ";"));
            File.WriteAllLines(connectionString, lines);
            logger.Log(removed > 0 ? $"Видалено авто #{id}" : $"Авто #{id} не знайдено");
        }

        public string GetVehicles()
        {
            List<string> lines = ReadAll();
            logger.Log("Переглянуто список авто");
            return string.Join(Environment.NewLine, lines.Select(l =>
            {
                int i = l.IndexOf(';');
                return l.Substring(0, i) + ". " + l.Substring(i + 1);
            }));
        }

        public void Close()
        {
            logger.Log("З'єднання з базою закрито");
        }
    }
}

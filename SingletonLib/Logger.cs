using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonLib
{
    public class Logger
    {
        private static Logger? instance;
        private DocumentSaver saver;
        private string logFile;

        private Logger()
        {
            saver = DocumentSaver.GetInstance();
            logFile = "log.txt";
        }

        public static Logger GetInstance()
        {
            if (instance == null) instance = new Logger();
            return instance;
        }

        public void Log(string message)
        {
            string old = saver.Load(logFile);
            string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
            saver.Save(logFile, old + line);
        }
    }
}

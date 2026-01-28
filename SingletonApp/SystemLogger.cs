using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonApp
{
    class SystemLogger
    {
        private static SystemLogger _instance;
        private SystemLogger() { }
        public static SystemLogger GetInstance()
        {
            if (_instance == null)
            {
                _instance = new SystemLogger();
            }
            return _instance;
        }
        public void Log(string message)
        {
            Console.WriteLine($"[LOG - {DateTime.Now}]: {message}");
        }
    }
}

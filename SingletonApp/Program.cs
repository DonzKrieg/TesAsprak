// See https://aka.ms/new-console-template for more information
using SingletonApp;

Console.WriteLine("Apliaksi Singleton");

SystemLogger logger1 = SystemLogger.GetInstance();
logger1.Log("Apliaksi mulai");

SystemLogger logger2 = SystemLogger.GetInstance();
logger2.Log("jalankan operasi database");

if (logger1 == logger2)
{
    logger1.Log("kedua logger adalah instansi yang sama");
}
else
{
    logger1.Log("kedua logger adalah instansi yang berbeda");
}



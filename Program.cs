using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace LoadsManager
{
    internal class Program
    {
        static string LoadsPath = @"C:\A\Abak\Loads";
        static string FolderName = "ClientServer";
        static string AFolderName = "AClientServer";
        static string AppToRun = "AnyDesk.exe";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Monitoring başladı. Hər 1 dəqiqədən bir ClientServer qovluğu axtarılır...\n");

            while (true)
            {
                try
                {
                    CheckAndRunProcess();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Xəta: " + ex.Message);
                }

                Thread.Sleep(60 * 1000); // 1 dəqiqə
            }
        }

        static void CheckAndRunProcess()
        {
            string clientServerPath = Path.Combine(LoadsPath, FolderName);

            // ClientServer qovluğu YOXDUR → heç nə etmə
            if (!Directory.Exists(clientServerPath))
            {
                Console.WriteLine($"{DateTime.Now:HH:mm:ss} – ClientServer tapılmadı, gözlənilir...");
                return;
            }

            Console.WriteLine("\n*** ClientServer qovluğu aşkar edildi → Proses başlayır ***\n");

            RunProcess();
        }

        static void RunProcess()
        {
            // 1) Loads içində işləyən bütün prosesləri bağla
            CloseAllProcessesInLoadsFolder();

            string clientServerPath = Path.Combine(LoadsPath, FolderName);
            string aClientServerPath = Path.Combine(LoadsPath, AFolderName);

            // 2) Əgər AClientServer varsa → onu tarixlə adlandır
            if (Directory.Exists(aClientServerPath))
            {
                string newName = AFolderName + "_" + DateTime.Now.ToString("dd.MM.yyyy_HH.mm.ss");
                string newPath = Path.Combine(LoadsPath, newName);

                Directory.Move(aClientServerPath, newPath);
                Console.WriteLine($"Köhnə AClientServer tarixlə dəyişdirildi: {newName}");
            }

            // 3) Gələn ClientServer → AClientServer olur
            if (Directory.Exists(clientServerPath))
            {
                Directory.Move(clientServerPath, aClientServerPath);
                Console.WriteLine("Yeni ClientServer → AClientServer edildi.");
            }

            // 4) ServerQebul.exe-ni işə sal
            StartServerQebulIfExists();
        }

        // Bütün Loads proseslərini bağlayır
        public static void CloseAllProcessesInLoadsFolder()
        {
            string loads = LoadsPath.ToLower() + "\\";

            foreach (Process proc in Process.GetProcesses())
            {
                try
                {
                    string path = "";

                    try { path = proc.MainModule.FileName.ToLower(); }
                    catch { continue; }

                    if (path.StartsWith(loads))
                    {
                        Console.WriteLine($"→ Bağlanır: {proc.ProcessName}");
                        proc.Kill();
                        proc.WaitForExit(2000);
                    }
                }
                catch { }
            }
        }

        // AClientServer içindən ServerQebul işə salır
        public static void StartServerQebulIfExists()
        {
            string exePath = Path.Combine(LoadsPath, AFolderName, AppToRun);

            if (File.Exists(exePath))
            {
                Console.WriteLine($"ServerQebul.exe işə düşür...");
                Process.Start(exePath);
            }
            else
            {
                Console.WriteLine("ServerQebul.exe tapılmadı.");
            }
        }
    }
}

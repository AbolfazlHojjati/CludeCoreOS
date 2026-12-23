using System;
using System.IO;
using System.Net;
using System.ComponentModel;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void wget(string input)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("wget");
                string[] arg = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (arg.Length == 2)
                {
                    if (File.Exists(Address + arg[1].Trim()) || Directory.Exists(Address + arg[1].Trim()))
                    {
                        Error.FileWithSameName();
                    }
                    else
                    {
                        try
                        {
                            Console.CursorVisible = false;
                            WebClient client = new WebClient();
                            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                            isDownloading = true;
                            client.DownloadProgressChanged += progress_for_wget;
                            client.DownloadFileCompleted += compeleted_for_wget;
                            client.DownloadFileAsync(new Uri(arg[0].Trim()), Address + arg[1].Trim());
                            Console.WriteLine();
                        }
                        catch (Exception)
                        {
                            Error.SomethingWrong("wget");
                            isDownloading = false;
                            Console.CursorVisible = true;
                        }
                    }
                }
                else
                {
                    Error.BadUsage("wget");
                }
                Registry.Registry_Load();
            }
        }
        private static void progress_for_wget(object sender, DownloadProgressChangedEventArgs e)
        {
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write($"\r{e.ProgressPercentage}% ({e.BytesReceived}/{e.TotalBytesToReceive}) Byte");
        }
        private static void compeleted_for_wget(object sender, AsyncCompletedEventArgs e)
        {
            Console.WriteLine();
            Console.WriteLine();
            isDownloading = false;
            Console.CursorVisible = true;
        }
    }
}

using System;
using System.Diagnostics;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void time()
        {
            History.Add("time");
            string time = DateTime.Now.ToString("HH:mm:ss");
            Console.WriteLine(time);
            Result = time;
        }
        public static void time(string mode)
        {
            History.Add("time");
            string[] arg = mode.Trim().ToLower().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (arg.Length == 1)
            {
                switch (arg[0].Trim().ToLower())
                {
                    case "hour":
                    case "h":
                        string hour = DateTime.Now.Hour.ToString();
                        Console.WriteLine(hour);
                        Result = hour;
                        break;
                    case "minute":
                    case "m":
                        string minute = DateTime.Now.Minute.ToString();
                        Console.WriteLine(minute);
                        Result = minute;
                        break;
                    case "second":
                    case "s":
                        string second = DateTime.Now.Second.ToString();
                        Console.WriteLine(second);
                        Result = second;
                        break;
                    case "":
                    default:
                        Error.BadUsage("time");
                        break;
                }
            }
            else if (arg.Length >= 2)
            {
                switch (arg[0].Trim().ToLower())
                {
                    case "torch":
                    case ";":
                        if (File.Exists(Address + arg[1].Trim()))
                        {
                            Stopwatch sw = Stopwatch.StartNew();
                            Command.Torch_Commands_Managar(arg[1].Trim(), false);
                            sw.Stop();
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine("time: "+(sw.ElapsedMilliseconds/1000.0)+"s");
                            Result = (sw.ElapsedMilliseconds / 1000.0).ToString();                           
                        }
                        else
                        {
                            Error.FileNotFound(arg[1].Trim());
                        }
                        break;
                    case "":
                    default:
                        Error.BadUsage("time");
                        break;
                }
            }
            else
            {
                Error.BadUsage("time");
            }
        }
    }
}

using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void time()
        {
            History.Add("time");
            string time = DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
            Console.WriteLine(time);
            Result = time;
        }
        public static void time(string mode)
        {
            History.Add("time");
            string[] arg = mode.Trim().ToLower().Split(' ');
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
                            DateTime time1 = DateTime.Now;
                            Torch.Core.Start(arg[1].Trim(), false);
                            DateTime time2 = DateTime.Now;
                            TimeSpan dif = time2 - time1;
                            double time = dif.TotalSeconds;
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"time: {time:F3}s");
                            Result = $"{time:F3}";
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

using System;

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
            switch (mode.Trim().ToLower())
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
        
    }
}

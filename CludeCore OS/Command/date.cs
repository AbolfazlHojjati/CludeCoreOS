using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void date()
        {
            History.Add("date");
            string date = DateTime.Now.ToLongDateString() + "/" + DateTime.Now.Month + "/" + DateTime.Now.Day;
            Console.WriteLine(date);
            Result = date;
        }
        public static void date(string mode)
        {
            History.Add("date");
            string[] arg = mode.Trim().ToLower().Split(' ');
            if (arg.Length == 1)
            {
                switch (arg[0].Trim().ToLower())
                {
                    case "year":
                    case "y":
                        string year = DateTime.Now.Year.ToString();
                        Console.WriteLine(year);
                        Result = year;
                        break;
                    case "month":
                    case "m":
                        string month = DateTime.Now.Month.ToString();
                        Console.WriteLine(month);
                        Result = month;
                        break;
                    case "day":
                    case "d":
                        string day = DateTime.Now.Day.ToString();
                        Console.WriteLine(day);
                        Result = day;
                        break;
                    case "dayname":
                    case "dn":
                        string dayname = DateTime.Now.DayOfWeek.ToString();
                        Console.WriteLine(dayname);
                        Result = dayname;
                        break;
                    case "":
                    default:
                        Error.BadUsage("date");
                        break;
                }
            }
            else
            {
                Error.BadUsage("date");
            }
            string date = DateTime.Now.ToLongDateString() + "/" + DateTime.Now.Month + "/" + DateTime.Now.Day;
        }
    }
}

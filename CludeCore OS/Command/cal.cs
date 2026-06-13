using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        private static void cal_system(int year, int month, int today)
        {
            try
            {
                Console.WriteLine("{0}/{1}", year, month);
                Console.WriteLine("Sun Mon Tue Wed Thu Fri Sat");
                DateTime firstday = new DateTime(year, month, 1);
                int startday = (int)firstday.DayOfWeek;
                int daysinmonth = DateTime.DaysInMonth(year, month);
                for (int i = 0; i < startday; i++)
                {
                    Console.Write("    ");
                }
                for (int day = 1; day <= daysinmonth; day++)
                {
                    if (day == today)
                    {
                        switch (ColorCH)
                        {
                            case "yellow":
                                Console.ForegroundColor = ConsoleColor.DarkYellow;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                break;
                        }
                        Console.Write($"{day,2}  ");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else if ((day + startday - 1) % 7 == 0)
                    {
                        switch (ColorCH)
                        {
                            case "red":
                                Console.ForegroundColor = ConsoleColor.DarkRed;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Red;
                                break;
                        }
                        Console.Write($"{day,2}  ");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else
                    {
                        Console.Write($"{day,2}  ");
                    }
                    if ((day + startday) % 7 == 0)
                    {
                        Console.WriteLine();
                    }
                }
                Console.WriteLine();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
        public static void cal()
        {
            History.Add("cal");
            DateTime dt = DateTime.Today;
            int year = dt.Year;
            int month = dt.Month;
            int today = dt.Day;
            Result = year + "/" + month + "/" + today;
            cal_system(year, month, today);
        }
        public static void cal(string date)
        {
            History.Add("cal");
            string[] arg = date.Trim().ToLower().Split('/');
            try
            {
                if (arg.Length == 2)
                {
                    sbyte check = 0;
                    double year = Convert.ToDouble(arg[0].Trim());
                    double month = Convert.ToDouble(arg[1].Trim());
                    check++;
                    if (check == 1)
                    {
                        if (year >= 1980 && year <= 9999 && month >= 1 && month <= 12)
                        {
                            cal_system((int)year, (int)month, 0);
                            Result = year + "/" + month;
                        }
                        else
                        {
                            Error.NumberNotLimited();
                        }
                    }
                }
                else
                {
                    Error.BadUsage("cal");
                }
            }
            catch (FormatException)
            {
                Error.EnterDate();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
    }
}

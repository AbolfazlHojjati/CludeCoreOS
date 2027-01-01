using System;

namespace Torch
{
    public partial class StandardLibrary : RunTimeEnvironment
    {
        public static string time_full(string value)
        {
            if (!Is_Value_Empty(value)) { Error.Show(Error.Message.MethodDontNeedArgButEntered); return "?"; }
            else
            {
                string hour = DateTime.Now.Hour.ToString();
                string minute = DateTime.Now.Minute.ToString();
                string second = DateTime.Now.Second.ToString();
                return hour + ":" + minute + ":" + second;
            }
        }
        public static string time_second(string value)
        {
            if (!Is_Value_Empty(value)) { Error.Show(Error.Message.MethodDontNeedArgButEntered); return "?"; }
            else
            {
                return DateTime.Now.Second.ToString();
            }
        }
        public static string time_minute(string value)
        {
            if (!Is_Value_Empty(value)) { Error.Show(Error.Message.MethodDontNeedArgButEntered); return "?"; }
            else
            {
                return DateTime.Now.Minute.ToString();
            }
        }
        public static string time_hour(string value)
        {
            if (!Is_Value_Empty(value)) { Error.Show(Error.Message.MethodDontNeedArgButEntered); return "?"; }
            else
            {
                return DateTime.Now.Hour.ToString();
            }
        }
        public static string date_full(string value)
        {
            if (!Is_Value_Empty(value)) { Error.Show(Error.Message.MethodDontNeedArgButEntered); return "?"; }
            else
            {
                int day = DateTime.Now.Day;
                int month = DateTime.Now.Month;
                int year = DateTime.Now.Year;
                return year + "/" + month + "/" + day;
            }
        }
        public static string date_day(string value)
        {
            if (!Is_Value_Empty(value)) { Error.Show(Error.Message.MethodDontNeedArgButEntered); return "?"; }
            else
            {
                return DateTime.Now.Day.ToString();
            }
        }
        public static string date_month(string value)
        {
            if (!Is_Value_Empty(value)) { Error.Show(Error.Message.MethodDontNeedArgButEntered); return "?"; }
            else
            {
                return DateTime.Now.Month.ToString();
            }
        }
        public static string date_year(string value)
        {
            if (!Is_Value_Empty(value)) { Error.Show(Error.Message.MethodDontNeedArgButEntered); return "?"; }
            else
            {
                return DateTime.Now.Year.ToString();
            }
        }
        public static string date_dayname(string value)
        {
            if (!Is_Value_Empty(value)) { Error.Show(Error.Message.MethodDontNeedArgButEntered); return "?"; }
            else
            {
                return DateTime.Now.DayOfWeek.ToString();
            }
        }
    }
}

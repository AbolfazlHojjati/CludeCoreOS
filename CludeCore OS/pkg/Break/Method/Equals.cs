using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Globalization;
using System.Text;
using System.Net;
using System.Diagnostics;

namespace Break_Language
{
    public class equals_class : Code
    {
        public static void equals_method()
        {
            SetUp.banner("equals", 1);
            object obj1 = null;
            object obj2 = null;
            sbyte check = 0;
            Console.Write("Enter Object 1: ");
            string select1 = Console.ReadLine();
            switch (select1.Trim())
            {
                case "$str":
                case "$string":
                    SetUp.banner("string id", 2);
                    Console.Write("$: ");
                    int var_num;
                    bool flag = int.TryParse(Console.ReadLine(), out var_num);
                    if (flag == true)
                    {
                        try
                        {
                            obj1 = string_list[var_num];
                            check++;
                        }
                        catch (IndexOutOfRangeException)
                        {
                            Error.string_not_found();
                        }
                    }
                    else
                    {
                        Error.type_id_of_string();
                    }
                    break;
                case "$$num":
                case "$$number":
                    SetUp.banner("number id", 2);
                    Console.Write("$$: ");
                    int var_num2;
                    bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                    if (flag2 == true)
                    {
                        try
                        {
                            obj1 = number_list[var_num2];
                            check++;
                        }
                        catch (IndexOutOfRangeException)
                        {
                            Error.number_not_found();
                        }
                    }
                    else
                    {
                        Error.type_id_of_number();
                    }
                    break;
                case "$time":
                case "$time.full":
                    LocalVar.time_full_localvar();
                    obj1 = LocalVar.var_time_full;
                    check++;
                    break;
                case "$time.hour":
                    LocalVar.time_hour_localvar();
                    obj1 = LocalVar.var_time_hour;
                    check++;
                    break;
                case "$time.minute":
                    LocalVar.time_minute_localvar();
                    obj1 = LocalVar.var_time_minute;
                    check++;
                    break;
                case "$time.second":
                    LocalVar.time_second_localvar();
                    obj1 = LocalVar.var_time_second;
                    check++;
                    break;
                case "$date":
                case "$date.full":
                    LocalVar.date_full_localvar();
                    obj1 = LocalVar.var_date_full;
                    check++;
                    break;
                case "$date.day":
                    LocalVar.date_day_localvar();
                    obj1 = LocalVar.var_date_day;
                    check++;
                    break;
                case "$date.dayname":
                    LocalVar.date_dayname_localvar();
                    obj1 = LocalVar.var_date_dayname;
                    check++;
                    break;
                case "$date.month":
                    LocalVar.date_month_localvar();
                    obj1 = LocalVar.var_date_month;
                    check++;
                    break;
                case "$date.year":
                    LocalVar.date_year_localvar();
                    obj1 = LocalVar.var_date_year;
                    check++;
                    break;
                case "$$random":
                    LocalVar.random_number_localvar();
                    obj1 = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    obj1 = LocalVar.var_pi_number;
                    check++;
                    break;
                case "$line":
                    LocalVar.line_localvar();
                    obj1 = LocalVar.var_line;
                    check++;
                    break;
                case "$!bool":
                    SetUp.banner("bool id", 2);
                    Console.Write("$: ");
                    int var_num8;
                    bool flag8 = int.TryParse(Console.ReadLine(), out var_num8);
                    if (flag8 == true)
                    {
                        try
                        {
                            obj1 = bool_list[var_num8];
                            check++;
                        }
                        catch (IndexOutOfRangeException)
                        {
                            Error.bool_not_found();
                        }
                    }
                    else
                    {
                        Error.type_id_of_bool();
                    }
                    break;
                case "$!false":
                    obj1 = LocalVar.var_bool_false;
                    check++;
                    break;
                case "$!true":
                    obj1 = LocalVar.var_bool_true;
                    check++;
                    break;
                default:
                    obj1 = select1;
                    if (obj1.ToString() != "" && obj1.ToString().Trim() != "|")
                    {
                        check++;
                    }
                    else
                    {
                        Error.type_something();
                    }
                    break;
            }
            if (check == 1)
            {
                SetUp.banner("equals", 4);
                Console.Write("Enter Object 2: ");
                string select2 = Console.ReadLine();
                switch (select2.Trim())
                {
                    case "$str":
                    case "$string":
                        SetUp.banner("string id", 5);
                        Console.Write("$: ");
                        int var_num;
                        bool flag = int.TryParse(Console.ReadLine(), out var_num);
                        if (flag == true)
                        {
                            try
                            {
                                obj2 = string_list[var_num];
                                check++;
                            }
                            catch (IndexOutOfRangeException)
                            {
                                Error.string_not_found();
                            }
                        }
                        else
                        {
                            Error.type_id_of_string();
                        }
                        break;
                    case "$$num":
                    case "$$number":
                        SetUp.banner("number id", 5);
                        Console.Write("$$: ");
                        int var_num2;
                        bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                        if (flag2 == true)
                        {
                            try
                            {
                                obj2 = number_list[var_num2];
                                check++;
                            }
                            catch (IndexOutOfRangeException)
                            {
                                Error.number_not_found();
                            }
                        }
                        else
                        {
                            Error.type_id_of_number();
                        }
                        break;
                    case "$time":
                    case "$time.full":
                        LocalVar.time_full_localvar();
                        obj2 = LocalVar.var_time_full;
                        check++;
                        break;
                    case "$time.hour":
                        LocalVar.time_hour_localvar();
                        obj2 = LocalVar.var_time_hour;
                        check++;
                        break;
                    case "$time.minute":
                        LocalVar.time_minute_localvar();
                        obj2 = LocalVar.var_time_minute;
                        check++;
                        break;
                    case "$time.second":
                        LocalVar.time_second_localvar();
                        obj2 = LocalVar.var_time_second;
                        check++;
                        break;
                    case "$date":
                    case "$date.full":
                        LocalVar.date_full_localvar();
                        obj2 = LocalVar.var_date_full;
                        check++;
                        break;
                    case "$date.day":
                        LocalVar.date_day_localvar();
                        obj2 = LocalVar.var_date_day;
                        check++;
                        break;
                    case "$date.dayname":
                        LocalVar.date_dayname_localvar();
                        obj2 = LocalVar.var_date_dayname;
                        check++;
                        break;
                    case "$date.month":
                        LocalVar.date_month_localvar();
                        obj2 = LocalVar.var_date_month;
                        check++;
                        break;
                    case "$date.year":
                        LocalVar.date_year_localvar();
                        obj2 = LocalVar.var_date_year;
                        check++;
                        break;
                    case "$$random":
                        LocalVar.random_number_localvar();
                        obj2 = LocalVar.var_random_number;
                        check++;
                        break;
                    case "$$pi":
                        obj2 = LocalVar.var_pi_number;
                        check++;
                        break;
                    case "$line":
                        LocalVar.line_localvar();
                        obj2 = LocalVar.var_line;
                        check++;
                        break;
                    case "$!bool":
                        SetUp.banner("bool id", 5);
                        Console.Write("$: ");
                        int var_num8;
                        bool flag8 = int.TryParse(Console.ReadLine(), out var_num8);
                        if (flag8 == true)
                        {
                            try
                            {
                                obj2 = bool_list[var_num8];
                                check++;
                            }
                            catch (IndexOutOfRangeException)
                            {
                                Error.bool_not_found();
                            }
                        }
                        else
                        {
                            Error.type_id_of_bool();
                        }
                        break;
                    case "$!false":
                        obj2 = LocalVar.var_bool_false;
                        check++;
                        break;
                    case "$!true":
                        obj2 = LocalVar.var_bool_true;
                        check++;
                        break;
                    default:
                        obj2 = select2;
                        if (obj2.ToString() != "" && obj2.ToString().Trim() != "|")
                        {
                            check++;
                        }
                        else
                        {
                            Error.type_something();
                        }
                        break;
                }
                if (check == 2)
                {
                    try
                    {
                        if (obj1.Equals(obj2))
                        {
                            bool_list[bool_count] = true;
                            SetUp.banner("bool", 7);
                            Console.Write("$!{0}: {1}", bool_count, true);
                            Console.WriteLine();
                        }
                        else
                        {
                            bool_list[bool_count] = false;
                            SetUp.banner("bool", 7);
                            Console.Write("$!{0}: {1}", bool_count, false);
                            Console.WriteLine();
                        }
                    }
                    catch (NullReferenceException)
                    {
                        bool_list[bool_count] = false;
                        SetUp.banner("bool", 7);
                        Console.Write("$!{0}: {1}", bool_count, false);
                        Console.WriteLine();
                    }
                }
            }
        }

    }
}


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
    public class string_class : Code
    {
        public static void new_string_method()
        {
            SetUp.banner("string", 1);
            Console.Write("${0}: ", string_count);
            string str = Console.ReadLine();
            switch (str.Trim())
            {
                case "$str":
                case "$string":
                    SetUp.banner("string id", 2);
                    Console.Write("$: ");
                    int var_num1;
                    bool flag1 = int.TryParse(Console.ReadLine(), out var_num1);
                    if (flag1 == true)
                    {
                        try
                        {
                            string_list[string_count] = string_list[var_num1];
                            SetUp.banner("string", 3);
                            Console.Write("${0}: {1}", string_count, string_list[var_num1]);
                            Console.WriteLine();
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
                            string_list[string_count] = Convert.ToString(number_list[var_num2]);
                            SetUp.banner("string", 3);
                            Console.Write("${0}: {1}", string_count, number_list[var_num2]);
                            Console.WriteLine();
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
                    string_list[string_count] = LocalVar.var_time_full;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_time_full);
                    Console.WriteLine();
                    break;
                case "$time.hour":
                    LocalVar.time_hour_localvar();
                    string_list[string_count] = LocalVar.var_time_hour;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_time_hour);
                    Console.WriteLine();
                    break;
                case "$time.minute":
                    LocalVar.time_minute_localvar();
                    string_list[string_count] = LocalVar.var_time_minute;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_time_minute);
                    Console.WriteLine();
                    break;
                case "$time.second":
                    LocalVar.time_second_localvar();
                    string_list[string_count] = LocalVar.var_time_second;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_time_second);
                    Console.WriteLine();
                    break;
                case "$date":
                case "$date.full":
                    LocalVar.date_full_localvar();
                    string_list[string_count] = LocalVar.var_date_full;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_date_full);
                    Console.WriteLine();
                    break;
                case "$date.day":
                    LocalVar.date_day_localvar();
                    string_list[string_count] = LocalVar.var_date_day;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_date_day);
                    Console.WriteLine();
                    break;
                case "$date.dayname":
                    LocalVar.date_dayname_localvar();
                    string_list[string_count] = LocalVar.var_date_dayname;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_date_dayname);
                    Console.WriteLine();
                    break;
                case "$date.month":
                    LocalVar.date_month_localvar();
                    string_list[string_count] = LocalVar.var_date_month;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_date_month);
                    Console.WriteLine();
                    break;
                case "$date.year":
                    LocalVar.date_year_localvar();
                    string_list[string_count] = LocalVar.var_date_year;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_date_year);
                    Console.WriteLine();
                    break;
                case "$$random":
                    LocalVar.random_number_localvar();
                    string_list[string_count] = LocalVar.var_random_number.ToString();
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_random_number);
                    Console.WriteLine();
                    break;
                case "$$pi":
                    string_list[string_count] = Convert.ToString(LocalVar.var_pi_number);
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_pi_number);
                    Console.WriteLine();
                    break;
                case "$line":
                    LocalVar.line_localvar();
                    string_list[string_count] = LocalVar.var_line;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_line);
                    Console.WriteLine();
                    break;
                case "$!bool":
                    SetUp.banner("bool id", 2);
                    Console.Write("$: ");
                    int var_num3;
                    bool flag3 = int.TryParse(Console.ReadLine(), out var_num3);
                    if (flag3 == true)
                    {
                        try
                        {
                            string_list[string_count] = Convert.ToString(bool_list[var_num3]);
                            SetUp.banner("string", 3);
                            Console.Write("${0}: {1}", string_count, bool_list[var_num3]);
                            Console.WriteLine();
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
                    string_list[string_count] = Convert.ToString(LocalVar.var_bool_false);
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_bool_false);
                    Console.WriteLine();
                    break;
                case "$!true":
                    string_list[string_count] = Convert.ToString(LocalVar.var_bool_true);
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, LocalVar.var_bool_true);
                    Console.WriteLine();
                    break;
                default:
                    if (str == "" || str.Contains("|")) { string_list[string_count] = ""; }
                    else { string_list[string_count] = str; }
                    break;
            }
        }
        public static void pointer_string_method()
        {
            SetUp.banner("string id", 1);
            Console.Write("$: ");
            int var_num;
            bool flag = int.TryParse(Console.ReadLine(), out var_num);
            if (flag == true)
            {
                try
                {
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", var_num, string_list[var_num]);
                    Console.WriteLine();
                    SetUp.banner("string", 3);
                    Console.Write("Enter New For ${0}: ", var_num);
                    string str = Console.ReadLine();
                    switch (str.Trim())
                    {
                        case "$str":
                        case "$string":
                            SetUp.banner("string id", 4);
                            Console.Write("$: ");
                            int var_num1;
                            bool flag1 = int.TryParse(Console.ReadLine(), out var_num1);
                            if (flag1 == true)
                            {
                                try
                                {
                                    string_list[var_num] = string_list[var_num1];
                                    SetUp.banner("string", 5);
                                    Console.Write("${0}: {1}", var_num, string_list[var_num1]);
                                    Console.WriteLine();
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
                            SetUp.banner("number id", 4);
                            Console.Write("$$: ");
                            int var_num2;
                            bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                            if (flag2 == true)
                            {
                                try
                                {
                                    string_list[var_num] = Convert.ToString(number_list[var_num2]);
                                    SetUp.banner("string", 5);
                                    Console.Write("${0}: {1}", var_num, number_list[var_num2]);
                                    Console.WriteLine();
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
                            string_list[var_num] = LocalVar.var_time_full;
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_time_full);
                            Console.WriteLine();
                            break;
                        case "$time.hour":
                            LocalVar.time_hour_localvar();
                            string_list[var_num] = LocalVar.var_time_hour;
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_time_hour);
                            Console.WriteLine();
                            break;
                        case "$time.minute":
                            LocalVar.time_minute_localvar();
                            string_list[var_num] = LocalVar.var_time_minute;
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_time_minute);
                            Console.WriteLine();
                            break;
                        case "$time.second":
                            LocalVar.time_second_localvar();
                            string_list[var_num] = LocalVar.var_time_second;
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_time_second);
                            Console.WriteLine();
                            break;
                        case "$date":
                        case "$date.full":
                            LocalVar.date_full_localvar();
                            string_list[var_num] = LocalVar.var_date_full;
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_date_full);
                            Console.WriteLine();
                            break;
                        case "$date.day":
                            LocalVar.date_day_localvar();
                            string_list[var_num] = LocalVar.var_date_day;
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_date_day);
                            Console.WriteLine();
                            break;
                        case "$date.dayname":
                            LocalVar.date_dayname_localvar();
                            string_list[var_num] = LocalVar.var_date_dayname;
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_date_dayname);
                            Console.WriteLine();
                            break;
                        case "$date.month":
                            LocalVar.date_month_localvar();
                            string_list[var_num] = LocalVar.var_date_month;
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_date_month);
                            Console.WriteLine();
                            break;
                        case "$date.year":
                            LocalVar.date_year_localvar();
                            string_list[var_num] = LocalVar.var_date_year;
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_date_year);
                            Console.WriteLine();
                            break;
                        case "$$random":
                            LocalVar.random_number_localvar();
                            string_list[var_num] = LocalVar.var_random_number.ToString();
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_random_number);
                            Console.WriteLine();
                            break;
                        case "$$pi":
                            string_list[var_num] = Convert.ToString(LocalVar.var_pi_number);
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_pi_number);
                            Console.WriteLine();
                            break;
                        case "$line":
                            LocalVar.line_localvar();
                            string_list[var_num] = LocalVar.var_line;
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_line);
                            Console.WriteLine();
                            break;
                        case "$!bool":
                            SetUp.banner("bool id", 4);
                            Console.Write("$: ");
                            int var_num3;
                            bool flag3 = int.TryParse(Console.ReadLine(), out var_num3);
                            if (flag3 == true)
                            {
                                try
                                {
                                    string_list[var_num] = Convert.ToString(bool_list[var_num3]);
                                    SetUp.banner("string", 5);
                                    Console.Write("${0}: {1}", var_num, bool_list[var_num3]);
                                    Console.WriteLine();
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
                            string_list[var_num] = Convert.ToString(LocalVar.var_bool_false);
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_bool_false);
                            Console.WriteLine();
                            break;
                        case "$!true":
                            string_list[var_num] = Convert.ToString(LocalVar.var_bool_true);
                            SetUp.banner("string", 4);
                            Console.Write("${0}: {1}", var_num, LocalVar.var_bool_true);
                            Console.WriteLine();
                            break;
                        default:
                            if (str == "" || str.Contains("|")) { string_list[var_num] = ""; }
                            else { string_list[var_num] = str; }
                            break;
                    }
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
        }
        public static void string_lower_method()
        {
            SetUp.banner("string id", 1);
            Console.Write("$: ");
            int var_num;
            bool flag = int.TryParse(Console.ReadLine(), out var_num);
            if (flag == true)
            {
                try
                {
                    string str_lower = string_list[var_num].ToLower();
                    string_list[var_num] = str_lower;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", var_num, str_lower);
                    Console.WriteLine();
                }
                catch (IndexOutOfRangeException)
                {
                    Error.string_not_found();
                }
                catch (NullReferenceException)
                {
                    Error.string_not_found();
                }
            }
            else
            {
                Error.type_id_of_string();
            }
        }
        public static void string_upper_method()
        {
            SetUp.banner("string id", 1);
            Console.Write("$: ");
            int var_num;
            bool flag = int.TryParse(Console.ReadLine(), out var_num);
            if (flag == true)
            {
                try
                {
                    string str_upper = string_list[var_num].ToUpper();
                    string_list[var_num] = str_upper;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", var_num, str_upper);
                    Console.WriteLine();
                }
                catch (IndexOutOfRangeException)
                {
                    Error.string_not_found();
                }
                catch (NullReferenceException)
                {
                    Error.string_not_found();
                }
            }
            else
            {
                Error.type_id_of_string();
            }
        }
        public static void string_trim_method()
        {
            SetUp.banner("string id", 1);
            Console.Write("$: ");
            int var_num;
            bool flag = int.TryParse(Console.ReadLine(), out var_num);
            if (flag == true)
            {
                try
                {
                    string str_trim = string_list[var_num].Trim();
                    string_list[var_num] = str_trim;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", var_num, str_trim);
                    Console.WriteLine();
                }
                catch (IndexOutOfRangeException)
                {
                    Error.string_not_found();
                }
                catch (NullReferenceException)
                {
                    Error.string_not_found();
                }
            }
            else
            {
                Error.type_id_of_string();
            }
        }

        public static void new_string_random_method()
        {
            SetUp.banner("random", 1);
            Console.Write("Enter Range Number: ");
            sbyte check = 0;
            int range = 0;
            string select = Console.ReadLine().Trim();
            switch (select)
            {
                default:
                    try
                    {
                        range = Convert.ToInt32(select);
                        check++;
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_range();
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
                            range = Convert.ToInt32(number_list[var_num2]);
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
                case "$str":
                case "$string":
                    SetUp.banner("string id", 2);
                    Console.Write("$: ");
                    int var_num3;
                    bool flag3 = int.TryParse(Console.ReadLine(), out var_num3);
                    if (flag3 == true)
                    {
                        try
                        {
                            range = Convert.ToInt32(string_list[var_num3]);
                            check++;
                        }
                        catch (IndexOutOfRangeException)
                        {
                            Error.string_not_found();
                        }
                        catch (FormatException)
                        {
                            Error.cant_convert_string_to_number();
                        }
                    }
                    else
                    {
                        Error.type_id_of_string();
                    }
                    break;
                case "$$random":
                    LocalVar.random_number_localvar();
                    range = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    range = Convert.ToInt32(LocalVar.var_pi_number);
                    check++;
                    break;
            }
            if (check == 1)
            {
                Random rnd = new Random();
                string str = "";
                for (int i = 1; i <= range; i++)
                {
                    byte n = Convert.ToByte(rnd.Next(52));
                    switch (n)
                    {
                        #region random sys
                        case 0:
                            str += "Q";
                            break;
                        case 1:
                            str += "W";
                            break;
                        case 2:
                            str += "E";
                            break;
                        case 3:
                            str += "R";
                            break;
                        case 4:
                            str += "T";
                            break;
                        case 5:
                            str += "Y";
                            break;
                        case 6:
                            str += "U";
                            break;
                        case 7:
                            str += "I";
                            break;
                        case 8:
                            str += "O";
                            break;
                        case 9:
                            str += "P";
                            break;
                        case 10:
                            str += "A";
                            break;
                        case 11:
                            str += "S";
                            break;
                        case 12:
                            str += "D";
                            break;
                        case 13:
                            str += "F";
                            break;
                        case 14:
                            str += "G";
                            break;
                        case 15:
                            str += "H";
                            break;
                        case 16:
                            str += "J";
                            break;
                        case 17:
                            str += "K";
                            break;
                        case 18:
                            str += "L";
                            break;
                        case 19:
                            str += "Z";
                            break;
                        case 20:
                            str += "X";
                            break;
                        case 21:
                            str += "C";
                            break;
                        case 22:
                            str += "V";
                            break;
                        case 23:
                            str += "B";
                            break;
                        case 24:
                            str += "N";
                            break;
                        case 25:
                            str += "M";
                            break;
                        case 26:
                            str += "q";
                            break;
                        case 27:
                            str += "w";
                            break;
                        case 28:
                            str += "e";
                            break;
                        case 29:
                            str += "r";
                            break;
                        case 30:
                            str += "t";
                            break;
                        case 31:
                            str += "y";
                            break;
                        case 32:
                            str += "u";
                            break;
                        case 33:
                            str += "i";
                            break;
                        case 34:
                            str += "o";
                            break;
                        case 35:
                            str += "p";
                            break;
                        case 36:
                            str += "a";
                            break;
                        case 37:
                            str += "s";
                            break;
                        case 38:
                            str += "d";
                            break;
                        case 39:
                            str += "f";
                            break;
                        case 40:
                            str += "g";
                            break;
                        case 41:
                            str += "h";
                            break;
                        case 42:
                            str += "j";
                            break;
                        case 43:
                            str += "k";
                            break;
                        case 44:
                            str += "l";
                            break;
                        case 45:
                            str += "z";
                            break;
                        case 46:
                            str += "x";
                            break;
                        case 47:
                            str += "c";
                            break;
                        case 48:
                            str += "v";
                            break;
                        case 49:
                            str += "b";
                            break;
                        case 50:
                            str += "n";
                            break;
                        case 51:
                            str += "m";
                            break;
                            #endregion
                    }
                }
                string_list[string_count] = str;
                SetUp.banner("string", 3);
                Console.Write("${0}: {1}", string_count, str);
                Console.WriteLine();
            }
        }
        public static void new_string_random_lower_method()
        {
            SetUp.banner("random", 1);
            Console.Write("Enter Range Number: ");
            sbyte check = 0;
            int range = 0;
            string select = Console.ReadLine().Trim();
            switch (select)
            {
                default:
                    try
                    {
                        range = Convert.ToInt32(select);
                        check++;
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_range();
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
                            range = Convert.ToInt32(number_list[var_num2]);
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
                case "$str":
                case "$string":
                    SetUp.banner("string id", 2);
                    Console.Write("$: ");
                    int var_num3;
                    bool flag3 = int.TryParse(Console.ReadLine(), out var_num3);
                    if (flag3 == true)
                    {
                        try
                        {
                            range = Convert.ToInt32(string_list[var_num3]);
                            check++;
                        }
                        catch (IndexOutOfRangeException)
                        {
                            Error.string_not_found();
                        }
                        catch (FormatException)
                        {
                            Error.cant_convert_string_to_number();
                        }
                    }
                    else
                    {
                        Error.type_id_of_string();
                    }
                    break;
                case "$$random":
                    LocalVar.random_number_localvar();
                    range = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    range = Convert.ToInt32(LocalVar.var_pi_number);
                    check++;
                    break;
            }
            if (check == 1)
            {
                Random rnd = new Random();
                string str = "";
                for (int i = 1; i <= range; i++)
                {
                    byte n = Convert.ToByte(rnd.Next(26));
                    switch (n)
                    {
                        #region random sys
                        case 0:
                            str += "q";
                            break;
                        case 1:
                            str += "w";
                            break;
                        case 2:
                            str += "e";
                            break;
                        case 3:
                            str += "r";
                            break;
                        case 4:
                            str += "t";
                            break;
                        case 5:
                            str += "y";
                            break;
                        case 6:
                            str += "u";
                            break;
                        case 7:
                            str += "i";
                            break;
                        case 8:
                            str += "o";
                            break;
                        case 9:
                            str += "p";
                            break;
                        case 10:
                            str += "a";
                            break;
                        case 11:
                            str += "s";
                            break;
                        case 12:
                            str += "d";
                            break;
                        case 13:
                            str += "f";
                            break;
                        case 14:
                            str += "g";
                            break;
                        case 15:
                            str += "h";
                            break;
                        case 16:
                            str += "j";
                            break;
                        case 17:
                            str += "k";
                            break;
                        case 18:
                            str += "l";
                            break;
                        case 19:
                            str += "z";
                            break;
                        case 20:
                            str += "x";
                            break;
                        case 21:
                            str += "c";
                            break;
                        case 22:
                            str += "v";
                            break;
                        case 23:
                            str += "b";
                            break;
                        case 24:
                            str += "n";
                            break;
                        case 25:
                            str += "m";
                            break;
                            #endregion
                    }
                }
                string_list[string_count] = str;
                SetUp.banner("string", 3);
                Console.Write("${0}: {1}", string_count, str);
                Console.WriteLine();
            }
        }
        public static void new_string_random_upper_method()
        {
            SetUp.banner("random", 1);
            Console.Write("Enter Range Mode: ");
            sbyte check = 0;
            int range = 0;
            string select = Console.ReadLine().Trim();
            switch (select)
            {
                default:
                    try
                    {
                        range = Convert.ToInt32(select);
                        check++;
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_range();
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
                            range = Convert.ToInt32(number_list[var_num2]);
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
                case "$str":
                case "$string":
                    SetUp.banner("string id", 2);
                    Console.Write("$: ");
                    int var_num3;
                    bool flag3 = int.TryParse(Console.ReadLine(), out var_num3);
                    if (flag3 == true)
                    {
                        try
                        {
                            range = Convert.ToInt32(string_list[var_num3]);
                            check++;
                        }
                        catch (IndexOutOfRangeException)
                        {
                            Error.string_not_found();
                        }
                        catch (FormatException)
                        {
                            Error.cant_convert_string_to_number();
                        }
                    }
                    else
                    {
                        Error.type_id_of_string();
                    }
                    break;
                case "$$random":
                    LocalVar.random_number_localvar();
                    range = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    range = Convert.ToInt32(LocalVar.var_pi_number);
                    check++;
                    break;
            }
            if (check == 1)
            {
                Random rnd = new Random();
                string str = "";
                for (int i = 1; i <= range; i++)
                {
                    byte n = Convert.ToByte(rnd.Next(26));
                    switch (n)
                    {
                        #region random sys
                        case 0:
                            str += "Q";
                            break;
                        case 1:
                            str += "W";
                            break;
                        case 2:
                            str += "E";
                            break;
                        case 3:
                            str += "R";
                            break;
                        case 4:
                            str += "T";
                            break;
                        case 5:
                            str += "Y";
                            break;
                        case 6:
                            str += "U";
                            break;
                        case 7:
                            str += "I";
                            break;
                        case 8:
                            str += "O";
                            break;
                        case 9:
                            str += "P";
                            break;
                        case 10:
                            str += "A";
                            break;
                        case 11:
                            str += "S";
                            break;
                        case 12:
                            str += "D";
                            break;
                        case 13:
                            str += "F";
                            break;
                        case 14:
                            str += "G";
                            break;
                        case 15:
                            str += "H";
                            break;
                        case 16:
                            str += "J";
                            break;
                        case 17:
                            str += "K";
                            break;
                        case 18:
                            str += "L";
                            break;
                        case 19:
                            str += "Z";
                            break;
                        case 20:
                            str += "X";
                            break;
                        case 21:
                            str += "C";
                            break;
                        case 22:
                            str += "V";
                            break;
                        case 23:
                            str += "B";
                            break;
                        case 24:
                            str += "N";
                            break;
                        case 25:
                            str += "M";
                            break;
                            #endregion
                    }
                }
                string_list[string_count] = str;
                SetUp.banner("string", 3);
                Console.Write("${0}: {1}", string_count, str);
                Console.WriteLine();
            }
        }
        public static void string_length_method()
        {
            SetUp.banner("string id", 1);
            Console.Write("$: ");
            int var_num;
            bool flag = int.TryParse(Console.ReadLine(), out var_num);
            if (flag == true)
            {
                try
                {
                    int str_length = string_list[var_num].Length;
                    number_list[number_count] = str_length;
                    SetUp.banner("number", 2);
                    Console.Write("$${0}: {1}", number_count, str_length);
                    Console.WriteLine();
                }
                catch (IndexOutOfRangeException)
                {
                    Error.string_not_found();
                }
                catch (NullReferenceException)
                {
                    number_list[number_count] = 0;
                    SetUp.banner("number", 2);
                    Console.Write("$${0}: {1}", number_count, 0);
                    Console.WriteLine();
                }
            }
            else
            {
                Error.type_id_of_string();
            }
        }


        public static void string_reverse_method()
        {
            SetUp.banner("string id", 1);
            Console.Write("$: ");
            int var_num;
            bool flag = int.TryParse(Console.ReadLine(), out var_num);
            if (flag == true)
            {
                try
                {
                    string str_text = string_list[var_num];
                    char[] spell = str_text.ToCharArray();
                    int character = str_text.Length;
                    string text_reverse = "";
                    for (sbyte i = Convert.ToSByte(character); i > 0; i--)
                    {
                        text_reverse += spell[i - 1];
                    }
                    string_list[var_num] = text_reverse;
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", var_num, text_reverse);
                    Console.WriteLine();
                }
                catch (IndexOutOfRangeException)
                {
                    Error.string_not_found();
                }
                catch (NullReferenceException)
                {
                    Error.cant_reverse_string();
                }
            }
            else
            {
                Error.type_id_of_string();
            }
        }













    }
}

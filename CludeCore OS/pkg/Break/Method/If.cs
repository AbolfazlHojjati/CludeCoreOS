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

    public class if_class : Code
    {
        public static void if_number_compare_method()
        {
            SetUp.banner("if condition", 1);
            Console.Write("Enter A: ");
            sbyte check = 0;
            double a = 0, b = 0;
            string select1 = Console.ReadLine().Trim();
            switch (select1)
            {
                default:
                    try
                    {
                        a = Convert.ToDouble(select1);
                        check++;
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_a();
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
                            a = number_list[var_num2];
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
                            a = Convert.ToDouble(string_list[var_num3]);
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
                    a = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    a = LocalVar.var_pi_number;
                    check++;
                    break;
            }
            if (check == 1)
            {
                SetUp.banner("if condition", 3);
                Console.Write("Enter B: ");
                string select2 = Console.ReadLine().Trim();
                switch (select2)
                {
                    default:
                        try
                        {
                            b = Convert.ToDouble(select2);
                            check++;
                        }
                        catch (FormatException)
                        {
                            Error.type_number_for_b();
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
                                b = number_list[var_num2];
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
                        SetUp.banner("string id", 4);
                        Console.Write("$: ");
                        int var_num3;
                        bool flag3 = int.TryParse(Console.ReadLine(), out var_num3);
                        if (flag3 == true)
                        {
                            try
                            {
                                b = Convert.ToDouble(string_list[var_num3]);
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
                        b = LocalVar.var_random_number;
                        check++;
                        break;
                    case "$$pi":
                        b = LocalVar.var_pi_number;
                        check++;
                        break;
                }
                if (check == 2)
                {
                    SetUp.banner("if condition", 5);
                    Console.Write("Enter Comparator Sign(A ? B): ");
                    string sign1 = Console.ReadLine().Trim();
                    switch (sign1)
                    {
                        case "<":
                            sign1 = "<";
                            check++;
                            break;
                        case ">":
                            sign1 = ">";
                            check++;
                            break;
                        case "=":
                            sign1 = "=";
                            check++;
                            break;
                        case "<=":
                            sign1 = "<=";
                            check++;
                            break;
                        case ">=":
                            sign1 = ">=";
                            check++;
                            break;
                        case "!=":
                            sign1 = "!=";
                            check++;
                            break;
                        default:
                            Error.type_op_for_comparator_sigh();
                            break;
                        case "$str":
                        case "$string":
                            SetUp.banner("string id", 6);
                            Console.Write("$: ");
                            int var_num8;
                            bool flag8 = int.TryParse(Console.ReadLine(), out var_num8);
                            if (flag8 == true)
                            {
                                try
                                {
                                    if (string_list[var_num8] == "<" || string_list[var_num8] == ">" || string_list[var_num8] == "=" || string_list[var_num8] == "<=" || string_list[var_num8] == ">=" || string_list[var_num8] == "!=")
                                    {
                                        sign1 = string_list[var_num8];
                                        check++;
                                    }
                                    else
                                    {
                                        Error.type_op_for_comparator_sigh();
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
                            break;
                    }
                    if (check == 3)
                    {
                        string condition = " ";
                        if (sign1 == "<") { condition = "a<b"; }
                        if (sign1 == ">") { condition = "a>b"; }
                        if (sign1 == "=") { condition = "a=b"; }
                        if (sign1 == "<=") { condition = "a<=b"; }
                        if (sign1 == ">=") { condition = "a>=b"; }
                        if (sign1 == "!=") { condition = "a!=b"; }
                        bool true_false = false;
                        switch (condition)
                        {
                            case "a>b":
                                if (a > b == true) { true_false = true; } else { true_false = false; }
                                break;
                            case "a<b":
                                if (a < b == true) { true_false = true; } else { true_false = false; }
                                break;
                            case "a=b":
                                if (a == b == true) { true_false = true; } else { true_false = false; }
                                break;
                            case "a>=b":
                                if (a >= b == true) { true_false = true; } else { true_false = false; }
                                break;
                            case "a<=b":
                                if (a <= b == true) { true_false = true; } else { true_false = false; }
                                break;
                            case "a!=b":
                                if (a != b == true) { true_false = true; } else { true_false = false; }
                                break;
                        }
                        bool_list[bool_count] = true_false;
                        SetUp.banner("bool", 7);
                        Console.Write("$!{0}: {1}", bool_count, true_false);
                        Console.WriteLine();
                    }
                }
            }
        }

        public static void if_string_startwith_method()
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
                    Console.Write("Enter Char: ");
                    string character = Console.ReadLine();
                    if (character.Trim() == "" || character.Trim() == "|")
                    {
                        Error.type_character();
                    }
                    else
                    {
                        switch (character)
                        {
                            case "$str":
                            case "$string":
                                SetUp.banner("string id", 3);
                                Console.Write("$: ");
                                int var_num1;
                                bool flag1 = int.TryParse(Console.ReadLine(), out var_num1);
                                if (flag1 == true)
                                {
                                    try
                                    {
                                        character = string_list[var_num1];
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
                                SetUp.banner("number id", 3);
                                Console.Write("$$: ");
                                int var_num2;
                                bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                                if (flag2 == true)
                                {
                                    try
                                    {
                                        character = Convert.ToString(number_list[var_num2]);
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
                                character = LocalVar.var_time_full;
                                break;
                            case "$time.hour":
                                LocalVar.time_hour_localvar();
                                character = LocalVar.var_time_hour;
                                break;
                            case "$time.minute":
                                LocalVar.time_minute_localvar();
                                character = LocalVar.var_time_minute;
                                break;
                            case "$time.second":
                                LocalVar.time_second_localvar();
                                character = LocalVar.var_time_second;
                                break;
                            case "$date":
                            case "$date.full":
                                LocalVar.date_full_localvar();
                                character = LocalVar.var_date_full;
                                break;
                            case "$date.day":
                                LocalVar.date_day_localvar();
                                character = LocalVar.var_date_day;
                                break;
                            case "$date.dayname":
                                LocalVar.date_dayname_localvar();
                                character = LocalVar.var_date_dayname;
                                break;
                            case "$date.month":
                                LocalVar.date_month_localvar();
                                character = LocalVar.var_date_month;
                                break;
                            case "$date.year":
                                LocalVar.date_year_localvar();
                                character = LocalVar.var_date_year;
                                break;
                            case "$$random":
                                LocalVar.random_number_localvar();
                                character = LocalVar.var_random_number.ToString();
                                break;
                            case "$$pi":
                                character = Convert.ToString(LocalVar.var_pi_number);
                                break;
                            case "$line":
                                LocalVar.line_localvar();
                                character = LocalVar.var_line;
                                break;
                            case "$!bool":
                                SetUp.banner("bool id", 3);
                                Console.Write("$: ");
                                int var_num3;
                                bool flag3 = int.TryParse(Console.ReadLine(), out var_num3);
                                if (flag3 == true)
                                {
                                    try
                                    {
                                        character = Convert.ToString(bool_list[var_num3]);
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
                                character = Convert.ToString(LocalVar.var_bool_false);
                                break;
                            case "$!true":
                                character = Convert.ToString(LocalVar.var_bool_true);
                                break;
                            default:
                                break;
                        }

                        try
                        {
                            bool str_startwith = string_list[var_num].StartsWith(character);
                            bool_list[bool_count] = str_startwith;
                            SetUp.banner("bool", 4);
                            Console.Write("$!{0}: {1}", bool_count, str_startwith);
                            Console.WriteLine();
                        }
                        catch (NullReferenceException)
                        {
                            bool_list[bool_count] = false;
                            SetUp.banner("bool", 4);
                            Console.Write("$!{0}: {1}", bool_count, false);
                            Console.WriteLine();
                        }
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
        public static void if_string_endwith_method()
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
                    Console.Write("Enter Char: ");
                    string character = Console.ReadLine();
                    if (character.Trim() == "" || character.Trim() == "|")
                    {
                        Error.type_character();
                    }
                    else
                    {
                        switch (character)
                        {
                            case "$str":
                            case "$string":
                                SetUp.banner("string id", 3);
                                Console.Write("$: ");
                                int var_num1;
                                bool flag1 = int.TryParse(Console.ReadLine(), out var_num1);
                                if (flag1 == true)
                                {
                                    try
                                    {
                                        character = string_list[var_num1];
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
                                SetUp.banner("number id", 3);
                                Console.Write("$$: ");
                                int var_num2;
                                bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                                if (flag2 == true)
                                {
                                    try
                                    {
                                        character = Convert.ToString(number_list[var_num2]);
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
                                character = LocalVar.var_time_full;
                                break;
                            case "$time.hour":
                                LocalVar.time_hour_localvar();
                                character = LocalVar.var_time_hour;
                                break;
                            case "$time.minute":
                                LocalVar.time_minute_localvar();
                                character = LocalVar.var_time_minute;
                                break;
                            case "$time.second":
                                LocalVar.time_second_localvar();
                                character = LocalVar.var_time_second;
                                break;
                            case "$date":
                            case "$date.full":
                                LocalVar.date_full_localvar();
                                character = LocalVar.var_date_full;
                                break;
                            case "$date.day":
                                LocalVar.date_day_localvar();
                                character = LocalVar.var_date_day;
                                break;
                            case "$date.dayname":
                                LocalVar.date_dayname_localvar();
                                character = LocalVar.var_date_dayname;
                                break;
                            case "$date.month":
                                LocalVar.date_month_localvar();
                                character = LocalVar.var_date_month;
                                break;
                            case "$date.year":
                                LocalVar.date_year_localvar();
                                character = LocalVar.var_date_year;
                                break;
                            case "$$random":
                                LocalVar.random_number_localvar();
                                character = LocalVar.var_random_number.ToString();
                                break;
                            case "$$pi":
                                character = Convert.ToString(LocalVar.var_pi_number);
                                break;
                            case "$line":
                                LocalVar.line_localvar();
                                character = LocalVar.var_line;
                                break;
                            case "$!bool":
                                SetUp.banner("bool id", 3);
                                Console.Write("$: ");
                                int var_num3;
                                bool flag3 = int.TryParse(Console.ReadLine(), out var_num3);
                                if (flag3 == true)
                                {
                                    try
                                    {
                                        character = Convert.ToString(bool_list[var_num3]);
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
                                character = Convert.ToString(LocalVar.var_bool_false);
                                break;
                            case "$!true":
                                character = Convert.ToString(LocalVar.var_bool_true);
                                break;
                            default:
                                break;
                        }
                        try
                        {
                            bool str_startwith = string_list[var_num].EndsWith(character);
                            bool_list[bool_count] = str_startwith;
                            SetUp.banner("bool", 4);
                            Console.Write("$!{0}: {1}", bool_count, str_startwith);
                            Console.WriteLine();
                        }
                        catch (NullReferenceException)
                        {
                            bool_list[bool_count] = false;
                            SetUp.banner("bool", 4);
                            Console.Write("$!{0}: {1}", bool_count, false);
                            Console.WriteLine();
                        }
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


        public static void if_string_indexof_method()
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
                    Console.Write("Enter Char: ");
                    string character = Console.ReadLine();
                    if (character.Trim() == "" || character.Trim() == "|")
                    {
                        Error.type_character();
                    }
                    else
                    {
                        switch (character)
                        {
                            case "$str":
                            case "$string":
                                SetUp.banner("string id", 3);
                                Console.Write("$: ");
                                int var_num1;
                                bool flag1 = int.TryParse(Console.ReadLine(), out var_num1);
                                if (flag1 == true)
                                {
                                    try
                                    {
                                        character = string_list[var_num1];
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
                                SetUp.banner("number id", 3);
                                Console.Write("$$: ");
                                int var_num2;
                                bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                                if (flag2 == true)
                                {
                                    try
                                    {
                                        character = Convert.ToString(number_list[var_num2]);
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
                                character = LocalVar.var_time_full;
                                break;
                            case "$time.hour":
                                LocalVar.time_hour_localvar();
                                character = LocalVar.var_time_hour;
                                break;
                            case "$time.minute":
                                LocalVar.time_minute_localvar();
                                character = LocalVar.var_time_minute;
                                break;
                            case "$time.second":
                                LocalVar.time_second_localvar();
                                character = LocalVar.var_time_second;
                                break;
                            case "$date":
                            case "$date.full":
                                LocalVar.date_full_localvar();
                                character = LocalVar.var_date_full;
                                break;
                            case "$date.day":
                                LocalVar.date_day_localvar();
                                character = LocalVar.var_date_day;
                                break;
                            case "$date.dayname":
                                LocalVar.date_dayname_localvar();
                                character = LocalVar.var_date_dayname;
                                break;
                            case "$date.month":
                                LocalVar.date_month_localvar();
                                character = LocalVar.var_date_month;
                                break;
                            case "$date.year":
                                LocalVar.date_year_localvar();
                                character = LocalVar.var_date_year;
                                break;
                            case "$$random":
                                LocalVar.random_number_localvar();
                                character = LocalVar.var_random_number.ToString();
                                break;
                            case "$$pi":
                                character = Convert.ToString(LocalVar.var_pi_number);
                                break;
                            case "$line":
                                LocalVar.line_localvar();
                                character = LocalVar.var_line;
                                break;
                            case "$!bool":
                                SetUp.banner("bool id", 3);
                                Console.Write("$: ");
                                int var_num3;
                                bool flag3 = int.TryParse(Console.ReadLine(), out var_num3);
                                if (flag3 == true)
                                {
                                    try
                                    {
                                        character = Convert.ToString(bool_list[var_num3]);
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
                                character = Convert.ToString(LocalVar.var_bool_false);
                                break;
                            case "$!true":
                                character = Convert.ToString(LocalVar.var_bool_true);
                                break;
                            default:
                                break;
                        }
                        try
                        {
                            int str_indexof = string_list[var_num].IndexOf(character);
                            if (str_indexof >= 0)
                            {
                                bool_list[bool_count] = true;
                                SetUp.banner("bool", 4);
                                Console.Write("$!{0}: {1}", bool_count, true);
                                Console.WriteLine();
                            }
                            else
                            {
                                bool_list[bool_count] = false;
                                SetUp.banner("bool", 4);
                                Console.Write("$!{0}: {1}", bool_count, false);
                                Console.WriteLine();
                            }
                        }
                        catch (NullReferenceException)
                        {
                            bool_list[bool_count] = false;
                            SetUp.banner("bool", 4);
                            Console.Write("$!{0}: {1}", bool_count, false);
                            Console.WriteLine();
                        }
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


















    }
}

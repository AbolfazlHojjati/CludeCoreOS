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

    public class loop_class : Code
    {
        static int loop_range = 0;
        public static void loop_method()
        {
            SetUp.banner("loop", 1);
            Console.Write("Enter Range Number: ");
            sbyte check = 0;
            int range = 0;
            int jump = 0;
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
                if (range <= 1)
                {
                    Error.number_is_not_limited_number();
                }
                else
                {
                    loop_range_list[count] = range;
                    SetUp.banner("loop", 3);
                    Console.Write("Enter Jump Number: ");
                    string select1 = Console.ReadLine().Trim();
                    switch (select1)
                    {
                        default:
                            try
                            {
                                jump = Convert.ToInt32(select1);
                                check++;
                            }
                            catch (FormatException)
                            {
                                jump = 1;
                                check++;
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
                                    jump = Convert.ToInt32(number_list[var_num2]);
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
                                    jump = Convert.ToInt32(string_list[var_num3]);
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
                            jump = LocalVar.var_random_number;
                            check++;
                            break;
                        case "$$pi":
                            jump = Convert.ToInt32(LocalVar.var_pi_number);
                            check++;
                            break;
                    }
                    if (check == 2)
                    {
                        if (jump <= 0)
                        {
                            jump = 1;
                        }
                        loop_jump_list[count] = jump;
                        SetUp.banner("loop", 5);
                        Console.Write("Enter Code: ");
                        string code = Console.ReadLine().Trim();
                        switch (code.Trim())
                        {
                            case "$str":
                            case "$string":
                                SetUp.banner("string id", 6);
                                Console.Write("$: ");
                                int var_num;
                                bool flag = int.TryParse(Console.ReadLine(), out var_num);
                                if (flag == true)
                                {
                                    try
                                    {
                                        code = string_list[var_num];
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
                        }
                        switch (code.Trim())
                        {
                            case "echo":
                            case "echo.line":
                                loop_code_list[count] = "echo.line";
                                echo_class.echo_method();
                                break;
                            case "echo.write":
                                loop_code_list[count] = "echo.write";
                                echo_class.echo_method();
                                break;
                            case "echo.write.endcount.right":
                                loop_code_list[count] = "echo.write.endcount.right";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.line.endcount.right":
                            case "echo.endcount.right":
                                loop_code_list[count] = "echo.endcount.right";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.write.startcount.right":
                                loop_code_list[count] = "echo.write.startcount.right";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.line.startcount.right":
                            case "echo.startcount.right":
                                loop_code_list[count] = "echo.startcount.right";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.write.endcount.left":
                                loop_code_list[count] = "echo.write.endcount.left";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.line.endcount.left":
                            case "echo.endcount.left":
                                loop_code_list[count] = "echo.endcount.left";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.write.startcount.left":
                                loop_code_list[count] = "echo.write.startcount.left";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.line.startcount.left":
                            case "echo.startcount.left":
                                loop_code_list[count] = "echo.startcount.left";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.empty":
                                loop_code_list[count] = "echo.empty";
                                break;
                            case "use":
                                loop_code_list[count] = "command.break.load";
                                loop_code_use();
                                break;





                            case "color.clear;":
                            case "history;":
                            case "time;":
                            case "date;":
                            case "pwd;":
                            case "ls;":
                            case "ls.info;":
                            case "hello;":
                            case "ip;":
                            case "paste;":
                            case "uname;":
                            case "whoami;":
                            case "cal;":
                            case "uptime;":
                            case "clear;":
                            case "version.changelog;":
                            case "ver.changelog;":
                            case "info;":
                            case "top;":
                                code = code.Trim().Remove(code.Length - 1);
                                loop_code_list[count] = "command."+ code;
                                break;
                            
                            case "echo;":
                            case "color;":
                            case "cd;":
                            case "touch;":
                            case "copy;":
                            case "figlet;":
                            case "remove;":
                            case "removedir;":
                            case "removedir.all;":
                            case "version;":
                            case "ver;":
                            case "chdrive;":
                            case "math;":
                            case "math.avg;":
                            case "math.bmi;":
                            case "math.parity;":
                            case "math.round;":
                            case "math.sqrt;":
                            case "math.abs;":
                            case "math.comp;":
                            case "count;":
                            case "kill;":
                            case "rename;":
                            case "makedir;":
                            case "ishere;":
                            case "read;":
                            case "beep;":
                            case "random;":
                            case "random.text;":
                            case "random.number;":
                            case "random.symbol;":
                            case "random.text.number;":
                            case "random.number.text;":
                            case "random.number.symbol;":
                            case "random.symbol.number;":
                            case "random.text.symbol;":
                            case "random.symbol.text;":
                            case "random.text.number.symbol;":
                            case "random.text.symbol.number;":
                            case "random.number.text.symbol;":
                            case "random.number.symbol.text;":
                            case "random.symbol.text.number;":
                            case "random.symbol.number.text;":
                            case "space;":
                            case "spell;":
                            case "reverse;":
                            case "timer;":
                            case "move;":
                            case "run;":
                            case "web;":
                            case "ping;":
                            case "help;":
                            case "read.end;":
                            case "read.start;":
                            case "tput;":
                            case "pipe;":
                            case "renamedir;":
                            case "read.line;":
                            case "grep;":
                            case "grep.outbool;":
                            case "grep.outline;":
                            case "grep.outcount;":
                            case "zip;":
                            case "unzip;":
                            case "loop;":
                            case "wget;":
                                code = code.Trim().Remove(code.Length - 1);
                                loop_code_list[count] = "command."+ code;
                                loop_code_cludecore();
                                break;
                           

                            default:
                                sbyte check_new = 0;
                                if (code.StartsWith("new ") == true) //new
                                {
                                    string arg = code.Substring(4);
                                    switch (arg.Trim())
                                    {
                                        case "str":
                                        case "string":
                                            loop_range = range;
                                            loop_new_string();
                                            check_new++;
                                            loop_code_list[count] = "not";////
                                            break;
                                        case "num":
                                        case "number":
                                            loop_range = range;
                                            loop_new_number();
                                            check_new++;
                                            loop_code_list[count] = "not";////
                                            break;
                                        case "bool":
                                            loop_range = range;
                                            loop_new_bool();
                                            check_new++;
                                            loop_code_list[count] = "not";////
                                            break;
                                    }
                                }
                                if (check_new == 0)
                                {
                                    Error.name_is_not_defind_in_loop();
                                    loop_code_list[count] = "not";////
                                }
                                break;
                        }

                    }
                }
            }
        }







        public static void loop_code_use()
        {
            SetUp.banner("use", 7);
            Console.Write("Enter Break File Name: ");
            string input = Console.ReadLine().Trim();
            switch (input)
            {
                case "$str":
                case "$string":
                    SetUp.banner("string id", 8);
                    Console.Write("$: ");
                    int var_num;
                    bool flag = int.TryParse(Console.ReadLine(), out var_num);
                    if (flag == true)
                    {
                        try
                        {
                            loop_arg_list[count] = string_list[var_num];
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
                default:
                    if (input != "")
                    {
                        if (File.Exists(CludeCoreOS.Kernel.Address + input))
                        {
                            loop_arg_list[count] = input;
                        }
                        else
                        {
                            loop_arg_list[count] = input;
                            CludeCoreOS.Error.FileNotFound(input);
                        }
                    }
                    else
                    {
                        Error.type_something();
                    }
                    break;
            }

        }

        public static void loop_code_cludecore()
        {
            SetUp.banner("cludecore", 7);
            Console.Write("Enter Input: ");
            string input = Console.ReadLine();
            switch (input.Trim())
            {
                case "$str":
                case "$string":
                    SetUp.banner("string id", 8);
                    Console.Write("$: ");
                    int var_num;
                    bool flag = int.TryParse(Console.ReadLine(), out var_num);
                    if (flag == true)
                    {
                        try
                        {
                            loop_arg_list[count] = string_list[var_num];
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
                    SetUp.banner("number id", 8);
                    Console.Write("$$: ");
                    int var_num1;
                    bool flag1 = int.TryParse(Console.ReadLine(), out var_num1);
                    if (flag1 == true)
                    {
                        try
                        {
                            loop_arg_list[count] = number_list[var_num1].ToString();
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
                case "$!bool":
                    SetUp.banner("bool id", 8);
                    Console.Write("$: ");
                    int var_num2;
                    bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                    if (flag2 == true)
                    {
                        try
                        {
                            loop_arg_list[count] = bool_list[var_num2].ToString();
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
                case "$$pi":
                    loop_arg_list[count] = Convert.ToString(LocalVar.var_pi_number);
                    break;
                case "$!false":
                    loop_arg_list[count] = Convert.ToString(LocalVar.var_bool_false);
                    break;
                case "$!true":
                    loop_arg_list[count] = Convert.ToString(LocalVar.var_bool_true);
                    break;
                default:
                    loop_arg_list[count] = input;
                    break;
            }

        }






        static void loop_new_string()
        {
            SetUp.banner("string", 1);
            string loop_str = "";
            Console.Write("${0} To Range {1}: ", string_count, loop_range);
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
                            loop_str = string_list[var_num1];
                            SetUp.banner("string", 3);
                            Console.Write("${0} To Range {1}: {2}", string_count, loop_range, string_list[var_num1]);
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
                            loop_str = Convert.ToString(number_list[var_num2]);
                            SetUp.banner("string", 3);
                            Console.Write("${0} To Range {1}: {2}", string_count, loop_range, number_list[var_num2]);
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
                    loop_str = LocalVar.var_time_full;
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_time_full);
                    Console.WriteLine();
                    break;
                case "$time.hour":
                    LocalVar.time_hour_localvar();
                    loop_str = LocalVar.var_time_hour;
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_time_hour);
                    Console.WriteLine();
                    break;
                case "$time.minute":
                    LocalVar.time_minute_localvar();
                    loop_str = LocalVar.var_time_minute;
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_time_minute);
                    Console.WriteLine();
                    break;
                case "$time.second":
                    LocalVar.time_second_localvar();
                    loop_str = LocalVar.var_time_second;
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_time_second);
                    Console.WriteLine();
                    break;
                case "$date":
                case "$date.full":
                    LocalVar.date_full_localvar();
                    loop_str = LocalVar.var_date_full;
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_date_full);
                    Console.WriteLine();
                    break;
                case "$date.day":
                    LocalVar.date_day_localvar();
                    loop_str = LocalVar.var_date_day;
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_date_day);
                    Console.WriteLine();
                    break;
                case "$date.dayname":
                    LocalVar.date_dayname_localvar();
                    loop_str = LocalVar.var_date_dayname;
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_date_dayname);
                    Console.WriteLine();
                    break;
                case "$date.month":
                    LocalVar.date_month_localvar();
                    loop_str = LocalVar.var_date_month;
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_date_month);
                    Console.WriteLine();
                    break;
                case "$date.year":
                    LocalVar.date_year_localvar();
                    loop_str = LocalVar.var_date_year;
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_date_year);
                    Console.WriteLine();
                    break;
                case "$$random":
                    LocalVar.random_number_localvar();
                    loop_str = LocalVar.var_random_number.ToString();
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_random_number);
                    Console.WriteLine();
                    break;
                case "$$pi":
                    loop_str = Convert.ToString(LocalVar.var_pi_number);
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_pi_number);
                    Console.WriteLine();
                    break;
                case "$line":
                    LocalVar.line_localvar();
                    loop_str = LocalVar.var_line;
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_line);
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
                            loop_str = Convert.ToString(bool_list[var_num3]);
                            SetUp.banner("string", 3);
                            Console.Write("${0} To Range {1}: {2}", string_count, loop_range, bool_list[var_num3]);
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
                    loop_str = Convert.ToString(LocalVar.var_bool_false);
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_bool_false);
                    Console.WriteLine();
                    break;
                case "$!true":
                    loop_str = Convert.ToString(LocalVar.var_bool_true);
                    SetUp.banner("string", 2);
                    Console.Write("${0} To Range {1}: {2}", string_count, loop_range, LocalVar.var_bool_true);
                    Console.WriteLine();
                    break;
                default:
                    if (str == "") { loop_str = ""; }
                    else { loop_str = str; }
                    break;
            }
            for (int i = 0; i < loop_range; i++)
            {
                string_list[string_count] = loop_str;
                string_count++;
            }
        }

        static void loop_new_number()
        {
            SetUp.banner("number", 1);
            double loop_num = 0;
            Console.Write("Enter Number: ");
            string select = Console.ReadLine().Trim();
            switch (select)
            {
                default:
                    try
                    {
                        loop_num = Convert.ToDouble(select);
                        SetUp.banner("number", 2);
                        Console.WriteLine("$${0} To Range {1}: {2}", number_count, loop_range, select.Trim());
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_number();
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
                            loop_num = number_list[var_num2];
                            SetUp.banner("number", 3);
                            Console.Write("$${0} To Range {1}: {2}", number_count, loop_range, number_list[var_num2]);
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
                            loop_num = Convert.ToDouble(string_list[var_num3]);
                            SetUp.banner("number", 3);
                            Console.Write("$${0} To Range {1}: {2}", number_count, loop_range, string_list[var_num3]);
                            Console.WriteLine();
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
                    loop_num = LocalVar.var_random_number;
                    SetUp.banner("number", 2);
                    Console.Write("$${0} To Range {1}: {2}", number_count, loop_range, LocalVar.var_random_number);
                    Console.WriteLine();
                    break;
                case "$$pi":
                    loop_num = Convert.ToInt32(LocalVar.var_pi_number);
                    SetUp.banner("number", 2);
                    Console.Write("$${0} To Range {1}: {2}", number_count, loop_range, LocalVar.var_pi_number);
                    Console.WriteLine();
                    break;
            }
            for (int i = 0; i < loop_range; i++)
            {
                number_list[number_count] = loop_num;
                number_count++;
            }
        }
        static void loop_new_bool()
        {
            SetUp.banner("bool", 1);
            bool loop_bool = false;
            Console.Write("$!{0} To Range {1}: ", bool_count, loop_range);
            string select = Console.ReadLine();
            switch (select.Trim())
            {
                case "true":
                    loop_bool = true;
                    break;
                case "false":
                    loop_bool = false;
                    break;
                case "$!false":
                    loop_bool = LocalVar.var_bool_false;
                    SetUp.banner("bool", 2);
                    Console.Write("$!{0} To Range {1}: {2}", bool_count, loop_range, LocalVar.var_bool_false);
                    Console.WriteLine();
                    break;
                case "$!true":
                    loop_bool = LocalVar.var_bool_true;
                    SetUp.banner("bool", 2);
                    Console.Write("$!{0} To Range {1}: {2}", bool_count, loop_range, LocalVar.var_bool_true);
                    Console.WriteLine();
                    break;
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
                            loop_bool = Convert.ToBoolean(string_list[var_num1]);
                            SetUp.banner("bool", 3);
                            Console.Write("$!{0} To Range {1}: {2}", bool_count, loop_range, string_list[var_num1]);
                            Console.WriteLine();
                        }
                        catch (IndexOutOfRangeException)
                        {
                            Error.string_not_found();
                        }
                        catch (FormatException)
                        {
                            Error.cant_convert_string_to_bool();
                        }
                    }
                    else
                    {
                        Error.type_id_of_string();
                    }
                    break;
                case "$!bool":
                    SetUp.banner("bool id", 2);
                    Console.Write("$: ");
                    int var_num2;
                    bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                    if (flag2 == true)
                    {
                        try
                        {
                            loop_bool = bool_list[var_num2];
                            SetUp.banner("bool", 3);
                            Console.Write("$!{0} To Range {1}: {2}", bool_count, loop_range, bool_list[var_num2]);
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
                default:
                    Error.type_true_or_false();
                    break;
            }
            for (int i = 0; i < loop_range; i++)
            {
                bool_list[bool_count] = loop_bool;
                bool_count++;
            }
        }





























    }
}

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
    public class bool_class : Code
    {
        public static void new_bool_method()
        {
            SetUp.banner("bool", 1);
            Console.Write("$!{0}: ", bool_count);
            string select = Console.ReadLine();
            switch (select.Trim().ToLower())
            {
                case "true":
                    bool_list[bool_count] = true;
                    break;
                case "false":
                    bool_list[bool_count] = false;
                    break;
                case "$!false":
                    bool_list[bool_count] = LocalVar.var_bool_false;
                    SetUp.banner("bool", 2);
                    Console.Write("$!{0}: {1}", bool_count, LocalVar.var_bool_false);
                    Console.WriteLine();
                    break;
                case "$!true":
                    bool_list[bool_count] = LocalVar.var_bool_true;
                    SetUp.banner("bool", 2);
                    Console.Write("$!{0}: {1}", bool_count, LocalVar.var_bool_true);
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
                            bool_list[bool_count] = Convert.ToBoolean(string_list[var_num1]);
                            SetUp.banner("bool", 3);
                            Console.Write("$!{0}: {1}", bool_count, string_list[var_num1]);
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
                        Error.type_id_of_bool();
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
                            bool_list[bool_count] = bool_list[var_num2];
                            SetUp.banner("bool", 3);
                            Console.Write("$!{0}: {1}", bool_count, bool_list[var_num2]);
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
        }
        public static void pointer_bool_method()
        {
            SetUp.banner("bool id", 1);
            Console.Write("$!: ");
            int var_num;
            bool flag = int.TryParse(Console.ReadLine(), out var_num);
            if (flag == true)
            {
                SetUp.banner("bool", 2);
                Console.Write("$!{0}: {1}", var_num, bool_list[var_num]);
                Console.WriteLine();
                SetUp.banner("bool", 3);
                Console.Write("Enter New For $!{0}: ", var_num);
                string select = Console.ReadLine();
                switch (select.Trim().ToLower())
                {
                    case "true":
                        bool_list[var_num] = true;
                        break;
                    case "false":
                        bool_list[var_num] = false;
                        break;
                    case "$!false":
                        bool_list[var_num] = LocalVar.var_bool_false;
                        SetUp.banner("bool", 4);
                        Console.Write("$!{0}: {1}", var_num, LocalVar.var_bool_false);
                        Console.WriteLine();
                        break;
                    case "$!true":
                        bool_list[var_num] = LocalVar.var_bool_true;
                        SetUp.banner("bool", 4);
                        Console.Write("$!{0}: {1}", var_num, LocalVar.var_bool_true);
                        Console.WriteLine();
                        break;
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
                                bool_list[var_num] = Convert.ToBoolean(string_list[var_num1]);
                                SetUp.banner("bool", 5);
                                Console.Write("$!{0}: {1}", var_num, string_list[var_num1]);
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
                        SetUp.banner("bool id", 4);
                        Console.Write("$: ");
                        int var_num2;
                        bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                        if (flag2 == true)
                        {
                            try
                            {
                                bool_list[var_num] = bool_list[var_num2];
                                SetUp.banner("bool", 5);
                                Console.Write("$!{0}: {1}", var_num, bool_list[var_num2]);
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
            }
            else
            {
                Error.type_id_of_bool();
            }
        }




    }
}

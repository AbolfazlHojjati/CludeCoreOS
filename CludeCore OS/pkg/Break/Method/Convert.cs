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
    public class convert_class : Code
    {
        public static void convert_tobool()
        {
            SetUp.banner("convert", 1);
            Console.Write("Enter: ");
            string select = Console.ReadLine();
            switch (select.Trim())
            {
                case "$str":
                case "$string":
                    SetUp.banner("string id", 2);
                    Console.Write("$: ");
                    int var_num1;
                    bool flag = int.TryParse(Console.ReadLine(), out var_num1);
                    if (flag == true)
                    {
                        try
                        {
                            if (string_list[var_num1] == "" || string_list[var_num1] == null)
                            {
                                bool_list[bool_count] = Convert.ToBoolean("FOR BUG");
                            }
                            else
                            {
                                bool_list[bool_count] = Convert.ToBoolean(string_list[var_num1]);
                            }
                            SetUp.banner("bool", 3);
                            Console.Write("$!{0}: {1}", bool_count, bool_list[bool_count]);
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
                default:
                    Error.name_is_not_defind_in_convert_tobool();
                    break;
            }
        }
        public static void convert_tonumber()
        {
            SetUp.banner("convert", 1);
            Console.Write("Enter: ");
            string select = Console.ReadLine();
            switch (select.Trim())
            {
                case "$str":
                case "$string":
                    SetUp.banner("string id", 2);
                    Console.Write("$: ");
                    int var_num1;
                    bool flag = int.TryParse(Console.ReadLine(), out var_num1);
                    if (flag == true)
                    {
                        try
                        {
                            if (string_list[var_num1] == "" || string_list[var_num1] == null)
                            {
                                number_list[number_count] = Convert.ToDouble("FOR BUG");
                            }
                            else
                            {
                                number_list[number_count] = Convert.ToDouble(string_list[var_num1]);
                            }
                            SetUp.banner("number", 3);
                            Console.Write("$${0}: {1}", number_count, number_list[number_count]);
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
                default:
                    Error.name_is_not_defind_in_convert_tonumber();
                    break;
            }
        }
        public static void convert_tostring()
        {
            SetUp.banner("convert", 1);
            Console.Write("Enter: ");
            string select = Console.ReadLine();
            switch (select.Trim())
            {
                case "$$num":
                case "$$number":
                    SetUp.banner("number id", 2);
                    Console.Write("$$: ");
                    int var_num1;
                    bool flag1 = int.TryParse(Console.ReadLine(), out var_num1);
                    if (flag1 == true)
                    {
                        try
                        {
                            string_list[string_count] = Convert.ToString(number_list[var_num1]);
                            SetUp.banner("string", 3);
                            Console.Write("${0}: {1}", string_count, string_list[string_count]);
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
                case "$$random":
                    LocalVar.random_number_localvar();
                    string_list[string_count] = LocalVar.var_random_number.ToString();
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, string_list[string_count]);
                    Console.WriteLine();
                    break;
                case "$$pi":
                    string_list[string_count] = Convert.ToString(LocalVar.var_pi_number);
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, string_list[string_count]);
                    Console.WriteLine();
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
                            string_list[string_count] = Convert.ToString(bool_list[var_num2]);
                            SetUp.banner("string", 3);
                            Console.Write("${0}: {1}", string_count, string_list[string_count]);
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
                    Console.Write("${0}: {1}", string_count, string_list[string_count]);
                    Console.WriteLine();
                    break;
                case "$!true":
                    string_list[string_count] = Convert.ToString(LocalVar.var_bool_true);
                    SetUp.banner("string", 2);
                    Console.Write("${0}: {1}", string_count, string_list[string_count]);
                    Console.WriteLine();
                    break;
                default:
                    Error.name_is_not_defind_in_convert_tostring();
                    break;
            }
        }



















    }
}


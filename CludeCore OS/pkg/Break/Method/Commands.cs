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
    public class BreakCommands : Code
    {
        public static void command_use()
        {
            SetUp.banner("use", 1);
            Console.Write("Enter Break File Name: ");
            string input = Console.ReadLine().Trim();
            switch (input)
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
                            command_code[count] = "command.break.load";
                            command_arg[count] = string_list[var_num];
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
                            command_code[count] = "command.break.load";
                            command_arg[count] = input;
                        }
                        else
                        {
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

        public static void command_cludecore(string command)
        {
            SetUp.banner("cludecore", 1);
            command_code[count] = "command." + command;
            Console.Write("Enter Input: ");
            string input = Console.ReadLine();
            switch (input.Trim())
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
                            command_arg[count] = string_list[var_num];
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
                    int var_num1;
                    bool flag1 = int.TryParse(Console.ReadLine(), out var_num1);
                    if (flag1 == true)
                    {
                        try
                        {
                            command_arg[count] = number_list[var_num1].ToString();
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
                    SetUp.banner("bool id", 2);
                    Console.Write("$: ");
                    int var_num2;
                    bool flag2 = int.TryParse(Console.ReadLine(), out var_num2);
                    if (flag2 == true)
                    {
                        try
                        {
                            command_arg[count] = bool_list[var_num2].ToString();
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
                    command_arg[count] = Convert.ToString(LocalVar.var_pi_number);
                    break;
                case "$!false":
                    command_arg[count] = Convert.ToString(LocalVar.var_bool_false);
                    break;
                case "$!true":
                    command_arg[count] = Convert.ToString(LocalVar.var_bool_true);
                    break;
                default:
                    command_arg[count] = input;
                    break;
            }
        }


















    }
}

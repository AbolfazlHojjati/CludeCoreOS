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
    public class open_class : Code
    {
        public static void open_link_method()
        {
            SetUp.banner("open", 1);
            Console.Write("Enter Link: ");
            string link = Console.ReadLine();
            switch (link.Trim())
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
                            open_link_list[count] = string_list[var_num];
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
                            open_link_list[count] = Convert.ToString(number_list[var_num2]);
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
                    open_link_list[count] = "$time.full";
                    break;
                case "$time.hour":
                    open_link_list[count] = "$time.hour";
                    break;
                case "$time.minute":
                    open_link_list[count] = "$time.minute";
                    break;
                case "$time.second":
                    open_link_list[count] = "$time.second";
                    break;
                case "$date":
                case "$date.full":
                    open_link_list[count] = "$date.full";
                    break;
                case "$date.day":
                    open_link_list[count] = "$date.day";
                    break;
                case "$date.dayname":
                    open_link_list[count] = "$date.dayname";
                    break;
                case "$date.month":
                    open_link_list[count] = "$date.month";
                    break;
                case "$date.year":
                    open_link_list[count] = "$date.year";
                    break;
                case "$$random":
                    open_link_list[count] = "$$random";
                    break;
                case "$$pi":
                    open_link_list[count] = Convert.ToString(LocalVar.var_pi_number);
                    break;
                case "$line":
                    open_link_list[count] = "line";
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
                            open_link_list[count] = Convert.ToString(bool_list[var_num8]);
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
                    open_link_list[count] = Convert.ToString(LocalVar.var_bool_false);
                    break;
                case "$!true":
                    open_link_list[count] = Convert.ToString(LocalVar.var_bool_true);
                    break;
                default:
                    if (link.Trim() == "|")
                    {
                        open_link_list[count] = " ";
                    }
                    else
                    {
                        open_link_list[count] = link;
                    }
                    break;
            }
        }
        public static void open_app_method()
        {
            SetUp.banner("open", 1);
            Console.Write("Enter App Name: ");
            string name = Console.ReadLine();
            switch (name.Trim())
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
                            if (string_list[var_num] != "" || string_list[var_num] != null)
                            {
                                open_app_list[count] = string_list[var_num];
                            }
                            else
                            {
                                Error.string_is_empty();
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
                default:
                    if (name != "" && name.Trim() != "|")
                    {
                        open_app_list[count] = name;
                    }
                    else
                    {
                        Error.type_name_of_app();
                        open_app_list[count] = "";
                    }
                    break;
            }
        }









    }
}
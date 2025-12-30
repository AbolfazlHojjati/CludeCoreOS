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

    public class echo_class : Code
    {
        public static void echo_method()
        {
            SetUp.banner("echo", 1);
            int check = 0;
            Console.Write("Enter Text: ");
            string text = Console.ReadLine();
            switch (text.Trim())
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
                            echo_list[count] = string_list[var_num];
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
                            echo_list[count] = Convert.ToString(number_list[var_num2]);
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
                case "$!bool":
                    SetUp.banner("bool id", 2);
                    Console.Write("$: ");
                    int var_num8;
                    bool flag8 = int.TryParse(Console.ReadLine(), out var_num8);
                    if (flag8 == true)
                    {
                        try
                        {
                            echo_list[count] = Convert.ToString(bool_list[var_num8]);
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
                case "$time":
                case "$time.full":
                    echo_list[count] = "$time.full";
                    check++;
                    break;
                case "$time.hour":
                    echo_list[count] = "$time.hour";
                    check++;
                    break;
                case "$time.minute":
                    echo_list[count] = "$time.minute";
                    check++;
                    break;
                case "$time.second":
                    echo_list[count] = "$time.second";
                    check++;
                    break;
                case "$date":
                case "$date.full":
                    echo_list[count] = "$date.full";
                    check++;
                    break;
                case "$date.day":
                    echo_list[count] = "$date.day";
                    check++;
                    break;
                case "$date.dayname":
                    echo_list[count] = "$date.dayname";
                    check++;
                    break;
                case "$date.month":
                    echo_list[count] = "$date.month";
                    check++;
                    break;
                case "$date.year":
                    echo_list[count] = "$date.year";
                    check++;
                    break;
                case "$$random":
                    echo_list[count] = "$$random";
                    check++;
                    break;
                case "$$pi":
                    echo_list[count] = Convert.ToString(LocalVar.var_pi_number);
                    check++;
                    break;
                case "$line":
                    echo_list[count] = "$line";
                    check++;
                    break;
                case "$!false":
                    echo_list[count] = Convert.ToString(LocalVar.var_bool_false);
                    check++;
                    break;
                case "$!true":
                    echo_list[count] = Convert.ToString(LocalVar.var_bool_true);
                    check++;
                    break;
                default:
                    if (text.Trim() == "|")
                    {
                        echo_list[count] = "";
                    }
                    else
                    {
                        echo_list[count] = text;
                    }
                    check++;
                    break;
            }
            if (text != "" && check == 1)
            {
                SetUp.banner("color", 3);
                Console.Write("Enter Color: ");
                string color_select = Console.ReadLine().Trim();
                switch (color_select)
                {
                    case "random":
                        echo_colorCH[count] = "random";
                        break;
                    case "$str":
                    case "$string":
                        SetUp.banner("string id", 4);
                        Console.Write("$: ");
                        int var_num;
                        bool flag = int.TryParse(Console.ReadLine(), out var_num);
                        if (flag == true)
                        {
                            try
                            {
                                if (string_list[var_num].Trim() == "")
                                {
                                    echo_colorCH[count] = "white";
                                }
                                else
                                {
                                    echo_colorCH[count] = string_list[var_num].Trim();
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
                    case "red":
                        echo_colorCH[count] = "red";
                        break;
                    case "blue":
                        echo_colorCH[count] = "blue";
                        break;
                    case "cyan":
                        echo_colorCH[count] = "cyan";
                        break;
                    case "green":
                        echo_colorCH[count] = "green";
                        break;
                    case "yellow":
                        echo_colorCH[count] = "yellow";
                        break;
                    case "magenta":
                        echo_colorCH[count] = "magenta";
                        break;
                    case "gray":
                        echo_colorCH[count] = "gray";
                        break;
                    case "darkred":
                    case "dark red":
                        echo_colorCH[count] = "darkred";
                        break;
                    case "darkblue":
                    case "dark blue":
                        echo_colorCH[count] = "darkblue";
                        break;
                    case "darkcyan":
                    case "dark cyan":
                        echo_colorCH[count] = "darkcyan";
                        break;
                    case "darkgreen":
                    case "dark green":
                        echo_colorCH[count] = "darkgreen";
                        break;
                    case "darkyellow":
                    case "dark yellow":
                        echo_colorCH[count] = "darkyellow";
                        break;
                    case "darkmagenta":
                    case "dark magenta":
                        echo_colorCH[count] = "darkmagenta";
                        break;
                    case "darkgray":
                    case "dark gray":
                        echo_colorCH[count] = "darkgray";
                        break;
                    default:
                        echo_colorCH[count] = "white";
                        break;
                }
            }
            else { }
        }

        public static void echo_colored_for_loop_method()
        {
            SetUp.banner("echo", 1);
            Console.Write("Enter Text: ");
            string text = Console.ReadLine();
            switch (text.Trim())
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
                            echo_list[count] = string_list[var_num];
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
                            echo_list[count] = Convert.ToString(number_list[var_num2]);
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
                    int var_num8;
                    bool flag8 = int.TryParse(Console.ReadLine(), out var_num8);
                    if (flag8 == true)
                    {
                        try
                        {
                            echo_list[count] = Convert.ToString(bool_list[var_num8]);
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
                case "$time":
                case "$time.full":
                    echo_list[count] = "$time.full";
                    break;
                case "$time.hour":
                    echo_list[count] = "$time.hour";
                    break;
                case "$time.minute":
                    echo_list[count] = "$time.minute";
                    break;
                case "$time.second":
                    echo_list[count] = "$time.second";
                    break;
                case "$date":
                case "$date.full":
                    echo_list[count] = "$date.full";
                    break;
                case "$date.day":
                    echo_list[count] = "$date.day";
                    break;
                case "$date.dayname":
                    echo_list[count] = "$date.dayname";
                    break;
                case "$date.month":
                    echo_list[count] = "$date.month";
                    break;
                case "$date.year":
                    echo_list[count] = "$date.year";
                    break;
                case "$$random":
                    echo_list[count] = "$$random";
                    break;
                case "$$pi":
                    echo_list[count] = Convert.ToString(LocalVar.var_pi_number);
                    break;
                case "$line":
                    echo_list[count] = "$line";
                    break;
                case "$!false":
                    echo_list[count] = Convert.ToString(LocalVar.var_bool_false);
                    break;
                case "$!true":
                    echo_list[count] = Convert.ToString(LocalVar.var_bool_true);
                    break;
                default:
                    if (text.Trim() == "|")
                    {
                        echo_list[count] = "";
                    }
                    else
                    {
                        echo_list[count] = text;
                    }
                    break;
            }
            SetUp.banner("color", 3);
            Console.Write("Enter Color: ");
            string color_select = Console.ReadLine().Trim();
            switch (color_select)
            {
                case "random":
                    echo_colorCH[count] = "random";
                    break;
                case "$str":
                case "$string":
                    SetUp.banner("string id", 4);
                    Console.Write("$: ");
                    int var_num;
                    bool flag = int.TryParse(Console.ReadLine(), out var_num);
                    if (flag == true)
                    {
                        try
                        {
                            if (string_list[var_num].Trim() == "")
                            {
                                echo_colorCH[count] = "white";
                            }
                            else
                            {
                                echo_colorCH[count] = string_list[var_num].Trim();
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
                case "red":
                    echo_colorCH[count] = "red";
                    break;
                case "blue":
                    echo_colorCH[count] = "blue";
                    break;
                case "cyan":
                    echo_colorCH[count] = "cyan";
                    break;
                case "green":
                    echo_colorCH[count] = "green";
                    break;
                case "yellow":
                    echo_colorCH[count] = "yellow";
                    break;
                case "magenta":
                    echo_colorCH[count] = "magenta";
                    break;
                case "gray":
                    echo_colorCH[count] = "gray";
                    break;
                case "darkred":
                case "dark red":
                    echo_colorCH[count] = "darkred";
                    break;
                case "darkblue":
                case "dark blue":
                    echo_colorCH[count] = "darkblue";
                    break;
                case "darkcyan":
                case "dark cyan":
                    echo_colorCH[count] = "darkcyan";
                    break;
                case "darkgreen":
                case "dark green":
                    echo_colorCH[count] = "darkgreen";
                    break;
                case "darkyellow":
                case "dark yellow":
                    echo_colorCH[count] = "darkyellow";
                    break;
                case "darkmagenta":
                case "dark magenta":
                    echo_colorCH[count] = "darkmagenta";
                    break;
                case "darkgray":
                case "dark gray":
                    echo_colorCH[count] = "darkgray";
                    break;
                default:
                    echo_colorCH[count] = "white";
                    break;
            }
        }


    }
}

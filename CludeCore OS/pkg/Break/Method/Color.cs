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
    public class color_class : Code
    {
        public static void color_method()
        {
            SetUp.banner("color", 1);
            Console.Write("Enter Color: ");
            string select = Console.ReadLine().Trim();
            switch (select)
            {
                case "random":
                    color[count] = "random";
                    break;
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
                            if (string_list[var_num] == null || string_list[var_num].Trim() == "|") { color[count] = "white"; }
                            else
                            {
                                color[count] = string_list[var_num].Trim();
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
                    color[count] = "red";
                    break;
                case "blue":
                    color[count] = "blue";
                    break;
                case "cyan":
                    color[count] = "cyan";
                    break;
                case "green":
                    color[count] = "green";
                    break;
                case "yellow":
                    color[count] = "yellow";
                    break;
                case "magenta":
                    color[count] = "magenta";
                    break;
                case "gray":
                    color[count] = "gray";
                    break;
                case "darkred":
                case "dark red":
                    color[count] = "darkred";
                    break;
                case "darkblue":
                case "dark blue":
                    color[count] = "darkblue";
                    break;
                case "darkcyan":
                case "dark cyan":
                    color[count] = "darkcyan";
                    break;
                case "darkgreen":
                case "dark green":
                    color[count] = "darkgreen";
                    break;
                case "darkyellow":
                case "dark yellow":
                    color[count] = "darkyellow";
                    break;
                case "darkmagenta":
                case "dark magenta":
                    color[count] = "darkmagenta";
                    break;
                case "darkgray":
                case "dark gray":
                    color[count] = "darkgray";
                    break;
                default:
                case "":
                case "|":
                    color[count] = "white";
                    break;
            }
        }

        public static void color_red_method()
        {
            color[count] = "red";
        }
        public static void color_blue_method()
        {
            color[count] = "blue";
        }
        public static void color_cyan_method()
        {
            color[count] = "cyan";
        }
        public static void color_green_method()
        {
            color[count] = "green";
        }
        public static void color_yellow_method()
        {
            color[count] = "yellow";
        }
        public static void color_magenta_method()
        {
            color[count] = "magenta";
        }
        public static void color_gray_method()
        {
            color[count] = "gray";
        }
        public static void color_darkred_method()
        {
            color[count] = "darkred";
        }
        public static void color_darkblue_method()
        {
            color[count] = "darkblue";
        }
        public static void color_darkcyan_method()
        {
            color[count] = "darkcyan";
        }
        public static void color_darkgreen_method()
        {
            color[count] = "darkgreen";
        }
        public static void color_darkyellow_method()
        {
            color[count] = "darkyellow";
        }
        public static void color_darkgray_method()
        {
            color[count] = "darkgray";
        }
        public static void color_darkmagenta_method()
        {
            color[count] = "darkmagenta";
        }
        public static void color_white_method()
        {
            color[count] = "white";
        }
        public static void color_random_method()
        {
            color[count] = "random";
        }

    }
}


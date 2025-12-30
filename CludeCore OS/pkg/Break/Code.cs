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

using CludeCoreOS;

namespace Break_Language
{

    public class Code : Kernel
    {
        public static string version = CludeCoreOS.Kernel.Break_Version;
        public static uint count = 0;
        public static string input = "";
        public static string[] code_name = new string[9999];
        public static List<string> save = new List<string>();
        public static string[] command_code = new string[9999];
        public static string[] command_arg = new string[9999];

        public static string[] echo_colorCH = new string[9999];
        public static string[] echo_list = new string[9999];
        public static double[] sleep_list = new double[9999];
        public static string[] string_list = new string[9999];
        public static double[] number_list = new double[9999];
        public static bool[] bool_list = new bool[9999];
        public static uint number_count = 0;
        public static uint string_count = 0;
        public static uint bool_count = 0;
        public static int[] loop_range_list = new int[9999];
        public static int[] loop_jump_list = new int[9999];
        public static string[] loop_code_list = new string[9999];
        public static string[] loop_arg_list = new string[9999];
        public static string[] open_link_list = new string[9999];
        public static string[] open_app_list = new string[9999];
        public static string[] color = new string[9999];
        public static int[] draw_line_x1_list = new int[9999];
        public static int[] draw_line_x2_list = new int[9999];
        public static int[] draw_line_y1_list = new int[9999];
        public static int[] draw_line_y2_list = new int[9999];
        public static string[] draw_line_color_list = new string[9999];
        public static int[] draw_line_random_range_list = new int[9999];
        public static string[] draw_line_random_color_list = new string[9999];
        public static int[] draw_circle_x1_list = new int[9999];
        public static int[] draw_circle_y1_list = new int[9999];
        public static int[] draw_circle_radius_list = new int[9999];
        public static string[] draw_circle_color_list = new string[9999];

        public static void Break()
        {
            SetUp.start_banner();
            for (int i = 0; i < 9999; i++)
            {
                string_list[i] = "";
            }
            input = "";
            while (input != ".exit")
            {
                try
                {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write(" >>> ");
                        Console.ForegroundColor = ConsoleColor.White;
                        input = Console.ReadLine().Trim();
                    switch (input.Trim())
                    {
                        case "echo":
                        case "echo.line":
                            count++;
                            code_name[count] = "echo.line";
                            echo_class.echo_method();
                            break;
                        case "echo.write":
                            count++;
                            code_name[count] = "echo.write";
                            echo_class.echo_method();
                            break;
                        case "echo.empty":
                            count++;
                            code_name[count] = "echo.empty";
                            break;
                        case "str.lower":
                        case "string.lower":
                            count++;
                            string_class.string_lower_method();
                            break;
                        case "str.upper":
                        case "string.upper":
                            count++;
                            string_class.string_upper_method();
                            break;
                        case "str.trim":
                        case "string.trim":
                            count++;
                            string_class.string_trim_method();
                            break;
                        case "str.reverse":
                        case "string.reverse":
                            count++;
                            string_class.string_reverse_method();
                            break;
                        case "str.length":
                        case "string.length":
                            count++;
                            string_class.string_length_method();
                            number_count++;
                            break;
                        case "set.str":
                        case "set.string":
                            count++;
                            string_class.pointer_string_method();
                            break;
                        case "set.num":
                        case "set.number":
                            count++;
                            number_class.pointer_number_method();
                            break;
                        case "num.next":
                        case "number.next":
                            count++;
                            number_class.number_next_method();
                            break;
                        case "num.back":
                        case "number.back":
                            count++;
                            number_class.number_back_method();
                            break;
                        case "set.bool":
                            count++;
                            bool_class.pointer_bool_method();
                            break;
                        case "equals":
                            count++;
                            equals_class.equals_method();
                            bool_count++;
                            break;
                        case "sleep":
                            count++;
                            code_name[count] = "sleep";
                            sleep_class.sleep_method();
                            break;
                        case "math.+":
                        case "math.add":
                            count++;
                            math_class.math_system_method("add");
                            number_count++;
                            break;
                        case "math.-":
                        case "math.sub":
                            count++;
                            math_class.math_system_method("sun");
                            number_count++;
                            break;
                        case "math./":
                        case "math.div":
                            count++;
                            math_class.math_system_method("div");
                            number_count++;
                            break;
                        case "math.*":
                        case "math.mul":
                            count++;
                            math_class.math_system_method("mul");
                            number_count++;
                            break;
                        case "math.**":
                        case "math.pow":
                            count++;
                            math_class.math_system_method("pow");
                            number_count++;
                            break;
                        case "math.sqrt":
                            count++;
                            math_class.math_sqrt_method();
                            number_count++;
                            break;
                        case "math.abs":
                            count++;
                            math_class.math_abs_method();
                            number_count++;
                            break;
                        case "math.avg":
                            count++;
                            math_class.math_system_method("avg");
                            number_count++;
                            break;
                        case "math.round":
                            count++;
                            math_class.math_round_method();
                            number_count++;
                            break;
                        case "loop":
                            count++;
                            code_name[count] = "loop";
                            loop_class.loop_method();
                            break;
                        case "open.link":
                            count++;
                            code_name[count] = "open.link";
                            open_class.open_link_method();
                            break;
                        case "open.app":
                            count++;
                            code_name[count] = "open.app";
                            open_class.open_app_method();
                            break;
                        case "color":
                            count++;
                            code_name[count] = "color";
                            color_class.color_method();
                            break;
                        case "color.reset":
                            count++;
                            code_name[count] = "color.reset";
                            break;
                        case "color.red":
                            count++;
                            code_name[count] = "color";
                            color_class.color_red_method();
                            break;
                        case "color.blue":
                            count++;
                            code_name[count] = "color";
                            color_class.color_blue_method();
                            break;
                        case "color.cyan":
                            count++;
                            code_name[count] = "color";
                            color_class.color_cyan_method();
                            break;
                        case "color.green":
                            count++;
                            code_name[count] = "color";
                            color_class.color_green_method();
                            break;
                        case "color.yellow":
                            count++;
                            code_name[count] = "color";
                            color_class.color_yellow_method();
                            break;
                        case "color.magenta":
                            count++;
                            code_name[count] = "color";
                            color_class.color_magenta_method();
                            break;
                        case "color.gray":
                            count++;
                            code_name[count] = "color";
                            color_class.color_gray_method();
                            break;
                        case "color.white":
                            count++;
                            code_name[count] = "color";
                            color_class.color_white_method();
                            break;
                        case "color.random":
                            count++;
                            code_name[count] = "color";
                            color_class.color_random_method();
                            break;
                        case "color.darkred":
                        case "color.dark red":
                            count++;
                            code_name[count] = "color";
                            color_class.color_darkred_method();
                            break;
                        case "color.darkblue":
                        case "color.dark blue":
                            count++;
                            code_name[count] = "color";
                            color_class.color_darkblue_method();
                            break;
                        case "color.darkcyan":
                        case "color.dark cyan":
                            count++;
                            code_name[count] = "color";
                            color_class.color_darkcyan_method();
                            break;
                        case "color.darkgreen":
                        case "color.dark green":
                            count++;
                            code_name[count] = "color";
                            color_class.color_darkgreen_method();
                            break;
                        case "color.darkyellow":
                        case "color.dark yellow":
                            count++;
                            code_name[count] = "color";
                            color_class.color_darkyellow_method();
                            break;
                        case "color.darkmagenta":
                        case "color.dark magenta":
                            count++;
                            code_name[count] = "color";
                            color_class.color_darkmagenta_method();
                            break;
                        case "color.darkgray":
                        case "color.dark gray":
                            count++;
                            code_name[count] = "color";
                            color_class.color_darkgray_method();
                            break;
                        case "end":
                            count++;
                            code_name[count] = "end";
                            break;
                        case "convert.tobool":
                            count++;
                            convert_class.convert_tobool();
                            bool_count++;
                            break;
                        case "convert.tonumber":
                        case "convert.tonum":
                            count++;
                            convert_class.convert_tonumber();
                            number_count++;
                            break;
                        case "convert.tostring":
                        case "convert.tostr":
                            count++;
                            convert_class.convert_tostring();
                            string_count++;
                            break;
                        case "use":
                            count++;
                            code_name[count] = "command";
                            BreakCommands.command_use();
                            break;
                        case "draw.line":
                            count++;
                            code_name[count] = "draw.line";
                            draw_class.draw_line_method();
                            break;
                        case "draw.line.random":
                            count++;
                            code_name[count] = "draw.line.random";
                            draw_class.draw_line_random_method();
                            break;
                        case "draw.circle":
                            count++;
                            code_name[count] = "draw.circle";
                            draw_class.draw_circle_method();
                            break;



                        case "pwd;":
                        case "ls;":
                        case "ls.info;":
                        case "hello;":
                        case "color.clear;":
                        case "history;":
                        case "time;":
                        case "date;":
                        case "ip;":
                        case "paste;":
                        case "uname;":
                        case "whoami;":
                        case "cal;":
                        case "uptime;":
                        case "info;":
                        case "clear;":
                        case "version.changelog;":
                        case "ver.changelog;":
                        case "top;":
                            count++;
                            code_name[count] = "command";
                            input = input.Trim().Remove(input.Length - 1);
                            command_code[count] = "command."+input;
                            command_arg[count] = "";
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
                        case "sleep;":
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
                        case "kill;":
                            input = input.Trim().Remove(input.Length - 1);
                            count++;
                            code_name[count] = "command";
                            BreakCommands.command_cludecore(input);
                            break;                                                                 
                       
                       


                        default:
                            sbyte check = 0;
                            if (input.StartsWith("new ") == true) //new
                            {
                                string arg = input.Substring(4);
                                switch (arg.Trim())
                                {
                                    #region new
                                    case "str":
                                    case "string":
                                        count++;
                                        string_class.new_string_method();
                                        string_count++;
                                        check++;
                                        break;
                                    case "str.random":
                                    case "string.random":
                                        count++;
                                        string_class.new_string_random_method();
                                        string_count++;
                                        check++;
                                        break;
                                    case "str.random.lower":
                                    case "string.random.lower":
                                        count++;
                                        string_class.new_string_random_lower_method();
                                        string_count++;
                                        check++;
                                        break;
                                    case "str.random.upper":
                                    case "string.random.upper":
                                        count++;
                                        string_class.new_string_random_upper_method();
                                        string_count++;
                                        check++;
                                        break;
                                    case "num":
                                    case "number":
                                        count++;
                                        number_class.new_number_method();
                                        number_count++;
                                        check++;
                                        break;
                                    case "num.random":
                                    case "number.random":
                                        count++;
                                        number_class.new_number_random_method();
                                        number_count++;
                                        check++;
                                        break;
                                    case "bool":
                                        count++;
                                        bool_class.new_bool_method();
                                        bool_count++;
                                        check++;
                                        break;
                                        #endregion
                                }
                            }
                            if (input.StartsWith("if ") == true) //if
                            {
                                string arg = input.Substring(3);
                                switch (arg.Trim())
                                {
                                    #region if
                                    case "num.compare":
                                    case "number.compare":
                                        count++;
                                        if_class.if_number_compare_method();
                                        bool_count++;
                                        check++;
                                        break;
                                    case "str.startwith":
                                    case "string.startwith":
                                        count++;
                                        if_class.if_string_startwith_method();
                                        bool_count++;
                                        check++;
                                        break;
                                    case "str.endwith":
                                    case "string.endwith":
                                        count++;
                                        if_class.if_string_endwith_method();
                                        bool_count++;
                                        check++;
                                        break;
                                    case "str.indexof":
                                    case "string.indexof":
                                        count++;
                                        if_class.if_string_indexof_method();
                                        bool_count++;
                                        check++;
                                        break;
                                        #endregion
                                }

                            }
                            if (input.StartsWith(".help.new ") == true) //help new
                            {
                                string arg = input.Substring(9);
                                switch (arg.Trim())
                                {
                                    #region new
                                    case "str":
                                    case "string":
                                        Help.new_string_help();
                                        check++;
                                        break;
                                    case "str.random":
                                    case "string.random":
                                        Help.new_string_random_help();
                                        check++;
                                        break;
                                    case "str.random.lower":
                                    case "string.random.lower":
                                        Help.new_string_random_lower_help();
                                        check++;
                                        break;
                                    case "str.random.upper":
                                    case "string.random.upper":
                                        Help.new_string_random_upper_help();
                                        check++;
                                        break;
                                    case "num":
                                    case "number":
                                        Help.new_number_help();
                                        check++;
                                        break;
                                    case "num.random":
                                    case "number.random":
                                        Help.new_number_random_help();
                                        check++;
                                        break;
                                    case "bool":
                                        Help.new_bool_help();
                                        check++;
                                        break;
                                        #endregion
                                }
                            }
                            if (input.StartsWith(".help.if ") == true) //help if
                            {
                                string arg = input.Substring(8);
                                switch (arg.Trim())
                                {
                                    #region if
                                    case "num.compare":
                                    case "number.compare":
                                        Help.if_number_compare_help();
                                        check++;
                                        break;
                                    case "str.startwith":
                                    case "string.startwith":
                                        Help.if_string_startwith_help();
                                        check++;
                                        break;
                                    case "str.endwith":
                                    case "string.endwith":
                                        Help.if_string_endwith_help();
                                        check++;
                                        break;
                                    case "str.indexof":
                                    case "string.indexof":
                                        Help.if_string_indexof_help();
                                        check++;
                                        break;
                                        #endregion
                                }
                            }
                            if (input.StartsWith(".help ") == true) // help cludecore command
                            {
                                string arg = input.Substring(6);
                                CludeCoreOS.Help.help(arg.Trim());
                                check++;
                            }
                            #region comment & error
                            sbyte comment = Convert.ToSByte(input.IndexOf("#"));
                            if (comment == 0) { count++; code_name[count] = input.Trim(); }
                            else
                            {
                                if (check == 0)
                                {
                                    if (input.Length <= 16)
                                    {
                                        Console.ForegroundColor = ConsoleColor.DarkRed;
                                        Console.WriteLine(" Name '{0}' Is Not Defined.", input);
                                        Console.ForegroundColor = ConsoleColor.White;
                                    }
                                    else
                                    {
                                        Console.ForegroundColor = ConsoleColor.DarkRed;
                                        Console.WriteLine(" Name Is Not Defined.");
                                        Console.ForegroundColor = ConsoleColor.White;
                                    }
                                }
                            }
                            break;
                        #endregion

                        #region control command
                        case "":
                            break;
                        case ".load":
                            RunTimeEnvironment.Load_In_Break(save);
                            break;
                        case ".save":
                            Save.SaveToFile();
                            break;
                        case ".save.tostartup":
                            Save.SaveAsStartup();
                            break;
                        case ".help":
                            Help.help_text();
                            break;
                        case ".version":
                            Control.version_control();
                            break;
                        case ".time":
                            Control.time_control();
                            break;
                        case ".new":
                            Control.new_project_control();
                            break;
                        case ".value.num":
                        case ".value.number":
                            Control.value_num_control();
                            break;
                        case ".value.str":
                        case ".value.string":
                            Control.value_str_control();
                            break;
                        case ".value.bool":
                            Control.value_bool_control();
                            break;
                        case ".where":
                            Control.where_control();
                            break;
                        case ".change.random.range":
                            Control.random_number_range_control();
                            break;
                        case ".change.line.char":
                            Control.line_char_control();
                            break;
                        case ".change.draw.char":
                            Control.draw_char_control();
                            break;
                        case ".source":
                            Control.source_control();
                            break;
                        case ".exit":
                            Console.WriteLine();
                            CludeCoreOS.Shell.Shell_Loop();
                            break;
                        #endregion

                        #region help
                        case ".help.draw.circle":
                            Help.draw_circle_help();
                            break;
                        case ".snap.help.command":
                            Help.snap_command_help();
                            break;
                        case ".help.draw.line.random":
                            Help.draw_line_random_help();
                            break;
                        case ".help.draw.line":
                            Help.draw_line_help();
                            break;
                        case ".help.use":
                            Help.use_help();
                            break;
                        case ".help.echo":
                        case ".help.echo.line":
                            Help.echo_line_help();
                            break;
                        case ".help.echo.write":
                            Help.echo_write_help();
                            break;
                        case ".help.echo.empty":
                            Help.echo_empty_help();
                            break;
                        case ".help.str.lower":
                        case ".help.string.lower":
                            Help.string_lower_help();
                            break;
                        case ".help.str.upper":
                        case ".help.string.upper":
                            Help.string_upper_help();
                            break;
                        case ".help.str.trim":
                        case ".help.string.trim":
                            Help.string_trim_help();
                            break;
                        case ".help.str.reverse":
                        case ".help.string.reverse":
                            Help.string_reverse_help();
                            break;
                        case ".help.str.length":
                        case ".help.string.length":
                            Help.string_length_help();
                            break;
                        case ".help.set.str":
                        case ".help.set.string":
                            Help.set_string_help();
                            break;
                        case ".help.set.num":
                        case ".help.set.number":
                            Help.set_number_help();
                            break;
                        case ".help.num.next":
                        case ".help.number.next":
                            Help.number_next_help();
                            break;
                        case ".help.num.back":
                        case ".help.number.back":
                            Help.number_back_help();
                            break;
                        case ".help.set.bool":
                            Help.set_bool_help();
                            break;
                        case ".help.equals":
                            Help.equals_help();
                            break;
                        case ".help.sleep":
                            Help.sleep_help();
                            break;
                        case ".help.math.+":
                        case ".help.math.add":
                            Help.math_add_help();
                            break;
                        case ".help.math.-":
                        case ".help.math.sub":
                            Help.math_sub_help();
                            break;
                        case ".help.math./":
                        case ".help.math.div":
                            Help.math_div_help();
                            break;
                        case ".help.math.*":
                        case ".help.math.mul":
                            Help.math_mul_help();
                            break;
                        case ".help.math.**":
                        case ".help.math.pow":
                            Help.math_pow_help();
                            break;
                        case ".help.math.sqrt":
                            Help.math_sqrt_help();
                            break;
                        case ".help.math.abs":
                            Help.math_abs_help();
                            break;
                        case ".help.math.avg":
                            Help.math_avg_help();
                            break;
                        case ".help.math.round":
                            Help.math_round_help();
                            break;
                        case ".help.loop":
                            Help.loop_help();
                            break;
                        case ".help.open.link":
                            Help.open_link_help();
                            break;
                        case ".help.open.app":
                            Help.open_app_help();
                            break;
                        case ".help.color":
                            Help.color_help();
                            break;
                        case ".help.color.reset":
                            Help.color_reset_help();
                            break;
                        case ".help.end":
                            Help.end_help();
                            break;
                        case ".help.convert.tobool":
                            Help.convert_tobool_help();
                            break;
                        case ".help.convert.tonumber":
                        case ".help.convert.tonum":
                            Help.convert_tonumber_help();
                            break;
                        case ".help.convert.tostring":
                        case ".help.convert.tostr":
                            Help.convert_tostring_help();
                            break;
                            #endregion


                    }
                }
                catch (IndexOutOfRangeException)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine(" Out Of Break Data, Please Load Program.");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
        }
















    }
}


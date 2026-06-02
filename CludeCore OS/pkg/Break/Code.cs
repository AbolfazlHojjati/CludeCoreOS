using System;
using System.Collections.Generic;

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
                        case "sleep":
                            count++;
                            code_name[count] = "sleep";
                            sleep_class.sleep_method();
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
                        case "dns;":
                        case "devlist;":
                            count++;
                            code_name[count] = "command";
                            input = input.Trim().Remove(input.Length - 1);
                            command_code[count] = "command." + input;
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
                        case "wssv;":
                        case "nslockup;":
                            input = input.Trim().Remove(input.Length - 1);
                            count++;
                            code_name[count] = "command";
                            BreakCommands.command_cludecore(input);
                            break;




                        default:
                            sbyte check = 0;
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
                        case ".help.sleep":
                            Help.sleep_help();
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


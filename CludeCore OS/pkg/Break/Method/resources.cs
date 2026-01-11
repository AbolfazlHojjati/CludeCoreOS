using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Globalization;
using System.Text;
using System.Net;
using System.Diagnostics;
using System.Security.Cryptography;

namespace Break_Language
{
    public class SetUp : Code
    {
        public static void new_program_set()
        {
            count = 0;
            input = "";
            number_count = 0;
            string_count = 0;
            bool_count = 0;
            Array.Clear(code_name, 0, 9999);
            Array.Clear(echo_colorCH, 0, 9999);
            Array.Clear(echo_list, 0, 9999);
            Array.Clear(sleep_list, 0, 9999);
            Array.Clear(string_list, 0, 9999);
            Array.Clear(number_list, 0, 9999);
            Array.Clear(bool_list, 0, 9999);
            Array.Clear(loop_code_list, 0, 9999);
            Array.Clear(loop_range_list, 0, 9999);
            Array.Clear(loop_jump_list, 0, 9999);
            Array.Clear(loop_arg_list, 0, 9999);
            Array.Clear(open_link_list, 0, 9999);
            Array.Clear(open_app_list, 0, 9999);
            Array.Clear(color, 0, 9999);
            Array.Clear(draw_line_x1_list, 0, 9999);
            Array.Clear(draw_line_x2_list, 0, 9999);
            Array.Clear(draw_line_y1_list, 0, 9999);
            Array.Clear(draw_line_y2_list, 0, 9999);
            Array.Clear(draw_line_color_list, 0, 9999);
            Array.Clear(draw_line_random_color_list, 0, 9999);
            Array.Clear(draw_line_random_range_list, 0, 9999);
            Array.Clear(draw_circle_x1_list, 0, 9999);
            Array.Clear(draw_circle_y1_list, 0, 9999);
            Array.Clear(draw_circle_color_list, 0, 9999);
            Array.Clear(draw_circle_radius_list, 0, 9999);
            LocalVar.random_number_range1 = 0;
            LocalVar.random_number_range2 = 64000;
            LocalVar.line_char = "-";
            LocalVar.draw_char = "█";
            save.Clear();
            for (int i = 0; i < 9999; i++)
            {
                string_list[i] = "";
            }
        }
        public static void start_banner()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void banner(string code, sbyte space)
        {
            string text = "";
            for (sbyte i = 0; i < space; i++)
            {
                text += " ";
            }
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(text+"<");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(code);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;           
        }
        public static void color_theme_syntax_for_break(double length, string[] break_text, string mode)
        {
            string for_result = "";
            int i;
            if (mode == "brix") { i = 1; } else { i = 0; }
            for (i = i; i < length; i++)
            {
                if (mode == "read") { }
                else
                {
                    switch (ColorCH)
                    {
                        case "cyan":
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                    }
                    Console.Write("{0}: ", i);
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #region color
                if (break_text[i].StartsWith("color|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("color");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region echo.line
                if (break_text[i].StartsWith("echo.line|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("echo.line");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region echo.write
                if (break_text[i].StartsWith("echo.write|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("echo.write");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region echo.empty
                if (break_text[i].StartsWith("echo.empty"))
                {
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.WriteLine("echo.empty");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region sleep
                if (break_text[i].StartsWith("sleep|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("sleep");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region open.link
                if (break_text[i].StartsWith("open.link|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("open.link");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region open.app
                if (break_text[i].StartsWith("open.app|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("open.app");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region end
                if (break_text[i].StartsWith("end"))
                {
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.WriteLine("end");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region command
                if (break_text[i].StartsWith("command|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("command");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region comments
                if (break_text[i].StartsWith("#"))
                {
                    switch (ColorCH)
                    {
                        case "darkgreen":
                            Console.ForegroundColor = ConsoleColor.Green;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            break;
                    }
                    Console.WriteLine(break_text[i]);
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region loop
                if (break_text[i].StartsWith("loop|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("loop");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[3]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[4]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[5]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[6]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region draw.line
                if (break_text[i].StartsWith("draw|line|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("draw");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[3]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[4]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[5]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[6]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region draw.line.random
                if (break_text[i].StartsWith("draw|line.random|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("draw");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("line.random");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[3]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                #region draw.circle
                if (break_text[i].StartsWith("draw|circle|"))
                {
                    string[] arg = break_text[i].Split('|');
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write("draw");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    Console.Write(arg[1]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[2]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[3]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.Write(arg[4]);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("|");
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    Console.Write(arg[5]);
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.White;
                }
                #endregion
                if (break_text[i].StartsWith("color|") == false && break_text[i].StartsWith("echo.line|") == false && break_text[i].StartsWith("echo.write|") == false && break_text[i].StartsWith("echo.empty") == false && break_text[i].StartsWith("sleep|") == false && break_text[i].StartsWith("open.link|") == false && break_text[i].StartsWith("open.app|") == false && break_text[i].StartsWith("end") == false && break_text[i].StartsWith("command|") == false && break_text[i].StartsWith("loop|") == false && break_text[i].StartsWith("#") == false && break_text[i].StartsWith("draw|line|") == false && break_text[i].StartsWith("draw|line.random|") == false && break_text[i].StartsWith("draw|circle|") == false)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine(break_text[i]);
                }
                for_result += break_text[i] + Environment.NewLine;
            }
            Result = for_result;
        }
    }
    public class Control : Code
    {
        public static void Snap(string command)
        {
            switch(command.Trim())
            {
                case ".help.draw.circle":
                    Help.draw_circle_help();
                    break;
                case ".help.command":
                    Help.snap_command_help();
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
                case ".change.random.range.default":
                    Control.random_number_default_localvar();
                    break;
                case ".change.line.char.default":
                    Control.line_char_default_localvar();
                    break;
                case ".change.draw.char.default":
                    Control.draw_char_default_localvar();
                    break;
                case ".source":
                    Control.source_control();
                    break;
                case ".exit":
                    Error.snap_command_not_work_here();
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
                default:
                case "":
                    Error.command_is_not_defind_in_snap();
                    break;
            }
        }
        public static void where_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter: ");
            var text = Console.ReadLine();
            sbyte check = 0;
            for (int i = 0; i <= 9998; i++)
            {
                if (string_list[i] == text.ToString())
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write(" >>");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("snap");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("> ");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("Found {0} In ${1}.", text, i);
                    check++;
                }
                if (number_list[i].ToString().Trim() == text.ToString().Trim())
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write(" >>");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("snap");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("> ");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("Found {0} In $${1}.", text, i);
                    check++;
                }
                if (bool_list[i].ToString().Trim().ToLower() == text.ToString().Trim().ToLower())
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write(" >>");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("snap");
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("> ");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("Found {0} In $!{1}.", text, i);
                    check++;
                }             
            }
            if (check == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write(" >>");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("snap");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("> ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("{0} Not Found", text);
            }
        }
        public static void value_str_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter Value Id: ");
            int value_number_str;
            bool flag = int.TryParse(Console.ReadLine(), out value_number_str);
            if (flag == true)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write(" >>");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("snap");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("> ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("${0}: {1}", value_number_str, string_list[value_number_str]);
                Console.WriteLine();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine(" Type Id For Value!");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
        public static void value_num_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter Value Id: ");
            int value_number_num;
            bool flag = int.TryParse(Console.ReadLine(), out value_number_num);
            if (flag == true)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write(" >>");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("snap");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("> ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("$${0}: {1}", value_number_num, number_list[value_number_num]);
                Console.WriteLine();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine(" Type Id For Value!");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
        public static void value_bool_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter Value Id: ");
            int value_number_bool;
            bool flag = int.TryParse(Console.ReadLine(), out value_number_bool);
            if (flag == true)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write(" >>");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("snap");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("> ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("$!{0}: {1}", value_number_bool, bool_list[value_number_bool]);
                Console.WriteLine();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine(" Type Id For Value!");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
        public static void version_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Version: {0}", version);
            Console.WriteLine();
        }
        public static void time_control()
        {
            string hour = Convert.ToString(DateTime.Now.Hour);
            string minute = Convert.ToString(DateTime.Now.Minute);
            string second = Convert.ToString(DateTime.Now.Second);
            int day = DateTime.Now.Day;
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;
            string time = hour + ":" + minute + ":" + second + " " + year + "/" + month + "/" + day;
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Time: {0}", time);
            Console.WriteLine();
        }
        

        public static void random_number_range_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter Range 1 Number: ");
            int range1;
            bool flag1 = int.TryParse(Console.ReadLine(), out range1);
            if (flag1 == true)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write(" >>");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("snap");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("> ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Enter Range 2 Number: ");
                int range2;
                bool flag2 = int.TryParse(Console.ReadLine(), out range2);
                if (flag2 == true)
                {
                    if (range1 < range2)
                    {
                        LocalVar.random_number_range1 = range1;
                        LocalVar.random_number_range2 = range2;
                    }
                    else
                    {
                        LocalVar.random_number_range1 = range2;
                        LocalVar.random_number_range2 = range1;
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine(" Type Number For Range!");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine(" Type Number For Range!");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
        public static void line_char_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter Line Char: ");
            string character = Console.ReadLine().Trim();
            if (character != "")
            {
                if (character.Trim() == "|")
                {
                    LocalVar.line_char = "-";
                }
                else
                {
                    LocalVar.line_char = character;
                }

            }
            else
            {
                Error.type_character();
            }
        }
        public static void draw_char_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter Draw Char: ");
            string character = Console.ReadLine().Trim();
            if (character != "")
            {
                if (character.Trim() == "|")
                {
                    LocalVar.draw_char = "█";
                }
                else
                {
                    LocalVar.draw_char = character;
                }

            }
            else
            {
                Error.type_character();
            }
        }
        public static void source_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Save.Build();
            Console.WriteLine();
            Break_Language.SetUp.color_theme_syntax_for_break(save.Count,save.ToArray(), "read");
            Console.WriteLine();
        }
        public static void new_project_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Create New Project.");
            Console.WriteLine();
            SetUp.new_program_set();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void random_number_default_localvar()
        {
            LocalVar.random_number_range1 = 0;
            LocalVar.random_number_range2 = 64000;
        }
        public static void line_char_default_localvar()
        {
            LocalVar.line_char = "-";
        }
        public static void draw_char_default_localvar()
        {
            LocalVar.draw_char = "█";
        }
    }


    public class LocalVar : Code
    {
        public const double var_pi_number = Math.PI;
        public static int var_random_number = 0;
        public static int random_number_range1 = 0;
        public static int random_number_range2 = 64000;
        public static string line_char = "-";
        public const bool var_bool_false = false;
        public const bool var_bool_true = true;
        public static string var_date_full;
        public static string var_date_day;
        public static string var_date_dayname;
        public static string var_date_month;
        public static string var_date_year;
        public static string var_time_full;
        public static string var_time_second;
        public static string var_time_minute;
        public static string var_time_hour;
        public static string var_line;
        public static string draw_char = "█";

        public static void time_full_localvar()
        {
            string hour = Convert.ToString(DateTime.Now.Hour);
            string minute = Convert.ToString(DateTime.Now.Minute);
            string second = Convert.ToString(DateTime.Now.Second);
            string time = hour + ":" + minute + ":" + second;
            var_time_full = time;
        }
        public static void time_second_localvar()
        {
            string second = Convert.ToString(DateTime.Now.Second);
            var_time_second = second;
        }
        public static void time_minute_localvar()
        {
            string minute = Convert.ToString(DateTime.Now.Minute);
            var_time_minute = minute;
        }
        public static void time_hour_localvar()
        {
            string hour = Convert.ToString(DateTime.Now.Hour);
            var_time_hour = hour;
        }
        public static void date_full_localvar()
        {
            int day = DateTime.Now.Day;
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;
            string date_full = year + "/" + month + "/" + day;
            var_date_full = date_full;
        }
        public static void date_day_localvar()
        {
            int day = DateTime.Now.Day;
            string date_day = day.ToString();
            var_date_day = date_day;
        }
        public static void date_month_localvar()
        {
            int month = DateTime.Now.Month;
            string date_month = month.ToString();
            var_date_month = date_month;
        }
        public static void date_year_localvar()
        {
            int year = DateTime.Now.Year;
            string date_year = year.ToString();
            var_date_year = date_year;
        }
        public static void date_dayname_localvar()
        {
            string day = DateTime.Now.DayOfWeek.ToString();
            string date_dayname = day;
            var_date_dayname = date_dayname;
        }
        public static void random_number_localvar()
        {
            if (random_number_range1 == random_number_range2)
            {
                var_random_number = random_number_range1;
            }
            else
            {
                int num = 0;
                byte[] randombyte = new byte[4];
                RandomNumberGenerator.Create().GetBytes(randombyte);
                int randomvalue = BitConverter.ToInt32(randombyte, 0) & int.MaxValue;
                num = random_number_range1 + (randomvalue % (random_number_range2 + 1 - random_number_range1));
                var_random_number = num;
            }
        }
        
        public static void line_localvar()
        {
            string line = "";
            for (int i = 0; i < Console.WindowWidth; i++)
            {
                line += line_char;
            }
            var_line = line;
        }


    }

    public class Error : Exception
    {
        public static void string_not_found()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" String Not Found!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void cant_convert_string_to_bool()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Cant Convert String To Bool!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_id_of_string()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Id Of String!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void bool_not_found()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Bool Not Found!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_id_of_bool()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Id Of Bool!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_true_or_false()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($" Type 'True,False' For Bool!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_time_for_sleep()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Time Number For Sleep!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void number_not_found()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Number Not Found!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_id_of_number()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Id Of Number!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_something()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Somethings!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_number_for_range()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Number For Range!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void cant_convert_string_to_number()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Cant Convert String To Number!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_character()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Character!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void number_is_not_limited_number()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Number Is Not Limited Number!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void name_is_not_defind_in_loop()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Name Is Not Defined In Loop!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_number_for_a()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Number For A!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_number_for_b()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Number For B!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_number_for_points()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Number For Points!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_op_for_comparator_sigh()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($" Type '<,=,>,<=,!=,>=' For Comparator Sign!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_number_for_number()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Number For Number!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void string_is_empty()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" String Is Empty!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_name_of_app()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Name Of App!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void name_is_not_defind_in_convert_tobool()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Name Is Not Defined In Convert ToBool!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void name_is_not_defind_in_convert_tonumber()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Name Is Not Defined In Convert ToNumber!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void name_is_not_defind_in_convert_tostring()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Name Is Not Defined In Convert ToString!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void cant_reverse_string()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Cant Reverse String!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void enter_name()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Enter Name For File!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void snap_command_not_work_here()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" This Snap Command Not Working Here!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void command_is_not_defind_in_snap()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Command Is Not Defined In Snap!");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }




























}



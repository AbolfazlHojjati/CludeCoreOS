using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Linq;

namespace Break_Language
{
    public class RunTimeEnvironment : Code
    {
        private static void Resource_For_Run(int length, List<string> text)
        {
            for (int i = 0; i < length; i++)
            {
                try
                {
                    #region color
                    if (text[i].StartsWith("color"))
                    {
                        string[] arg = text[i].Split('|');
                        switch (arg[1])
                        {
                            case "reset":
                                Console.ResetColor();
                                break;
                            default:
                            case "":
                                Console.BackgroundColor = ConsoleColor.White;
                                break;
                            case "red":
                                Console.BackgroundColor = ConsoleColor.Red;
                                break;
                            case "blue":
                                Console.BackgroundColor = ConsoleColor.Blue;
                                break;
                            case "cyan":
                                Console.BackgroundColor = ConsoleColor.Cyan;
                                break;
                            case "green":
                                Console.BackgroundColor = ConsoleColor.Green;
                                break;
                            case "yellow":
                                Console.BackgroundColor = ConsoleColor.Yellow;
                                break;
                            case "magenta":
                                Console.BackgroundColor = ConsoleColor.Magenta;
                                break;
                            case "darkred":
                                Console.BackgroundColor = ConsoleColor.DarkRed;
                                break;
                            case "darkblue":
                                Console.BackgroundColor = ConsoleColor.DarkBlue;
                                break;
                            case "darkcyan":
                                Console.BackgroundColor = ConsoleColor.DarkCyan;
                                break;
                            case "darkgreen":
                                Console.BackgroundColor = ConsoleColor.DarkGreen;
                                break;
                            case "darkyellow":
                                Console.BackgroundColor = ConsoleColor.DarkYellow;
                                break;
                            case "darkmagenta":
                                Console.BackgroundColor = ConsoleColor.DarkMagenta;
                                break;
                            case "darkgray":
                                Console.BackgroundColor = ConsoleColor.DarkGray;
                                break;
                            case "gray":
                                Console.BackgroundColor = ConsoleColor.Gray;
                                break;
                            case "random":
                                Random rnd = new Random();
                                Console.BackgroundColor = (ConsoleColor)rnd.Next(1, 15);
                                break;
                        }
                    }
                    #endregion
                    #region echo.line
                    if (text[i].StartsWith("echo.line"))
                    {
                        string[] arg = text[i].Split('|');
                        color_system_for_break(arg[2]);
                        echo_line_command_for_runtime(arg[1]);
                    }
                    #endregion
                    #region echo.write
                    if (text[i].StartsWith("echo.write"))
                    {
                        string[] arg = text[i].Split('|');
                        color_system_for_break(arg[2]);
                        echo_write_command_for_runtime(arg[1]);
                    }
                    #endregion
                    #region echo.empty
                    if (text[i].StartsWith("echo.empty"))
                    {
                        Console.WriteLine();
                    }
                    #endregion
                    #region sleep
                    if (text[i].StartsWith("sleep"))
                    {
                        string[] arg = text[i].Split('|');
                        double time = Convert.ToDouble(arg[1]);
                        if (time == -1000)
                        {
                            LocalVar.random_number_localvar();
                            Thread.Sleep(LocalVar.var_random_number * 1000);
                        }
                        else
                        {
                            Thread.Sleep(Convert.ToInt32(time));
                        }

                    }
                    #endregion
                    #region open.link
                    if (text[i].StartsWith("open.link"))
                    {
                        string[] arg = text[i].Split('|');
                        string link = is_localvar(arg[1].Trim()).ToString();
                        Process.Start("chrome.exe", link);                       
                    }
                    #endregion
                    #region open.app
                    if (text[i].StartsWith("open.app"))
                    {
                        string[] arg = text[i].Split('|');
                        try
                        {
                            Process.Start(arg[1]);
                        }
                        catch (InvalidOperationException) { }
                        catch (Exception) { }
                    }
                    #endregion
                    #region end
                    if (text[i].StartsWith("end"))
                    {
                        i = length;
                    }
                    #endregion
                    #region loop
                    if (text[i].StartsWith("loop"))
                    {
                        string[] arg = text[i].Split('|');
                        string cludecorecommandarg = arg[6];
                        int jump = Convert.ToInt32(arg[5].Trim());
                        int range = Convert.ToInt32(arg[2].Trim());
                        if (range == 0) { }
                        else
                        {
                            if (arg[1].Trim() == "echo.empty")
                            {
                                for (int j = 0; j < range; j = j + jump)
                                {
                                    Console.WriteLine();
                                }
                            }
                            else
                            {
                                if (arg[1].Trim() == "not") { }
                                else
                                {
                                    string echo_text = arg[3];
                                    string echo_color = arg[4];
                                    for (int num = 0; num < range; num = num + jump)
                                    {
                                        switch (arg[1].Trim())
                                        {
                                            case "echo.line":
                                                color_system_for_break(echo_color);
                                                echo_line_command_for_runtime(echo_text);
                                                break;
                                            case "echo.write":
                                                color_system_for_break(echo_color);
                                                echo_write_command_for_runtime(echo_text);
                                                break;

                                            case "echo.write.startcount.right":
                                                color_system_for_break(echo_color);
                                                int new_num1 = num + 1;
                                                string input1 = is_localvar(echo_text).ToString();
                                                echo_write_command_for_runtime(input1 + new_num1);
                                                break;

                                            case "echo.startcount.right":
                                                color_system_for_break(echo_color);
                                                int new_num2 = num + 1;
                                                string input2 = is_localvar(echo_text).ToString();
                                                echo_line_command_for_runtime(input2 + new_num2);                                              
                                                Console.ForegroundColor = ConsoleColor.White;
                                                break;
                                            case "echo.write.startcount.left":
                                                color_system_for_break(echo_color);
                                                int new_num3 = num + 1;
                                                string input3 = is_localvar(echo_text).ToString();
                                                echo_write_command_for_runtime(new_num3 + input3);
                                                Console.ForegroundColor = ConsoleColor.White;
                                                break;

                                            case "echo.startcount.left":
                                                color_system_for_break(echo_color);
                                                int new_num4 = num + 1;
                                                string input4 = is_localvar(echo_text).ToString();
                                                echo_line_command_for_runtime(new_num4 + input4);
                                                Console.ForegroundColor = ConsoleColor.White;
                                                break;

                                            case "echo.endcount.left":
                                                color_system_for_break(echo_color);
                                                int new_num5 = range - num;
                                                string input5 = is_localvar(echo_text).ToString();
                                                echo_line_command_for_runtime(new_num5 + input5);
                                                Console.ForegroundColor = ConsoleColor.White;
                                                break;

                                            case "echo.endcount.right":
                                                color_system_for_break(echo_color);
                                                int new_num6 = range - num;
                                                string input6 = is_localvar(echo_text).ToString();
                                                echo_line_command_for_runtime(input6 + new_num6);
                                                Console.ForegroundColor = ConsoleColor.White;
                                                break;
                                            case "echo.write.endcount.left":
                                                color_system_for_break(echo_color);
                                                int new_num7 = range - num;
                                                string input7 = is_localvar(echo_text).ToString();
                                                echo_write_command_for_runtime(new_num7 + input7);
                                                Console.ForegroundColor = ConsoleColor.White;
                                                break;

                                            case "echo.write.endcount.right":
                                                color_system_for_break(echo_color);
                                                int new_num8 = range - num;
                                                string input8 = is_localvar(echo_text).ToString();
                                                echo_write_command_for_runtime(input8 + new_num8);
                                                Console.ForegroundColor = ConsoleColor.White;
                                                break;

                                            default:
                                                cludecore_command_system_for_runtime(arg[1].Trim(),cludecorecommandarg);
                                                break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    #endregion
                    #region command
                    if (text[i].StartsWith("command"))
                    {
                        string[] arg = text[i].Split('|');
                        string command_arg;
                        if (arg[2].Contains("|") == true)
                        {
                            command_arg = " ";
                        }
                        else
                        {
                            command_arg = arg[2];
                        }
                        cludecore_command_system_for_runtime(arg[1].Trim(), command_arg);
                    }
                    #endregion
                    #region draw.line
                    if (text[i].StartsWith("draw|line|"))
                    {
                        string[] arg = text[i].Split('|');
                        int x1 = Convert.ToInt32(arg[2]);
                        int y1 = Convert.ToInt32(arg[3]);
                        int x2 = Convert.ToInt32(arg[4]);
                        int y2 = Convert.ToInt32(arg[5]);
                        string color = arg[6].Trim();
                        int old_cursorx = Console.CursorLeft;
                        int old_cursory = Console.CursorTop;
                        int dx = Math.Abs(x2 - x1);
                        int dy = Math.Abs(y2 - y1);
                        int sx, sy = 0;
                        if (x1 < x2) { sx = 1; } else { sx = -1; }
                        if (y1 < y2) { sy = 1; } else { sy = -1; }
                        int err = dx - dy;
                        while (true)
                        {
                            if (x1 >= 0 && x1 < Console.WindowWidth - 1 && y1 >= 0 && y1 < Console.WindowHeight - 1)
                            {
                                color_system_for_break(color);
                                Console.SetCursorPosition(x1, y1);
                                Console.Write(LocalVar.draw_char);
                            }
                            if (x1 == x2 && y1 == y2) { break; }
                            int e2 = 2 * err;
                            if (e2 > -dy) { err -= dy; x1 += sx; }
                            if (e2 < dx) { err += dx; y1 += sy; }
                        }
                        Console.SetCursorPosition(old_cursorx, old_cursory);
                        Console.WriteLine();
                    }
                    #endregion
                    #region draw.line.random
                    if (text[i].StartsWith("draw|line.random|"))
                    {
                        string[] arg = text[i].Split('|');
                        int range = Convert.ToInt32(arg[2]);
                        string color = arg[3];
                        Random rnd_line = new Random();
                        int old_cursorx = Console.CursorLeft;
                        int old_cursory = Console.CursorTop;
                        int x1 = 0; int x2 = 0; int y1 = 0; int y2 = 0;
                        for (int m = 0; m < range; m++)
                        {
                            x1 = rnd_line.Next(0, Console.WindowWidth - 1);
                            x2 = rnd_line.Next(0, Console.WindowWidth - 1);
                            y1 = rnd_line.Next(0, Console.WindowHeight - 2);
                            y2 = rnd_line.Next(0, Console.WindowHeight - 2);
                            int dx = Math.Abs(x2 - x1);
                            int dy = Math.Abs(y2 - y1);
                            int sx, sy = 0;
                            if (x1 < x2) { sx = 1; } else { sx = -1; }
                            if (y1 < y2) { sy = 1; } else { sy = -1; }
                            int err = dx - dy;
                            while (true)
                            {
                                if (x1 >= 0 && x1 < Console.WindowWidth - 1 && y1 >= 0 && y1 < Console.WindowHeight - 1)
                                {
                                    color_system_for_break(color);
                                    Console.SetCursorPosition(x1, y1);
                                    Console.Write(LocalVar.draw_char);
                                }
                                if (x1 == x2 && y1 == y2) { break; }
                                int e2 = 2 * err;
                                if (e2 > -dy) { err -= dy; x1 += sx; }
                                if (e2 < dx) { err += dx; y1 += sy; }
                            }
                            Console.SetCursorPosition(old_cursorx, old_cursory);
                            Console.WriteLine();
                        }
                        break;
                    }
                    #endregion
                    #region draw.circle
                    if (text[i].StartsWith("draw|circle|"))
                    {
                        string[] arg = text[i].Split('|');
                        int cx = Convert.ToInt32(arg[2]);
                        int cy = Convert.ToInt32(arg[3]);
                        int radius = Convert.ToInt32(arg[4]);
                        string color = arg[5].Trim();
                        double aspectratio = 2.0;
                        int old_cursorx = Console.CursorLeft;
                        int old_cursory = Console.CursorTop;

                        double scalex = 2.0;
                        for (int y = -radius; y <= radius; y++)
                        {
                            for (int x = -radius; x <= radius; x++)
                            {
                                double normalizedx = x * scalex;
                                double normalizedy = y * aspectratio;
                                double distance = Math.Pow(normalizedx, 2) + Math.Pow(normalizedy, 2);
                                double minrange = Math.Pow(radius - 0.5, 2);
                                double maxrange = Math.Pow(radius + 0.5, 2);
                                if (distance >= minrange && distance <= maxrange)
                                {
                                    int drawx = cx + x * 2;
                                    int drawy = cy + y;
                                    if (drawx >= 0 && drawy >= 0 && drawx < Console.WindowWidth && drawy < Console.WindowHeight)
                                    {
                                        Console.SetCursorPosition(drawx, drawy);
                                        color_system_for_break(color);
                                        Console.Write(LocalVar.draw_char);
                                    }
                                }
                            }
                        }
                        Console.SetCursorPosition(old_cursorx, old_cursory);
                        Console.WriteLine();                       
                    }
                    #endregion
                }
                catch (Exception)
                {
                    CludeCoreOS.Error.BreakFileError();
                    i = length;
                }
            }
        }

        public static void Load(string filename)
        {
            string address = CludeCoreOS.Kernel.Address + filename;
            string check = File.ReadAllText(address);
            if (check != "")
            {
                List<string> text = new List<string>();
                text.AddRange(File.ReadAllLines(address));
                Resource_For_Run(text.Count, text);
                Console.ResetColor();
            }
        }
        public static void Load_In_Break(List<string> save)
        {
            Console.WriteLine();
            Save.Build();
            List<string> text = new List<string>();
            for (int i = 0; i < save.Count; i++)
            {
                text.Add(save[i].ToString());
            }
            Resource_For_Run(text.Count, text);
            save.Clear();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            input = "";
            Console.Write(" Press Any Key To Continue...");
            Console.ReadKey();
            Console.WriteLine();
            Console.WriteLine();
            Console.ResetColor();
        }
        

        private static object is_localvar(string arg)
        {
            object output = "";
            if (arg == "$time.full" || arg == "$time")
            {
                LocalVar.time_full_localvar();
               output = LocalVar.var_time_full;
            }
            else if (arg == "$time.hour")
            {
                LocalVar.time_hour_localvar();
                output = LocalVar.var_time_hour;
            }
            else if (arg == "$time.minute")
            {
                LocalVar.time_minute_localvar();
                output = LocalVar.var_time_minute;
            }
            else if (arg == "$time.second")
            {
                LocalVar.time_second_localvar();
                output = LocalVar.var_time_second;
            }
            else if (arg == "$date.full" || arg == "$date")
            {
                LocalVar.date_full_localvar();
                output = LocalVar.var_date_full;
            }
            else if (arg == "$date.day")
            {
                LocalVar.date_day_localvar();
                output = LocalVar.var_date_day;
            }
            else if (arg == "$date.dayname")
            {
                LocalVar.date_dayname_localvar();
                output = LocalVar.var_date_dayname;
            }
            else if (arg == "$date.month")
            {
                LocalVar.date_month_localvar();
                output = LocalVar.var_date_month;
            }
            else if (arg == "$date.year")
            {
                LocalVar.date_year_localvar();
                output = LocalVar.var_date_year;
            }
            else if (arg == "$$random")
            {
                LocalVar.random_number_localvar();
                output = LocalVar.var_random_number;
            }
            else if (arg == "$line")
            {
                LocalVar.line_localvar();
                output = LocalVar.var_line;
            }
            else
            {
                output = arg;
            }
            return output;
        }
        private static void cludecore_command_system_for_runtime(string command, string input)
        {
            string arg = is_localvar(input).ToString();            
            if (input.Trim() == "")
            {
                bool found = special_not_run_commands.Any(cmd => command.Trim().ToLower().StartsWith(cmd));
                if (found)
                {
                    Error.command_not_supported();
                }
                else
                {
                    CludeCoreOS.Shell.Break(command.Replace("command.", ""));
                }
            }
            else
            {
                bool found = special_not_run_commands.Any(cmd => command.Trim().ToLower().StartsWith(cmd));
                if (found)
                {
                    Error.command_not_supported();
                }
                else
                {
                    CludeCoreOS.Shell.Break(command.Replace("command.","") + " " + input);
                }
            }
        }

        private static void echo_write_command_for_runtime(string input)
        {
            object text = is_localvar(input);
            Console.Write(text);
            Console.ForegroundColor = ConsoleColor.White;
        }
        private static void echo_line_command_for_runtime(string input)
        {       
            object text = is_localvar(input);
            Console.WriteLine(text);
            Console.ForegroundColor = ConsoleColor.White;
        }
        private static void color_system_for_break(string color)
        {
            color = color.Trim().ToLower();
            switch (color)
            {
                default:
                case "":
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case "red":
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case "blue":
                    Console.ForegroundColor = ConsoleColor.Blue;
                    break;
                case "cyan":
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    break;
                case "green":
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case "yellow":
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case "magenta":
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    break;
                case "darkred":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                case "darkblue":
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                    break;
                case "darkcyan":
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    break;
                case "darkgreen":
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    break;
                case "darkyellow":
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    break;
                case "darkmagenta":
                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                    break;
                case "darkgray":
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    break;
                case "gray":
                    Console.ForegroundColor = ConsoleColor.Gray;
                    break;
                case "random":
                    int num = 0;
                    byte[] randombyte = new byte[4];
                    RandomNumberGenerator.Create().GetBytes(randombyte);
                    int randomvalue = BitConverter.ToInt32(randombyte, 0) & int.MaxValue;
                    num = 1 + (randomvalue % (15 - 1));
                    Console.ForegroundColor = (ConsoleColor)num;
                    break;
            }
        }
        














    }
}

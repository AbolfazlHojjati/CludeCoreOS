using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Security.Cryptography;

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
            switch(command.Trim())
            {
                case "command.dns":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.dns(); }
                    break;
                case "command.devlist":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.devlist(); }
                    break;
                case "command.wssv":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.wssv(arg); }
                    break;
                case "command.nslockup":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.kill(arg); }
                    break;
                case "command.kill":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.kill(arg); }                    
                    break;
                case "command.echo":
                    CludeCoreOS.Command.echo(arg);
                    break;
                case "command.color":
                    CludeCoreOS.Command.color(arg);
                    break;
                case "command.color.clear":
                    CludeCoreOS.Command.color_clear();
                    break;
                case "command.history":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.history(); }
                    break;
                case "command.date":
                    CludeCoreOS.Command.date();
                    break;
                case "command.time":
                    CludeCoreOS.Command.time();
                    break;
                case "command.cd":
                    CludeCoreOS.Command.cd(arg);
                    break;
                case "command.pwd":
                    CludeCoreOS.Command.pwd();
                    break;
                case "command.ls":
                    CludeCoreOS.Command.ls(CludeCoreOS.Kernel.Address, "noarg");
                    break;
                case "command.ls.info":
                    CludeCoreOS.Command.ls_info(CludeCoreOS.Kernel.Address, "noarg");
                    break;
                case "command.touch":
                    CludeCoreOS.Command.touch(arg);
                    break;
                case "command.copy":
                    CludeCoreOS.Command.copy(arg);
                    break;
                case "command.figlet":
                    CludeCoreOS.Command.figlet(arg);
                    break;
                case "command.remove":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.remove(arg); }
                    break;
                case "command.removedir":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.removedir(arg); }
                    break;
                case "command.removedir.all":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.removedir_all(arg); }
                    break;
                case "command.hello":
                    CludeCoreOS.Command.hello();
                    break;
                case "command.version":
                case "command.ver":
                    CludeCoreOS.Command.version(arg);
                    break;
                case "command.chdrive":
                    CludeCoreOS.Command.chdrive(arg);
                    break;
                case "command.math":
                    CludeCoreOS.Command.math(arg);
                    break;
                case "command.math.avg":
                    CludeCoreOS.Command.math_avg(arg);
                    break;
                case "command.math.bmi":
                    CludeCoreOS.Command.math_bmi(arg);
                    break;
                case "command.math.parity":
                    CludeCoreOS.Command.math_parity(arg);
                    break;
                case "command.math.round":
                    CludeCoreOS.Command.math_round(arg);
                    break;
                case "command.math.sqrt":
                    CludeCoreOS.Command.math_sqrt(arg);
                    break;
                case "command.math.abs":
                    CludeCoreOS.Command.math_abs(arg);
                    break;
                case "command.math.comp":
                    CludeCoreOS.Command.math_comp(arg);
                    break;
                case "command.ip":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.ip(); }
                    break;
                case "command.top":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.top(); }
                    break;
                case "command.count":
                    CludeCoreOS.Command.count(arg);
                    break;
                case "command.rename":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.rename(arg); }
                    break;
                case "command.makedir":
                    CludeCoreOS.Command.makedir(arg);
                    break;
                case "command.ishere":
                    CludeCoreOS.Command.ishere(arg);
                    break;
                case "command.read":
                    CludeCoreOS.Command.read(arg , "not");
                    break;
                case "command.beep":
                    CludeCoreOS.Command.beep(arg);
                    break;
                case "command.random":
                    CludeCoreOS.Command.random(arg);
                    break;
                case "command.random.text":
                    CludeCoreOS.Command.random_text(arg);
                    break;
                case "command.random.number":
                    CludeCoreOS.Command.random_number(arg);
                    break;
                case "command.random.symbol":
                    CludeCoreOS.Command.random_symbol(arg);
                    break;
                case "command.random.text.number":
                case "command.random.number.text":
                    CludeCoreOS.Command.random_text_number(arg);
                    break;
                case "command.random.number.symbol":
                case "command.random.symbol.number":
                    CludeCoreOS.Command.random_number_symbol(arg);
                    break;
                case "command.random.text.symbol":
                case "command.random.symbol.text":
                    CludeCoreOS.Command.random_text_symbol(arg);
                    break;
                case "command.random.text.number.symbol":
                case "command.random.text.symbol.number":
                case "command.random.number.text.symbol":
                case "command.random.number.symbol.text":
                case "command.random.symbol.text.number":
                case "command.random.symbol.number.text":
                    CludeCoreOS.Command.random_text_number_symbol(arg);
                    break;
                case "command.space":
                    CludeCoreOS.Command.space(arg);
                    break;
                case "command.spell":
                    CludeCoreOS.Command.spell(arg);
                    break;
                case "command.reverse":
                    CludeCoreOS.Command.reverse(arg);
                    break;
                case "command.timer":
                    CludeCoreOS.Command.timer(arg);
                    break;
                case "command.move":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.move(arg); }
                    break;
                case "command.paste":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.paste(); }
                    break;
                case "command.uname":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.uname(); }
                    break;
                case "command.whoami":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.whoami(); }
                    break;
                case "command.sleep":
                    CludeCoreOS.Command.sleep(arg);
                    break;
                case "command.run":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.run(arg); }
                    break;
                case "command.web":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.web(arg); }
                    break;
                case "command.cal":
                    CludeCoreOS.Command.cal();
                    break;
                case "command.uptime":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.uptime(); }
                    break;
                case "command.ping":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.ping(arg); }
                    break;
                case "command.help":
                    CludeCoreOS.Help.help(arg);
                    break;
                case "command.info":
                    CludeCoreOS.Command.info();
                    break;
                case "command.break.load":
                    Break_Language.Plugins.Break_Language_Load(arg);
                    break;
                case "command.read.end":
                    CludeCoreOS.Command.read(arg, "end");
                    break;
                case "command.read.start":
                    CludeCoreOS.Command.read(arg , "start");
                    break;
                case "command.tput":
                    CludeCoreOS.Command.tput(arg);
                    break;
                case "command.clear":
                    CludeCoreOS.Command.clear();
                    break;
                case "command.version.changelog":
                case "command.ver.changelog":
                    CludeCoreOS.Kernel.version_changelog();
                    break;
                case "command.pipe":
                    CludeCoreOS.Kernel.pipe(arg);
                    break;
                case "command.renamedir":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.renamedir(arg); }
                    break;
                case "command.read.line":
                    CludeCoreOS.Command.read_line(arg);
                    break;
                case "command.grep":
                    CludeCoreOS.Command.grep(arg);
                    break;
                case "command.grep.outbool":
                    CludeCoreOS.Command.grep_outbool(arg);
                    break;
                case "command.grep.outline":
                    CludeCoreOS.Command.grep_outline(arg);
                    break;
                case "command.grep.outcount":
                    CludeCoreOS.Command.grep_outcount(arg);
                    break;
                case "command.zip":
                    CludeCoreOS.Command.zip(arg);
                    break;
                case "command.unzip":
                    CludeCoreOS.Command.unzip(arg);
                    break;
                case "command.loop":
                    CludeCoreOS.Command.loop(arg);
                    break;
                case "command.wget":
                    if (high_security_switch == "on") { CludeCoreOS.Error.HighSecurityIsOn(); }
                    else { CludeCoreOS.Command.wget(arg); }
                    break;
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

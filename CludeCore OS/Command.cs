using System;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Diagnostics;
using System.Data;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.ComponentModel;
using System.Management;

namespace CludeCoreOS
{
    public class Command : Kernel
    {


        public static void echo(string text)
        {
            History.Add("echo");
            #region code

            #region color
            if (text.Trim().ToLower().StartsWith("$darkblue "))
            {
                switch (ColorCH)
                {
                    case "darkblue":
                        Console.ForegroundColor = ConsoleColor.Blue;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("$darkblue");
                text = text.ToLower().Trim().Remove(n, n + 10);
            }
            else if (text.Trim().ToLower().StartsWith("$darkcyan "))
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
                int n = text.Trim().ToLower().IndexOf("$darkcyan");
                text = text.ToLower().Trim().Remove(n, n + 10);
            }
            else if (text.Trim().ToLower().StartsWith("$darkgray "))
            {
                switch (ColorCH)
                {
                    case "darkgray":
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("$darkgray");
                text = text.ToLower().Trim().Remove(n, n + 10);
            }
            else if (text.Trim().ToLower().StartsWith("$darkgreen "))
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
                int n = text.Trim().ToLower().IndexOf("$darkgreen");
                text = text.ToLower().Trim().Remove(n, n + 11);
            }
            else if (text.Trim().ToLower().StartsWith("$darkmagenta "))
            {
                switch (ColorCH)
                {
                    case "darkmagenta":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("$darkmagenta");
                text = text.ToLower().Trim().Remove(n, n + 13);
            }
            else if (text.Trim().ToLower().StartsWith("$darkred "))
            {
                switch (ColorCH)
                {
                    case "darkred":
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("$darkred");
                text = text.ToLower().Trim().Remove(n, n + 8);
            }
            else if (text.Trim().ToLower().StartsWith("$darkyellow "))
            {
                switch (ColorCH)
                {
                    case "darkyellow":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("$darkyellow");
                text = text.ToLower().Trim().Remove(n, n + 12);
            }
            else if (text.Trim().ToLower().StartsWith("$blue "))
            {
                switch (ColorCH)
                {
                    case "blue":
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Blue;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("$blue");
                text = text.ToLower().Trim().Remove(n, n + 6);
            }
            else if (text.Trim().ToLower().StartsWith("$cyan "))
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
                int n = text.Trim().ToLower().IndexOf("$cyan");
                text = text.ToLower().Trim().Remove(n, n + 6);
            }
            else if (text.Trim().ToLower().StartsWith("$gray "))
            {
                switch (ColorCH)
                {
                    case "gray":
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("$gray");
                text = text.ToLower().Trim().Remove(n, n + 6);
            }
            else if (text.Trim().ToLower().StartsWith("$green "))
            {
                switch (ColorCH)
                {
                    case "green":
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("$green");
                text = text.ToLower().Trim().Remove(n, n + 7);
            }
            else if (text.Trim().ToLower().StartsWith("$magenta "))
            {
                switch (ColorCH)
                {
                    case "magenta":
                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("$magenta");
                text = text.ToLower().Trim().Remove(n, n + 9);
            }
            else if (text.Trim().ToLower().StartsWith("$red "))
            {
                switch (ColorCH)
                {
                    case "red":
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("$red");
                text = text.ToLower().Trim().Remove(n, n + 5);
            }
            else if (text.Trim().ToLower().StartsWith("$yellow "))
            {
                switch (ColorCH)
                {
                    case "yellow":
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("$yellow");
                text = text.ToLower().Trim().Remove(n, n + 8);
            }
            else if (text.Trim().ToLower().StartsWith("$cyan "))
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
                int n = text.Trim().ToLower().IndexOf("$cyan");
                text = text.ToLower().Trim().Remove(n, n + 6);
            }
            else if (text.Trim().ToLower().StartsWith("$random "))
            {
                Kernel.text_color_random_system();
                int n = text.Trim().ToLower().IndexOf("$random");
                text = text.ToLower().Trim().Remove(n, n + 8);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
            }
            #endregion

            if (text.Trim().ToLower().Contains("$list.comment"))
            {
                string t = "";
                foreach (var item in Comment)
                {
                    t += item + Environment.NewLine;
                }
                text = text.Replace("$list.comment", t);
            }
            if (text.Trim().ToLower().Contains("$list.command"))
            {
                Array.Sort(Command_List);
                string t = "";
                foreach (var item in Command_List)
                {
                    t += item + Environment.NewLine;
                }
                text = text.Replace("$list.command", t);
            }
            if (text.Trim().ToLower().Contains("$list.reg"))
            {
                string t = "";
                foreach (var item in Registry_List)
                {
                    t += item + Environment.NewLine;
                }
                text = text.Replace("$list.reg", t);
            }
            if (text.Trim().ToLower().Contains("$list.color"))
            {
                string t = "";
                foreach (var item in Color_List)
                {
                    t += item + Environment.NewLine;
                }
                text = text.Replace("$list.color", t);
            }
            if (text.Trim().ToLower().Contains("$time"))
            {
                text = text.Replace("$time", DateTime.Now.ToLongTimeString());
            }
            if (text.Trim().ToLower().Contains("$tag"))
            {
                text = text.Replace("$tag", Console.Title);
            }
            if (text.Trim().ToLower().Contains("$user"))
            {
                text = text.Replace("$user", Environment.UserName);
            }
            if (text.Trim().ToLower().Contains("$t"))
            {
                text = text.Replace("$t", "     ");
            }
            if (text.Trim().ToLower().Contains("$n"))
            {
                text = text.Replace("$n", Environment.NewLine);
            }
            if (text.Trim().ToLower().Contains("$line"))
            {
                string line = "";
                for (int i = 0; i < Console.WindowWidth; i++)
                {
                    line += "-";
                }
                text = text.Replace("$line", line);
            }
            if (text.Trim().ToLower().Contains("$pid"))
            {
                int currentPID = Process.GetCurrentProcess().Id;
                text = text.Replace("$pid", currentPID.ToString());
            }         
            if (text.Trim().ToLower().Contains("$date"))
            {
                text = text.Replace("$date", DateTime.Now.ToLongDateString());
            }
            if (text.Trim().ToLower().Contains("$shell"))
            {
                text = text.Replace("$shell", "Break");
            }
            if (text.Trim().ToLower().Contains("$system.version"))
            {
                string bit;
                if (Environment.Is64BitOperatingSystem) { bit = "64"; }
                else { bit = "32"; }
                text = text.Replace("$system.version", Environment.OSVersion + " & " + bit + " bit");
            }
            if (text.Trim().ToLower().Contains("$color"))
            {
                string color;
                if (Color_Is_Random == true)
                {
                    color = "random: " + ColorCH;
                }
                else
                {
                    color = ColorCH;
                }
                text = text.Replace("$color", color);
            }
            if (text.Trim().ToLower().Contains("$prompt.color"))
            {
                string color;
                if (Shell_Prompt_Color_Is_Random == true)
                {
                    color = "random: " + Shell_Prompt_Color;
                }
                else
                {
                    color = Shell_Prompt_Color;
                }
                text = text.Replace("$prompt.color", color);
            }
            if (text.Trim().ToLower().Contains("$prompt"))
            {
                text = text.Replace("$prompt", Shell_Prompt);
            }
            if (text.Trim().ToLower().Contains("$drive"))
            {
                string drive = Address.Remove(3);
                text = text.Replace("$drive", drive);
            }
            if (text.Trim().ToLower().Contains("$runpath"))
            {
                text = text.Replace("$runpath", Environment.CommandLine);
            }
            if (text.Trim().ToLower().Contains("$pastepath"))
            {
                text = text.Replace("$pastepath", Paste);
            }
            if (text.Trim().ToLower().Contains("$screen"))
            {
                text = text.Replace("$screen", Console.WindowWidth + "," + Console.WindowHeight);
            }         
            if (text.Trim().ToLower().Contains("$system.name"))
            {
                text = text.Replace("$system.name", Environment.MachineName);
            }
            if (text.Trim().ToLower().Contains("$breakrcpath"))
            {
                text = text.Replace("$breakrcpath", breakrc_Address);
            }
            if (text.Trim().ToLower().Contains("$historypath"))
            {
                text = text.Replace("$historypath", etc_Address + "history.txt");
            }
            if (text.Trim().ToLower().Contains("$errorpath"))
            {
                text = text.Replace("$errorpath", etc_Address + "error.txt");
            }
            if (text.Trim().ToLower().Contains("$az"))
            {
                text = text.Replace("$az", "A-B-C-D-E-F-G-H-I-J-K-L-M-N-O-P-Q-R-S-T-U-V-W-X-Y-Z");
            }
            if (text.Trim().ToLower().Contains("$za"))
            {
                text = text.Replace("$za", "Z-Y-X-W-V-U-T-S-R-Q-P-O-N-M-L-K-J-I-H-G-F-E-D-C-B-A");
            }
            if (text.Trim().ToLower().Contains("$cursor.position"))
            {
                text = text.Replace("$cursor.position", Console.CursorLeft + "," + Console.CursorTop);
            }
            if (text.Trim().ToLower().Contains("$cursor.size"))
            {
                text = text.Replace("$cursor.size", Console.CursorSize.ToString());
            }
            if (text.Trim().ToLower().Contains("$screen.max"))
            {
                text = text.Replace("$screen.max", Console.LargestWindowWidth + "," + Console.LargestWindowHeight);
            }
            Console.WriteLine(text);
            Result = text;
            Console.ForegroundColor = ConsoleColor.White;
            #endregion
        }

        private static void loop_engine(int range1, int range2, int jump, string command, string arg)
        {
            try {
                bool shouldBreak = false;
                string og_arg = arg;
                for (int i = range1; i <= range2; i += jump)
                {
                    string currentArg = og_arg;
                    if (currentArg.Contains("$count"))
                    {
                        currentArg = currentArg.Replace("$count", i.ToString());
                    }
                    switch (command)
                    {
                        #region command arg
                        case "wssv":
                            wssv(currentArg);
                            break;
                        case "nslookup":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { nslookup(currentArg); }
                            break;
                        case "kill":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { kill(currentArg); }
                            break;
                        case "math.comp":
                            math_comp(currentArg);
                            break;
                        case "math.abs":
                            math_abs(currentArg);
                            break;
                        case "math.sqrt":
                            math_sqrt(currentArg);
                            break;
                        case "math.round":
                            math_round(currentArg);
                            break;
                        case "math.parity":
                            math_parity(currentArg);
                            break;
                        case "math.bmi":
                            math_bmi(currentArg);
                            break;
                        case "math.avg":
                            math_avg(currentArg);
                            break;
                        case "pipe":
                            pipe(currentArg);
                            break;
                        case "wget":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { wget(currentArg); }
                            break;
                        case "unzip":
                            unzip(currentArg);
                            break;
                        default:
                        case "":
                            Error.Command_Not_Found(command);
                            shouldBreak = true;
                            break;
                        case "time":
                            time(currentArg);
                            break;
                        case "help":
                            Help.help(currentArg);
                            break;
                        case "date":
                            date(currentArg);
                            break;
                        case "echo":
                            echo(currentArg);
                            break;
                        case "cd":
                            cd(currentArg);
                            break;
                        case "ls":
                            ls(currentArg, "arg");
                            break;
                        case "ls.info":
                            ls_info(currentArg, "arg");
                            break;
                        case "veersion":
                        case "ver":
                            version(currentArg);
                            break;
                        case "tag":
                            tag(currentArg);
                            break;
                        case "beep":
                            beep(currentArg);
                            break;
                        case "cal":
                            cal(currentArg);
                            break;
                        case "break":
                        case ";":
                            Kernel.Break_Language_Load(currentArg);
                            break;
                        case "color":
                            color(currentArg);
                            break;
                        case "touch":
                            touch(currentArg);
                            break;
                        case "copy":
                            copy(currentArg);
                            break;
                        case "figlet":
                            figlet(currentArg);
                            break;
                        case "remove":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { remove(currentArg); }
                            break;
                        case "removedir":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { removedir(currentArg); }
                            break;
                        case "removedir.all":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { removedir_all(currentArg); }
                            break;
                        case "chdrive":
                            chdrive(currentArg);
                            break;
                        case "math":
                            math(currentArg);
                            break;
                        case "count":
                            count(currentArg);
                            break;
                        case "rename":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { rename(currentArg); }
                            break;
                        case "renamedir":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { renamedir(currentArg); }
                            break;
                        case "makedir":
                            makedir(currentArg);
                            break;
                        case "ishere":
                            ishere(currentArg);
                            break;
                        case "read":
                            read(currentArg, "not");
                            break;
                        case "read.start":
                            read(currentArg, "start");
                            break;
                        case "read.end":
                            read(currentArg, "end");
                            break;
                        case "read.line":
                            read(currentArg, "line");
                            break;
                        case "random":
                            random(currentArg);
                            break;
                        case "random.text":
                            random_text(currentArg);
                            break;
                        case "random.number":
                            random_number(currentArg);
                            break;
                        case "random.symbol":
                            random_symbol(currentArg);
                            break;
                        case "random.text.number":
                        case "random.number.text":
                            random_text_number(currentArg);
                            break;
                        case "random.text.symbol":
                        case "random.symbol.text":
                            random_text_symbol(currentArg);
                            break;
                        case "random.number.symbol":
                        case "random.symbol.number":
                            random_number_symbol(currentArg);
                            break;
                        case "random.text.number.symbol":
                        case "random.text.symbol.number":
                        case "random.number.text.symbol":
                        case "random.number.symbol.text":
                        case "random.symbol.text.number":
                        case "random.symbol.number.text":
                            random_text_number_symbol(currentArg);
                            break;
                        case "space":
                            space(currentArg);
                            break;
                        case "spell":
                            spell(currentArg);
                            break;
                        case "reverse":
                            reverse(currentArg);
                            break;
                        case "timer":
                            timer(currentArg);
                            break;
                        case "move":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { move(currentArg); }
                            break;
                        case "sleep":
                            sleep(currentArg);
                            break;
                        case "run":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { run(currentArg); }
                            break;
                        case "web":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { web(currentArg); }
                            break;
                        case "ping":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { ping(currentArg); }
                            break;
                        case "tput":
                            tput(currentArg);
                            break;
                        case "grep":
                            grep(currentArg);
                            break;
                        case "grep.outbool":
                            grep_outbool(currentArg);
                            break;
                        case "grep.outline":
                            grep_outline(currentArg);
                            break;
                        case "grep.outcount":
                            grep_outcount(currentArg);
                            break;
                        case "zip":
                            zip(currentArg);
                            break;
                            #endregion
                    }
                    if (shouldBreak == true)
                        break;
                }
                Result = command;
            }
            catch(OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
        private static void loop_engine(int range1, int range2, int jump, string command)
        {
            try {
                bool shouldBreak = false;
                for (int i = range1; i <= range2; i = i + jump)
                {
                    switch (command)
                    {
                        #region command
                        case "devlist":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { devlist(); }
                            break;
                        case "dns":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { dns(); }
                            break;
                        case "top":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { top(); }
                            break;
                        default:
                        case "":
                            Error.Command_Not_Found(command);
                            shouldBreak = true;
                            break;
                        case "time":
                            time();
                            break;
                        case "help":
                            Help.Main_Help();
                            break;
                        case "date":
                            date();
                            break;
                        case "color.clear":
                            color_clear();
                            break;
                        case "cd":
                            cd();
                            break;
                        case "pwd":
                            pwd();
                            break;
                        case "clear":
                            clear();
                            break;
                        case "ls":
                            ls(Address, "noarg");
                            break;
                        case "ls.info":
                            ls_info(Address, "noarg");
                            break;
                        case "hello":
                            hello();
                            break;
                        case "version":
                            version();
                            break;
                        case "ver":
                            ver();
                            break;
                        case "ip":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { ip(); }
                            break;
                        case "tag":
                            tag_default();
                            break;
                        case "paste":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { paste(); }
                            break;
                        case "uname":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { uname(); }
                            break;
                        case "whoami":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { whoami(); }
                            break;
                        case "history":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { history(); }
                            break;
                        case "history.clear":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { history_clear(); }
                            break;
                        case "history.save":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { history_save(); }
                            break;
                        case "cal":
                            cal();
                            break;
                        case "uptime":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { uptime(); }
                            break;
                        case "info":
                            info();
                            break;
                        case "version.changelog":
                        case "ver.changelog":
                            version_changelog();
                            break;
                        case "brix.help":
                            Brix.EditorPackage.help();
                            break;
                        case "snap.help.command":
                            Break_Language.Help.snap_command_help();
                            break;
                        case "prompt.default":
                            prompt_default();
                            break;
                            #endregion
                    }
                    if (shouldBreak == true)
                        break;
                }
                Result = command;
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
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
                    Console.Write("{0}: ",i);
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

        public static void prompt()
        {
            History.Add("prompt");
            Console.WriteLine("Special Character: $time  $pwd  $date  $drive  $newline  $hostname");
            Console.WriteLine();
            Console.Write("Enter Prompt: ");
            string prompt = Console.ReadLine();
            Registry_Add("prompt", prompt);
            if (prompt.Trim() == "")
            {
                Registry_Add("prompt_color", "not");
            }
            else
            {
                Console.Write("Enter Prompt Color: ");
                string color = Console.ReadLine().Trim().ToLower();
                switch (color)
                {
                    #region colors
                    case "blue":
                    case "cyan":
                    case "darkblue":
                    case "darkcyan":
                    case "darkgray":
                    case "darkgreen":
                    case "darkmagenta":
                    case "darkred":
                    case "darkyellow":
                    case "gray":
                    case "green":
                    case "magenta":
                    case "red":
                    case "yellow":
                    case "random":
                        Registry_Add("prompt_color", color);
                        break;
                    case "white":
                    case "":
                        Registry_Add("prompt_color", "white");
                        break;
                    default:
                        Error.ColorNotFound();
                        break;
                        #endregion
                }
            }
            Registry_Load();
        }
        public static void prompt_default()
        {
            History.Add("prompt");
            reg_def_prompt();
            reg_def_prompt_color();
            Registry_Load();
        }
        public static void echo()
        {
            History.Add("echo");
            Console.WriteLine();
        }
        public static void color(string color)
        {
            History.Add("color");
            switch (color.ToLower().Trim())
            {
                #region colors
                case "blue":
                case "cyan":
                case "darkblue":
                case "darkcyan":
                case "darkgray":
                case "darkgreen":
                case "darkmagenta":
                case "darkred":
                case "darkyellow":
                case "gray":
                case "green":
                case "magenta":
                case "red":
                case "white":
                case "yellow":
                case "random":
                    Registry_Add("color", color.Trim().ToLower());
                    break;
                default:
                    Error.ColorNotFound();
                    break;
                    #endregion
            }
            Registry_Load();
            Result = color.Trim().ToLower();
        }
        public static void color_clear()
        {
            History.Add("color");
            reg_def_color();
            Registry_Load();         
            Console.ResetColor();          
        }
    
        public static void history()
        {
            int i = 1;
            string text = "";
            foreach (var item in History)
            {
                Console.WriteLine("{0} -{1}", i, item);
                text += item + Environment.NewLine;
                i++;
            }
            Result = text;
        }
        public static void history_clear()
        {
            History.Clear();
        }
        public static void history_save()
        {
            int i = 1;
            string text = "";
            File.WriteAllText(etc_Address + "history.txt", "");
            foreach (var item in History)
            {
                File.AppendAllText(etc_Address + "history.txt", i + " -" + item + Environment.NewLine);
                text += item + Environment.NewLine;
                i++;
            }
            Result = text;
        }
        public static void time()
        {
            History.Add("time");
            string time = DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
            Console.WriteLine(time);
            Result = time;
        }
        public static void time(string mode)
        {
            History.Add("time");
            string[] arg = mode.Trim().ToLower().Split(' ');
            if (arg.Length == 1)
            {
                switch(arg[0].Trim().ToLower())
                {
                    case "hour":
                    case "h":
                        string hour = DateTime.Now.Hour.ToString();
                        Console.WriteLine(hour);
                        Result = hour;
                        break;
                    case "minute":
                    case "m":
                        string minute = DateTime.Now.Minute.ToString();
                        Console.WriteLine(minute);
                        Result = minute;
                        break;
                    case "second":
                    case "s":
                        string second = DateTime.Now.Second.ToString();
                        Console.WriteLine(second);
                        Result = second;
                        break;
                    case "":
                    default:
                        Error.BadUsage("time");
                        break;
                }
            }
            else if (arg.Length >= 2)
            {
                switch (arg[0].Trim().ToLower())
                {
                    case "break":
                    case ";":
                        if (File.Exists(Address + arg[1].Trim()))
                        {
                            DateTime time1 = DateTime.Now;
                            Break_Language_Load(arg[1].Trim());
                            DateTime time2 = DateTime.Now;
                            TimeSpan dif = time2 - time1;
                            double time = dif.TotalSeconds;
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine($"time: {time:F3}s");
                            Result = $"{time:F3}";
                        }
                        else
                        {
                            Error.FileNotFound(arg[1].Trim());
                        }
                        break;
                    case "":
                    default:
                        Error.BadUsage("time");
                        break;
                }
            }
            else
            {
                Error.BadUsage("time");
            }
        }
        public static void date()
        {
            History.Add("date");
            string date = DateTime.Now.ToLongDateString() + "/" + DateTime.Now.Month + "/" + DateTime.Now.Day;
            Console.WriteLine(date);
            Result = date;
        }
        public static void date(string mode)
        {
            History.Add("date");
            string[] arg = mode.Trim().ToLower().Split(' ');
            if (arg.Length == 1)
            {
                switch (arg[0].Trim().ToLower())
                {
                    case "year":
                    case "y":
                        string year = DateTime.Now.Year.ToString();
                        Console.WriteLine(year);
                        Result = year;
                        break;
                    case "month":
                    case "m":
                        string month = DateTime.Now.Month.ToString();
                        Console.WriteLine(month);
                        Result = month;
                        break;
                    case "day":
                    case "d":
                        string day = DateTime.Now.Day.ToString();
                        Console.WriteLine(day);
                        Result = day;
                        break;
                    case "dayname":
                    case "dn":
                        string dayname = DateTime.Now.DayOfWeek.ToString();
                        Console.WriteLine(dayname);
                        Result = dayname;
                        break;
                    case "":
                    default:
                        Error.BadUsage("date");
                        break;
                }
            }           
            else
            {
                Error.BadUsage("date");
            }
            string date = DateTime.Now.ToLongDateString() + "/" + DateTime.Now.Month + "/" + DateTime.Now.Day;
        }
        public static void cd(string path)
        {
            History.Add("cd");
            if (path.Trim() == "..")
            {
                try
                {
                    int id1 = Address.Length;
                    Address = Address.Remove(id1 - 1);
                    int id2 = Address.LastIndexOf(@"\");
                    Address = Address.Remove(id2);
                    Address = Address + @"\";
                    Result = Address;
                }
                catch (ArgumentOutOfRangeException)
                {
                    Error.DirectoryAccess();
                    Address = Address + @"\";
                }
            }
            else if (path.Trim().ToLower() == "$desktop")
            {
                Address = @"C:\Users\"+ Environment.UserName +@"\Desktop\";
                Result = Address;
            }
            else 
            {
                if (Directory.Exists(Address + path.Trim()))
                {
                    Address = Address + path.Trim() + @"\";
                    Result = Address;
                }
                else
                {
                    Error.DirectoryNotFound(path.Trim());
                }

            }
        }
        public static void cd()
        {
            History.Add("cd");
            Address = Home_Address;
            Result = Home_Address;
        }
        public static void pwd()
        {
            History.Add("pwd");
            Console.WriteLine(Address);
            Result = Address;
        }
        public static void clear()
        {
            History.Add("clear");
            Console.ResetColor();
            Console.Clear();
            Console.WriteLine();
        }

        public static void ls(string address, string mode)
        {
            switch(mode)
            {
                case "noarg":
                    address = Address;
                    break;
                case "arg":
                    address = Address + address.Trim() + @"\";
                    break;
            }
            if (Directory.Exists(address))
            {
                History.Add("ls");
                string text = "";
                string[] files = Directory.GetFiles(address);
                string[] folders = Directory.GetDirectories(address);
                foreach (var folder in folders)
                {
                    switch (ColorCH)
                    {
                        case "darkblue":
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            break;
                    }
                    Console.WriteLine(Path.GetFileName(folder));
                    Console.ForegroundColor = ConsoleColor.White;
                    text += Path.GetFileName(folder) + Environment.NewLine;
                }
                foreach (var file in files)
                {
                    if (file.EndsWith(".brk"))
                    {
                        switch (ColorCH)
                        {
                            case "darkyellow":
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.DarkYellow;
                                break;
                        }
                        Console.WriteLine(Path.GetFileName(file));
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else
                    {
                        Console.WriteLine(Path.GetFileName(file));
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    text += Path.GetFileName(file) + Environment.NewLine;
                }
                Result = text;
            }
            else
            {
                Error.AddressNotFound();
            }
        }
        public static void ls_info(string address,string mode)
        {
            switch (mode)
            {
                case "noarg":
                    address = Address;
                    break;
                case "arg":
                    address = Address + address.Trim() + @"\";
                    break;
            }
            if (Directory.Exists(address))
            {
                History.Add("ls");
                string text = "";
                sbyte size_of_space = 24;
                string[] files = Directory.GetFiles(address);
                string[] folders = Directory.GetDirectories(address);
                foreach (var folder in folders)
                {
                    DirectoryInfo info = new DirectoryInfo(address + Path.GetFileName(folder));
                    switch (ColorCH)
                    {
                        case "darkblue":
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            break;
                    }
                    string space = "";
                    for (int i = 1; i <= size_of_space - Path.GetFileName(folder).ToString().Length; i++)
                    {
                        space += " ";
                    }
                    Console.Write(Path.GetFileName(folder) + space);
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(info.CreationTime);
                    Console.WriteLine();                  
                    text += Path.GetFileName(folder) + space + info.CreationTime + Environment.NewLine;
                }
                foreach (var file in files)
                {
                    FileInfo info = new FileInfo(address + Path.GetFileName(file));
                    long filesize = info.Length;
                    string size_formate = " byte ";
                    if (filesize > 1024 && filesize < 1000000)
                    {
                        filesize = filesize / 1024;
                        size_formate = " kilobyte ";
                    }
                    if (filesize >= 1000000)
                    {
                        filesize = filesize / (1024 * 1024);
                        size_formate = " megabyte ";
                    }
                    string space1 = "", space2 = "";
                    for (int i = 1; i <= size_of_space - Path.GetFileName(file).Length; i++)
                    {
                        space1 += " ";
                    }
                    for (int i = 1; i <= size_of_space - info.Length.ToString().Length; i++)
                    {
                        space2 += " ";
                    }
                    if (file.EndsWith(".brk"))
                    {
                        switch (ColorCH)
                        {
                            case "darkyellow":
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.DarkYellow;
                                break;
                        }
                        Console.Write(Path.GetFileName(file) + space1);
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(filesize + size_formate + space2 + info.CreationTime);
                        Console.WriteLine();
                    }
                    else
                    {                       
                        Console.WriteLine(Path.GetFileName(file) + space1 + filesize + size_formate+ space2 + info.CreationTime);
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    text += Path.GetFileName(file) + space1 + filesize + size_formate+ space2 + info.CreationTime + Environment.NewLine;
                }
                Result = text;
            }
            else
            {
                Error.AddressNotFound();
            }
        }
        public static void touch(string input)
        {
            History.Add("touch");
            string[] arg = input.Trim().Split(' ');
            for (int i = 0; i < arg.Length; i++)
            {
                if (arg[i].Trim() != "")
                {
                    if (File.Exists(Address + arg[i].Trim()))
                    {
                        Error.FileWithSameName();
                    }
                    else
                    {
                        try
                        {
                            File.WriteAllText(Address + arg[i].Trim(), "");
                            Result = input.Trim();
                        }
                        catch (Exception)
                        {
                            Error.SomethingWrong("touch");
                        }
                    }
                }
            }
        }

        public static void copy(string input)
        {
            History.Add("copy");
            string[] arg = input.Trim().Split(' ');
            for (int j = 0; j < arg.Length; j++)
            {
                if (File.Exists(Address + arg[j].Trim()))
                {
                    string[] files = Directory.GetFiles(Address);
                    string[] folders = Directory.GetDirectories(Address);
                    int length = folders.Length + files.Length;
                    int num = 0;
                    for (int i = 1; i < length; i++)
                    {
                        if (File.Exists(Address + "(" + i + ")" + arg[j].Trim())) { }
                        else
                        {
                            num = i;
                            i = length;
                            break;
                        }
                    }
                    try
                    {
                        File.Copy(Address + arg[j].Trim(), Address + "(" + num + ")" + arg[j].Trim());
                        Result = input.Trim();
                    }
                    catch (IOException)
                    {
                        Error.FileWithSameName();
                    }
                }
                else
                {
                    if (arg[j].Trim() != "")
                    {
                        if (Directory.Exists(Address + arg[j] + @"\") == true)
                        {
                            Error.CantCopyDirectory();
                        }
                        else
                        {
                            Error.FileNotFound(arg[j].Trim());
                        }
                    }
                }
            }        
        }
       
        public static void figlet(string text)
        {
            History.Add("figlet");
            char[] ch = text.ToCharArray();
            string line1 = "", line2 = "", line3 = "", line4 = "", line5 = "";
            foreach (var item in ch)
            {
                switch (item.ToString())
                {
                    #region characters
                    case "Q":
                        line1 += @"  ___  ";
                        line2 += @" / _ \ ";
                        line3 += @"| | | |";
                        line4 += @"| |_| |";
                        line5 += @" \__\_\";
                        break;
                    case "W":
                        line1 += @"__        __";
                        line2 += @"\ \      / /";
                        line3 += @" \ \ /\ / / ";
                        line4 += @"  \ V  V /  ";
                        line5 += @"   \_/\_/   ";
                        break;
                    case "E":
                        line1 += @" _____ ";
                        line2 += @"| ____|";
                        line3 += @"|  _|  ";
                        line4 += @"| |___ ";
                        line5 += @"|_____|";
                        break;
                    case "R":
                        line1 += @" ____  ";
                        line2 += @"|  _ \ ";
                        line3 += @"| |_) |";
                        line4 += @"|  _ < ";
                        line5 += @"|_| \_\";
                        break;
                    case "T":
                        line1 += @" _____ ";
                        line2 += @"|_   _|";
                        line3 += @"  | |  ";
                        line4 += @"  | |  ";
                        line5 += @"  |_|  ";
                        break;
                    case "Y":
                        line1 += @"__   __";
                        line2 += @"\ \ / /";
                        line3 += @" \ V / ";
                        line4 += @"  | |  ";
                        line5 += @"  |_|  ";
                        break;
                    case "U":
                        line1 += @" _   _ ";
                        line2 += @"| | | |";
                        line3 += @"| | | |";
                        line4 += @"| |_| |";
                        line5 += @" \___/ ";
                        break;
                    case "I":
                        line1 += @" ___ ";
                        line2 += @"|_ _|";
                        line3 += @" | | ";
                        line4 += @" | | ";
                        line5 += @"|___|";
                        break;
                    case "O":
                        line1 += @"  ___  ";
                        line2 += @" / _ \ ";
                        line3 += @"| | | |";
                        line4 += @"| |_| |";
                        line5 += @" \___/ ";
                        break;
                    case "P":
                        line1 += @" ____  ";
                        line2 += @"|  _ \ ";
                        line3 += @"| |_) |";
                        line4 += @"|  __/ ";
                        line5 += @"|_|    ";
                        break;
                    case "A":
                        line1 += @"    _    ";
                        line2 += @"   / \   ";
                        line3 += @"  / _ \  ";
                        line4 += @" / ___ \ ";
                        line5 += @"/_/   \_\";
                        break;
                    case "S":
                        line1 += @" ____  ";
                        line2 += @"/ ___| ";
                        line3 += @"\___ \ ";
                        line4 += @" ___) |";
                        line5 += @"|____/ ";
                        break;
                    case "D":
                        line1 += @" ____  ";
                        line2 += @"|  _ \ ";
                        line3 += @"| | | |";
                        line4 += @"| |_| |";
                        line5 += @"|____/ ";
                        break;
                    case "F":
                        line1 += @" _____ ";
                        line2 += @"| ___ |";
                        line3 += @"| |_   ";
                        line4 += @"|  _|  ";
                        line5 += @"|_|    ";
                        break;
                    case "G":
                        line1 += @"  ____ ";
                        line2 += @" / ___|";
                        line3 += @"| |  _ ";
                        line4 += @"| |_| |";
                        line5 += @" \____|";
                        break;
                    case "H":
                        line1 += @" _   _ ";
                        line2 += @"| | | |";
                        line3 += @"| |_| |";
                        line4 += @"|  _  |";
                        line5 += @"|_| |_|";
                        break;
                    case "J":
                        line1 += @"     _ ";
                        line2 += @"    | |";
                        line3 += @" _  | |";
                        line4 += @"| |_| |";
                        line5 += @" \___/ ";
                        break;
                    case "K":
                        line1 += @" _  __ ";
                        line2 += @"| |/ / ";
                        line3 += @"| ' /  ";
                        line4 += @"| . \  ";
                        line5 += @"|_|\_\ ";
                        break;
                    case "L":
                        line1 += @" _     ";
                        line2 += @"| |    ";
                        line3 += @"| |    ";
                        line4 += @"| |___ ";
                        line5 += @"|_____|";
                        break;
                    case "Z":
                        line1 += @" _____ ";
                        line2 += @"|__  / ";
                        line3 += @"  / /  ";
                        line4 += @" / /_  ";
                        line5 += @"/____| ";
                        break;
                    case "X":
                        line1 += @"__  __ ";
                        line2 += @"\ \/ / ";
                        line3 += @" \  /  ";
                        line4 += @" /  \  ";
                        line5 += @"/_/\_\ ";
                        break;
                    case "C":
                        line1 += @"  ____ ";
                        line2 += @" / ___|";
                        line3 += @"| |    ";
                        line4 += @"| |___ ";
                        line5 += @" \____|";
                        break;
                    case "V":
                        line1 += @"__     __";
                        line2 += @"\ \   / /";
                        line3 += @" \ \ / / ";
                        line4 += @"  \ V /  ";
                        line5 += @"   \_/   ";
                        break;
                    case "B":
                        line1 += @" ____  ";
                        line2 += @"| __ ) ";
                        line3 += @"|  _ \ ";
                        line4 += @"| |_) |";
                        line5 += @"|____/ ";
                        break;
                    case "N":
                        line1 += @" _   _ ";
                        line2 += @"| \ | |";
                        line3 += @"|  \| |";
                        line4 += @"| |\  |";
                        line5 += @"|_| \_|";
                        break;
                    case "M":
                        line1 += @" __  __ ";
                        line2 += @"|  \/  |";
                        line3 += @"| |\/| |";
                        line4 += @"| |  | |";
                        line5 += @"|_|  |_|";
                        break;
                    case "q":
                        line1 += @"  __ _ ";
                        line2 += @" / _` |";
                        line3 += @"| (_| |";
                        line4 += @" \__, |";
                        line5 += @"    |_|";
                        break;
                    case "w":
                        line1 += @"          ";
                        line2 += @"__      __";
                        line3 += @"\ \ /\ / /";
                        line4 += @" \ V  V / ";
                        line5 += @"  \_/\_/  ";
                        break;
                    case "e":
                        line1 += @"      ";
                        line2 += @"  ___ ";
                        line3 += @" / _ \";
                        line4 += @"|  __/";
                        line5 += @" \___|";
                        break;
                    case "r":
                        line1 += @"      ";
                        line2 += @" _ __ ";
                        line3 += @"| '__|";
                        line4 += @"| |   ";
                        line5 += @"|_|   ";
                        break;
                    case "t":
                        line1 += @" _   ";
                        line2 += @"| |_ ";
                        line3 += @"| __|";
                        line4 += @"| |_ ";
                        line5 += @" \__|";
                        break;
                    case "y":
                        line1 += @" _   _ ";
                        line2 += @"| | | |";
                        line3 += @"| |_| |";
                        line4 += @" \__, |";
                        line5 += @" |___/ ";
                        break;
                    case "u":
                        line1 += @"       ";
                        line2 += @" _   _ ";
                        line3 += @"| | | |";
                        line4 += @"| |_| |";
                        line5 += @" \__,_|";
                        break;
                    case "i":
                        line1 += @" _ ";
                        line2 += @"(_)";
                        line3 += @"| |";
                        line4 += @"| |";
                        line5 += @"|_|";
                        break;
                    case "o":
                        line1 += @"       ";
                        line2 += @"  ___  ";
                        line3 += @" / _ \ ";
                        line4 += @"| (_) |";
                        line5 += @" \___/ ";
                        break;
                    case "p":
                        line1 += @" _ __  ";
                        line2 += @"| '_ \ ";
                        line3 += @"| |_) |";
                        line4 += @"| .__/ ";
                        line5 += @"|_|    ";
                        break;
                    case "a":
                        line1 += @"       ";
                        line2 += @"  __ _ ";
                        line3 += @" / _` |";
                        line4 += @"| (_| |";
                        line5 += @" \__,_|";
                        break;
                    case "s":
                        line1 += @"     ";
                        line2 += @" ___ ";
                        line3 += @"/ __|";
                        line4 += @"\__ \";
                        line5 += @"|___/";
                        break;
                    case "d":
                        line1 += @"     _ ";
                        line2 += @"  __| |";
                        line3 += @" / _` |";
                        line4 += @"| (_| |";
                        line5 += @" \__,_|";
                        break;
                    case "f":
                        line1 += @"  __ ";
                        line2 += @" / _|";
                        line3 += @"| |_ ";
                        line4 += @"|  _|";
                        line5 += @"|_|  ";
                        break;
                    case "g":
                        line1 += @"  __ _ ";
                        line2 += @" / _` |";
                        line3 += @"| (_| |";
                        line4 += @" \__, |";
                        line5 += @" |___/ ";
                        break;
                    case "h":
                        line1 += @" _     ";
                        line2 += @"| |__  ";
                        line3 += @"| '_ \ ";
                        line4 += @"| | | |";
                        line5 += @"|_| |_|";
                        break;
                    case "j":
                        line1 += @"  (_)";
                        line2 += @"  | |";
                        line3 += @"  | |";
                        line4 += @" _/ |";
                        line5 += @"|__/ ";
                        break;
                    case "k":
                        line1 += @" _    ";
                        line2 += @"| | __";
                        line3 += @"| |/ /";
                        line4 += @"|   < ";
                        line5 += @"|_|\_\";
                        break;
                    case "l":
                        line1 += @" _ ";
                        line2 += @"| |";
                        line3 += @"| |";
                        line4 += @"| |";
                        line5 += @"|_|";
                        break;
                    case "z":
                        line1 += @"     ";
                        line2 += @" ____";
                        line3 += @"|_  /";
                        line4 += @" / / ";
                        line5 += @"/___|";
                        break;
                    case "x":
                        line1 += @"      ";
                        line2 += @"__  __";
                        line3 += @"\ \/ /";
                        line4 += @" >  < ";
                        line5 += @"/_/\_\";
                        break;
                    case "c":
                        line1 += @"      ";
                        line2 += @"  ___ ";
                        line3 += @" / __|";
                        line4 += @"| (__ ";
                        line5 += @" \___|";
                        break;
                    case "v":
                        line1 += @"       ";
                        line2 += @"__   __";
                        line3 += @"\ \ / /";
                        line4 += @" \ V / ";
                        line5 += @"  \_/  ";
                        break;
                    case "b":
                        line1 += @" _     ";
                        line2 += @"| |__  ";
                        line3 += @"| '_ \ ";
                        line4 += @"| |_) |";
                        line5 += @"|_.__/ ";
                        break;
                    case "n":
                        line1 += @"       ";
                        line2 += @" _ __  ";
                        line3 += @"| '_ \ ";
                        line4 += @"| | | |";
                        line5 += @"|_| |_|";
                        break;
                    case "m":
                        line1 += @"           ";
                        line2 += @" _ __ ___  ";
                        line3 += @"| '_ ` _ \ ";
                        line4 += @"| | | | | |";
                        line5 += @"|_| |_| |_|";
                        break;
                    case "1":
                        line1 += @" _ ";
                        line2 += @"/ |";
                        line3 += @"| |";
                        line4 += @"| |";
                        line5 += @"|_|";
                        break;
                    case "2":
                        line1 += @" ____  ";
                        line2 += @"|___ \ ";
                        line3 += @"  __) |";
                        line4 += @" / __/ ";
                        line5 += @"|_____|";
                        break;
                    case "3":
                        line1 += @" _____ ";
                        line2 += @"|___ / ";
                        line3 += @"  |_ \ ";
                        line4 += @" ___) |";
                        line5 += @"|____/ ";
                        break;
                    case "4":
                        line1 += @" _  _   ";
                        line2 += @"| || |  ";
                        line3 += @"| || |_ ";
                        line4 += @"|__   _|";
                        line5 += @"   |_|  ";
                        break;
                    case "5":
                        line1 += @" ____  ";
                        line2 += @"| ___| ";
                        line3 += @"|___ \ ";
                        line4 += @" ___) |";
                        line5 += @"|____/ ";
                        break;
                    case "6":
                        line1 += @"  __   ";
                        line2 += @" / /_  ";
                        line3 += @"| '_ \ ";
                        line4 += @"| (_) |";
                        line5 += @" \___/ ";
                        break;
                    case "7":
                        line1 += @" _____ ";
                        line2 += @"|___  |";
                        line3 += @"   / / ";
                        line4 += @"  / /  ";
                        line5 += @" /_/   ";
                        break;
                    case "8":
                        line1 += @"  ___  ";
                        line2 += @" ( _ ) ";
                        line3 += @" / _ \ ";
                        line4 += @"| (_) |";
                        line5 += @" \___/ ";
                        break;
                    case "9":
                        line1 += @"  ___  ";
                        line2 += @" / _ \ ";
                        line3 += @"| (_) |";
                        line4 += @" \__, |";
                        line5 += @"   /_/ ";
                        break;
                    case "0":
                        line1 += @"  ___  ";
                        line2 += @" / _ \ ";
                        line3 += @"| | | |";
                        line4 += @"| |_| |";
                        line5 += @" \___/ ";
                        break;
                    case " ":
                        line1 += @"     ";
                        line2 += @"     ";
                        line3 += @"     ";
                        line4 += @"     ";
                        line5 += @"     ";
                        break;
                    case "!":
                        line1 += @" _ ";
                        line2 += @"| |";
                        line3 += @"| |";
                        line4 += @"|_|";
                        line5 += @"(_)";
                        break;
                    case "@":
                        line1 += @"  ____  ";
                        line2 += @" / __ \ ";
                        line3 += @"/ / _` |";
                        line4 += @"\ \__,_|";
                        line5 += @" \____ /";
                        break;
                    case "#":
                        line1 += @"   _  _   ";
                        line2 += @" _| || |_ ";
                        line3 += @"|_  ..  _|";
                        line4 += @"|_      _|";
                        line5 += @"  |_||_|  ";
                        break;
                    case "$":
                        line1 += @" | | ";
                        line2 += @"/ __)";
                        line3 += @"\__ \";
                        line4 += @"(   /";
                        line5 += @" |_| ";
                        break;
                    case "%":
                        line1 += @" _  __";
                        line2 += @"(_)/ /";
                        line3 += @"  / / ";
                        line4 += @" / /_ ";
                        line5 += @"/_/(_)";
                        break;
                    case "^":
                        line1 += @" /\ ";
                        line2 += @"|/\|";
                        line3 += @"    ";
                        line4 += @"    ";
                        line5 += @"    ";
                        break;
                    case "&":
                        line1 += @"  ___   ";
                        line2 += @" ( _ )  ";
                        line3 += @" / _ \/\";
                        line4 += @"| (_>  <";
                        line5 += @" \___/\/";
                        break;
                    case "*":
                        line1 += @"      ";
                        line2 += @"__/\__";
                        line3 += @"\    /";
                        line4 += @"/_  _\";
                        line5 += @"  \/  ";
                        break;
                    case "(":
                        line1 += @" / /";
                        line2 += @"| | ";
                        line3 += @"| | ";
                        line4 += @"| | ";
                        line5 += @" \_\";
                        break;
                    case ")":
                        line1 += @"\ \ ";
                        line2 += @" | |";
                        line3 += @" | |";
                        line4 += @" | |";
                        line5 += @"/_/ ";
                        break;
                    case "-":
                        line1 += @"       ";
                        line2 += @"       ";
                        line3 += @" _____ ";
                        line4 += @"|_____|";
                        line5 += @"       ";
                        break;
                    case "_":
                        line1 += @"        ";
                        line2 += @"        ";
                        line3 += @"        ";
                        line4 += @" ______ ";
                        line5 += @"|______|";
                        break;
                    case "=":
                        line1 += @"        ";
                        line2 += @"        ";
                        line3 += @" ______ ";
                        line4 += @"|______|";
                        line5 += @"|______|";
                        break;
                    case "+":
                        line1 += @"       ";
                        line2 += @"   _   ";
                        line3 += @" _| |_ ";
                        line4 += @"|_   _|";
                        line5 += @"  |_|  ";
                        break;
                    case "~":
                        line1 += @" /\/|";
                        line2 += @"|/\/ ";
                        line3 += @"     ";
                        line4 += @"     ";
                        line5 += @"     ";
                        break;
                    case "`":
                        line1 += @" _ ";
                        line2 += @"( )";
                        line3 += @" \|";
                        line4 += @"   ";
                        line5 += @"   ";
                        break;
                    case "<":
                        line1 += @"  __";
                        line2 += @" / /";
                        line3 += @"/ / ";
                        line4 += @"\ \ ";
                        line5 += @" \_\";
                        break;
                    case ">":
                        line1 += @"__  ";
                        line2 += @"\ \ ";
                        line3 += @" \ \";
                        line4 += @" / /";
                        line5 += @"/_/ ";
                        break;
                    case ".":
                        line1 += @"   ";
                        line2 += @"   ";
                        line3 += @"   ";
                        line4 += @" _ ";
                        line5 += @"(_)";
                        break;
                    case ",":
                        line1 += @"   ";
                        line2 += @"   ";
                        line3 += @" _ ";
                        line4 += @"( )";
                        line5 += @"|/ ";
                        break;
                    case "?":
                        line1 += @" ___ ";
                        line2 += @"|__ \";
                        line3 += @"  / /";
                        line4 += @" |_| ";
                        line5 += @" (_) ";
                        break;
                    case "/":
                        line1 += @"    __";
                        line2 += @"   / /";
                        line3 += @"  / / ";
                        line4 += @" / /  ";
                        line5 += @"/_/   ";
                        break;
                    case ";":
                        line1 += @" _ ";
                        line2 += @"(_)";
                        line3 += @" _ ";
                        line4 += @"( )";
                        line5 += @"|/ ";
                        break;
                    case ":":
                        line1 += @"   ";
                        line2 += @" _ ";
                        line3 += @"(_)";
                        line4 += @" _ ";
                        line5 += @"(_)";
                        break;
                    case "[":
                        line1 += @"| _|";
                        line2 += @"| |";
                        line3 += @"| |";
                        line4 += @"| |";
                        line5 += @"|__|";
                        break;
                    case "]":
                        line1 += @"|_ |";
                        line2 += @" | |";
                        line3 += @" | |";
                        line4 += @" | |";
                        line5 += @"|__|";
                        break;
                    case "{":
                        line1 += @" / /";
                        line2 += @"| | ";
                        line3 += @"< < ";
                        line4 += @"| | ";
                        line5 += @" \_\";
                        break;
                    case "}":
                        line1 += @"\ \ ";
                        line2 += @" | |";
                        line3 += @" > >";
                        line4 += @" | |";
                        line5 += @"/_/ ";
                        break;
                    case "|":
                        line1 += @"| |";
                        line2 += @"| |";
                        line3 += @"| |";
                        line4 += @"| |";
                        line5 += @"|_|";
                        break;
                    case "'":
                        line1 += @" _ ";
                        line2 += @"( )";
                        line3 += @"|/ ";
                        line4 += @"   ";
                        line5 += @"   ";
                        break;
                    default:
                        break;
                        #endregion
                }
            }
            if (line1 == "" && line2 == "" && line3 == "" && line4 == "" && line5 == "") { }
            else
            {
                Console.WriteLine(line1);
                Console.WriteLine(line2);
                Console.WriteLine(line3);
                Console.WriteLine(line4);
                Console.WriteLine(line5);
                Result = line1 + Environment.NewLine + line2 + Environment.NewLine + line3 + Environment.NewLine + line4 + Environment.NewLine + line5;
            }           
        }

        public static void remove(string input)
        {
            History.Add("remove");
            string[] arg = input.Trim().Split(' ');
            for (int i = 0; i < arg.Length; i++)
            {
                string path = Address + arg[i].Trim();
                if (File.Exists(path))
                {
                    if (Security.CS_is_special_resources(path) == true)
                    {
                        File.Delete(path);
                        Result = input.Trim();
                    }
                    else
                    {
                        Error.CantRemoveThisFile();
                    }
                }
                else
                {
                    if (arg[i].Trim() != "")
                    {
                        if (Directory.Exists(Address + arg[i].Trim() + @"\") == true)
                        {
                            Error.CantRemoveDirectory();
                        }
                        else
                        {
                            Error.FileNotFound(arg[i].Trim());
                        }
                    }
                }
            }          
        }
        public static void removedir(string input)
        {
            History.Add("removedir");
            string[] arg = input.Trim().Split(' ');
            for (int i = 0; i < arg.Length; i++)
            {
                if (arg[i].Trim() != "")
                {
                    if (Directory.Exists(Address + arg[i].Trim() + @"\"))
                    {
                        try
                        {
                            if (Security.CS_is_special_resources(Address + arg[i].Trim() + @"\") == true)
                            {
                                Directory.Delete(Address + arg[i].Trim());
                                Result = input.Trim();
                            }
                            else
                            {
                                Error.CantRemoveThisDirectory();
                            }
                        }
                        catch (Exception)
                        {
                            Error.DirectoryIsNotEmpty(arg[i].Trim());
                        }
                    }
                    else
                    {
                        if (File.Exists(Address + arg[i].Trim()) == true)
                        {
                            Error.CantRemoveFile();
                        }
                        else
                        {
                            Error.DirectoryNotFound(arg[i].Trim());
                        }
                    }
                }
            }
        }
        public static void removedir_all(string input)
        {
            History.Add("removedir");
            string[] arg = input.Trim().Split(' ');
            for (int i = 0; i < arg.Length; i++)
            {
                if (arg[i].Trim() != "")
                {
                    if (Directory.Exists(Address + arg[i].Trim() + @"\"))
                    {
                        if (Security.CS_is_special_resources(Address + arg[i].Trim() + @"\") == true)
                        {
                            Directory.Delete(Address + arg[i].Trim(), true);
                            Result = input.Trim();
                        }
                        else
                        {
                            Error.CantRemoveThisDirectory();
                        }
                    }
                    else
                    {
                        if (File.Exists(Address + arg[i].Trim()) == true)
                        {
                            Error.CantRemoveFile();
                        }
                        else
                        {
                            Error.DirectoryNotFound(arg[i].Trim());
                        }
                    }
                }
            }
        }
        public static void hello()
        {
            History.Add("hello");
            Console.WriteLine("Hello World!");
            Result = "Hello World!";
        }
        public static void chdrive(string drive)
        {
            History.Add("chdrive");
            drive = drive.Trim().ToUpper();
            if (drive.Trim().Length == 1 && drive.Trim().Contains(@"\") == false && drive.Trim().Contains(@":") == false)
            {
                drive = drive + @":\";
                if (Directory.Exists(drive))
                {
                    Address = drive;
                    Result = drive;
                }
                else
                {
                    drive = drive.Remove(1);
                    Error.DriveNotFound(drive.Trim());
                }
            }
            else
            {
                Error.DriveNotFound(drive.Trim());
            }
        }


        public static void math(string number)
        {
            History.Add("math");
            try
            {
                DataTable table = new DataTable();
                double result = Convert.ToDouble(table.Compute(number, string.Empty));
                Console.WriteLine(result);
                Result = result.ToString();
            }
            catch (Exception)
            {
                Error.EnterNumber();
            }
        }
        public static void math_avg(string input)
        {
            History.Add("math");
            try
            {
                string[] arg = input.Trim().Split(' ');
                double num = 0;
                for (int i = 0; i < arg.Length; i++)
                {
                    num += Convert.ToDouble(arg[i]);
                }
                num = num / arg.Length;
                Console.WriteLine(num);
                Result = num.ToString();
            }
            catch(FormatException)
            {
                Error.EnterNumber();
            }
        }
        public static void math_bmi(string input)
        {
            History.Add("math");
            try
            {
                string[] arg = input.Trim().Split(' ');
                if (arg.Length == 2)
                {
                    double height = Convert.ToDouble(arg[0].Trim()) / 100;
                    double weight = Convert.ToDouble(arg[1].Trim());
                    double bmi = weight / (height * height);
                    Console.WriteLine(bmi);
                    Result = bmi.ToString();
                    if (bmi < 18.5) { Console.WriteLine("Low Weight"); }                       
                    if (bmi > 18.5 && bmi < 24.9) { Console.WriteLine("Normal Weight"); }                           
                    if (bmi > 25 && bmi < 29.9) { Console.WriteLine("High Weight"); }
                    if (bmi > 30 && bmi < 34.9) { Console.WriteLine("Fat"); }
                    if (bmi > 35) { Console.WriteLine("Very Fat"); }                      
                }
                else
                {
                    Error.BadUsage("math");
                }
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
        }
        public static void math_parity(string num)
        {
            History.Add("math");
            try
            {
                double number = Convert.ToDouble(num.Trim());
                if (number % 2 == 1)
                {
                    Console.WriteLine("Number Is Odd.");
                    Result = "odd";
                }
                else
                {
                    Console.WriteLine("Number Is Even.");
                    Result = "even";
                }
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
        }
        public static void math_round(string num)
        {
            History.Add("math");
            try
            {
                double number = Convert.ToDouble(num.Trim());
                double round = Math.Round(number);
                Console.WriteLine(round);
                Result = round.ToString();
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
        }
        public static void math_sqrt(string num)
        {
            History.Add("math");
            try
            {
                double number = Convert.ToDouble(num.Trim());
                double sqrt = Math.Sqrt(number);
                Console.WriteLine(sqrt);
                Result = sqrt.ToString();
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
        }
        public static void math_abs(string num)
        {
            History.Add("math");
            try
            {
                double number = Convert.ToDouble(num.Trim());
                double abs = Math.Abs(number);
                Console.WriteLine(abs);
                Result = abs.ToString();
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
        }
        public static void math_comp(string input)
        {
            History.Add("math");
            try
            {
                string text = "";
                string[] str_num = input.Trim().Split(' ');
                double[] num = Array.ConvertAll(str_num, double.Parse);
                Array.Sort(num);
                foreach (var item in num)
                {
                    text += item+" ";
                }
                Console.WriteLine(text);
                Result = text;
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
        }
        public static void ip()
        {
            History.Add("ip");
            string text = "";
            var hostname = Dns.GetHostName();
            var ip = Dns.GetHostEntry(hostname);
            Console.WriteLine(hostname);
            text += hostname + Environment.NewLine;
            foreach (var address in ip.AddressList)
            {
                Console.WriteLine(address.ToString());
                text += address.ToString() + Environment.NewLine;
            }
            Result = text;
        }
        public static void count(string input)
        {
            History.Add("count");
            StringBuilder sb = new StringBuilder();
            input = input.Trim();
            string[] arg = input.Split(' ');
            if (arg.Length == 2)
            {
                try
                {
                    int num1 = Convert.ToInt32(arg[0]);
                    int num2 = Convert.ToInt32(arg[1]);                   
                    if (num1 > num2)
                    {
                        for (int i = num1; i >= num2; i--)
                        {
                            sb.Append(i + Environment.NewLine);
                        }
                    }
                    if (num1 < num2)
                    {
                        for (int i = num1; i <= num2; i++)
                        {
                            sb.Append(i + Environment.NewLine);
                        }
                    }
                    if (num1 == num2)
                    {
                        sb.Append(num1 + Environment.NewLine);
                    }
                    Console.WriteLine(sb);
                    Result = sb.ToString();
                }
                catch (FormatException)
                {
                    Error.EnterNumber();
                }
                catch(OverflowException)
                {
                    Error.NumberNotLimited();
                }
                catch(OutOfMemoryException)
                {
                    Error.NotEnoughMemory();
                }
            }
            else
            {
                if (arg.Length == 3)
                {
                    try
                    {
                        int jump = Convert.ToInt32(arg[0]);
                        int num1 = Convert.ToInt32(arg[1]);
                        int num2 = Convert.ToInt32(arg[2]);
                        if (jump <= 0)
                        {
                            Error.NumberNotLimited();
                        }
                        else
                        {
                            if (num1 > num2)
                            {
                                for (int i = num1; i >= num2; i = i - jump)
                                {
                                    sb.Append(i + Environment.NewLine);
                                }
                            }
                            if (num1 < num2)
                            {
                                for (int i = num1; i <= num2; i = i + jump)
                                {
                                    sb.Append(i + Environment.NewLine);
                                }
                            }
                            if (num1 == num2)
                            {
                                sb.Append(num1 + Environment.NewLine);
                            }
                            Console.WriteLine(sb);
                            Result = sb.ToString();
                        }
                    }
                    catch (FormatException)
                    {
                        Error.EnterNumber();
                    }
                    catch(OverflowException)
                    {
                        Error.NumberNotLimited();
                    }
                    catch (OutOfMemoryException)
                    {
                        Error.NotEnoughMemory();
                    }
                }
                else
                {
                    Error.BadUsage("count");
                }
            }          
        }
        public static void rename(string input)
        {
            History.Add("rename");
            input = input.Trim();
            string[] arg = input.Split(' ');
            if (arg.Length == 2)
            {
                string oldname = arg[0];
                string newname = arg[1];
                if (File.Exists(Address + oldname))
                {
                    if (File.Exists(Address + newname))
                    {
                        Error.FileWithSameName();
                    }
                    else
                    {
                        if (Directory.Exists(Address + newname + @"\"))
                        {
                            Error.FolderWithSameName();
                        }
                        else
                        {
                            if (Security.CS_is_special_resources(Address + oldname.Trim()) == true)
                            {
                                newname = Address + newname.Trim();
                                oldname = Address + oldname.Trim();
                                File.Move(oldname, newname);
                                Result = arg[0] + " " + arg[1];
                            }
                            else
                            {
                                Error.CantRenameThisFile();
                            }
                        }
                    }
                }
                else
                {
                    Error.FileNotFound(oldname.Trim());
                }
            }
            else
            {
                Error.BadUsage("rename");
            }
        }
        public static void renamedir(string input)
        {
            History.Add("renamedir");
            input = input.Trim();
            string[] arg = input.Split(' ');
            if (arg.Length == 2)
            {
                string oldname = arg[0];
                string newname = arg[1];
                if (Directory.Exists(Address + oldname + @"\"))
                {
                    if (Directory.Exists(Address + newname + @"\"))
                    {
                        Error.FolderWithSameName();
                    }
                    else
                    {
                        if (File.Exists(Address + newname))
                        {
                            Error.FileWithSameName();
                        }
                        else
                        {
                            if (Security.CS_is_special_resources(Address + oldname.Trim() + @"\") == true)
                            {
                                try
                                {
                                    newname = Address + newname.Trim() + @"\";
                                    oldname = Address + oldname.Trim() + @"\";
                                    Directory.Move(oldname, newname);
                                    Result = arg[0] + " " + arg[1];
                                }
                                catch(Exception)
                                {
                                    Error.SomethingWrong("renamedir");
                                }
                            }
                            else
                            {
                                Error.CantRenameThisDirectory();
                            }
                        }
                    }
                }
                else
                {
                    Error.DirectoryNotFound(oldname.Trim());
                }
            }
            else
            {
                Error.BadUsage("renamedir");
            }
        }

        public static void makedir(string input)
        {
            History.Add("makedir");
            string[] arg = input.Trim().Split(' ');
            for (int i = 0; i < arg.Length; i++)
            {
                if (arg[i].Trim() != "")
                {
                    if (Directory.Exists(Address + arg[i].Trim() + @"\"))
                    {
                        Error.FolderWithSameName();
                    }
                    else
                    {
                        try
                        {
                            Directory.CreateDirectory(Address + arg[i].Trim() + @"\");
                            Result = input.Trim();
                        }
                        catch (Exception)
                        {
                            Error.CantCreateFolder();
                        }
                    }
                }
            }
        }
        public static void ishere(string input)
        {
            History.Add("ishere");
            string[] arg = input.Trim().Split(' ');
            for (int i = 0; i < arg.Length; i++)
            {
                if (File.Exists(Address + arg[i].ToLower()))
                {
                    Console.WriteLine("{0} Is Here.", arg[i]);
                    Result = true.ToString();
                }
                else
                {
                    if (arg[i].Trim() != "")
                    {
                        if (Directory.Exists(Address + arg[i].ToLower() + @"\"))
                        {
                            Console.WriteLine("{0} Is Here.", arg[i]);
                            Result = true.ToString();
                        }
                        else
                        {
                            Console.WriteLine("{0} Not Found.", arg[i]);
                            Result = false.ToString();
                        }
                    }
                }
            }            
        }
        public static void tag(string text)
        {
            History.Add("tag");
            text = text.Trim();
            try
            {
                Registry_Add("tag", text);
                Registry_Load();
                Result = text;
            }
            catch (Exception)
            {
                Error.SomethingWrong("tag");
            }
        }
        public static void tag_default()
        {
            History.Add("tag");
            reg_def_tag();
            Registry_Load();
        }
        public static void read(string filename , string start_end)
        {
            History.Add("read");
            filename = filename.Trim();
            if (File.Exists(Address + filename.ToLower()))
            {
                if (filename.EndsWith(".brk"))
                {
                    try
                    {
                        if (start_end == "start")
                        {
                            List<string> break_text = new List<string>();
                            break_text.AddRange(File.ReadAllLines(Address + filename.ToLower()));
                            int length = Convert.ToInt32(break_text.Count / 2);
                            color_theme_syntax_for_break(length, break_text.ToArray() , "read");
                        }
                        else if (start_end == "end")
                        {
                            List<string> break_text = new List<string>();
                            break_text.AddRange(File.ReadAllLines(Address + filename.ToLower()));
                            int length = Convert.ToInt32(break_text.Count / 2);
                            if (length < 1) { length = 0; }
                            color_theme_syntax_for_break(length, break_text.ToArray(), "read");
                        }
                        else
                        {
                            List<string> break_text = new List<string>();
                            break_text.AddRange(File.ReadAllLines(Address + filename.ToLower()));
                            int length = break_text.Count;
                            color_theme_syntax_for_break(length, break_text.ToArray(), "read");
                        }
                    }
                    catch (IndexOutOfRangeException) { }
                    catch (OverflowException) { Error.FileIsSoBig(); }
                }
                else
                {
                    try
                    {
                        if (start_end == "start")
                        {
                            List<string> text = new List<string>();
                            text.AddRange(File.ReadAllLines(Address + filename.ToLower()));
                            int text_length = Convert.ToInt32(text.Count / 2);
                            string for_result = "";
                            for (int i = 0; i < text_length; i++)
                            {
                                Console.WriteLine(text[i]);
                                for_result += text[i] + Environment.NewLine;
                            }
                            Result = for_result;
                        }
                        else if (start_end == "end")
                        {
                            List<string> text = new List<string>();
                            text.AddRange(File.ReadAllLines(Address + filename.ToLower()));
                            int text_length = Convert.ToInt32(text.Count / 2);
                            string for_result = "";
                            if (text_length < 1) { text_length = 0; }
                            for (int i = text_length; i < text.Count; i++)
                            {
                                Console.WriteLine(text[i]);
                                for_result += text[i] + Environment.NewLine;
                            }
                            Result = for_result;
                        }
                        else
                        {
                            string text = File.ReadAllText(Address + filename.ToLower());
                            Console.WriteLine(text);
                            Result = text;
                        }
                    }
                    catch (IndexOutOfRangeException) { }
                    catch (OverflowException) { Error.FileIsSoBig(); }
                }
            }
            else
            {
                Error.FileNotFound(filename);
            }
        }      
        public static void read_line(string filename)
        {
            History.Add("read");
            try
            {
                if (File.Exists(Address + filename.ToLower()))
                {
                    int counter = 0;
                    List<string> text = new List<string>();
                    text.AddRange(File.ReadAllLines(Address + filename));
                    for (int i = 0; i < text.Count; i++) { counter++; }
                    Console.WriteLine(filename.Trim() + " Have " + counter + " Line.");
                    Result = counter.ToString();
                }
                else
                {
                    Error.FileNotFound(filename.Trim());
                }
            }
            catch (IndexOutOfRangeException) { }
            catch (OverflowException) { Error.FileIsSoBig(); }
        }
        
        public static void beep()
        {
            History.Add("beep");
            string input = "";
            string keys = "";
            Console.WriteLine("Press Any Key To Beep, Type '!' For Exit.");
            Console.Write("> ");
            while (input.Trim().ToLower() != "!")
            {
                input = Convert.ToString(Console.ReadKey().KeyChar);
                keys += input;
                #region keys
                switch (input)
                {
                    case "1":
                        Console.Beep(100, 50);
                        break;
                    case "2":
                    case "@":
                        Console.Beep(200, 50);
                        break;
                    case "3":
                    case "#":
                        Console.Beep(300, 50);
                        break;
                    case "4":
                    case "$":
                        Console.Beep(400, 50);
                        break;
                    case "5":
                    case "%":
                        Console.Beep(500, 50);
                        break;
                    case "6":
                    case "^":
                        Console.Beep(600, 50);
                        break;
                    case "7":
                    case "&":
                        Console.Beep(700, 50);
                        break;
                    case "8":
                    case "*":
                        Console.Beep(800, 50);
                        break;
                    case "9":
                    case "(":
                        Console.Beep(900, 50);
                        break;
                    case "0":
                    case ")":
                        Console.Beep(1000, 50);
                        break;
                    case "q":
                        Console.Beep(1100, 50);
                        break;
                    case "w":
                        Console.Beep(1200, 50);
                        break;
                    case "e":
                        Console.Beep(1300, 50);
                        break;
                    case "r":
                        Console.Beep(1400, 50);
                        break;
                    case "t":
                        Console.Beep(1500, 50);
                        break;
                    case "y":
                        Console.Beep(1600, 50);
                        break;
                    case "u":
                        Console.Beep(1700, 50);
                        break;
                    case "i":
                        Console.Beep(1800, 50);
                        break;
                    case "o":
                        Console.Beep(1900, 50);
                        break;
                    case "p":
                        Console.Beep(2000, 50);
                        break;
                    case "a":
                        Console.Beep(2100, 50);
                        break;
                    case "s":
                        Console.Beep(2200, 50);
                        break;
                    case "d":
                        Console.Beep(2300, 50);
                        break;
                    case "f":
                        Console.Beep(2400, 50);
                        break;
                    case "g":
                        Console.Beep(2500, 50);
                        break;
                    case "h":
                        Console.Beep(2600, 50);
                        break;
                    case "j":
                        Console.Beep(2700, 50);
                        break;
                    case "k":
                        Console.Beep(2800, 50);
                        break;
                    case "l":
                        Console.Beep(2900, 50);
                        break;
                    case "z":
                        Console.Beep(3000, 50);
                        break;
                    case "x":
                        Console.Beep(3100, 50);
                        break;
                    case "c":
                        Console.Beep(3200, 50);
                        break;
                    case "v":
                        Console.Beep(3300, 50);
                        break;
                    case "b":
                        Console.Beep(3400, 50);
                        break;
                    case "n":
                        Console.Beep(3500, 50);
                        break;
                    case "m":
                        Console.Beep(3600, 50);
                        break;
                    case ",":
                    case "<":
                        Console.Beep(3700, 50);
                        break;
                    case ".":
                    case ">":
                        Console.Beep(3800, 50);
                        break;
                    case "?":
                    case "/":
                        Console.Beep(3900, 50);
                        break;
                    case ":":
                    case ";":
                        Console.Beep(4000, 50);
                        break;
                    case "'":
                        Console.Beep(4100, 50);
                        break;
                    case "{":
                    case "[":
                        Console.Beep(4200, 50);
                        break;
                    case "}":
                    case "]":
                        Console.Beep(4300, 50);
                        break;
                    case "-":
                    case "_":
                        Console.Beep(4400, 50);
                        break;
                    case "=":
                    case "+":
                        Console.Beep(4500, 50);
                        break;
                    case "`":
                    case "~":
                        Console.Beep(4600, 50);
                        break;
                }
                #endregion
            }
            Result = keys;
            Console.WriteLine();
        }
        public static void beep(string num)
        {
            History.Add("beep");
            try {
                int number = Convert.ToInt32(num);
                Console.Beep(number, 50);
                Result = number.ToString();
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch (Exception)
            {
                Error.NumberNotLimited();
            }    
        }
        public static void random(string input)
        {
            History.Add("random");
            string[] arg = input.Trim().Split(' ');
            Random rnd = new Random();
            int number = rnd.Next(0, arg.Length);
            Console.WriteLine(arg[number]);
            Result = arg[number];
        }

        public static void random_text(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            try
            {
                string text = "";
                uint range = Convert.ToUInt32(input);
                Random rnd = new Random();
                for (int i = 0; i < range; i++)
                {
                    sbyte number = Convert.ToSByte(rnd.Next(52));
                    switch (number)
                    {
                        #region text
                        case 0:
                            text += "A";
                            break;
                        case 1:
                            text += "Q";
                            break;
                        case 2:
                            text += "W";
                            break;
                        case 3:
                            text += "E";
                            break;
                        case 4:
                            text += "R";
                            break;
                        case 5:
                            text += "T";
                            break;
                        case 6:
                            text += "Y";
                            break;
                        case 7:
                            text += "U";
                            break;
                        case 8:
                            text += "I";
                            break;
                        case 9:
                            text += "O";
                            break;
                        case 10:
                            text += "P";
                            break;
                        case 11:
                            text += "S";
                            break;
                        case 12:
                            text += "D";
                            break;
                        case 13:
                            text += "F";
                            break;
                        case 14:
                            text += "G";
                            break;
                        case 15:
                            text += "H";
                            break;
                        case 16:
                            text += "J";
                            break;
                        case 17:
                            text += "K";
                            break;
                        case 18:
                            text += "L";
                            break;
                        case 19:
                            text += "Z";
                            break;
                        case 20:
                            text += "X";
                            break;
                        case 21:
                            text += "C";
                            break;
                        case 22:
                            text += "V";
                            break;
                        case 23:
                            text += "B";
                            break;
                        case 24:
                            text += "N";
                            break;
                        case 25:
                            text += "M";
                            break;
                        case 26:
                            text += "a";
                            break;
                        case 27:
                            text += "q";
                            break;
                        case 28:
                            text += "w";
                            break;
                        case 29:
                            text += "e";
                            break;
                        case 30:
                            text += "r";
                            break;
                        case 31:
                            text += "t";
                            break;
                        case 32:
                            text += "y";
                            break;
                        case 33:
                            text += "u";
                            break;
                        case 34:
                            text += "i";
                            break;
                        case 35:
                            text += "o";
                            break;
                        case 36:
                            text += "p";
                            break;
                        case 37:
                            text += "s";
                            break;
                        case 38:
                            text += "d";
                            break;
                        case 39:
                            text += "f";
                            break;
                        case 40:
                            text += "g";
                            break;
                        case 41:
                            text += "h";
                            break;
                        case 42:
                            text += "j";
                            break;
                        case 43:
                            text += "k";
                            break;
                        case 44:
                            text += "l";
                            break;
                        case 45:
                            text += "z";
                            break;
                        case 46:
                            text += "x";
                            break;
                        case 47:
                            text += "c";
                            break;
                        case 48:
                            text += "v";
                            break;
                        case 49:
                            text += "b";
                            break;
                        case 50:
                            text += "n";
                            break;
                        case 51:
                            text += "m";
                            break;
                            #endregion
                    }
                }
                Console.WriteLine(text);
                Result = text;
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch(OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
        public static void random_number(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            string[] arg = input.Split(' ');
            if (arg.Length == 1)
            {
                try
                {
                    string text = "";
                    uint range = Convert.ToUInt32(input);
                    Random rnd = new Random();
                    for (int i = 0; i < range; i++)
                    {
                        sbyte number = Convert.ToSByte(rnd.Next(10));
                        switch (number)
                        {
                            #region number
                            case 0:
                                text += "1";
                                break;
                            case 1:
                                text += "2";
                                break;
                            case 2:
                                text += "3";
                                break;
                            case 3:
                                text += "4";
                                break;
                            case 4:
                                text += "5";
                                break;
                            case 5:
                                text += "6";
                                break;
                            case 6:
                                text += "7";
                                break;
                            case 7:
                                text += "8";
                                break;
                            case 8:
                                text += "9";
                                break;
                            case 9:
                                text += "0";
                                break;
                                #endregion
                        }
                    }
                    Console.WriteLine(text);
                    Result = text;
                }
                catch (FormatException)
                {
                    Error.EnterNumber();
                }
                catch (OverflowException)
                {
                    Error.NumberNotLimited();
                }
            }
            if (arg.Length == 2)
            {
                try
                {
                    int range1 = Convert.ToInt32(arg[0]);
                    int range2 = Convert.ToInt32(arg[1]);
                    int n;
                    Random rnd = new Random();
                    if (range1 < range2)
                    {
                        n = rnd.Next(range1, range2+1);
                    }
                    else
                    {
                        n = rnd.Next(range2, range1+1);
                    }
                    Console.WriteLine(n);
                    Result = n.ToString();
                }
                catch (FormatException)
                {
                    Error.EnterNumber();
                }
                catch (OverflowException)
                {
                    Error.NumberNotLimited();
                }

            }
            if (arg.Length != 2 && arg.Length != 1)
            {
                Error.BadUsage("random");
            }
        }
        public static void random_symbol(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            try
            {
                string text = "";
                uint range = Convert.ToUInt32(input);
                Random rnd = new Random();
                for (int i = 0; i < range; i++)
                {
                    sbyte number = Convert.ToSByte(rnd.Next(29));
                    switch (number)
                    {
                        #region symbol
                        case 0:
                            text += "!";
                            break;
                        case 1:
                            text += "@";
                            break;
                        case 2:
                            text += "#";
                            break;
                        case 3:
                            text += "$";
                            break;
                        case 4:
                            text += "%";
                            break;
                        case 5:
                            text += "^";
                            break;
                        case 6:
                            text += "&";
                            break;
                        case 7:
                            text += "*";
                            break;
                        case 8:
                            text += "(";
                            break;
                        case 9:
                            text += ")";
                            break;
                        case 10:
                            text += "-";
                            break;
                        case 11:
                            text += "_";
                            break;
                        case 12:
                            text += "=";
                            break;
                        case 13:
                            text += "+";
                            break;
                        case 14:
                            text += "`";
                            break;
                        case 15:
                            text += "~";
                            break;
                        case 16:
                            text += "{";
                            break;
                        case 17:
                            text += "}";
                            break;
                        case 18:
                            text += "[";
                            break;
                        case 19:
                            text += "]";
                            break;
                        case 20:
                            text += @"\";
                            break;
                        case 21:
                            text += "|";
                            break;
                        case 22:
                            text += "<";
                            break;
                        case 23:
                            text += ">";
                            break;
                        case 24:
                            text += ",";
                            break;
                        case 25:
                            text += ".";
                            break;
                        case 26:
                            text += "/";
                            break;
                        case 27:
                            text += "?";
                            break;
                        case 28:
                            text += "'";
                            break;
                            #endregion
                    }
                }
                Console.WriteLine(text);
                Result = text;
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
        public static void random_text_number(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            try
            {
                string text = "";
                uint range = Convert.ToUInt32(input);
                Random rnd = new Random();
                for (int i = 0; i < range; i++)
                {
                    sbyte number = Convert.ToSByte(rnd.Next(62));
                    switch (number)
                    {
                        #region text number
                        case 0:
                            text += "A";
                            break;
                        case 1:
                            text += "Q";
                            break;
                        case 2:
                            text += "W";
                            break;
                        case 3:
                            text += "E";
                            break;
                        case 4:
                            text += "R";
                            break;
                        case 5:
                            text += "T";
                            break;
                        case 6:
                            text += "Y";
                            break;
                        case 7:
                            text += "U";
                            break;
                        case 8:
                            text += "I";
                            break;
                        case 9:
                            text += "O";
                            break;
                        case 10:
                            text += "P";
                            break;
                        case 11:
                            text += "S";
                            break;
                        case 12:
                            text += "D";
                            break;
                        case 13:
                            text += "F";
                            break;
                        case 14:
                            text += "G";
                            break;
                        case 15:
                            text += "H";
                            break;
                        case 16:
                            text += "J";
                            break;
                        case 17:
                            text += "K";
                            break;
                        case 18:
                            text += "L";
                            break;
                        case 19:
                            text += "Z";
                            break;
                        case 20:
                            text += "X";
                            break;
                        case 21:
                            text += "C";
                            break;
                        case 22:
                            text += "V";
                            break;
                        case 23:
                            text += "B";
                            break;
                        case 24:
                            text += "N";
                            break;
                        case 25:
                            text += "M";
                            break;
                        case 26:
                            text += "a";
                            break;
                        case 27:
                            text += "q";
                            break;
                        case 28:
                            text += "w";
                            break;
                        case 29:
                            text += "e";
                            break;
                        case 30:
                            text += "r";
                            break;
                        case 31:
                            text += "t";
                            break;
                        case 32:
                            text += "y";
                            break;
                        case 33:
                            text += "u";
                            break;
                        case 34:
                            text += "i";
                            break;
                        case 35:
                            text += "o";
                            break;
                        case 36:
                            text += "p";
                            break;
                        case 37:
                            text += "s";
                            break;
                        case 38:
                            text += "d";
                            break;
                        case 39:
                            text += "f";
                            break;
                        case 40:
                            text += "g";
                            break;
                        case 41:
                            text += "h";
                            break;
                        case 42:
                            text += "j";
                            break;
                        case 43:
                            text += "k";
                            break;
                        case 44:
                            text += "l";
                            break;
                        case 45:
                            text += "z";
                            break;
                        case 46:
                            text += "x";
                            break;
                        case 47:
                            text += "c";
                            break;
                        case 48:
                            text += "v";
                            break;
                        case 49:
                            text += "b";
                            break;
                        case 50:
                            text += "n";
                            break;
                        case 51:
                            text += "m";
                            break;
                        case 52:
                            text += "1";
                            break;
                        case 53:
                            text += "2";
                            break;
                        case 54:
                            text += "3";
                            break;
                        case 55:
                            text += "4";
                            break;
                        case 56:
                            text += "5";
                            break;
                        case 57:
                            text += "6";
                            break;
                        case 58:
                            text += "7";
                            break;
                        case 59:
                            text += "8";
                            break;
                        case 60:
                            text += "9";
                            break;
                        case 61:
                            text += "0";
                            break;
                            #endregion
                    }
                }
                Console.WriteLine(text);
                Result = text;
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
        public static void random_number_symbol(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            try
            {
                string text = "";
                uint range = Convert.ToUInt32(input);
                Random rnd = new Random();
                for (int i = 0; i < range; i++)
                {
                    sbyte number = Convert.ToSByte(rnd.Next(39));
                    switch (number)
                    {
                        #region number symbol
                        case 0:
                            text += "!";
                            break;
                        case 1:
                            text += "@";
                            break;
                        case 2:
                            text += "#";
                            break;
                        case 3:
                            text += "$";
                            break;
                        case 4:
                            text += "%";
                            break;
                        case 5:
                            text += "^";
                            break;
                        case 6:
                            text += "&";
                            break;
                        case 7:
                            text += "*";
                            break;
                        case 8:
                            text += "(";
                            break;
                        case 9:
                            text += ")";
                            break;
                        case 10:
                            text += "-";
                            break;
                        case 11:
                            text += "_";
                            break;
                        case 12:
                            text += "=";
                            break;
                        case 13:
                            text += "+";
                            break;
                        case 14:
                            text += "`";
                            break;
                        case 15:
                            text += "~";
                            break;
                        case 16:
                            text += "{";
                            break;
                        case 17:
                            text += "}";
                            break;
                        case 18:
                            text += "[";
                            break;
                        case 19:
                            text += "]";
                            break;
                        case 20:
                            text += @"\";
                            break;
                        case 21:
                            text += "|";
                            break;
                        case 22:
                            text += "<";
                            break;
                        case 23:
                            text += ">";
                            break;
                        case 24:
                            text += ",";
                            break;
                        case 25:
                            text += ".";
                            break;
                        case 26:
                            text += "/";
                            break;
                        case 27:
                            text += "?";
                            break;
                        case 28:
                            text += "'";
                            break;
                        case 29:
                            text += "1";
                            break;
                        case 30:
                            text += "2";
                            break;
                        case 31:
                            text += "3";
                            break;
                        case 32:
                            text += "4";
                            break;
                        case 33:
                            text += "5";
                            break;
                        case 34:
                            text += "6";
                            break;
                        case 35:
                            text += "7";
                            break;
                        case 36:
                            text += "8";
                            break;
                        case 37:
                            text += "9";
                            break;
                        case 38:
                            text += "0";
                            break;
                            #endregion
                    }
                }
                Console.WriteLine(text);
                Result = text;
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
        public static void random_text_symbol(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            try
            {
                string text = "";
                uint range = Convert.ToUInt32(input);
                Random rnd = new Random();
                for (int i = 0; i < range; i++)
                {
                    sbyte number = Convert.ToSByte(rnd.Next(81));
                    switch (number)
                    {
                        #region text symbol
                        case 0:
                            text += "A";
                            break;
                        case 1:
                            text += "Q";
                            break;
                        case 2:
                            text += "W";
                            break;
                        case 3:
                            text += "E";
                            break;
                        case 4:
                            text += "R";
                            break;
                        case 5:
                            text += "T";
                            break;
                        case 6:
                            text += "Y";
                            break;
                        case 7:
                            text += "U";
                            break;
                        case 8:
                            text += "I";
                            break;
                        case 9:
                            text += "O";
                            break;
                        case 10:
                            text += "P";
                            break;
                        case 11:
                            text += "S";
                            break;
                        case 12:
                            text += "D";
                            break;
                        case 13:
                            text += "F";
                            break;
                        case 14:
                            text += "G";
                            break;
                        case 15:
                            text += "H";
                            break;
                        case 16:
                            text += "J";
                            break;
                        case 17:
                            text += "K";
                            break;
                        case 18:
                            text += "L";
                            break;
                        case 19:
                            text += "Z";
                            break;
                        case 20:
                            text += "X";
                            break;
                        case 21:
                            text += "C";
                            break;
                        case 22:
                            text += "V";
                            break;
                        case 23:
                            text += "B";
                            break;
                        case 24:
                            text += "N";
                            break;
                        case 25:
                            text += "M";
                            break;
                        case 26:
                            text += "a";
                            break;
                        case 27:
                            text += "q";
                            break;
                        case 28:
                            text += "w";
                            break;
                        case 29:
                            text += "e";
                            break;
                        case 30:
                            text += "r";
                            break;
                        case 31:
                            text += "t";
                            break;
                        case 32:
                            text += "y";
                            break;
                        case 33:
                            text += "u";
                            break;
                        case 34:
                            text += "i";
                            break;
                        case 35:
                            text += "o";
                            break;
                        case 36:
                            text += "p";
                            break;
                        case 37:
                            text += "s";
                            break;
                        case 38:
                            text += "d";
                            break;
                        case 39:
                            text += "f";
                            break;
                        case 40:
                            text += "g";
                            break;
                        case 41:
                            text += "h";
                            break;
                        case 42:
                            text += "j";
                            break;
                        case 43:
                            text += "k";
                            break;
                        case 44:
                            text += "l";
                            break;
                        case 45:
                            text += "z";
                            break;
                        case 46:
                            text += "x";
                            break;
                        case 47:
                            text += "c";
                            break;
                        case 48:
                            text += "v";
                            break;
                        case 49:
                            text += "b";
                            break;
                        case 50:
                            text += "n";
                            break;
                        case 51:
                            text += "m";
                            break;
                        case 52:
                            text += "!";
                            break;
                        case 53:
                            text += "@";
                            break;
                        case 54:
                            text += "#";
                            break;
                        case 55:
                            text += "$";
                            break;
                        case 56:
                            text += "%";
                            break;
                        case 57:
                            text += "^";
                            break;
                        case 58:
                            text += "&";
                            break;
                        case 59:
                            text += "*";
                            break;
                        case 60:
                            text += "(";
                            break;
                        case 61:
                            text += ")";
                            break;
                        case 62:
                            text += "-";
                            break;
                        case 63:
                            text += "_";
                            break;
                        case 64:
                            text += "=";
                            break;
                        case 65:
                            text += "+";
                            break;
                        case 66:
                            text += "`";
                            break;
                        case 67:
                            text += "~";
                            break;
                        case 68:
                            text += "{";
                            break;
                        case 69:
                            text += "}";
                            break;
                        case 70:
                            text += "[";
                            break;
                        case 71:
                            text += "]";
                            break;
                        case 72:
                            text += @"\";
                            break;
                        case 73:
                            text += "|";
                            break;
                        case 74:
                            text += "<";
                            break;
                        case 75:
                            text += ">";
                            break;
                        case 76:
                            text += ",";
                            break;
                        case 77:
                            text += ".";
                            break;
                        case 78:
                            text += "/";
                            break;
                        case 79:
                            text += "?";
                            break;
                        case 80:
                            text += "'";
                            break;
                            #endregion
                    }
                }
                Console.WriteLine(text);
                Result = text;
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
        public static void random_text_number_symbol(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            try
            {
                string text = "";
                uint range = Convert.ToUInt32(input);
                Random rnd = new Random();
                for (int i = 0; i < range; i++)
                {
                    sbyte number = Convert.ToSByte(rnd.Next(91));
                    switch (number)
                    {
                        #region text number symbol
                        case 0:
                            text += "A";
                            break;
                        case 1:
                            text += "Q";
                            break;
                        case 2:
                            text += "W";
                            break;
                        case 3:
                            text += "E";
                            break;
                        case 4:
                            text += "R";
                            break;
                        case 5:
                            text += "T";
                            break;
                        case 6:
                            text += "Y";
                            break;
                        case 7:
                            text += "U";
                            break;
                        case 8:
                            text += "I";
                            break;
                        case 9:
                            text += "O";
                            break;
                        case 10:
                            text += "P";
                            break;
                        case 11:
                            text += "S";
                            break;
                        case 12:
                            text += "D";
                            break;
                        case 13:
                            text += "F";
                            break;
                        case 14:
                            text += "G";
                            break;
                        case 15:
                            text += "H";
                            break;
                        case 16:
                            text += "J";
                            break;
                        case 17:
                            text += "K";
                            break;
                        case 18:
                            text += "L";
                            break;
                        case 19:
                            text += "Z";
                            break;
                        case 20:
                            text += "X";
                            break;
                        case 21:
                            text += "C";
                            break;
                        case 22:
                            text += "V";
                            break;
                        case 23:
                            text += "B";
                            break;
                        case 24:
                            text += "N";
                            break;
                        case 25:
                            text += "M";
                            break;
                        case 26:
                            text += "a";
                            break;
                        case 27:
                            text += "q";
                            break;
                        case 28:
                            text += "w";
                            break;
                        case 29:
                            text += "e";
                            break;
                        case 30:
                            text += "r";
                            break;
                        case 31:
                            text += "t";
                            break;
                        case 32:
                            text += "y";
                            break;
                        case 33:
                            text += "u";
                            break;
                        case 34:
                            text += "i";
                            break;
                        case 35:
                            text += "o";
                            break;
                        case 36:
                            text += "p";
                            break;
                        case 37:
                            text += "s";
                            break;
                        case 38:
                            text += "d";
                            break;
                        case 39:
                            text += "f";
                            break;
                        case 40:
                            text += "g";
                            break;
                        case 41:
                            text += "h";
                            break;
                        case 42:
                            text += "j";
                            break;
                        case 43:
                            text += "k";
                            break;
                        case 44:
                            text += "l";
                            break;
                        case 45:
                            text += "z";
                            break;
                        case 46:
                            text += "x";
                            break;
                        case 47:
                            text += "c";
                            break;
                        case 48:
                            text += "v";
                            break;
                        case 49:
                            text += "b";
                            break;
                        case 50:
                            text += "n";
                            break;
                        case 51:
                            text += "m";
                            break;
                        case 52:
                            text += "!";
                            break;
                        case 53:
                            text += "@";
                            break;
                        case 54:
                            text += "#";
                            break;
                        case 55:
                            text += "$";
                            break;
                        case 56:
                            text += "%";
                            break;
                        case 57:
                            text += "^";
                            break;
                        case 58:
                            text += "&";
                            break;
                        case 59:
                            text += "*";
                            break;
                        case 60:
                            text += "(";
                            break;
                        case 61:
                            text += ")";
                            break;
                        case 62:
                            text += "-";
                            break;
                        case 63:
                            text += "_";
                            break;
                        case 64:
                            text += "=";
                            break;
                        case 65:
                            text += "+";
                            break;
                        case 66:
                            text += "`";
                            break;
                        case 67:
                            text += "~";
                            break;
                        case 68:
                            text += "{";
                            break;
                        case 69:
                            text += "}";
                            break;
                        case 70:
                            text += "[";
                            break;
                        case 71:
                            text += "]";
                            break;
                        case 72:
                            text += @"\";
                            break;
                        case 73:
                            text += "|";
                            break;
                        case 74:
                            text += "<";
                            break;
                        case 75:
                            text += ">";
                            break;
                        case 76:
                            text += ",";
                            break;
                        case 77:
                            text += ".";
                            break;
                        case 78:
                            text += "/";
                            break;
                        case 79:
                            text += "?";
                            break;
                        case 80:
                            text += "'";
                            break;
                        case 81:
                            text += "1";
                            break;
                        case 82:
                            text += "2";
                            break;
                        case 83:
                            text += "3";
                            break;
                        case 84:
                            text += "4";
                            break;
                        case 85:
                            text += "5";
                            break;
                        case 86:
                            text += "6";
                            break;
                        case 87:
                            text += "7";
                            break;
                        case 88:
                            text += "8";
                            break;
                        case 89:
                            text += "9";
                            break;
                        case 90:
                            text += "0";
                            break;
                            #endregion
                    }
                }
                Console.WriteLine(text);
                Result = text;
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }

        public static void space(string number)
        {
            History.Add("space");
            number = number.Trim();
            try {
                uint range = Convert.ToUInt32(number);
                for (int i = 1; i <= range; i++)
                {
                    Console.WriteLine();
                }
                Result = range.ToString();
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
        public static void spell(string text)
        {
            History.Add("spell");
            string arg = "";
            text = text.Trim();
            char[] word = text.ToCharArray();
            foreach (var item in word)
            {
                Console.WriteLine(item);
                arg += item + Environment.NewLine;
            }
            Console.WriteLine();
            Console.WriteLine("This Text Has {0} Character.", text.Length);
            Result = arg;
        }
        public static void reverse(string text)
        {
            History.Add("reverse");
            text = text.Trim();
            char[] word = text.ToCharArray();
            int character = text.Length;
            string text_reverse = "";
            for (int i = character; i > 0; i--)
            {
                text_reverse += word[i - 1];
            }
            Console.WriteLine(text_reverse);
            Result = text_reverse;
        }

        public static void timer(string time)
        {
            History.Add("timer");
            time = time.Trim();
            try {
                uint second = Convert.ToUInt32(time);
                for (int i = 1; i <= second; i++)
                {
                    string timer = DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
                    Console.WriteLine(timer);
                    Thread.Sleep(1000);
                }
                Console.WriteLine("Done.");
                Result = second.ToString();
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
        public static void move(string file)
        {
            History.Add("move");
            file = file.Trim();
            if (File.Exists(Address + file))
            {
                if (Security.CS_is_special_resources(Address + file) == true)
                {
                    Paste = Address + file;
                    Paste_OG_FileName = file;
                    Result = Paste;
                }
                else
                {
                    Error.CantMoveThisFile();
                }
            }
            else
            {
                if (Directory.Exists(Address + file + @"\"))
                {
                    if (Security.CS_is_special_resources(Address + file + @"\") == true)
                    {
                        Paste = Address + file + @"\";
                        Paste_OG_FileName = file + @"\";
                        Result = Paste;
                    }
                    else
                    {
                        Error.CantMoveThisDirectory();
                    }
                }
                else
                {
                    Error.FileNotFound(file);
                }
            }
        }
        public static void paste()
        {
            History.Add("paste");
            if (Paste_OG_FileName == "" && Paste == "not") { }
            else
            {
                if (File.Exists(Paste))
                {
                    if (File.Exists(Address + Paste_OG_FileName))
                    {
                        Error.FileWithSameName();
                    }
                    else
                    {
                        File.Move(Paste, Address + Paste_OG_FileName);
                        Paste = "not";
                        Result = Paste_OG_FileName;
                        Paste_OG_FileName = "";
                    }
                }
                else
                {
                    if (Directory.Exists(Paste))
                    {
                        if (Directory.Exists(Address + Paste_OG_FileName))
                        {
                            Error.FolderWithSameName();
                        }
                        else
                        {
                            Directory.Move(Paste, Address + Paste_OG_FileName);
                            Paste = "not";
                            Result = Paste_OG_FileName;
                            Paste_OG_FileName = "";
                        }
                    }
                    else
                    {
                        Error.FileNotFound(Paste_OG_FileName);
                        Paste = "not";
                        Paste_OG_FileName = "";
                    }
                }
            }
        }
        public static void uname()
        {
            History.Add("uname");
            Console.WriteLine(Environment.OSVersion.Platform);
            Result = Environment.OSVersion.Platform.ToString();
        }
        public static void whoami()
        {
            History.Add("whoami");
            Console.WriteLine(Environment.UserName);
            Result = Environment.UserName;
        }
        public static void sleep(string time)
        {
            History.Add("sleep");
            time = time.Trim();
            try
            {
                double second = Convert.ToDouble(time);
                if (second > 0)
                {
                    Thread.Sleep(Convert.ToInt32(second) * 1000);
                    Result = time;
                }
                else
                {
                    Error.NumberNotLimited();
                }
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
        public static void run(string appname)
        {
            History.Add("run");
            appname = appname.Trim();
            if (appname.Trim() == "new")
            {
                Process.Start("cludecoreos.exe");
            }
            else
            {
                try
                {
                    Process.Start(appname);
                    Result = appname;
                }
                catch (Exception)
                {
                    Error.CantFindApp(appname);
                }
            }
        }
        public static void web(string link)
        {
            History.Add("web");
            link = link.Trim();
            Process.Start("chrome.exe", link);
            Result = link;
        }
        public static void notepad(string filename)
        {
            History.Add("notepad");
            try
            {
                filename = filename.Trim();
                Console.WriteLine("Enter '$exit' To End.");
                Console.WriteLine();
                if (File.Exists(Address + filename)) { }
                else { File.WriteAllText(Address + filename, ""); }
                string old_text = File.ReadAllText(Address + filename);
                if (old_text.Trim() == "") { }
                else { Console.WriteLine(old_text); }
                string textforresult = "";
                string text = "";
                uint i = 0;
                while (text.ToLower().Trim() != "$exit")
                {
                    if (i >= 1)
                    {
                        File.AppendAllText(Address + filename, text + Environment.NewLine);
                    }
                    text = Console.ReadLine();
                    i++;
                    if (text.ToLower().Trim() != "$exit")
                    {
                        textforresult += text + Environment.NewLine;
                    }
                }
                Result = textforresult;
            }
            catch(Exception)
            {
                Error.SomethingWrong("notepad");
            }
        }
        
        private static void cal_system(int year, int month, int today)
        {
            try
            {
                Console.WriteLine("{0}/{1}", year, month);
                Console.WriteLine("Sun Mon Tue Wed Thu Fri Sat");
                DateTime firstday = new DateTime(year, month, 1);
                int startday = (int)firstday.DayOfWeek;
                int daysinmonth = DateTime.DaysInMonth(year, month);
                for (int i = 0; i < startday; i++)
                {
                    Console.Write("    ");
                }
                for (int day = 1; day <= daysinmonth; day++)
                {
                    if (day == today)
                    {
                        switch (ColorCH)
                        {
                            case "yellow":
                                Console.ForegroundColor = ConsoleColor.DarkYellow;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                break;
                        }
                        Console.Write($"{day,2}  ");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else if ((day + startday - 1) % 7 == 0)
                    {
                        switch (ColorCH)
                        {
                            case "red":
                                Console.ForegroundColor = ConsoleColor.DarkRed;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Red;
                                break;
                        }
                        Console.Write($"{day,2}  ");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else
                    {
                        Console.Write($"{day,2}  ");
                    }
                    if ((day + startday) % 7 == 0)
                    {
                        Console.WriteLine();
                    }
                }
                Console.WriteLine();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
        public static void cal()
        {
            History.Add("cal");
            DateTime dt = DateTime.Today;
            int year = dt.Year;
            int month = dt.Month;
            int today = dt.Day;
            Result = year + "/" + month + "/" + today;
            cal_system(year, month, today);
        }
        public static void cal(string date)
        {
            History.Add("cal");
            string[] arg = date.Trim().ToLower().Split('/');
            try
            {
                if (arg.Length == 2)
                {
                    sbyte check = 0;
                    int year = Convert.ToInt32(arg[0].Trim());
                    int month = Convert.ToInt32(arg[1].Trim());
                    check++;
                    if (check == 1)
                    {
                        if (year >= 1980 && year <= 9999 && month >= 1 && month <= 12)
                        {
                            cal_system(year, month , 0);
                            Result = year + "/" + month;
                        }
                        else
                        {
                            Error.NumberNotLimited();
                        }
                    }
                }
                else
                {
                    Error.BadUsage("cal");
                }
            }
            catch(FormatException)
            {
                Error.EnterDate();
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
        public static void ping(string host)
        {
            History.Add("ping");
            host = host.Trim();
            Ping ping = new Ping();
            try
            {
                PingReply replay = ping.Send(host);
                if (replay.Status == IPStatus.Success)
                {
                    Console.WriteLine("Ping To '{0}' Success.", host);
                    Console.WriteLine("IP Address: " + replay.Address);
                    Console.WriteLine("Time: " + replay.RoundtripTime + " ms");
                    Result = host + Environment.NewLine + replay.Address + Environment.NewLine + replay.RoundtripTime + " ms";
                }
                else
                {
                    Console.WriteLine("Ping To '{0}' Not Success.", host);
                }
            }
            catch (Exception)
            {
                Error.PingError(host);
            }
        }
        public static void uptime()
        {
            History.Add("uptime");
            try
            {
                int sec, h, m, s;
                sec = Environment.TickCount / 1000;
                if (sec < 3600)
                {
                    h = 0;
                    m = sec / 60;
                    s = sec % 60;
                }
                else
                {
                    h = sec / 3600;
                    m = (sec % 3600) / 60;
                    s = (sec % 3600) % 60;
                }
                Console.WriteLine("{0}:{1}:{2}", h, m, s);
                Result = h + ":" + m + ":" + s;
            }
            catch(Exception)
            {
                Error.SomethingWrong("uptime");
            }
        }
        
        public static void info()
        {
            History.Add("info");
            Console.WriteLine("CludeCore OS, A Open Source Operating System ");
            Console.WriteLine("Without Need To Boot On System & Can Be Install ");
            Console.WriteLine("On Other OS Like Windows, Finished On 26 Sep 2024 In C#.");
            Console.WriteLine();
            Console.WriteLine("Please Report Any Bug To Us.");
            Console.WriteLine("Email: cludeos.reports@gmail.com");
            Result = "CludeCore OS, A Open Source Operating System " + Environment.NewLine + "Without Need To Boot On System & Cant Be Install " + Environment.NewLine + "On Other OS Like Windows, Finished On 26 Sep 2024 In C#." + Environment.NewLine + " " + Environment.NewLine + "Please Report Any Bug To Us." + Environment.NewLine + "Email: cludeos.reports@gmail.com";
        }

        public static void tput(string input)
        {
            History.Add("tput");
            input = input.Trim();
            sbyte check = 0; 
            string[] arg = input.Split(' ');
            switch(arg[0].ToLower().Trim())
            {
                case "cup":
                    #region code 
                    if (arg.Length == 3)
                    {
                        try
                        {
                            int x = Convert.ToInt32(arg[1]);
                            int y = Convert.ToInt32(arg[2]);
                            check++;
                            if (check == 1)
                            {
                                if (x >= Console.WindowWidth) { check++; }
                                if (check == 1)
                                {
                                    if (x >= 0 && y >= 0)
                                    {
                                        old_cursor_x = Console.CursorLeft;
                                        old_cursor_y = Console.CursorTop;
                                        Console.SetCursorPosition(x, y);
                                        Result = x + " " + y;
                                    }
                                    else
                                    {
                                        Error.NumberNotLimited();
                                    }
                                }
                            }
                        }
                        catch(FormatException)
                        {
                            Error.EnterNumber();
                        }
                        catch (OverflowException)
                        {
                            Error.NumberNotLimited();
                        }
                    }
                    else
                    {
                        Error.BadUsage("tput");
                    }
#endregion
                    break;
                case "bel":
                    #region code
                    if (arg.Length == 1)
                    {
                       Console.Beep(800, 500);
                       Result = "bel";                       
                    }
                    else
                    {
                        Error.BadUsage("tput"); 
                    }
#endregion
                    break;
                case "cuv":
                    #region code
                    if (arg.Length == 2)
                    {
                        switch(arg[1].Trim().ToLower())
                        {
                            case "on":
                            case "1":
                            case "true":
                            case "t":
                            case "y":
                            case "":
                            default:
                                Registry_Add("cursor_show", "true");
                                Result = arg[1].Trim();
                                break;
                            case "off":
                            case "0":
                            case "false":
                            case "f":
                            case "n":
                                Registry_Add("cursor_show", "false");
                                Result = arg[1].Trim();
                                break;
                        }
                        Registry_Load();
                    }
                    else
                    {
                        Error.BadUsage("tput");
                    }
                    #endregion
                    break;
                case "rcup":
                    #region code
                    if (arg.Length == 1)
                    {
                        if (old_cursor_x >= 0 && old_cursor_y >= 1)
                        {
                            Console.SetCursorPosition(old_cursor_x, old_cursor_y - 1);
                            int old_cursory = old_cursor_y - 1;
                            Result = old_cursor_x + " " + old_cursory;
                        }
                    }
                    else
                    {
                        Error.BadUsage("tput");
                    }
                    #endregion                    
                    break;
                case "cus":
                    #region code
                    if (arg.Length == 2)
                    {
                        try
                        {
                            int size = Convert.ToInt32(arg[1].Trim());
                            if (size >= 1 && size <= 100)
                            {
                                Registry_Add("cursor_size", size.ToString());
                                Registry_Load();
                                Result = size.ToString();
                            }
                            else
                            {
                                Error.NumberNotLimited();
                            }
                        }
                        catch(FormatException)
                        {
                            Error.EnterNumber();
                        }
                        catch (OverflowException)
                        {
                            Error.NumberNotLimited();
                        }
                    }
                    else
                    {
                        Error.BadUsage("tput");
                    }
                    #endregion                    
                    break;
                case "scr":
                    #region code
                    if (arg.Length == 3)
                    {
                        try
                        {
                            sbyte check_scr = 0;
                            int w = Convert.ToInt32(arg[1]);
                            int h = Convert.ToInt32(arg[2]);
                            check_scr++;
                            if (check_scr == 1)
                            {
                                if (Console.WindowWidth == 211 && Console.WindowHeight == 49) { }
                                else
                                {
                                    if (w >= 1 && w <= Console.LargestWindowWidth && h >= 1 && h <= Console.LargestWindowHeight)
                                    {
                                        Registry_Add("screen_w", w.ToString()); Registry_Add("screen_h", h.ToString()); Registry_Load();
                                    }
                                    else
                                    {
                                        Error.NumberNotLimited();
                                    }
                                }
                                Result = arg[0] + " " + arg[1];
                            }
                        }
                        catch (FormatException)
                        {
                            Error.EnterNumber();
                        }
                        catch (ArgumentOutOfRangeException)
                        {
                            Error.NumberNotLimited();
                        }
                        catch (OverflowException)
                        {
                            Error.NumberNotLimited();
                        }
                    }
                    else if (arg.Length == 1)
                    {
                        reg_def_screen_h();
                        reg_def_screen_w();
                        Registry_Load();
                    }
                    else
                    {
                        Error.BadUsage("tput");
                    }
                    #endregion
                    break;
                case "flash":
                    #region code
                    if (arg.Length == 1)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.Clear();
                        Console.ResetColor();
                        Console.Clear();
                        Console.WriteLine();
                        Result = "flash";

                    }
                    else
                    {
                        Error.BadUsage("tput");
                    }
                    #endregion
                    break;
                case "":
                default:
                    Error.BadUsage("tput");
                    break;
            } 
        }
        
        public static void grep(string input)
        {
            History.Add("grep");
            string[] arg = input.Trim().Split(' ');
            if (arg.Length == 2 && arg[0].Trim() != "")
            {
                string key = arg[0].Trim();
                string filename = arg[1].Trim();
                if (File.Exists(Address + filename))
                {
                    Result = key;
                    string text = File.ReadAllText(Address + filename);
                    int index = 0;
                    int keyline = key.Length;
                    while (index < text.Length)
                    {
                        int nextindex = text.IndexOf(key, index);
                        if (nextindex == -1)
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write(text.Substring(index));
                            break;
                        }

                        Console.Write(text.Substring(index, nextindex - index));
                        switch (ColorCH)
                        {
                            case "red":
                                Console.ForegroundColor = ConsoleColor.DarkRed;
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Red;
                                break;
                        }
                        Console.Write(text.Substring(nextindex, keyline));
                        Console.ForegroundColor = ConsoleColor.White;
                        index = nextindex + keyline;
                    }
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else
                {
                    Error.FileNotFound(filename);
                }
            }
            else
            {
                Error.BadUsage("grep");
            }
        }
        public static void grep_outbool(string input)
        {
            History.Add("grep");
            string[] arg = input.Trim().Split(' ');
            if (arg.Length == 2 && arg[0].Trim() != "")
            {
                string key = arg[0].Trim();
                string filename = arg[1].Trim();
                if (File.Exists(Address + filename))
                {
                    string text = File.ReadAllText(Address + filename);
                    if (text.Contains(key))
                    {
                        Console.WriteLine("{0} Found In File {1}.", key, filename);
                        Result = "true";
                    }
                    else
                    {
                        Console.WriteLine("{0} Not Found In File {1}.",key,filename);
                        Result = "false";
                    }
                }
                else
                {
                    Error.FileNotFound(filename);
                }
            }
            else
            {
                Error.BadUsage("grep");
            }
        }

        public static void grep_outline(string input)
        {
            History.Add("grep");
            string[] arg = input.Trim().Split(' ');
            if (arg.Length == 2 && arg[0].Trim() != "")
            {
                string key = arg[0].Trim();
                string filename = arg[1].Trim();
                if (File.Exists(Address + filename))
                {
                    Result = key;
                    string[] lines = File.ReadAllLines(Address + filename);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string line = lines[i];
                        int index = 0;
                        bool found = false;
                        while(index < line.Length)
                        {
                            int nextindex = line.IndexOf(key, index);
                            if (nextindex == -1) { break; }
                            found = true;
                            Console.ForegroundColor = ConsoleColor.White;
                            if(index == 0)
                            {
                                Console.Write(i+1 + ": ");
                            }
                            Console.Write(line.Substring(index,nextindex-index));
                            switch (ColorCH)
                            {
                                case "red":
                                    Console.ForegroundColor = ConsoleColor.DarkRed;
                                    break;
                                default:
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    break;
                            }
                            Console.Write(line.Substring(nextindex,key.Length));
                            index = nextindex + key.Length;
                        }
                        if (found)
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine(line.Substring(index));
                        }
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                }
                else
                {
                    Error.FileNotFound(filename);
                }
            }
            else
            {
                Error.BadUsage("grep");
            }
        }
        public static void grep_outcount(string input)
        {
            History.Add("grep");
            string[] arg = input.Trim().Split(' ');
            if (arg.Length == 2 && arg[0].Trim() != "")
            {
                string key = arg[0].Trim();
                string filename = arg[1].Trim();
                if (File.Exists(Address + filename))
                {
                    string text = File.ReadAllText(Address + filename);
                    int count = Regex.Matches(text, Regex.Escape(key)).Count;
                    if (count == 0)
                    {
                        Console.WriteLine("{0} Not Found In File {1}.",key,filename);
                        Result = "0";
                    }
                    else
                    {
                        Console.WriteLine("Find {0} In File {1} {2} Times.", key, filename, count);
                        Result = count.ToString();
                    }                   
                }
                else
                {
                    Error.FileNotFound(filename);
                }
            }
            else
            {
                Error.BadUsage("grep");
            }
        }

        public static void zip(string filename)
        {
            History.Add("zip");
            filename = filename.Trim();
            string source_file = Address + filename;
            string zip_file = Address + filename + ".zip";            
            if (File.Exists(zip_file) == false)
            {
                if (File.Exists(Address + filename) == true)
                {
                    try
                    {
                            Random rnd = new Random();
                            int name = rnd.Next(1000, 999999);
                            Directory.CreateDirectory(Address + name.ToString() + @"\");
                            File.Copy(source_file, Address + name.ToString() + @"\" + filename);
                            ZipFile.CreateFromDirectory(Address + name.ToString() + @"\", zip_file);
                            Directory.Delete(Address + name.ToString() + @"\", true);                    
                    }
                    catch (Exception)
                    {
                        Error.SomethingWrong("zip");
                    }
                }
                else
                {
                    if (Directory.Exists(Address + filename + @"\"))
                    {
                            ZipFile.CreateFromDirectory(source_file, zip_file);
                            Result = filename;                    
                    }
                    else
                    {
                        Error.FileNotFound(filename);
                    }
                }
            }
            else
            {
                Error.ZipAlreadyExists();
            }
        }
        public static void unzip(string filename)
        {
            History.Add("unzip");
            filename = filename.Trim();
            string path = Address + filename;
            if (File.Exists(path))
            {
                if (path.EndsWith(".zip"))
                {
                    try
                    {
                        string extract = path.Replace(".zip", "");
                        ZipFile.ExtractToDirectory(path, extract);
                        Result = filename;
                    }
                    catch(Exception)
                    {
                        Error.FileWithSameName();
                    }
                }
                else
                {
                    Error.FormatNotSupported();
                }
            }
            else
            {
                Error.FileNotFound(filename);
            }
        }

        public static void loop(string input)
        {
            History.Add("loop");
            string[] arg = input.Trim().Split(' ');
            if (arg.Length == 3 || arg.Length == 4)
            {
                if (arg[0].Contains("-"))
                {
                    string[] range = arg[0].Trim().Split('-');
                    if (range.Length == 2)
                    {
                        try
                        {
                            int range1 = Convert.ToInt32(range[0]);
                            int range2 = Convert.ToInt32(range[1]);
                            int jump = Convert.ToInt32(arg[1].Trim());
                            if (jump >= 1 && range1 >= 0 && range2 >= 0)
                            {
                                if (arg.Length == 3)
                                {
                                    if (range1 > range2)
                                    {
                                        loop_engine(range2, range1, jump, arg[2].Trim().ToLower());
                                    }
                                    else if (range2 >= range1)
                                    {
                                        loop_engine(range1, range2, jump, arg[2].Trim().ToLower());
                                    }
                                }
                                else
                                {
                                    if (range1 > range2)
                                    {
                                        loop_engine(range2, range1, jump, arg[2].Trim().ToLower(), arg[3].Trim());
                                    }
                                    else if (range2 >= range1)
                                    {
                                        loop_engine(range1, range2, jump, arg[2].Trim().ToLower(), arg[3].Trim());
                                    }
                                }
                            }
                            else
                            {
                                Error.NumberNotLimited();
                            }
                        }
                        catch(FormatException)
                        {
                            Error.EnterNumber();
                        }
                        catch (OverflowException)
                        {
                            Error.NumberNotLimited();
                        }
                    }
                    else
                    {
                        Error.BadUsage("loop");
                    }
                }
                else
                {
                    Error.BadUsage("loop");
                }
            }
            else if (arg.Length >= 5)
            {
                if (arg[0].Contains("-"))
                {
                    string[] range = arg[0].Trim().Split('-');
                    if (range.Length == 2)
                    {
                        try
                        {
                            int range1 = Convert.ToInt32(range[0]);
                            int range2 = Convert.ToInt32(range[1]);
                            int jump = Convert.ToInt32(arg[1].Trim());
                            if (jump >= 1 && range1 >= 0 && range2 >= 0)
                            {
                                string arg_command = "";
                                for (int i = 3; i < arg.Length; i++)
                                {
                                    arg_command += arg[i].Trim() + " ";
                                }
                                if (range1 > range2)
                                {
                                    loop_engine(range2, range1, jump, arg[2].Trim().ToLower(), arg_command);
                                }
                                else if (range2 >= range1)
                                {
                                    loop_engine(range1, range2, jump, arg[2].Trim().ToLower(), arg_command);
                                }
                            }
                            else
                            {
                                Error.NumberNotLimited();
                            }
                        }
                        catch (FormatException)
                        {
                            Error.EnterNumber();
                        }
                        catch (OverflowException)
                        {
                            Error.NumberNotLimited();
                        }
                    }
                    else
                    {
                        Error.BadUsage("loop");
                    }
                }
                else
                {
                    Error.BadUsage("loop");
                }
            }
            else
            {
                Error.BadUsage("loop");
            }
        }
     
        public static void wget(string input)
        {
            History.Add("wget");
            string[] arg = input.Trim().Split(' ');
            if (arg.Length == 2)
            {
                if (File.Exists(Address + arg[1].Trim()) || Directory.Exists(Address + arg[1].Trim()))
                {
                    Error.FileWithSameName();
                }
                else
                {                    
                    try
                    {
                        Console.CursorVisible = false;
                        WebClient client = new WebClient();
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                        isDownloading = true;
                        client.DownloadProgressChanged += progress_for_wget;
                        client.DownloadFileCompleted += compeleted_for_wget;
                        client.DownloadFileAsync(new Uri(arg[0].Trim()), Address + arg[1].Trim());
                        Result = arg[0].Trim();
                    }
                    catch (Exception)
                    {
                        Error.SomethingWrong("wget");
                    }
                }
            }
            else
            {
                Error.BadUsage("wget");
            }
        }
        private static void progress_for_wget(object sender, DownloadProgressChangedEventArgs e)
        {
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write($"\r{e.ProgressPercentage}% ({e.BytesReceived}/{e.TotalBytesToReceive}) byte");
        }
        private static void compeleted_for_wget(object sender, AsyncCompletedEventArgs e)
        {
            Console.WriteLine();
            Console.WriteLine();
            isDownloading = false;
            Console.CursorVisible = true;
        }


        public static void top()
        {
            History.Add("top");
            Console.WriteLine();
            Console.WriteLine("PID\t\t\tName\t\t\t\t\t\t\t    Mem");
            string line = "";
            for (int i = 0; i < Console.WindowWidth; i++)
            {
                line += "-";
            }
            Console.WriteLine(line);
            Process[] processList = Process.GetProcesses();
            foreach (Process p in processList)
            {
                try
                {
                    double memory = p.WorkingSet64 / 1024 / 1024;
                    string pid = p.Id.ToString();
                    string name = p.ProcessName;
                    string mem = memory.ToString("F2");
                    string space = "";
                    for (int i = 0; i < 60 - name.Length; i++)
                    {
                        space += " ";
                    }
                    Console.WriteLine("{0}\t\t\t{1}{2}{3}", pid, name,space, mem);
                }
                catch { }
            }
            Console.WriteLine();
            Console.WriteLine("Total Tasks: "+processList.Length);
            Console.WriteLine();
        }

        public static void kill(string pid)
        {
            History.Add("kill");
            try
            {
                int id = Convert.ToInt32(pid.Trim());
                Process proc = Process.GetProcessById(id);
                proc.Kill();
            }
            catch (FormatException)
            {
                Error.EnterNumber();
            }
            catch (ArgumentException)
            {
                Error.ProcessNotFound(pid);
            }          
        }



        public static void dns()
        {
            History.Add("dns");
            string text = "";
            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up)
                    continue;
                if (ni.NetworkInterfaceType != NetworkInterfaceType.Ethernet && ni.NetworkInterfaceType != NetworkInterfaceType.Wireless80211)
                    continue;
                var ipProps = ni.GetIPProperties();
                var dnsAddresses = ipProps.DnsAddresses;
                if (dnsAddresses.Count > 0)
                {
                    Console.WriteLine("Adapter: "+ni.Name);
                    text += "Adapter: " + ni.Name + Environment.NewLine; 
                    foreach (IPAddress dns in dnsAddresses)
                    {
                        if (dns.AddressFamily == AddressFamily.InterNetwork || (dns.AddressFamily == AddressFamily.InterNetworkV6 && !dns.IsIPv6LinkLocal))
                        {
                            Console.WriteLine("DNS: " + dns);
                            text += "DNS: " + dns + Environment.NewLine; 
                        }
                    }
                    Console.WriteLine();
                }
            }
            Result = text;
        }

        public static void nslookup(string input)
        {
            History.Add("nslookup");
            input = input.Trim();
            IPAddress ip; 
            if (IPAddress.TryParse(input, out ip))
            {
                try
                {
                    IPHostEntry entry = Dns.GetHostEntry(ip);
                    Console.WriteLine($"HostName: {entry.HostName}");
                }
                catch
                {
                    Console.WriteLine("HostName Not Found For This IP.");
                }
            }
            else
            {
                try
                {
                    IPAddress[] addresses = Dns.GetHostAddresses(input);
                    foreach (var address in addresses)
                    {
                        Console.WriteLine($"IP: "+address);
                    }
                }
                catch
                {
                    Console.WriteLine("IP Not Found For This HostName.");
                }
            }
        }

        public static void wssv(string link)
        {
            History.Add("wssv");
            link = link.Trim();
            try
            {
                WebClient client = new WebClient();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                Console.WriteLine(client.DownloadString(link));
            }
            catch(Exception)
            {
                Error.SomethingWrong("wssv");
            }
        }
   

        public static void devlist()
        {
            History.Add("devlist");
            try
            {
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity");
                foreach (ManagementObject obj in searcher.Get())
                {
                    Console.WriteLine("Device: " + obj["Name"]);
                }
            }
            catch(Exception)
            {
                Error.SomethingWrong("devlist");
            }
        }

















    }
}

using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        private static void loop_engine(double range1, double range2, double jump, string command, string arg)
        {
            try
            {
                bool shouldBreak = false;
                string og_arg = arg;
                for (int i = (int)range1; i <= (int)range2; i += (int)jump)
                {
                    string currentArg = og_arg;
                    if (currentArg.Contains("@count"))
                    {
                        currentArg = currentArg.Replace("@count", i.ToString());
                    }
                    switch (command)
                    {
                        #region command arg  
                        case "filetext.add":
                            filetext_add(currentArg);
                            break;
                        case "filetext.write":
                            filetext_write(currentArg);
                            break;
                        case "filetext.clear":
                            filetext_clear(currentArg);
                            break;
                        case "torch":
                        case ";":
                            Torch.Core.Start(currentArg, false);
                            break;
                        case "wssv":
                            wssv(currentArg);
                            break;
                        case "nslookup":
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                            else { nslookup(currentArg); }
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
                            Break_Language.Plugins.Break_Language_Load(currentArg);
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
                        default:
                        case "":
                            Error.Command_Not_Found(command);
                            shouldBreak = true;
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
        private static void loop_engine(double range1, double range2, double jump, string command)
        {
            try
            {
                bool shouldBreak = false;
                for (int i = (int)range1; i <= (int)range2; i = i + (int)jump)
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
                        default:
                        case "":
                            Error.Command_Not_Found(command);
                            shouldBreak = true;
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
                            double range1 = Convert.ToDouble(range[0]);
                            double range2 = Convert.ToDouble(range[1]);
                            double jump = Convert.ToDouble(arg[1].Trim());
                            if ((int)jump >= 1 && (int)range1 >= 0 && (int)range2 >= 0)
                            {
                                if (arg.Length == 3)
                                {
                                    if ((int)range1 > (int)range2)
                                    {
                                        loop_engine((int)range2, (int)range1, (int)jump, arg[2].Trim().ToLower());
                                    }
                                    else if ((int)range2 >= (int)range1)
                                    {
                                        loop_engine((int)range1, (int)range2, (int)jump, arg[2].Trim().ToLower());
                                    }
                                }
                                else
                                {
                                    if ((int)range1 > (int)range2)
                                    {
                                        loop_engine((int)range2, (int)range1, (int)jump, arg[2].Trim().ToLower(), arg[3].Trim());
                                    }
                                    else if ((int)range2 >= (int)range1)
                                    {
                                        loop_engine((int)range1, (int)range2, (int)jump, arg[2].Trim().ToLower(), arg[3].Trim());
                                    }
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
            else if (arg.Length >= 5)
            {
                if (arg[0].Contains("-"))
                {
                    string[] range = arg[0].Trim().Split('-');
                    if (range.Length == 2)
                    {
                        try
                        {
                            double range1 = Convert.ToDouble(range[0]);
                            double range2 = Convert.ToDouble(range[1]);
                            double jump = Convert.ToDouble(arg[1].Trim());
                            if ((int)jump >= 1 && (int)range1 >= 0 && (int)range2 >= 0)
                            {
                                string arg_command = "";
                                for (int i = 3; i < arg.Length; i++)
                                {
                                    arg_command += arg[i].Trim() + " ";
                                }
                                if ((int)range1 > (int)range2)
                                {
                                    loop_engine((int)range2, (int)range1, (int)jump, arg[2].Trim().ToLower(), arg_command);
                                }
                                else if ((int)range2 >= (int)range1)
                                {
                                    loop_engine((int)range1, (int)range2, (int)jump, arg[2].Trim().ToLower(), arg_command);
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









    }
}

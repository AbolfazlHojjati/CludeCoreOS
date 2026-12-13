using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using Torch;

namespace CludeCoreOS
{
    public class Shell : Kernel
    {
        public static List<string> suggestions = new List<string>();
        public static List<string> buffer = new List<string>();

        public static void Break(string input)
        {
            if (input.Trim().Contains("!!") == true || input.Trim() == "" || input.Trim().StartsWith("#")) { }
            else { ShellLastInput = input; }
            switch (input.ToLower().Trim())
            {
                //// default command

                case "":
                case "break":
                    break;
                case "!!":
                    Shell.RunLastCommand();
                    break;
                case "prompt":
                    Command.prompt();
                    break;
                case "pwd":
                    Command.pwd();
                    break;
                case "torch":
                    Torch.Core.Idle();
                    break;
                case "clear":
                    Command.clear();
                    break;
                case "hello":
                    Command.hello();
                    break;
                case "info":
                    Command.info();
                    break;
                case "help":
                    Help.Help_Show_Main();
                    break;
                case "reboot":
                    Kernel.Reboot();
                    break;
                case "cal":
                    Command.cal();
                    break;
                case "beep":
                    Command.beep();
                    break;
                case "exit":
                    Kernel.exit();
                    break;
                case "restart":
                    Kernel.Restart();
                    break;
                case "ver":
                    Command.ver();
                    break;
                case "version":
                    Command.version();
                    break;
                case "echo":
                    Command.echo();
                    break;
                case "time":
                    Command.time();
                    break;
                case "date":
                    Command.date();
                    break;
                case "cd":
                    Command.cd();
                    break;            
                case "color.clear":
                    Command.color_clear();
                    break;
                case "ls":
                    Command.ls(Address, "noarg");
                    break;
                case "ls.info":
                    Command.ls_info(Address, "noarg");
                    break;
                case "tag":
                    Command.tag_default();
                    break;
                case "cs":
                    Security.CS_Menu();
                    break;
                case "version.changelog":
                case "ver.changelog":
                    Kernel.version_changelog();
                    break;
                case "brix.help":
                    Brix.EditorPackage.help();
                    break;
                case "prompt.default":
                    Command.prompt_default();
                    break;
                case "tree":
                    Command.tree();
                    break;
                case "reg.load":
                case "registry.load":
                    Registry.Registry_Load();
                    break;
                case "mem":
                    Command.mem();
                    break;
                case "notepad":
                    Command.notepad();
                    break;
                case "gc":
                    Command.gc();
                    break;
                case "repairnow":
                    Command.repairnow();
                    break;
                case "errorlog":
                    Command.errorlog();
                    break;
                case "scannow":
                    Command.scannow();
                    break;
                case "restorepoint":
                    Command.restorepoint();
                    break;
                case "color":
                    Command.color();
                    break;

                //// high security default command

                case "ip":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Command.ip(); }
                    break;
                case "dns":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Command.dns(); }
                    break;
                case "paste":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Command.paste(); }
                    break;
                case "uname":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Command.uname(); }
                    break;
                case "whoami":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Command.whoami(); }
                    break;
                case "uptime":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Command.uptime(); }
                    break;
                case "top":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Command.top(); }
                    break;
                case "devlist":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Command.devlist(); }
                    break;
                case "history":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Command.history(); }
                    break;
                case "history.clear":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Command.history_clear(); }
                    break;
                case "history.save":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Command.history_save(); }
                    break;
                case "registry":
                case "reg":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Registry.Registry_Editor(0); }
                    break;
                case "registry.default":
                case "reg.default":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Registry.Registry_EditorDefaultAll(); }
                    break;

                //// bad usage error command
                case "remove":
                case "removedir":
                case "removedir.all":
                case "touch":
                case "copy":
                case "figlet":
                case "chdrive":
                case "math":
                case "math.avg":
                case "math.bmi":
                case "math.parity":
                case "math.round":
                case "math.sqrt":
                case "math.abs":
                case "math.sort":
                case "math.sum":
                case "count":
                case "rename":
                case "makedir":
                case "ishere":
                case "read":
                case "random":
                case "random.text":
                case "random.number":
                case "random.char":
                case "random.text.number":
                case "random.number.text":
                case "random.text.char":
                case "random.char.text":
                case "random.number.char":
                case "random.char.number":
                case "random.text.number.char":
                case "random.text.char.number":
                case "random.number.text.char":
                case "random.number.char.text":
                case "random.char.text.number":
                case "random.char.number.text":
                case "space":
                case "spell":
                case "reverse":
                case "move":
                case "sleep":
                case "run":
                case "web":
                case "ping":
                case "brix":
                case "read.start":
                case "read.end":
                case "tput":
                case "renamedir":
                case "read.line":
                case "grep":
                case "grep.outbool":
                case "grep.outline":
                case "grep.outcount":
                case "zip":
                case "unzip":
                case "loop":
                case "wget":
                case "kill":
                case "nslookup":
                case "wssv":
                case "filetext":
                case "filetext.add":
                case "filetext.write":
                case "filetext.clear":
                case "highsecurity":
                case "backup":
                case "backup.save":
                case "backup.restore":
                case "restorebackup":
                case "stat":
                case "sha1x":
                case "help.work":
                case "help.ver":
                case "help.version":
                case "help.usage":
                    Error.BadUsage(input.ToLower().Trim());
                    break;

                //// arg need command

                default:
                    if (input.StartsWith("#")) // comment
                    {
                        Comment.Add(input.Trim());
                    }
                    else if (input.Trim().StartsWith(";")) // torch shortcut
                    {
                        Torch.Core.Start(input.Remove(0, 1), false);
                    }
                    else if (input.Trim().StartsWith(">"))
                    {
                        Error.SyntaxError();
                    }
                    else
                    {
                        string[] Parts = input.TrimStart().Split('&');
                        if (Parts.Length > 1)
                        {
                            for (int i = 0; i < Parts.Length; i++)
                            {
                                Parts[i] = Parts[i].Trim();
                                if (string.IsNullOrWhiteSpace(Parts[i]))
                                {
                                    Error.SyntaxError();
                                    break;
                                }
                                else
                                {
                                    Shell.Break(Parts[i]);
                                }
                            }
                        }
                        else
                        {
                            string[] parser = input.TrimStart().Split(new[] { ' ' }, 2);
                            if (parser.Length >= 2)
                            {
                                string command = parser[0].Trim().ToLower();
                                string args = parser[1];
                                var commands = new Dictionary<string, Action<string>>
                             {
                             { "echo", arg => Command.echo(arg) },
                             { "torch", arg => Torch.Core.Start(arg,false) },
                             { "cd", arg => Command.cd(arg) },
                             { "touch", arg => Command.touch(arg) },
                             { "copy", arg => Command.copy(arg) },
                             { "figlet", arg => Command.figlet(arg) },
                             { "remove", arg => Command.remove(arg) },
                             { "removedir", arg => Command.removedir(arg) },
                             { "removedir.all", arg => Command.removedir_all(arg) },
                             { "chdrive", arg => Command.chdrive(arg) },
                             { "math", arg => Command.math(arg) },
                             { "math.avg", arg => Command.math_avg(arg) },
                             { "math.bmi", arg => Command.math_bmi(arg) },
                             { "math.parity", arg => Command.math_parity(arg) },
                             { "math.round", arg => Command.math_round(arg) },
                             { "math.sqrt", arg => Command.math_sqrt(arg) },
                             { "math.abs", arg => Command.math_abs(arg) },
                             { "math.sort", arg => Command.math_sort(arg) },
                             { "math.sum", arg => Command.math_sum(arg) },
                             { "count", arg => Command.count(arg) },
                             { "rename", arg => Command.rename(arg) },
                             { "renamedir", arg => Command.renamedir(arg) },
                             { "makedir", arg => Command.makedir(arg) },
                             { "ishere", arg => Command.ishere(arg) },
                             { "tag", arg => Command.tag(arg) },
                             { "read", arg => Command.read(arg,"not") },
                             { "read.start", arg => Command.read(arg,"start") },
                             { "read.end", arg => Command.read(arg,"end") },
                             { "read.line", arg => Command.read_line(arg) },
                             { "beep", arg => Command.beep(arg) },
                             { "random", arg => Command.random(arg) },
                             { "random.text", arg => Command.random(arg,true,false,false) },
                             { "random.number", arg => Command.random(arg, false, true, false) },
                             { "random.char", arg => Command.random(arg,false,false,true) },
                             { "random.text.number", arg => Command.random(arg,true,true,false) },
                             { "random.number.text", arg => Command.random(arg,true,true,false) },
                             { "random.text.char", arg => Command.random(arg,true,false,true) },
                             { "random.char.text", arg => Command.random(arg, true, false, true) },
                             { "random.number.char", arg => Command.random(arg,false,true,true) },
                             { "random.char.number", arg => Command.random(arg,false,true,true) },
                             { "random.text.number.char", arg => Command.random(arg, true, true, true) },
                             { "random.text.char.number", arg => Command.random(arg, true, true, true) },
                             { "random.number.text.char", arg => Command.random(arg, true, true, true) },
                             { "random.number.char.text", arg => Command.random(arg, true, true, true) },
                             { "random.char.text.number", arg => Command.random(arg, true, true, true) },
                             { "random.char.number.text", arg => Command.random(arg, true, true, true) },
                             { "space", arg => Command.space(arg) },
                             { "spell", arg => Command.spell(arg) },
                             { "reverse", arg => Command.reverse(arg) },
                             { "move", arg => Command.move(arg) },
                             { "sleep", arg => Command.sleep(arg) },
                             { "run", arg => Command.run(arg) },
                             { "web", arg => Command.web(arg) },
                             { "notepad", arg => Command.notepad(arg) },
                             { "ping", arg => Command.ping(arg) },
                             { "version", arg => Help.Help_Show_Command_Version(arg) },
                             { "ver", arg =>  Help.Help_Show_Command_Version(arg) },
                             { "help.version", arg => Help.Help_Show_Command_Version(arg) },
                             { "help.ver", arg =>  Help.Help_Show_Command_Version(arg) },
                             { "brix", arg => Brix.TextEditor.new_file_setup(arg) },
                             { "help", arg => Help.Help_Show_Command_Full(arg) },
                             { "help.work", arg => Help.Help_Show_Command_Work(arg) },
                             { "help.usage", arg => Help.Help_Show_Command_Usage(arg) },
                             { "ls", arg => Command.ls(arg,"arg") },
                             { "ls.info", arg => Command.ls_info(arg,"arg") },
                             { "tput", arg => Command.tput(arg) },
                             { "time", arg => Command.time(arg) },
                             { "date", arg => Command.date(arg) },
                             { "cal", arg => Command.cal(arg) },
                             { "grep", arg => Command.grep(arg) },
                             { "grep.outbool", arg => Command.grep_outbool(arg) },
                             { "grep.outline", arg => Command.grep_outline(arg) },
                             { "grep.outcount", arg => Command.grep_outcount(arg) },
                             { "zip", arg => Command.zip(arg) },
                             { "unzip", arg => Command.unzip(arg) },
                             { "reg", arg => Registry.Registry_Editor(arg) },
                             { "registry", arg => Registry.Registry_Editor(arg) },
                             { "loop", arg => Command.loop(arg) },
                             { "wget", arg => Command.wget(arg) },
                             { "kill", arg => Command.kill(arg) },
                             { "nslookup", arg => Command.nslookup(arg) },
                             { "wssv", arg => Command.wssv(arg) },
                             { "cs", arg => Security.CS_Shortcut(arg) },
                             { "filetext.add", arg => Command.filetext_add(arg) },
                             { "filetext.write", arg => Command.filetext_write(arg) },
                             { "filetext.clear", arg => Command.filetext_clear(arg) },
                             { "highsecurity", arg => Command.highsecurity(arg) },
                             { "restorepoint", arg => Command.restorepoint(arg) },
                             { "backup.save", arg => Command.backup_save(arg) },
                             { "backup.restore", arg => Command.backup_restore(arg) },
                             { "stat", arg => Command.stat(arg) },
                             { "sha1x", arg => Command.sha1x(arg) },
                             { "color", arg => Command.color(arg) }
                             };
                                Action<string> handler;
                                if (commands.TryGetValue(command, out handler))
                                {
                                    handler(Shell_Variable(args));
                                }
                                else
                                {
                                    Shell_Continue(input);
                                }
                            }
                            else
                            {
                                Shell_Continue(input);
                            }
                        }
                    }
                    break;
            }
        }


        public static void Shell_Loop()
        {
            while (on_off)
            {
                if (isDownloading == false)
                {
                    Before_Shell_Run();
                    string input = (Console.ReadLine() ?? "").TrimStart();
                    Break(input);
                }
            }
        }
        private static void Prompt_Creator()
        {
            string prompt = Shell_Prompt;
            if (Shell_Prompt.Contains("@time"))
            {
                string time = DateTime.Now.ToString("HH:mm:ss");
                prompt = prompt.Replace("@time", time);
            }
            if (Shell_Prompt.Contains("@date"))
            {
                string date = DateTime.Now.Year.ToString() + "/" + DateTime.Now.Month.ToString() + "/" + DateTime.Now.Day.ToString();
                prompt = prompt.Replace("@date", date);
            }
            if (Shell_Prompt.Contains("@pwd"))
            {
                prompt = prompt.Replace("@pwd", Address);
            }
            if (Shell_Prompt.Contains("@drive"))
            {
                string drive = Address.Remove(3);
                prompt = prompt.Replace("@drive", drive);
            }
            if (Shell_Prompt.Contains("@newline"))
            {
                prompt = prompt.Replace("@newline", "\n");
            }
            if (Shell_Prompt.Contains("@hostname"))
            {
                var hostname = Dns.GetHostName();
                prompt = prompt.Replace("@hostname", hostname);
            }

            if (Shell_Prompt_Color_Is_Random == true)
            {
                Shell_Prompt_Color = Kernel.color_random_system();
            }
            switch (Shell_Prompt_Color)
            {
                #region color
                case "blue":
                    switch (ColorCH)
                    {
                        case "blue":
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                    }
                    break;
                case "cyan":
                    switch (ColorCH)
                    {
                        case "cyan":
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                    }
                    break;
                case "darkblue":
                    switch (ColorCH)
                    {
                        case "darkblue":
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            break;
                    }
                    break;
                case "darkcyan":
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    break;
                case "darkgray":
                    switch (ColorCH)
                    {
                        case "darkgray":
                            Console.ForegroundColor = ConsoleColor.Gray;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            break;
                    }
                    break;
                case "darkgreen":
                    switch (ColorCH)
                    {
                        case "darkgreen":
                            Console.ForegroundColor = ConsoleColor.Green;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            break;
                    }
                    break;
                case "darkmagenta":
                    switch (ColorCH)
                    {
                        case "darkmagenta":
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkMagenta;
                            break;
                    }
                    break;
                case "darkred":
                    switch (ColorCH)
                    {
                        case "darkred":
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                    }
                    break;
                case "darkyellow":
                    switch (ColorCH)
                    {
                        case "darkyellow":
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                    }
                    break;
                case "gray":
                    switch (ColorCH)
                    {
                        case "gray":
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Gray;
                            break;
                    }
                    break;
                case "green":
                    switch (ColorCH)
                    {
                        case "green":
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Green;
                            break;
                    }
                    break;
                case "magenta":
                    switch (ColorCH)
                    {
                        case "magenta":
                            Console.ForegroundColor = ConsoleColor.DarkMagenta;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            break;
                    }
                    break;
                case "red":
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    break;
                case "white":
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        case "white":
                            Console.ForegroundColor = ConsoleColor.Gray;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.White;
                            break;
                    }
                    break;
                case "yellow":
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        case "white":
                            Console.ForegroundColor = ConsoleColor.Gray;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    break;
                case "not":
                default:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                    #endregion
            }

            Console.Write(prompt);
            Console.ForegroundColor = ConsoleColor.White;
        }
        private static void Before_Shell_Run()
        {
            if (Color_Is_Random == true)
            {
                ColorCH = Kernel.color_random_system();
            }
            switch (ColorCH)
            {
                #region color
                case "blue":
                    Console.BackgroundColor = ConsoleColor.Blue;
                    break;
                case "cyan":
                    Console.BackgroundColor = ConsoleColor.Cyan;
                    break;
                case "darkblue":
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    break;
                case "darkcyan":
                    Console.BackgroundColor = ConsoleColor.DarkCyan;
                    break;
                case "darkgray":
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                    break;
                case "darkgreen":
                    Console.BackgroundColor = ConsoleColor.DarkGreen;
                    break;
                case "darkmagenta":
                    Console.BackgroundColor = ConsoleColor.DarkMagenta;
                    break;
                case "darkred":
                    Console.BackgroundColor = ConsoleColor.DarkRed;
                    break;
                case "darkyellow":
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    break;
                case "gray":
                    Console.BackgroundColor = ConsoleColor.Gray;
                    break;
                case "green":
                    Console.BackgroundColor = ConsoleColor.Green;
                    break;
                case "magenta":
                    Console.BackgroundColor = ConsoleColor.Magenta;
                    break;
                case "red":
                    Console.BackgroundColor = ConsoleColor.Red;
                    break;
                case "white":
                    Console.BackgroundColor = ConsoleColor.White;
                    break;
                case "yellow":
                    Console.BackgroundColor = ConsoleColor.Yellow;
                    break;
                case "not":
                default:
                    Console.ResetColor();
                    break;
                    #endregion
            }
            Prompt_Creator();
            Security.RealTime_Scan_Repair();
            switch (ColorCH)
            {
                case "yellow":
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    break;
                case "white":
                    Console.ForegroundColor = ConsoleColor.Gray;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
            }
        }
        private static void Shell_Continue(string input)
        {
            foreach (var command in Command_List)
            {
                if (command.StartsWith(input.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    suggestions.Add(command);
                }
            }
            if (suggestions.Count > 0)
            {
                Error.Command_Not_Found_Did_You_Mean(input.Trim()); // command not found + did you mean
                suggestions.Clear();
            }
            else
            {
                buffer.Clear();
                if (input.Trim().ToLower() == "buffer")
                {
                    #region buffer system
                    string tInput = "";
                    while (tInput.ToLower() != ".exit;")
                    {
                        tInput = Console.ReadLine().Trim();
                        if (tInput.ToLower() == ".run;")
                        {
                            Torch.RunTimeEnvironment.BeforRun(buffer.Count, buffer, false, "shell", "");
                            break;
                        }
                        else if (tInput.ToLower() == ".clear;")
                        {
                            buffer.Clear();
                        }
                        else if (tInput.ToLower() == ".exit;")
                        {
                            break;
                        }
                        else if (tInput.ToLower() == ".list;")
                        {
                            for (int i = 1; i <= buffer.Count; i++)
                            {
                                Console.WriteLine(i + ": " + buffer[i - 1]);
                            }
                        }
                        else
                        {
                            buffer.Add(tInput);
                        }
                    }
                    #endregion
                    suggestions.Clear();
                }
                else if (input.Trim().StartsWith("fn")) { Error.Command_Not_Found(input.Trim()); }
                else
                {
                    buffer.Add(input);
                    Torch.RunTimeEnvironment.BeforRun(1, buffer, false, "shell", Address);
                    suggestions.Clear();
                }
            }
        }
        private static string Shell_Variable(string value)
        {
            for (int i = 0; i < Torch.Core.List_Var.Count; i++)
            {
                if (value.Contains("$" + Torch.Core.List_Var[i]))
                {
                    Variable var = VariableEngine.Variable_Memory[Torch.Core.List_Var[i]];
                    if (var.IsSet == false)
                    {
                        value = value.Replace("$" + Torch.Core.List_Var[i], "$" +var.Name);
                    }
                    else
                    {
                        value = value.Replace("$" + Torch.Core.List_Var[i], var.Value);
                    }
                }
            }
            if (value.Contains(@"$pwd"))
            {
                value = value.Replace(@"$pwd", Kernel.Address);
            }
            if (value.Contains(@"$home"))
            {
                value = value.Replace(@"$home", Kernel.Home_Address);
            }
            if (value.Contains(@"$desktop"))
            {
                value = value.Replace(@"$desktop", @"C:\Users\" + Environment.UserName + @"\Desktop\");
            }
            if (value.Contains(@"$result"))
            {
                if (Kernel.Result.Trim() != "")
                {
                    value = value.Replace(@"$result", Kernel.Result);
                }
                else
                {
                    Error.ResultIsEmpty();
                }
            }
            return value;
        }
        private static void RunLastCommand()
        {
            //run last comment
            //every comamnd save to 'ShellLastInput' and used for located latest
            //syntax is !!
            if (ShellLastInput.Trim() == "") { }
            else
            {
                Shell.Break(ShellLastInput);
            }
        }



    }
}


using System;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;

namespace CludeCoreOS
{
    public class Shell : Kernel
    {
        private static int check = 0;
        public static List<string> suggestions = new List<string>();
        public static List<string> buffer = new List<string>();

        public static void Shell_Loop()
        {
            while (on_off)
            {
                if (isDownloading == false)
                {
                    Before_Shell_Run();
                    string input = (Console.ReadLine() ?? "").TrimStart();
                    if (input.Trim() == "!!" || input.Trim() == "" || input.Trim().StartsWith("#")) { }
                    else { Shell_Input.Add(input); }
                    Break(input);
                }
            }
        }

        public static void Break(string input)
        {
            switch (input.ToLower().Trim())
            {
                //// default command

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
                    Help.Main_Help();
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
                case "":
                case "break":
                    break;
                case "!!":
                    RunLastCommand();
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
                case "cboot":
                    Kernel.cboot("CludeCoreOS");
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
                    Kernel.Registry_Load();
                    break;
                case "mem":
                    Command.mem();
                    break;
                case "notepad":
                    Command.notepad();
                    break;
                case "gc":
                    Kernel.RunGC();
                    break;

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
                    else { Kernel.Registry_Editor(0); }
                    break;
                case "registry.default":
                case "reg.default":
                    if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                    else { Kernel.Registry_EditorDefaultAll(); }
                    break;

                //// bad usage error command
                case "remove":
                case "removedir":
                case "removedir.all":
                case "touch":
                case "copy":
                case "color":
                case "figlet":
                case "chdrive":
                case "math":
                case "math.avg":
                case "math.bmi":
                case "math.parity":
                case "math.round":
                case "math.sqrt":
                case "math.abs":
                case "math.comp":
                case "count":
                case "rename":
                case "makedir":
                case "ishere":
                case "read":
                case "random":
                case "random.text":
                case "random.number":
                case "random.symbol":
                case "random.text.number":
                case "random.number.text":
                case "random.text.symbol":
                case "random.symbol.text":
                case "random.number.symbol":
                case "random.symbol.number":
                case "random.text.number.symbol":
                case "random.text.symbol.number":
                case "random.number.text.symbol":
                case "random.number.symbol.text":
                case "random.symbol.text.number":
                case "random.symbol.number.text":
                case "space":
                case "spell":
                case "reverse":
                case "timer":
                case "move":
                case "sleep":
                case "run":
                case "web":
                case "ping":
                case "pipe":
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
                    Error.BadUsage(input.ToLower().Trim());
                    break;
                //// arg need command                
                default:
                    if (input.StartsWith("#")) // comment
                    {
                        Comment.Add(input.Trim());
                    }
                    else
                    {
                        if (input.ToLower().StartsWith("torch ") == true) // torch
                        {
                            string arg = input.Substring(6);
                            Torch.Core.Start(arg, false);
                            check++;
                        }
                        if (input.ToLower().StartsWith(";") == true) // torch
                        {
                            string arg = input.Substring(1);
                            Torch.Core.Start(arg, false);
                            check++;
                        }
                        if (input.ToLower().StartsWith("echo ") == true) // echo
                        {
                            string arg = input.Substring(5);
                            Command.echo(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("color ") == true) // color
                        {
                            string arg = input.Substring(6);
                            Command.color(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("cd ") == true) // cd
                        {
                            string arg = input.Substring(3);
                            Command.cd(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("touch ") == true) // touch
                        {
                            string arg = input.Substring(6);
                            Command.touch(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("copy ") == true) // copy
                        {
                            string arg = input.Substring(5);
                            Command.copy(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("figlet ") == true) // figlet
                        {
                            string arg = input.Substring(7);
                            Command.figlet(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("remove ") == true) // remove
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(7);
                                Command.remove(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("removedir ") == true) // removedir 
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(10);
                                Command.removedir(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("removedir.all ") == true) // removedir.all 
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(14);
                                Command.removedir_all(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("chdrive ") == true) // chdrive 
                        {
                            string arg = input.Substring(8);
                            Command.chdrive(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("math ") == true) // math 
                        {
                            string arg = input.Substring(5);
                            Command.math(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("math.avg ") == true) // math.avg 
                        {
                            string arg = input.Substring(9);
                            Command.math_avg(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("math.bmi ") == true) // math.bmi 
                        {
                            string arg = input.Substring(9);
                            Command.math_bmi(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("math.parity ") == true) // math.parity 
                        {
                            string arg = input.Substring(12);
                            Command.math_parity(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("math.round ") == true) // math.round 
                        {
                            string arg = input.Substring(11);
                            Command.math_round(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("math.sqrt ") == true) // math.sqrt 
                        {
                            string arg = input.Substring(10);
                            Command.math_sqrt(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("math.abs ") == true) // math.abs 
                        {
                            string arg = input.Substring(9);
                            Command.math_abs(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("math.comp ") == true) // math.comp 
                        {
                            string arg = input.Substring(10);
                            Command.math_comp(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("count ") == true) // count 
                        {
                            string arg = input.Substring(6);
                            Command.count(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("rename ") == true) // rename
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(7);
                                Command.rename(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("renamedir ") == true) // renamedir
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(10);
                                Command.renamedir(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("makedir ") == true) // makedir 
                        {
                            string arg = input.Substring(8);
                            Command.makedir(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("ishere ") == true) // ishere 
                        {
                            string arg = input.Substring(7);
                            Command.ishere(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("tag ") == true) // tag 
                        {
                            string arg = input.Substring(4);
                            Command.tag(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("read ") == true) // read 
                        {
                            string arg = input.Substring(5);
                            Command.read(arg, "not");
                            check++;
                        }
                        if (input.ToLower().StartsWith("read.start ") == true) // read.start
                        {
                            string arg = input.Substring(11);
                            Command.read(arg, "start");
                            check++;
                        }
                        if (input.ToLower().StartsWith("read.end ") == true) // read.end
                        {
                            string arg = input.Substring(9);
                            Command.read(arg, "end");
                            check++;
                        }
                        if (input.ToLower().StartsWith("read.line ") == true) // read.line
                        {
                            string arg = input.Substring(10);
                            Command.read_line(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("beep ") == true) // beep 
                        {
                            string arg = input.Substring(5);
                            Command.beep(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("random ") == true) // random 
                        {
                            string arg = input.Substring(7);
                            Command.random(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("random.text ") == true) // random 
                        {
                            string arg = input.Substring(12);
                            Command.random_text(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("random.number ") == true) // random 
                        {
                            string arg = input.Substring(14);
                            Command.random_number(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("random.symbol ") == true) // random 
                        {
                            string arg = input.Substring(14);
                            Command.random_symbol(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("random.text.number ") == true || input.ToLower().StartsWith("random.number.text ") == true) // random 
                        {
                            string arg = input.Substring(19);
                            Command.random_text_number(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("random.text.symbol ") == true || input.ToLower().StartsWith("random.symbol.text ") == true) // random 
                        {
                            string arg = input.Substring(19);
                            Command.random_text_symbol(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("random.symbol.number ") == true || input.ToLower().StartsWith("random.number.symbol ") == true) // random 
                        {
                            string arg = input.Substring(21);
                            Command.random_number_symbol(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("random.text.number.symbol ") == true || input.ToLower().StartsWith("random.text.symbol.number ") == true || input.ToLower().StartsWith("random.number.text.symbol ") == true || input.ToLower().StartsWith("random.number.symbol.text ") == true || input.ToLower().StartsWith("random.symbol.text.number ") == true || input.ToLower().StartsWith("random.symbol.number.text ") == true) // random 
                        {
                            string arg = input.Substring(26);
                            Command.random_text_number_symbol(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("space ") == true) // space 
                        {
                            string arg = input.Substring(6);
                            Command.space(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("spell ") == true) // spell 
                        {
                            string arg = input.Substring(6);
                            Command.spell(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("reverse ") == true) // reverse 
                        {
                            string arg = input.Substring(8);
                            Command.reverse(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("timer ") == true) // timer 
                        {
                            string arg = input.Substring(6);
                            Command.timer(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("move ") == true) // move 
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(5);
                                Command.move(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("sleep ") == true) // sleep 
                        {
                            string arg = input.Substring(6);
                            Command.sleep(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("run ") == true) // run 
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(4);
                                Command.run(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("web ") == true) // web 
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(4);
                                Command.web(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("notepad ") == true) // notepad 
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(8);
                                Command.notepad(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("ping ") == true) // ping 
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(5);
                                Command.ping(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("version ") == true) // version 
                        {
                            string arg = input.Substring(8);
                            Command.version(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("ver ") == true) // version 
                        {
                            string arg = input.Substring(4);
                            Command.version(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("pipe ") == true) // pipe 
                        {
                            string arg = input.Substring(5);
                            Kernel.pipe(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("brix ") == true) // brix 
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(5);
                                Brix.TextEditor.new_file_setup(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("help ") == true) // help 
                        {
                            string arg = input.Substring(5);
                            Help.help(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("ls ") == true) // ls 
                        {
                            string arg = input.Substring(3);
                            Command.ls(arg, "arg");
                            check++;
                        }
                        if (input.ToLower().StartsWith("ls.info ") == true) // ls.info
                        {
                            string arg = input.Substring(8);
                            Command.ls_info(arg, "arg");
                            check++;
                        }
                        if (input.ToLower().StartsWith("tput ") == true) // tput 
                        {
                            string arg = input.Substring(5);
                            Command.tput(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("time ") == true) // time 
                        {
                            string arg = input.Substring(5);
                            Command.time(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("date ") == true) // date 
                        {
                            string arg = input.Substring(5);
                            Command.date(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("cal ") == true) // cal
                        {
                            string arg = input.Substring(4);
                            Command.cal(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("grep ") == true) // grep
                        {
                            string arg = input.Substring(5);
                            Command.grep(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("grep.outbool ") == true) // grep.outbool
                        {
                            string arg = input.Substring(13);
                            Command.grep_outbool(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("grep.outline ") == true) // grep.outline
                        {
                            string arg = input.Substring(13);
                            Command.grep_outline(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("grep.outcount ") == true) // grep.outcount
                        {
                            string arg = input.Substring(14);
                            Command.grep_outcount(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("zip ") == true) // zip
                        {
                            string arg = input.Substring(4);
                            Command.zip(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("unzip ") == true) // unzip
                        {
                            string arg = input.Substring(6);
                            Command.unzip(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("registry ") == true) // registry
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(9);
                                Kernel.Registry_Editor(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("reg ") == true) // registry
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(4);
                                Kernel.Registry_Editor(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("loop ") == true) // loop
                        {
                            string arg = input.Substring(5);
                            Command.loop(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("wget ") == true) // wget
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(5);
                                Command.wget(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("kill ") == true) // kill
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(5);
                                Command.kill(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("nslookup ") == true) // nslookup
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(9);
                                Command.nslookup(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("wssv ") == true) // wssv
                        {
                            if (high_security_switch == "on") { Error.HighSecurityIsOn(); check++; }
                            else
                            {
                                string arg = input.Substring(5);
                                Command.wssv(arg);
                                check++;
                            }
                        }
                        if (input.ToLower().StartsWith("cs ") == true) // cs
                        {
                            string arg = input.Substring(3);
                            Security.CS_Shortcut(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("filetext.add ") == true) // filetext
                        {
                            string arg = input.Substring(13);
                            Command.filetext_add(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("filetext.write ") == true) // filetext
                        {
                            string arg = input.Substring(15);
                            Command.filetext_write(arg);
                            check++;
                        }
                        if (input.ToLower().StartsWith("filetext.clear ") == true) // filetext
                        {
                            string arg = input.Substring(15);
                            Command.filetext_clear(arg);
                            check++;
                        }


                        else
                        {
                            if (check == 0)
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
                                                Torch.RunTimeEnvironment.BeforRun(buffer.Count, buffer, false, "shell","");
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
                                                    Console.WriteLine(i + ": " + buffer[i-1]);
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
                                        Torch.RunTimeEnvironment.Run(1, buffer, false, "shell");
                                        suggestions.Clear();
                                    }
                                }
                            }
                        }
                    }
                    break;
            }
            check = 0;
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
                string date = DateTime.Now.Year.ToString() + "/"+ DateTime.Now.Month.ToString() +"/"+ DateTime.Now.Day.ToString();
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
                prompt = prompt.Replace("@newline", Environment.NewLine);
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
        
        private static void RunLastCommand()
        {
            if (Shell_Input.Count <= 0) { }
            else
            {
                Break(Shell_Input[Shell_Input.Count-1]);
            }
        }

}
}


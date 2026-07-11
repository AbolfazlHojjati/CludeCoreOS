using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Reflection;
using System.Diagnostics;

//pkg
using CludeOS_Alpha;
using Brix;
using Torch;

namespace CludeCoreOS
{
    public class Kernel
    {
        public const string CludeCore_Version = "2.0";
        public const string Torch_Version = "0.9.1";
        public const string Break_Version = "1.7.1";
        public const string Patch_Version = "25";
        //compatibility check for restorepoint, for multipe version use >> "ver1|ver2|ver3"
        public static string RestorePoint_Compatibility_Version = "25";
        //output of command save in this
        public static string Result = "";
        //moving file address save in this
        public static string Paste = "";

        public static string Shell_Prompt;
        public static string Shell_Prompt_Color;
        public static bool Shell_Prompt_Color_Is_Random;

        public static List<string> History = new List<string>();

        public static List<string> Comment = new List<string>();
        //used only for !! system in shell
        public static List<string> Shell_Input = new List<string>();
        //every registry need to add in this lists and load method
        public static string[] Registry_List = new string[] { "prompt", "prompt_color", "start_address", "screen_w", "screen_h", "tag", "color", "cursor_size", "cursor_show", "startup", "boot_into_clude", "high_security", "error_show" };
        public static string[] Registry_Default_Value_List = new string[] { "@pwd-> ", "white", @"D:\CludeCore\Home\", "105", "25", " CludeCore OS", "not", "1", "on", "on", "off", "off", "on" };
        public static string[] Registry_Type_List = new string[] { "str", "str", "str", "int", "int", "str", "str", "int", "swt", "swt", "swt", "swt", "swt" };

        public static string[] Restore_Points_Parts = new string[] { "breakrc.tch", "error", "history", "main.zip", "reg", "result", "saved_history", "time", "ver" };

        public static string Address;
        public static string Default_Address = @"D:\CludeCore\";
        public static string Home_Address = Default_Address + @"Home\";
        public static string Core_Address = Default_Address + @"Core\";
        public static string breakrc_Address = Core_Address + @"breakrc.tch";
        public static string Registry_Address = Core_Address + @"Registry\";
        //for android remove default address and rename this to 'Default_Address' and make sure Security.Repair code is change
        private static string Android_Address = @"/storage/emulated/0/download/CludeCore/";
        public static string CludeOS_Address = Core_Address + @"CludeOS_Storage\";
        //make system exit
        public static bool on_off;

        public static int Screen_w;
        public static int Screen_h;

        //old cursor saved for 'tput' command
        public static int old_cursor_x = 0;
        public static int old_cursor_y = 0;
        public static string cursor_show;
        public static int cursor_size;
        //switchs for registry
        public static string startup_switch;
        public static string boot_into_clude_switch;
        public static string high_security_switch;
        public static string boot_status_show_switch;
        public static string error_show_switch;

        public static bool isDownloading;
        //char used in random methods
        public static string char_word = "qwertyuiopasdfghjklzxcvbnmQWERTYUIOPASDFGHJKLZXCVBNM";
        public static string char_number = "0123456789";
        public static string char_chars = "`~!@#$%^&*()-_=+[]{}|;:',.<>/?";

        public static bool Color_Is_Random;
        public static string ColorCH;
        public static string[] Color_List = new string[] { "darkblue", "darkcyan", "darkgray", "darkgreen", "darkmagenta", "darkred", "darkyellow", "blue", "cyan", "gray", "green", "magenta", "red", "white", "yellow", "random" };
        //every command added new to save in this list
        public static string[] Command_List = new string[]
        {
            "exit", "time", "date", "echo", "prompt", "color", "cd", "pwd", "clear", "ls", "hello", "version" , "ip", "tag", "beep", "paste", "wget","nslookup","tree", "scannow", "restorepoint",
             "uname", "whoami", "break", "reboot", "history", "cal", "uptime", "cboot", "touch", "copy", "figlet", "remove", "removedir", "chdrive", "dns", "torch", "restart", "repairnow", "sha1x",
               "math", "count", "rename", "makedir", "ishere", "read", "random", "space", "spell", "reverse", "timer", "move", "registry", "loop","kill", "devlist", "mem", "errorlog", "backup",
               "sleep", "run", "web", "notepad", "ping", "pipe","brix","help","info", "cs", "tput", "renamedir", "grep", "zip" , "unzip","top","wssv", "filetext", "gc", "highsecurity", "stat",
        };
        //exeption command for loop and torch
        public static string[] loop_not_run_commands = { "prompt", "reboot", "exit", "cboot", "cs", "reg", "registry", "notepad", "brix", "kill", "run", "web", "buffer" ,"restart", "restorepoint" ,"backup", "highsecurity" };
        public static string[] torch_shell_not_run_commands = { "cboot", "cs", "brix", "reg", "registry", "notepad", "pipe", "kill", "reboot", "torch", ";", "exit", "buffer" ,"restart", "restorepoint", "backup", "highsecurity" };

        public static string[] System_Variables = new string[] { "pwd" , "home", "desktop" };

        private static void Main()
        {
            //main method for boot
            Kernel.Boot();
        }
        private static void Boot()
        {
            try
            {
                //Boot System, reset every thing for successful start, use this pipeline

                //make on_off = ture ,for looping shell
                //clear color and screen, also make text colors white
                //clean list of history, comment, shell_input, and variable such as paste, result, old_cursor_xy, isdownloading
                //run garbage collector of system
                //run service 'Torch_init' to clear memory of torch programing language
                //run service 'RealTime_Scan_Repair' located in 'Security', this is most important, need to be successful or cludecore boot fail,
                //      this service make sure all system folders and file such as home\ core\ registry\ breakrc.tch\ and all reg is created 
                //run service 'Registry' such as Create, OneTimeLoad, Load to update system confings, Very Important
                //startup service checking through registry switchs and load 'breakrc.tch' script with torch
                //boot_into_clude sevice checking through registry switch to boot into old cludeos, not very important just for old days
                //run sevice 'RealTime_Protection' every turn for not supported error hapend and prevent crashes, very important for not freeze and crash
                //run 'Break Shell' 
                //Boot Successful
                on_off = true;
                Console.ResetColor();
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.White;
                History.Clear();
                Comment.Clear();
                Shell_Input.Clear();
                Paste = "";
                Result = "";
                old_cursor_x = 0;
                old_cursor_y = 0;
                isDownloading = false;
                Console.WriteLine();
                Kernel.RunGC();
                Torch.Core.Torch_init();
                Security.RealTime_Scan_Repair();
                Registry.Registry_Create();
                Registry.Registry_OneTimeLoad();
                Registry.Registry_Load();
                if (startup_switch == "on")
                {
                    Torch.Core.Startup_Load();
                }
                if (boot_into_clude_switch == "off")
                {
                    Shell.Shell_Loop();
                }
                else
                {
                    CludeOS_Alpha.Kernel.Reboot();
                }
            }
            catch (Exception e)
            {
                Security.RealTime_Protection(e.Message);
            }
        }
        public const string ver_cs = "1.1";
        public const string ver_exit = "1.0";
        public const string ver_time = "1.2";
        public const string ver_date = "1.1";
        public const string ver_echo = "2.3";
        public const string ver_prompt = "1.7";
        public const string ver_color = "1.2";
        public const string ver_cd = "1.2";
        public const string ver_pwd = "1.0";
        public const string ver_clear = "1.0";
        public const string ver_ls = "1.4";
        public const string ver_hello = "1.0";
        public const string ver_version = "1.6";
        public const string ver_ip = "1.0.AI";
        public const string ver_tag = "1.0";
        public const string ver_beep = "1.0";
        public const string ver_uname = "1.0";
        public const string ver_whoami = "1.1";
        public const string ver_reboot = "1.8";
        public const string ver_history = "1.2";
        public const string ver_cal = "1.2.AI";
        public const string ver_uptime = "1.0.AI";
        public const string ver_cboot = "1.5";
        public const string ver_touch = "1.4";
        public const string ver_copy = "1.2";
        public const string ver_figlet = "1.2";
        public const string ver_remove = "1.2";
        public const string ver_removedir = "1.3";
        public const string ver_chdrive = "1.0";
        public const string ver_math = "1.1";
        public const string ver_count = "1.3";
        public const string ver_rename = "1.2";
        public const string ver_makedir = "1.1";
        public const string ver_ishere = "1.1";
        public const string ver_read = "1.8";
        public const string ver_random = "1.6";
        public const string ver_space = "1.1";
        public const string ver_spell = "1.1";
        public const string ver_reverse = "1.0";
        public const string ver_timer = "1.0";
        public const string ver_move = "1.4";
        public const string ver_paste = "1.1";
        public const string ver_sleep = "1.0";
        public const string ver_run = "1.1";
        public const string ver_web = "1.0";
        public const string ver_notepad = "1.4";
        public const string ver_ping = "1.0.AI";
        public const string ver_pipe = "1.0";
        public const string ver_brix = "1.8";
        public const string ver_help = "1.4";
        public const string ver_info = "1.0";
        public const string ver_tput = "1.3";
        public const string ver_renamedir = "1.0";
        public const string ver_grep = "1.0.AI";
        public const string ver_zip = "1.1";
        public const string ver_unzip = "1.0";
        public const string ver_registry = "1.3";
        public const string ver_loop = "1.3";
        public const string ver_wget = "1.1";
        public const string ver_top = "1.0.AI";
        public const string ver_kill = "1.0.AI";
        public const string ver_dns = "1.0.AI";
        public const string ver_nslookup = "1.0.AI";
        public const string ver_wssv = "1.0";
        public const string ver_devlist = "1.0.AI";
        public const string ver_filetext = "1.0";
        public const string ver_tree = "1.0.AI";
        public const string ver_mem = "1.0";
        public const string ver_gc = "1.0";
        public const string ver_restart = "1.0";
        public const string ver_scannow = "1.0";
        public const string ver_errorlog = "1.0";
        public const string ver_highsecurity = "1.0";
        public const string ver_repairnow = "0.1";
        public const string ver_restorepoint = "1.0";
        public const string ver_backup = "1.0";
        public const string ver_stat = "1.0";
        public const string ver_sha1x = "1.0";

        #region System Functions
        public static void RunGC()
        {
            //garbage collector of c#
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }
        public static void Reboot()
        {
            //reboot
            Kernel.Boot();
        }
        public static void Restart()
        {
            Process.Start("cludecoreos.exe");
            exit();
        }
        public static void cboot(string os)
        {
            //setup boot for cludeos or cludecoreos  
            if (os == "cludeos")
            {
                Registry.Registry_SetRegDefault("boot_into_clude");
                CludeCoreOS.Kernel.Reboot();
            }
            else
            {
                CludeOS_Alpha.Kernel.Reboot();
            }
        }
        public static void exit()
        {
            //force exit by 2 ways 
            on_off = false;
            Environment.Exit(0);
        }
        public static void RunLastCommand()
        {
            //run last comment
            //every comamnd save to list 'shell_input' and used for located latest
            //syntax is !!
            if (Shell_Input.Count <= 0) { }
            else
            {
                Shell.Break(Shell_Input[Shell_Input.Count - 1]);
            }
        }
        public static int RandomNumberGeneratorSystem(int range1, int range2)
        {

            //this code generate random number not base of cpu speed
            //even in heavy loops always numbers is random
            if (range1 == range2)
            {
                return range1;
            }
            else
            {
                int r1, r2;
                if (range1 > range2)
                {
                    r1 = range2;
                    r2 = range1;
                }
                else
                {
                    r1 = range1;
                    r2 = range2;
                }
                int num = 0;
                byte[] randombyte = new byte[4];
                RandomNumberGenerator.Create().GetBytes(randombyte);
                int randomvalue = BitConverter.ToInt32(randombyte, 0) & int.MaxValue;
                num = r1 + (randomvalue % (r2 + 1 - r1));
                return num;
            }
        }
        public static string color_random_system()
        {
            //random color system used in os and torch
            Random rnd = new Random();
            int num = Kernel.RandomNumberGeneratorSystem(0, 13);
            switch (num)
            {
                case 0:
                    return "blue";
                case 1:
                    return "cyan";
                case 2:
                    return "darkblue";
                case 3:
                    return "darkcyan";
                case 4:
                    return "darkgray";
                case 5:
                    return "darkgreen";
                case 6:
                    return "darkmagenta";
                case 7:
                    return "darkred";
                case 8:
                    return "darkyellow";
                case 9:
                    return "gray";
                case 10:
                    return "green";
                case 11:
                    return "magenta";
                case 12:
                    return "red";
                case 13:
                    return "yellow";
                default:
                    return "not";
            }
        }
        #endregion
        #region Pipe

        private static void pipe_command(string command)
        {
            if (Result.Trim() != "")
            {
                switch (command.Trim().ToLower())
                {
                    #region command
                    case "filetext.add":
                        Command.filetext_add(Result);
                        break;
                    case "filetext.write":
                        Command.filetext_write(Result);
                        break;
                    case "filetext.clear":
                        Command.filetext_clear(Result);
                        break;
                    case "torch":
                    case ";":
                        Torch.Core.Start(Result, false);
                        break;
                    case "wssv":
                        Command.wssv(Result);
                        break;
                    case "nslookup":
                        if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                        else { Command.nslookup(Result); }
                        break;
                    case "kill":
                        if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                        else { Command.kill(Result); }
                        break;
                    case "math.sort":
                        Command.math_sort(Result);
                        break;
                    case "math.abs":
                        Command.math_abs(Result);
                        break;
                    case "math.sqrt":
                        Command.math_sqrt(Result);
                        break;
                    case "math.round":
                        Command.math_round(Result);
                        break;
                    case "math.parity":
                        Command.math_parity(Result);
                        break;
                    case "math.bmi":
                        Command.math_bmi(Result);
                        break;
                    case "math.avg":
                        Command.math_avg(Result);
                        break;
                    case "wget":
                        if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                        else { Command.wget(Result); }
                        break;
                    case "loop":
                        Command.loop(Result);
                        break;
                    case "unzip":
                        Command.unzip(Result);
                        break;
                    case "zip":
                        Command.zip(Result);
                        break;
                    case "echo":
                        Command.echo(Result);
                        break;
                    case "color":
                        Command.color(Result);
                        break;
                    case "cd":
                        Command.cd(Result);
                        break;
                    case "touch":
                        Command.touch(Result);
                        break;
                    case "copy":
                        Command.copy(Result);
                        break;
                    case "figlet":
                        Command.figlet(Result);
                        break;
                    case "remove":
                        if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                        else { Command.remove(Result); }
                        break;
                    case "removedir":
                        if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                        else { Command.removedir(Result); }
                        break;
                    case "removedir.all":
                        if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                        else { Command.removedir_all(Result); }
                        break;
                    case "chdrive":
                        Command.chdrive(Result);
                        break;
                    case "math":
                        Command.math(Result);
                        break;
                    case "count":
                        Command.count(Result);
                        break;
                    case "rename":
                        if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                        else { Command.rename(Result); }
                        break;
                    case "makedir":
                        Command.makedir(Result);
                        break;
                    case "ishere":
                        Command.ishere(Result);
                        break;
                    case "tag":
                        Command.tag(Result);
                        break;
                    case "read":
                        Command.read(Result, "not");
                        break;
                    case "beep":
                        Command.beep(Result);
                        break;
                    case "space":
                        Command.space(Result);
                        break;
                    case "spell":
                        Command.spell(Result);
                        break;
                    case "reverse":
                        Command.reverse(Result);
                        break;
                    case "timer":
                        Command.timer(Result);
                        break;
                    case "move":
                        if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                        else { Command.move(Result); }
                        break;
                    case "sleep":
                        Command.sleep(Result);
                        break;
                    case "run":
                        if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                        else { Command.run(Result); }
                        break;
                    case "web":
                        if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                        else { Command.web(Result); }
                        break;
                    case "notepad":
                        if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                        else { Command.notepad(Result); }
                        break;
                    case "ping":
                        if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                        else { Command.ping(Result); }
                        break;
                    case "version":
                    case "ver":
                        Command.version(Result);
                        break;
                    case "random":
                        Command.random(Result);
                        break;
                    case "random.text":
                        Command.random_text(Result);
                        break;
                    case "random.number":
                        Command.random_number(Result);
                        break;
                    case "random.char":
                        Command.random_char(Result);
                        break;
                    case "random.text.number":
                    case "random.number.text":
                        Command.random_text_char(Result);
                        break;
                    case "random.number.char":
                    case "random.char.number":
                        Command.random_number_char(Result);
                        break;
                    case "random.text.char":
                    case "random.char.text":
                        Command.random_text_char(Result);
                        break;
                    case "random.text.number.char":
                    case "random.text.char.number":
                    case "random.number.text.char":
                    case "random.number.char.text":
                    case "random.char.text.number":
                    case "random.char.number.text":
                        Command.random_text_number_char(Result);
                        break;
                    case "ls":
                        Command.ls(Result, "arg");
                        break;
                    case "ls.info":
                        Command.ls_info(Result, "arg");
                        break;
                    case "help":
                        Help.help(Result);
                        break;
                    case "read.end":
                        Command.read(Result, "end");
                        break;
                    case "read.start":
                        Command.read(Result, "start");
                        break;
                    case "read.line":
                        Command.read_line(Result);
                        break;
                    case "tput":
                        Command.tput(Result);
                        break;
                    default:
                    case "":
                        Error.PipeCommandNotFound(command.Trim());
                        break;
                    case "pipe":
                        Error.CantPipeInPipe();
                        break;
                    case "renamedir":
                        if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
                        else { Command.renamedir(Result); }
                        break;
                    case "grep":
                        Command.grep(Result);
                        break;
                    case "grep.outbool":
                        Command.grep_outbool(Result);
                        break;
                    case "grep.outline":
                        Command.grep_outline(Result);
                        break;
                    case "grep.outcount":
                        Command.grep_outcount(Result);
                        break;
                        #endregion
                }
            }
            else
            {
                Error.ResultIsEmpty();
            }
        }
        public static void pipe(string command)
        {
            string[] arg = command.Split(' ');
            if (arg.Length == 2)
            {
                if (arg[0].ToLower().Trim() == "addtofile")
                {
                    if (Result.Trim() != "")
                    {
                        if (Directory.Exists(Address))
                        {
                            if (File.Exists(Address + (arg[1].Trim())))
                            {
                                File.AppendAllText(Address + arg[1], Result + Environment.NewLine);
                            }
                            else
                            {
                                try
                                {
                                    File.WriteAllText(Address + arg[1].Trim(), "");
                                    File.AppendAllText(Address + arg[1], Result + Environment.NewLine);
                                }
                                catch (Exception)
                                {
                                    Error.SomethingWrong("pipe");
                                }
                            }
                        }
                        else
                        {
                            Error.AddressNotFound();
                        }
                    }
                    else
                    {
                        Error.ResultIsEmpty();
                    }
                }
                else
                {
                    if (arg[0].ToLower().Trim() == "tofile")
                    {
                        if (Result.Trim() != "")
                        {
                            if (Directory.Exists(Address))
                            {
                                if (File.Exists(Address + (arg[1].Trim())))
                                {
                                    File.WriteAllText(Address + arg[1], Result + Environment.NewLine);
                                }
                                else
                                {
                                    try
                                    {
                                        File.WriteAllText(Address + arg[1], Result + Environment.NewLine);
                                    }
                                    catch (Exception)
                                    {
                                        Error.SomethingWrong("pipe");
                                    }
                                }

                            }
                            else
                            {
                                Error.AddressNotFound();
                            }
                        }
                        else
                        {
                            Error.ResultIsEmpty();
                        }
                    }
                    else
                    {
                        Error.PipeCommandNotFound(arg[0].Trim());
                    }
                }
            }
            else
            {
                if (arg.Length == 3)
                {
                    if (arg[0].ToLower().Trim() == "from")
                    {
                        if (Directory.Exists(Address))
                        {
                            if (File.Exists(Address + (arg[1].Trim())))
                            {
                                Result = File.ReadAllText(Address + arg[1].Trim());
                                if (Result.Trim() == "") { Error.FileIsEmpty(arg[1].Trim()); }
                                else { pipe_command(arg[2].Trim()); }
                            }
                            else
                            {
                                Error.FileNotFound(arg[1].Trim());
                            }
                        }
                        else
                        {
                            Error.AddressNotFound();
                        }
                    }
                    else
                    {
                        Error.PipeCommandNotFound(arg[0].Trim());
                    }
                }
                else
                {
                    pipe_command(command.Trim());
                }
            }
        }
        #endregion
        #region Version

        public static void version()
        {
            History.Add("version");
            Console.WriteLine("CludeCore: v{0} Patch {1}", CludeCore_Version, Patch_Version);
            Console.WriteLine("Torch: v{0}", Torch_Version);
            Result = CludeCore_Version + " Patch " + Patch_Version + Environment.NewLine + Torch_Version;
            Console.WriteLine();
            Console.WriteLine("Version Notes: ");
            Console.WriteLine();
            Console.WriteLine("-.");
            Console.WriteLine();
        }
        public static void version(string name)
        {
            History.Add("version");
            string text = "";
            switch (name.Trim().ToLower())
            {
                #region command
                case "sha1x":
                    text += "v" + ver_sha1x;
                    break;
                case "stat":
                    text += "v" + ver_stat;
                    break;
                case "backup":
                case "backup.save":
                case "backup.restore":
                    text += "v" + ver_backup;
                    break;
                case "restorepoint":
                    text += "v" + ver_restorepoint;
                    break;
                case "repairnow":
                    text += "v" + ver_repairnow;
                    break;
                case "highsecurity":
                    text += "v" + ver_highsecurity;
                    break;
                case "errorlog":
                    text += "v" + ver_errorlog;
                    break;
                case "scannow":
                    text += "v" + ver_scannow;
                    break;
                case "restart":
                    text += "v" + ver_restart;
                    break;
                case "gc":
                    text += "v" + ver_gc;
                    break;
                case "mem":
                    text += "v" + ver_mem;
                    break;
                case "tree":
                    text += "v" + ver_tree;
                    break;
                case "filetext":
                case "filetext.add":
                case "filetext.write":
                case "filetext.clear":
                    text += "v" + ver_filetext;
                    break;
                case "torch":
                    text += "v" + Torch_Version;
                    break;
                case "devlist":
                    text += "v" + ver_devlist;
                    break;
                case "wssv":
                    text += "v" + ver_wssv;
                    break;
                case "nslookup":
                    text += "v" + ver_nslookup;
                    break;
                case "dns":
                    text += "v" + ver_dns;
                    break;
                case "kill":
                    text += "v" + ver_kill;
                    break;
                case "top":
                    text += "v" + ver_top;
                    break;
                case "wget":
                    text += "v" + ver_wget;
                    break;
                case "loop":
                    text += "v" + ver_loop;
                    break;
                case "registry":
                case "registry.default":
                case "reg":
                case "reg.default":
                    text += "v" + ver_registry;
                    break;
                case "unzip":
                    text += "v" + ver_unzip;
                    break;
                case "zip":
                    text += "v" + ver_zip;
                    break;
                case "grep":
                case "grep.outbool":
                case "grep.outline":
                case "grep.outcount":
                    text += "v" + ver_grep;
                    break;
                case "renamedir":
                    text += "v" + ver_renamedir;
                    break;
                case "tput":
                    text += "v" + ver_tput;
                    break;
                case "cs":
                    text += "v" + ver_cs;
                    break;
                case "info":
                    text += "v" + ver_info;
                    break;
                case "help":
                    text += "v" + ver_help;
                    break;
                case "break":
                case "breakshell":
                case "shell":
                    text += "v" + Break_Version;
                    break;
                case "clude":
                case "cludecore":
                case "cludecoreos":
                case "cludecore os":
                    text += "v" + CludeCore_Version;
                    break;
                case "patch":
                case "cludepatch":
                case "cludecorepatch":
                    text += Patch_Version;
                    break;
                case "exit":
                    text += "v" + ver_exit;
                    break;
                case "time":
                    text += "v" + ver_time;
                    break;
                case "date":
                    text += "v" + ver_date;
                    break;
                case "echo":
                    text += "v" + ver_echo;
                    break;
                case "prompt":
                    text += "v" + ver_prompt;
                    break;
                case "color":
                case "color.clear":
                    text += "v" + ver_color;
                    break;
                case "cd":
                    text += "v" + ver_cd;
                    break;
                case "pwd":
                    text += "v" + ver_pwd;
                    break;
                case "clear":
                    text += "v" + ver_clear;
                    break;
                case "ls":
                case "ls.info":
                    text += "v" + ver_ls;
                    break;
                case "hello":
                    text += "v" + ver_hello;
                    break;
                case "version":
                case "ver":
                case "version.changelog":
                case "ver.changelog":
                    text += "v" + ver_version;
                    break;
                case "ip":
                    text += "v" + ver_ip;
                    break;
                case "tag":
                    text += "v" + ver_tag;
                    break;
                case "beep":
                    text += "v" + ver_beep;
                    break;
                case "paste":
                    text += "v" + ver_paste;
                    break;
                case "uname":
                    text += "v" + ver_uname;
                    break;
                case "whoami":
                    text += "v" + ver_whoami;
                    break;
                case "reboot":
                    text += "v" + ver_reboot;
                    break;
                case "history":
                case "history.save":
                case "history.clear":
                    text += "v" + ver_history;
                    break;
                case "cal":
                    text += "v" + ver_cal;
                    break;
                case "uptime":
                    text += "v" + ver_uptime;
                    break;
                case "cboot":
                    text += "v" + ver_cboot;
                    break;
                case "touch":
                    text += "v" + ver_touch;
                    break;
                case "copy":
                    text += "v" + ver_copy;
                    break;
                case "figlet":
                    text += "v" + ver_figlet;
                    break;
                case "remove":
                    text += "v" + ver_remove;
                    break;
                case "removedir":
                case "removedir.all":
                    text += "v" + ver_removedir;
                    break;
                case "chdrive":
                    text += "v" + ver_chdrive;
                    break;
                case "math":
                case "math.avg":
                case "math.bmi":
                case "math.parity":
                case "math.round":
                case "math.sqrt":
                case "math.abs":
                case "math.sort":
                    text += "v" + ver_math;
                    break;
                case "count":
                    text += "v" + ver_count;
                    break;
                case "rename":
                    text += "v" + ver_rename;
                    break;
                case "makedir":
                    text += "v" + ver_makedir;
                    break;
                case "ishere":
                    text += "v" + ver_ishere;
                    break;
                case "read":
                case "read.end":
                case "read.start":
                case "read.line":
                    text += "v" + ver_read;
                    break;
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
                    text += "v" + ver_random;
                    break;
                case "space":
                    text += "v" + ver_space;
                    break;
                case "spell":
                    text += "v" + ver_spell;
                    break;
                case "reverse":
                    text += "v" + ver_reverse;
                    break;
                case "timer":
                    text += "v" + ver_timer;
                    break;
                case "move":
                    text += "v" + ver_move;
                    break;
                case "sleep":
                    text += "v" + ver_sleep;
                    break;
                case "run":
                    text += "v" + ver_run;
                    break;
                case "web":
                    text += "v" + ver_web;
                    break;
                case "notepad":
                    text += "v" + ver_notepad;
                    break;
                case "ping":
                    text += "v" + ver_ping;
                    break;
                case "pipe":
                    text += "v" + ver_pipe;
                    break;
                case "brix":
                    text += "v" + ver_brix;
                    break;
                default:
                case "":
                    Error.VersionNotFound(name.Trim());
                    break;
                    #endregion
            }
            Console.WriteLine(text);
            Result = text;
        }

        public static void ver()
        {
            History.Add("version");
            Console.WriteLine("CludeCore: v{0} Patch {1}", CludeCore_Version, Patch_Version);
            Console.WriteLine("Torch: v{0}", Torch_Version);
            Result = CludeCore_Version + " Patch " + Patch_Version + Environment.NewLine + Torch_Version;
        }
        public static void version_changelog()
        {
            History.Add("version");
            Assembly assembly = Assembly.GetExecutingAssembly();
            Stream stream = assembly.GetManifestResourceStream("CludeCoreOS.changelog.txt");
            StreamReader reader = new StreamReader(stream);
            string changelog = reader.ReadToEnd();
            reader.Close();
            stream.Close();
            Console.WriteLine(changelog);
        }
        #endregion
    }
    public class Registry : Kernel
    {
        public static void Registry_Load()
        {
            //registry load set this registry value after every changes
            //all regisrty added need to register in 'load' or 'onetimeload'
            #region prompt
            Shell_Prompt = File.ReadAllText(Registry_Address + "prompt");
            #endregion
            #region prompt color
            Shell_Prompt_Color = File.ReadAllText(Registry_Address + "prompt_color").Trim().ToLower();
            switch (Shell_Prompt_Color)
            {
                #region colors
                case "blue":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "blue";
                    break;
                case "cyan":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "cyan";
                    break;
                case "darkblue":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "darkblue";
                    break;
                case "darkcyan":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "darkcyan";
                    break;
                case "darkgray":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "darkgray";
                    break;
                case "darkgreen":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "darkgreen";
                    break;
                case "darkmagenta":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "darkmagenta";
                    break;
                case "darkred":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "darkred";
                    break;
                case "darkyellow":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "darkyellow";
                    break;
                case "gray":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "gray";
                    break;
                case "green":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "green";
                    break;
                case "magenta":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "magenta";
                    break;
                case "red":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "red";
                    break;
                case "white":
                case "":
                default:
                    Registry_SetRegDefault("prompt_color");
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "white";
                    break;
                case "yellow":
                    Shell_Prompt_Color_Is_Random = false;
                    Shell_Prompt_Color = "yellow";
                    break;
                case "random":
                    Shell_Prompt_Color_Is_Random = true;
                    break;
                    #endregion
            }
            #endregion
            #region screen
            try
            {
                Screen_w = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_w").Trim());
            }
            catch (FormatException) { Registry_SetRegDefault("screen_w"); Screen_w = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_w")); }
            try
            {
                Screen_h = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_h").Trim());
            }
            catch (FormatException) { Registry_SetRegDefault("screen_h"); Screen_h = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_h")); }

            if (Screen_w >= 1 && Screen_w <= Console.LargestWindowWidth) { } else { Registry_SetRegDefault("screen_w"); Screen_w = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_w")); }
            if (Screen_h >= 1 && Screen_h <= Console.LargestWindowHeight) { } else { Registry_SetRegDefault("screen_h"); Screen_h = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_h")); }
            Console.WindowWidth = Screen_w;
            Console.WindowHeight = Screen_h;
            #endregion
            #region tag
            Console.Title = File.ReadAllText(Registry_Address + "tag");
            #endregion
            #region color
            ColorCH = File.ReadAllText(Registry_Address + "color").Trim().ToLower();
            switch (ColorCH)
            {
                #region colors
                case "blue":
                    Color_Is_Random = false;
                    ColorCH = "blue";
                    break;
                case "cyan":
                    Color_Is_Random = false;
                    ColorCH = "cyan";
                    break;
                case "darkblue":
                    Color_Is_Random = false;
                    ColorCH = "darkblue";
                    break;
                case "darkcyan":
                    Color_Is_Random = false;
                    ColorCH = "darkcyan";
                    break;
                case "darkgray":
                    Color_Is_Random = false;
                    ColorCH = "darkgray";
                    break;
                case "darkgreen":
                    Color_Is_Random = false;
                    ColorCH = "darkgreen";
                    break;
                case "darkmagenta":
                    Color_Is_Random = false;
                    ColorCH = "darkmagenta";
                    break;
                case "darkred":
                    Color_Is_Random = false;
                    ColorCH = "darkred";
                    break;
                case "darkyellow":
                    Color_Is_Random = false;
                    ColorCH = "darkyellow";
                    break;
                case "gray":
                    Color_Is_Random = false;
                    ColorCH = "gray";
                    break;
                case "green":
                    Color_Is_Random = false;
                    ColorCH = "green";
                    break;
                case "magenta":
                    Color_Is_Random = false;
                    ColorCH = "magenta";
                    break;
                case "red":
                    Color_Is_Random = false;
                    ColorCH = "red";
                    break;
                case "white":
                    Color_Is_Random = false;
                    ColorCH = "white";
                    break;
                case "yellow":
                    Color_Is_Random = false;
                    ColorCH = "yellow";
                    break;
                case "random":
                    Color_Is_Random = true;
                    break;
                case "not":
                case "":
                default:
                    Registry_SetRegDefault("color");
                    Color_Is_Random = false;
                    ColorCH = "not";
                    break;
                    #endregion
            }
            #endregion
            #region cursor size
            try
            {
                cursor_size = Convert.ToInt32(File.ReadAllText(Registry_Address + "cursor_size").Trim());
            }
            catch (FormatException) { Registry_SetRegDefault("cursor_size"); cursor_size = Convert.ToInt32(File.ReadAllText(Registry_Address + "cursor_size")); }
            if (cursor_size >= 1 && cursor_size <= 100) { } else { Registry_SetRegDefault("cursor_size"); cursor_size = Convert.ToInt32(File.ReadAllText(Registry_Address + "cursor_size")); }
            #endregion
            #region cursor show
            cursor_show = File.ReadAllText(Registry_Address + "cursor_show").Trim().ToLower();
            switch (cursor_show)
            {
                case "on":
                case "1":
                case "true":
                case "t":
                case "y":
                case "yes":
                case "":
                default:
                    Registry_SetRegDefault("cursor_show");
                    cursor_show = "true";
                    break;
                case "off":
                case "0":
                case "false":
                case "f":
                case "n":
                case "no":
                    cursor_show = "false";
                    break;
            }
            Console.CursorSize = cursor_size;
            Console.CursorVisible = Convert.ToBoolean(cursor_show);
            #endregion
            #region high security
            high_security_switch = File.ReadAllText(Registry_Address + "high_security").Trim().ToLower();
            switch (high_security_switch)
            {
                case "on":
                case "1":
                case "true":
                case "t":
                case "y":
                case "yes":
                    high_security_switch = "on";
                    break;
                case "off":
                case "0":
                case "false":
                case "f":
                case "n":
                case "no":
                case "":
                default:
                    Registry_SetRegDefault("high_security");
                    high_security_switch = "off";
                    break;
            }

            #endregion
            #region error_show
            error_show_switch = File.ReadAllText(Registry_Address + "error_show").Trim().ToLower();
            switch (error_show_switch)
            {
                case "on":
                case "1":
                case "true":
                case "t":
                case "y":
                case "yes":
                case "":
                default:
                    Registry_SetRegDefault("error_show");
                    error_show_switch = "on";
                    break;
                case "off":
                case "0":
                case "false":
                case "f":
                case "n":
                case "no":
                    error_show_switch = "off";
                    break;
            }
            #endregion
        }
        public static void Registry_OneTimeLoad()
        {
            //registry load set this registry value after boot onetime
            //all regisrty added need to register in 'load' or 'onetimeload'
            #region address
            Address = File.ReadAllText(Registry_Address + "start_address").Trim();
            if (Directory.Exists(Address) == true && Address != "") { } else { Registry_SetRegDefault("start_address"); Address = File.ReadAllText(Registry_Address + "start_address"); }
            #endregion
            #region startup
            startup_switch = File.ReadAllText(Registry_Address + "startup").Trim().ToLower();
            switch (startup_switch)
            {
                case "on":
                case "1":
                case "true":
                case "t":
                case "y":
                case "yes":
                case "":
                default:
                    Registry_SetRegDefault("startup");
                    startup_switch = "on";
                    break;
                case "off":
                case "0":
                case "false":
                case "f":
                case "n":
                case "no":
                    startup_switch = "off";
                    break;
            }
            #endregion
            #region boot into clude
            boot_into_clude_switch = File.ReadAllText(Registry_Address + "boot_into_clude").Trim().ToLower();
            switch (boot_into_clude_switch)
            {
                case "on":
                case "1":
                case "true":
                case "t":
                case "y":
                case "yes":
                    boot_into_clude_switch = "on";
                    break;
                case "":
                default:
                case "off":
                case "0":
                case "false":
                case "f":
                case "n":
                case "no":
                    Registry_SetRegDefault("boot_into_clude");
                    boot_into_clude_switch = "off";
                    break;
            }
            #endregion
        }

        public static void Registry_Create()
        {
            //checking all registry file is exist or not
            //if exist pass
            //if not exist created them with default values located in list
            Registry_Repair();
            foreach (var reg in Registry_List)
            {
                if (File.Exists(Registry_Address + reg)) { }
                else
                {
                    Registry_SetRegDefault(reg);
                }
            }
        }

        public static void Registry_Repair()
        {
            //check registry folder is exist or not
            //if exist pass
            //if not exist created 
            //also check on bug exeption
            if (File.Exists(Core_Address + "registry")) { File.Delete(Core_Address + "registry"); }
            if (Directory.Exists(Registry_Address)) { }
            else { Security.Repair(Registry_Address); }
        }
        public static void Registry_SetRegDefault(string reg_name)
        {
            //set default value of entered registry
            //'Registry_Default_Value_List[Array.IndexOf(Registry_List, reg_name)]' this part get output of default value by only name of registry
            Registry_Repair();
            File.WriteAllText(Registry_Address + reg_name, Registry_Default_Value_List[Array.IndexOf(Registry_List, reg_name)]);
        }

        public static void Registry_Add(string reg_name, string value)
        {
            //for change registry values
            File.WriteAllText(Registry_Address + reg_name.Trim().ToLower(), value);
        }
        public static void Registry_AllDefaultTool()
        {
            //make all registry value to default by list
            for (int i = 0; i < Registry_List.Length; i++)
            {
                File.WriteAllText(Registry_Address + Registry_List[i], Registry_Default_Value_List[i]);
            }
            Registry_Load();
        }
        public static void Registry_EditorDefaultAll()
        {   //this is only used by shell
            History.Add("registry");
            Registry_AllDefaultTool();
        }
        private static void banner_registry()
        {
            #region banner
            Console.Clear();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            if (Console.WindowWidth == 211)
            {
                Console.WriteLine("                                                                                                     Registry                                                                                                     ");
            }
            else
            {
                string space1 = "";
                for (int i = 1; i <= (int)(Console.WindowWidth / 2); i++)
                {
                    space1 += " ";
                }
                string space2 = "";
                for (int i = 1; i <= (int)(Console.WindowWidth / 2) - 5; i++)
                {
                    space2 += " ";
                }
                Console.Write(space1 + "Registry" + space2); Console.WriteLine();
            }
            Console.ResetColor();
            #endregion
        }

        public static void Registry_Editor(string input)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("registry");
                Registry_Create();
                string[] arg = input.Trim().Split(new[] { ' ' }, 2);
                if (arg.Length == 2)
                {
                    string reg_name = arg[0].Trim().ToLower();
                    string value = arg[1];
                    if (Registry_List.Contains(reg_name) == true)
                    {
                        //this part just for change value of registry
                        Registry_Add(reg_name, value);
                        Registry_Load();
                    }
                    else
                    {
                        if (reg_name == "default")
                        {
                            //this part just for set default value for registry
                            #region default
                            reg_name = value.Trim().ToLower();
                            if (Registry_List.Contains(reg_name) == true)
                            {
                                int index = Array.IndexOf(Registry_List, reg_name);
                                Registry_Add(reg_name, Registry_Default_Value_List[index]);
                                Registry_Load();
                            }
                            else
                            {
                                Error.RegistryNotFound();
                            }
                            #endregion
                        }
                        else if (reg_name == "export")
                        {
                            //this part just for exporting all regisrty to one single file
                            #region export
                            //
                            value = value.Trim();
                            //make sure name always end with '.creg'

                            if (value.EndsWith(".creg")) { }
                            else { value = value + ".creg"; }
                            if (value.Replace(".creg", "") != "")
                            {
                                try
                                {
                                    if (!File.Exists(Address + value))
                                    {
                                        File.WriteAllText(Address + value, "");
                                        foreach (var item in Registry_List)
                                        {
                                            File.AppendAllText(Address + value, File.ReadAllText(Registry_Address + item) + Environment.NewLine);
                                        }
                                        Registry_Load();
                                    }
                                    else
                                    {
                                        Error.FileWithSameName();
                                    }
                                }
                                catch (IOException)
                                {
                                    Error.EnterFilenameNotDirectory();
                                }
                                catch (NotSupportedException)
                                {        
                                    Error.NamingProblem();
                                }
                                catch (ArgumentException)
                                {
                                    Error.NamingProblem();
                                }
                            }
                            else
                            {
                                Error.PleaseEnterName();
                            }
                            #endregion
                        }
                        else if (reg_name == "import")
                        {
                            //this part just for import registry file to system
                            #region import
                            value = value.Trim();
                            if (value != "")
                            {
                                if (File.Exists(Address + value))
                                {
                                    if (value.EndsWith(".creg"))
                                    {
                                        List<string> reg_in_file = new List<string>();
                                        reg_in_file.AddRange(File.ReadAllLines(Address + value));
                                        if (reg_in_file.Count == Registry_List.Length)
                                        {
                                            for (int i = 0; i < reg_in_file.Count; i++)
                                            {
                                                Registry_Add(Registry_List[i], reg_in_file[i]);
                                            }
                                            Registry_Load();
                                        }
                                        else
                                        {
                                            Error.RegistryIsBroken();
                                        }
                                    }
                                    else
                                    {
                                        Error.FormatNotSupported();
                                    }
                                }
                                else
                                {
                                    Error.FileNotFound(value);
                                }
                            }
                            else
                            {
                                Error.PleaseEnterName();
                            }
                            #endregion
                        }
                        else
                        {
                            Error.RegistryNotFound();
                        }
                    }
                }
                else
                {
                    Error.BadUsage("registry");
                }
            }
        }

        public static void Registry_Editor(int pointer)
        {
            //interactive menu for registry like grub
            Console.ResetColor();
            History.Add("registry");
            Registry_Create();
            Registry_Load();
            on_off = false;
            while (on_off == false)
            {
                //banners system
                banner_registry();
                Console.WriteLine("Name                   Type                Value     ");
                string line = "";
                for (int i = 0; i < Console.WindowWidth - 1; i++)
                {
                    line += "-";
                }
                Console.WriteLine(line);
                Console.WriteLine();
                List<string> value = new List<string>();
                for (int i = 0; i < Registry_List.Length; i++)
                {
                    value.Add(File.ReadAllText(Registry_Address + Registry_List[i]));
                    string space = "";
                    for (int j = 1; j <= 18 - Registry_List[i].Length; j++)
                    {
                        space += " ";
                    }
                    if (pointer == i)
                    {
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.Write(Registry_List[i]);
                        Console.ResetColor();
                        Console.Write(space + "      " + Registry_Type_List[i] + "                 " + value[i]);
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine(Registry_List[i] + space + "      " + Registry_Type_List[i] + "                 " + value[i]);
                    }
                }
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("Use The Arrow Keys To Select Which Registry Is Highlighted.");
                Console.WriteLine("Press 'Enter' To Set Value Of Highlighted Registry.");
                Console.WriteLine("Press 'F' To Set All Registry To Default Valuse.");
                Console.WriteLine("Press 'E' To Export Registry To File.");
                Console.WriteLine("Press 'I' To Import Registry File.");
                Console.WriteLine("Press 'Q' To Exit.");
                Console.WriteLine();
                Console.SetCursorPosition(0, 0);
                Console.CursorVisible = false;
                string input = Console.ReadKey().Key.ToString().Trim();
                if (input == ConsoleKey.Enter.ToString())
                {
                    //this part just for change value of registry
                    #region set registry
                    Registry_Create();
                    Console.CursorVisible = true;
                    banner_registry();
                    Console.WriteLine();
                    Console.WriteLine("Current Value: " + File.ReadAllText(Registry_Address + Registry_List[pointer]));
                    Console.WriteLine("Default Value: " + Registry_Default_Value_List[Array.IndexOf(Registry_List, Registry_List[pointer])]);
                    Console.WriteLine("Registry Type: " + Registry_Type_List[Array.IndexOf(Registry_List, Registry_List[pointer])]);
                    Console.WriteLine();
                    Console.Write("Set Value For '{0}': ", Registry_List[pointer]);
                    string value_of_reg = Console.ReadLine();
                    Registry_Create();
                    File.WriteAllText(Registry_Address + Registry_List[pointer], value_of_reg);
                    Registry_Load();
                    on_off = true;
                    Console.Clear();
                    Console.WriteLine();
                    #endregion
                }
                else if (input == ConsoleKey.DownArrow.ToString())
                {
                    if (pointer + 1 >= Registry_List.Length) { }
                    else { pointer = pointer + 1; }
                }
                else if (input == ConsoleKey.UpArrow.ToString())
                {
                    if (pointer - 1 <= -1) { }
                    else { pointer = pointer - 1; }
                }
                else if (input == ConsoleKey.F.ToString())
                {
                    //this part just for set default value for all registry
                    #region all default
                    Registry_Create();
                    Registry_AllDefaultTool();
                    on_off = true;
                    Console.Clear();
                    Console.WriteLine();
                    Registry_Load();
                    #endregion
                }
                else if (input == ConsoleKey.Q.ToString())
                {
                    #region exit
                    Registry_Create();
                    on_off = true;
                    Console.Clear();
                    Console.WriteLine();
                    Registry_Load();
                    #endregion
                }
                else if (input == ConsoleKey.E.ToString())
                {
                    //this part just for exporting all regisrty to one single file
                    #region export
                    Registry_Create();
                    Console.CursorVisible = true;
                    banner_registry();
                    Console.WriteLine();
                    Console.Write("Enter Name For Export Registry: ");
                    string ex_name = Console.ReadLine().Trim();
                    if (ex_name.Replace(".creg", "") != "")
                    {
                        if (ex_name.EndsWith(".creg")) { }
                        else { ex_name = ex_name + ".creg"; }
                        if (ex_name != "")
                        {
                            try
                            {
                                Registry_Create();
                                if (!File.Exists(Address + ex_name))
                                {
                                    File.WriteAllText(Address + ex_name, "");
                                    foreach (var item in Registry_List)
                                    {
                                        File.AppendAllText(Address + ex_name, File.ReadAllText(Registry_Address + item) + Environment.NewLine);
                                    }
                                    on_off = true;
                                    Console.Clear();
                                    Console.WriteLine();
                                    Registry_Load();
                                }
                                else
                                {
                                    on_off = true;
                                    Console.Clear();
                                    Console.WriteLine();
                                    Registry_Load();
                                    Error.FileWithSameName();
                                }
                            }
                            catch (IOException)
                            {
                                on_off = true;
                                Console.Clear();
                                Console.WriteLine();
                                Registry_Load();
                                Error.EnterFilenameNotDirectory();
                            }
                            catch (NotSupportedException)
                            {
                                on_off = true;
                                Console.Clear();
                                Console.WriteLine();
                                Registry_Load();
                                Error.NamingProblem();
                            }
                            catch (ArgumentException)
                            {
                                on_off = true;
                                Console.Clear();
                                Console.WriteLine();
                                Registry_Load();
                                Error.NamingProblem();
                            }
                        }
                        else
                        {
                            on_off = true;
                            Console.Clear();
                            Console.WriteLine();
                            Registry_Load();
                            Error.PleaseEnterName();
                        }
                    }
                    else
                    {
                        on_off = true;
                        Console.Clear();
                        Console.WriteLine();
                        Registry_Load();
                        Error.PleaseEnterName();
                    }
                    #endregion
                }
                else if (input == ConsoleKey.I.ToString())
                {
                    //this part just for import registry file to system
                    #region import
                    Registry_Create();
                    Console.CursorVisible = true;
                    banner_registry();
                    Console.WriteLine();
                    string[] files = Directory.GetFiles(Address);
                    int check = 0;
                    foreach (var item in files)
                    {
                        if (item.Trim().EndsWith(".creg"))
                        {
                            check++;
                        }
                    }
                    if (check != 0)
                    {
                        Console.WriteLine("Exports:");
                        foreach (var item in files)
                        {
                            if (item.Trim().EndsWith(".creg"))
                            {
                                Console.WriteLine("-" + Path.GetFileName(item));
                            }
                        }
                        Console.WriteLine();
                        Console.Write("Enter Name Of Exported Registry: ");
                        string ex_name = Console.ReadLine().Trim();
                        if (ex_name != "")
                        {
                            if (File.Exists(Address + ex_name))
                            {
                                if (ex_name.EndsWith(".creg"))
                                {
                                    List<string> reg_in_file = new List<string>();
                                    reg_in_file.AddRange(File.ReadAllLines(Address + ex_name));
                                    if (reg_in_file.Count == Registry_List.Length)
                                    {
                                        Registry_Create();
                                        for (int i = 0; i < reg_in_file.Count; i++)
                                        {
                                            Registry_Add(Registry_List[i], reg_in_file[i]);
                                        }
                                        on_off = true;
                                        Console.Clear();
                                        Console.WriteLine();
                                        Registry_Load();
                                    }
                                    else
                                    {
                                        on_off = true;
                                        Console.Clear();
                                        Console.WriteLine();
                                        Registry_Load();
                                        Error.RegistryIsBroken();
                                    }
                                }
                                else
                                {
                                    on_off = true;
                                    Console.Clear();
                                    Console.WriteLine();
                                    Registry_Load();
                                    Error.FormatNotSupported();
                                }
                            }
                            else
                            {
                                on_off = true;
                                Console.Clear();
                                Console.WriteLine();
                                Registry_Load();
                                Error.FileNotFound(ex_name);
                            }
                        }
                        else
                        {
                            on_off = true;
                            Console.Clear();
                            Console.WriteLine();
                            Registry_Load();
                            Error.PleaseEnterName();
                        }
                    }
                    else
                    {
                        on_off = true;
                        Console.Clear();
                        Console.WriteLine();
                        Registry_Load();
                        Error.NoExportedFileFound(Address);
                    }
                    #endregion
                }
                else
                {
                    continue;
                }
            }
        }
    }





















}
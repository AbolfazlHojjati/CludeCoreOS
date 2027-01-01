using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace CludeCoreOS
{
    public class Kernel
    {
        public const string CludeCore_Version = "2.0";
        public const string Break_Version = "2.0.3";
        public const string Patch_Version = "29";

        public static string RestorePoint_Compatibility_Version = "26|27|28|29";

        public static string Result = "";

        public static string Paste = "";

        public static string Shell_Prompt;
        public static string Shell_Prompt_Color;
        public static bool Shell_Prompt_Color_Is_Random;

        public static List<string> History = new List<string>();

        public static List<string> Comment = new List<string>();

        public static string ShellLastInput;
       
        public static string[] Restore_Points_Parts = new string[] { "breakrc.tch", "error", "history", "main.zip", "reg", "result", "saved_history", "time", "ver" };

        public static string Address;
        private static string Android_Address = @"/storage/emulated/0/download/CludeCore/";
        public static string Default_Address = OperatingSystem.IsAndroid() ? Android_Address : @"C:\CludeCore\";
        public static string Home_Address = Default_Address + "Home" + Path.DirectorySeparatorChar;
        public static string Core_Address = Default_Address + "Core" + Path.DirectorySeparatorChar;
        public static string breakrc_Address = Core_Address + "breakrc.tch";
        public static string Registry_Address = Core_Address + "Registry" + Path.DirectorySeparatorChar;

        public static bool on_off;

        public static int Screen_w;
        public static int Screen_h;

        public static int old_cursor_x = 0;
        public static int old_cursor_y = 0;
        public static string cursor_show;
        public static int cursor_size;

        public static string startup_switch;
        public static string boot_into_clude_switch;
        public static string high_security_switch;
        public static string boot_status_show_switch;
        public static string error_show_switch;

        public static bool isDownloading;
        public static readonly HttpClient client = new HttpClient();

        public static string char_word = "qwertyuiopasdfghjklzxcvbnmQWERTYUIOPASDFGHJKLZXCVBNM";
        public static string char_number = "0123456789";
        public static string char_chars = "`~!@#$%^&*()-_=+[]{}|;:',.<>/?";

        public static bool Color_Is_Random;
        public static string ColorCH;
        public static string[] Color_List = new string[] { "darkblue", "darkcyan", "darkgray", "darkgreen", "darkmagenta", "darkred", "darkyellow", "blue", "cyan", "gray", "green", "magenta", "red", "white", "yellow", "random" };

        public static string[] Registry_List = new string[] { "prompt", "prompt_color", "start_address", "screen_w", "screen_h", "tag", "color", "cursor_size", "cursor_show", "startup", "high_security", "error_show" };
        public static string[] Registry_Default_Value_List = new string[] { "@pwd-> ", "white", Home_Address, "105", "25", " CludeCore OS", "not", "1", "on", "on", "off", "on" };
        public static string[] Registry_Type_List = new string[] { "str", "str", "str", "int", "int", "str", "str", "int", "swt", "swt", "swt", "swt" };


        public static List<string> Command_List = Help.Entries.Select(cmd => cmd.Name).ToList();

        public static string[] LoopBlockedCommands = { "prompt", "reboot", "exit", "cs", "reg", "registry", "notepad", "brix", "kill", "run", "web", "buffer" ,"restart", "restorepoint" ,"backup", "highsecurity", "!!" };
        public static string[] TorchShellBlockedCommands = { "cs", "brix", "reg", "registry", "notepad", "kill", "reboot", "torch", ";", "exit", "buffer" ,"restart", "restorepoint", "backup", "highsecurity", "!!" };
        public static string[] Reserved_System_Variables = new string[] { "pwd" , "home", "desktop", "result" };
        public static string[] ProtectedPath = new string[] { Default_Address, Home_Address, Core_Address, breakrc_Address, Registry_Address, (Core_Address + "error.txt"), (Core_Address + "history.txt")};

        private static void Main()
        {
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
                //run command 'Torch_Update' for updating torch to get cludecore specific methods,helps and rules
                //run service 'Torch_init' to clear memory of torch programing language
                //run service 'Torch_InitializeTorchCallbacks' to configure the torch runtime.
                //run service 'RealTime_Scan_Repair' located in 'Security', this is most important, need to be successful or cludecore boot fail,
                //      this service make sure all system folders and file such as home\ core\ registry\ breakrc.tch\ and all reg is created 
                //run service 'Registry' such as Create, OneTimeLoad, Load to update system confings, Very Important
                //startup service checking through registry switchs and load 'breakrc.tch' script with torch
                //run sevice 'RealTime_Protection' every turn for not supported error hapend and prevent crashes, very important for not freeze and crash
                //run 'Break Shell' 
                //Boot Successful
                on_off = true;
                Console.ResetColor();
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.White;
                History.Clear();
                Comment.Clear();
                ShellLastInput = "";
                Paste = "";
                Result = "";
                old_cursor_x = 0;
                old_cursor_y = 0;
                isDownloading = false;
                Console.WriteLine();
                Kernel.RunGC();
                Kernel.Torch_Update();
                Torch.Core.Torch_init();
                Kernel.Torch_InitializeTorchCallbacks();             
                Security.RealTime_Scan_Repair();
                Registry.Registry_Create();
                Registry.Registry_OneTimeLoad();
                Registry.Registry_Load();

                if (startup_switch == "on")
                {
                    Kernel.Startup_Load();
                }
                Shell.Shell_Loop();
            }
            catch (Exception e)
            {
                Security.RealTime_Protection(e.Message);
            }
        }
        public const string ver_brix = "1.9";
        public const string ver_backup = "1.1";
        public const string ver_beep = "1.1";

        public const string ver_cs = "1.3";
        public const string ver_cal = "1.2.AI";
        public const string ver_cd = "1.4";
        public const string ver_chdrive = "1.0";
        public const string ver_clear = "1.0";
        public const string ver_color = "1.2";
        public const string ver_copy = "1.3";
        public const string ver_count = "3.0";
        
        public const string ver_date = "1.2";
        public const string ver_devlist = "1.0.AI";
        public const string ver_dns = "1.0.AI";

        public const string ver_echo = "3.0";
        public const string ver_exit = "1.0";
        public const string ver_errorlog = "1.0";

        public const string ver_figlet = "1.2";
        public const string ver_filetext = "1.2";
        public const string ver_find = "1.0";

        public const string ver_gc = "1.0";
        public const string ver_grep = "1.0.AI";

        public const string ver_hello = "1.0";
        public const string ver_highsecurity = "1.0";
        public const string ver_history = "1.2";
        public const string ver_help = "2.0";

        public const string ver_info = "1.2";
        public const string ver_ip = "1.0.AI";
        public const string ver_ishere = "1.2";

        public const string ver_kill = "1.1.AI";

        public const string ver_ls = "1.5";
        public const string ver_loop = "1.3";

        public const string ver_makedir = "1.1";
        public const string ver_math = "1.3";
        public const string ver_mem = "1.0";
        public const string ver_move = "1.4";

        public const string ver_notepad = "1.4";
        public const string ver_nslookup = "1.0.AI";

        public const string ver_prompt = "1.7";
        public const string ver_pwd = "1.0";
        public const string ver_ping = "1.0.AI";
        public const string ver_paste = "1.1";

        public const string ver_random = "1.6";
        public const string ver_read = "1.8";
        public const string ver_remove = "1.2";
        public const string ver_removedir = "1.4";
        public const string ver_rename = "1.2";
        public const string ver_renamedir = "1.0";
        public const string ver_reboot = "1.8";
        public const string ver_restart = "1.0";
        public const string ver_repairnow = "0.1";
        public const string ver_restorepoint = "1.0";
        public const string ver_run = "1.2";
        public const string ver_registry = "1.4";

        public const string ver_scannow = "1.0";
        public const string ver_stat = "1.1";
        public const string ver_hash64 = "1.1";
        public const string ver_sleep = "1.0";


        public const string ver_tag = "1.0";
        public const string ver_time = "1.3";
        public const string ver_touch = "1.4";
        public const string ver_tput = "1.3";
        public const string ver_top = "1.0.AI";
        public const string ver_tree = "1.0.AI";

        public const string ver_uname = "1.0";
        public const string ver_uptime = "1.0.AI";
        public const string ver_unzip = "1.0";

        public const string ver_version = "1.6";

        public const string ver_whoami = "1.1";
        public const string ver_web = "1.1";
        public const string ver_wget = "2.0.AI";
        public const string ver_wssv = "1.1.AI";

        public const string ver_zip = "1.1";

      
        
        public static void Torch_InitializeTorchCallbacks()
        {
            Torch.Core.Required_ExecuteShell = input => Shell.Break(input);
            Torch.Core.Required_GetCurrentAddress = () => Kernel.Address;
            Torch.Core.Optional_GetShellRules = () => Kernel.TorchShellBlockedCommands;
            Torch.Core.Optional_ShellCommandNotFoundErrorHandler = input => Error.Command_Not_Found(input);           
            Torch.Core.Optional_ProtectedPath = () => Kernel.ProtectedPath;
            Torch.Core.Optional_ReservedVariable = () => Kernel.Reserved_System_Variables;
            Torch.Core.Optional_ReservedMethod = () => Array.Empty<string>(); 
        }
        public static void Torch_Update()
        {
            Torch.HelpEntry help = new Torch.HelpEntry()
            {
                Name = "shell",
                Group = "Core",
                Info = "Use Break Shell Of CludeCore To Run Command",
                Syntax = "> value",
                Value = "object{command}",
                Return = ""
            };
            Torch.Core.Torch_Add_Help(help);
            Torch.Core.Torch_Add_SecurityRule(">", "Use CludeCore Shell And Run Commands, ");
        }
        public static void Startup_Load()
        {
            if (File.Exists(Kernel.breakrc_Address))
            {
                CludeCoreOS.Command.Torch_Commands_Managar(Kernel.breakrc_Address, true);
                EmptyResultPipe();
            }
            else
            {
                CludeCoreOS.Error.FileNotFound(Kernel.breakrc_Address);
            }
        }
        public static string ReadResource(string address)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            Stream stream = assembly.GetManifestResourceStream(address);
            StreamReader reader = new StreamReader(stream);
            string text = reader.ReadToEnd();
            reader.Close();
            stream.Close();
            return text;
        }
        public static bool IsFileSizeValid(string address, double sizeMB)
        {
            FileInfo info = new FileInfo(address);
            long size = info.Length;
            if (size > sizeMB * 1024 * 1024)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public static void SafeDeleteDirectory(string path)
        {
            foreach (string file in Directory.GetFiles(path.Trim(), "*", SearchOption.AllDirectories))
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }
            Directory.Delete(path.Trim(), true);
        }
        public static void RemoveReadOnly(string address)
        {
            address = address.Trim();
            if (File.Exists(address))
            {
                FileAttributes attributes = File.GetAttributes(address);
                if ((attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                {
                    new FileInfo(address).IsReadOnly = false;
                }
            }
        }
        public static void EmptyResultPipe()
        {
            Result = "";
        }
        public static void Flush_StringBuilder(StringBuilder sb)
        {
            if (sb.Length == 0) return;
            Console.WriteLine(sb.ToString());
            sb.Clear();
        }
        public static void RunGC()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }
        public static void Reboot()
        {
            Kernel.Boot();
        }
        public static void Restart()
        {
            try
            {
                Process.Start(Environment.ProcessPath);
                exit();
            }
            catch(Exception)
            {
                exit();
            }
        }        
        public static void exit()
        {
            on_off = false;
            Environment.Exit(0);
        }       
        public static int RandomNumberGeneratorSystem(int range1, int range2)
        {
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
        public static void Repair(string path, bool isDirectory)
        {
            if (isDirectory)
            {
                Directory.CreateDirectory(path);
            }
            else
            {
                Kernel.RemoveReadOnly(path);
                File.WriteAllText(path, "");
            }
        }
        public static void RenderMakeDownText(string content)
        {
            string[] lines = content.Split('\n');

            foreach (string original in lines)
            {
                string line = original.Trim();

                if (line.Length == 0)
                {
                    Console.WriteLine();
                    continue;
                }

                if (line.StartsWith("# "))
                {
                    Console.WriteLine();
                    switch (ColorCH)
                    {
                        case "cyan":
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                    }
                    Console.WriteLine("================================");
                    Console.WriteLine("  " + line.Substring(2).ToUpper());
                    Console.WriteLine("================================");
                    Console.ResetColor();
                }

                else if (line.StartsWith("## "))
                {
                    Console.WriteLine();
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    Console.WriteLine("  " + line.Substring(3));
                    Console.WriteLine("  --------------------------------");
                    Console.ResetColor();
                }

                else if (line.StartsWith("### "))
                {
                    Console.WriteLine();
                    switch (ColorCH)
                    {
                        case "green":
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Green;
                            break;
                    }
                    Console.WriteLine("    " + line.Substring(4));
                    Console.ResetColor();
                }

                else if (line == "---" || line == "***" || line == "___")
                {
                    Console.WriteLine("--------------------------------");
                }

                else if (line.StartsWith("- ") || line.StartsWith("* "))
                {
                    Console.WriteLine("    > " + MDFormatInline(line.Substring(2)));
                }

                else if (line.Length >= 3 && char.IsDigit(line[0]) && line[1] == '.' && line[2] == ' ')
                {
                    Console.WriteLine("    " + line[0] + ". " + MDFormatInline(line.Substring(3)));
                }

                else if (line.StartsWith("> "))
                {
                    switch (Kernel.ColorCH)
                    {
                        case "darkgray":
                            Console.ForegroundColor = ConsoleColor.Gray;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            break;
                    }
                    Console.WriteLine("  | " + MDFormatInline(line.Substring(2)));
                    Console.ResetColor();
                }

                else
                {
                    Console.WriteLine(MDFormatInline(line));
                }
            }

            Console.ResetColor();
        }

        private static string MDFormatInline(string text)
        {
            text = text.Replace("**", "");
            text = text.Replace("*", "");
            text = text.Replace("`", "'");

            return text;
        }
    }



    public class Registry : Kernel
    {      
        public static void Registry_Load()
        {
            try
            {
                #region prompt
                Shell_Prompt = Registry_Read("prompt");
                #endregion
                #region prompt color
                Shell_Prompt_Color = Registry_Read("prompt_color").Trim().ToLower();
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
                    Screen_w = Convert.ToInt32(Registry_Read("screen_w").Trim());
                }
                catch (FormatException) { Registry_SetRegDefault("screen_w"); Screen_w = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_w")); }
                catch (OverflowException) { Registry_SetRegDefault("screen_w"); Screen_w = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_w")); }
                try
                {
                    Screen_h = Convert.ToInt32(Registry_Read("screen_h").Trim());
                }
                catch (FormatException) { Registry_SetRegDefault("screen_h"); Screen_h = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_h")); }
                catch (OverflowException) { Registry_SetRegDefault("screen_h"); Screen_h = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_h")); }

                if (Screen_w >= 1 && Screen_w <= Console.LargestWindowWidth) { } else { Registry_SetRegDefault("screen_w"); Screen_w = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_w")); }
                if (Screen_h >= 1 && Screen_h <= Console.LargestWindowHeight) { } else { Registry_SetRegDefault("screen_h"); Screen_h = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_h")); }               
                if (OperatingSystem.IsWindows())
                {
                    Console.WindowWidth = Screen_w;
                    Console.WindowHeight = Screen_h;
                }
                #endregion
                #region tag
                Console.Title = Registry_Read("tag");
                #endregion
                #region color
                ColorCH = Registry_Read("color").Trim().ToLower();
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
                    cursor_size = Convert.ToInt32(Registry_Read("cursor_size").Trim());
                }
                catch (FormatException) { Registry_SetRegDefault("cursor_size"); cursor_size = Convert.ToInt32(File.ReadAllText(Registry_Address + "cursor_size")); }
                catch (OverflowException) { Registry_SetRegDefault("cursor_size"); cursor_size = Convert.ToInt32(File.ReadAllText(Registry_Address + "cursor_size")); }
                if (cursor_size >= 1 && cursor_size <= 100) { } else { Registry_SetRegDefault("cursor_size"); cursor_size = Convert.ToInt32(File.ReadAllText(Registry_Address + "cursor_size")); }
                #endregion
                #region cursor show
                cursor_show = Registry_Read("cursor_show").Trim().ToLower();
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
                if (OperatingSystem.IsWindows())
                {
                    Console.CursorSize = cursor_size;
                }
                Console.CursorVisible = Convert.ToBoolean(cursor_show);
                #endregion
                #region high security
                high_security_switch = Registry_Read("high_security").Trim().ToLower();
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
                error_show_switch = Registry_Read("error_show").Trim().ToLower();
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
            catch (OverflowException) { }
            catch (OutOfMemoryException) { }
        }
        public static void Registry_OneTimeLoad()
        {
            try
            {
                #region start_address
                Address = Registry_Read("start_address").Trim();
                if (Directory.Exists(Address) == true && Address != "") { } else { Registry_SetRegDefault("start_address"); Address = File.ReadAllText(Registry_Address + "start_address"); }
                #endregion
                #region startup
                startup_switch = Registry_Read("startup").Trim().ToLower();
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
            }
            catch (OverflowException) { }
            catch (OutOfMemoryException) { }
        }
        private static string Registry_Read(string regName)
        {
            if (IsFileSizeValid(Registry_Address + regName, 0.125))
            {
                return File.ReadAllText(Registry_Address + regName);
            }
            else
            {
                Registry_SetRegDefault(regName);

                return Registry_Default_Value_List[Array.IndexOf(Registry_List, regName)];
            }
        }
        public static void Registry_Create()
        {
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
            if (File.Exists(Core_Address + "registry"))
            {
                Kernel.RemoveReadOnly(Core_Address + "registry");
                File.Delete(Core_Address + "registry");
            }
            if (Directory.Exists(Registry_Address)) { }
            else { Kernel.Repair(Registry_Address, true); }
        }
        public static void Registry_SetRegDefault(string reg_name)
        {
            Registry_Repair();
            Kernel.RemoveReadOnly(Registry_Address + reg_name);
            File.WriteAllText(Registry_Address + reg_name, Registry_Default_Value_List[Array.IndexOf(Registry_List, reg_name)]);
        }

        public static void Registry_Add(string reg_name, string value)
        {
            Kernel.RemoveReadOnly(Registry_Address + reg_name.Trim().ToLower());
            File.WriteAllText(Registry_Address + reg_name.Trim().ToLower(), value);
        }
        public static void Registry_AllDefaultTool()
        {
            for (int i = 0; i < Registry_List.Length; i++)
            {
                Kernel.RemoveReadOnly(Registry_Address + Registry_List[i]);
                File.WriteAllText(Registry_Address + Registry_List[i], Registry_Default_Value_List[i]);
            }
            Registry_Load();
        }
        public static void Registry_EditorDefaultAll()
        {   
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
                        Registry_Add(reg_name, value);
                        Registry_Load();
                    }
                    else
                    {
                        if (reg_name == "default")
                        {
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
                            #region export
                            value = value.Trim();
                            if (value.EndsWith(".creg")) { }
                            else { value = value + ".creg"; }
                            if (value.Replace(".creg", "") != "")
                            {
                                try
                                {
                                    if (!File.Exists(Address + value))
                                    {
                                        Kernel.RemoveReadOnly(Address + value);
                                        File.WriteAllText(Address + value, "");
                                        foreach (var item in Registry_List)
                                        {
                                            File.AppendAllText(Address + value, File.ReadAllText(Registry_Address + item) + "\n");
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
                                catch (OutOfMemoryException)
                                {
                                    Error.FileIsSoBig();
                                }
                                catch (OverflowException)
                                {
                                    Error.FileIsSoBig();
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
                            #region import
                            value = value.Trim();
                            if (value != "")
                            {
                                if (File.Exists(Address + value))
                                {
                                    if (value.EndsWith(".creg"))
                                    {
                                        if (IsFileSizeValid(Address + value, 0.125))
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
                                            Error.FileIsSoBig();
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
            Console.ResetColor();
            History.Add("registry");
            on_off = false;
            while (on_off == false)
            {
                Registry_Create();
                Registry_Load();
                banner_registry();
                Console.WriteLine("Name                   Type                Value     ");
                string line = "";
                for (int i = 0; i < Console.WindowWidth - 1; i++)
                {
                    line += "-";
                }
                Console.WriteLine(line);
                Console.WriteLine();
                try
                {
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
                                        Kernel.RemoveReadOnly(Address + ex_name);
                                        File.WriteAllText(Address + ex_name, "");
                                        foreach (var item in Registry_List)
                                        {
                                            File.AppendAllText(Address + ex_name, File.ReadAllText(Registry_Address + item) + "\n");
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
                                catch (OutOfMemoryException)
                                {
                                    on_off = true;
                                    Console.Clear();
                                    Console.WriteLine();
                                    Registry_Load();
                                    Error.FileIsSoBig();
                                }
                                catch (OverflowException)
                                {
                                    on_off = true;
                                    Console.Clear();
                                    Console.WriteLine();
                                    Registry_Load();
                                    Error.FileIsSoBig();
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
                                        if (IsFileSizeValid(Address + ex_name, 0.125))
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
                                            Error.FileIsSoBig();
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
                catch (OutOfMemoryException)
                {
                    Error.FileIsSoBig();
                }
                catch (OverflowException)
                {
                    Error.FileIsSoBig();
                }
            }
        }
    }





















}
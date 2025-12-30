using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Text;

//pkg
using CludeOS_Alpha;
using Break_Language;
using Brix;
using Torch;

namespace CludeCoreOS
{
    public class Kernel
    { 
        public const string CludeCore_Version = "1.3";
        public const string Break_Version = "1.6.5";
        public const string Patch_Version = "23";

        public static string Result = "";

        public static string Paste = "not";
        public static string Paste_OG_FileName = "";

        public static string Shell_Prompt;
        public static string Shell_Prompt_Color;
        public static bool Shell_Prompt_Color_Is_Random;

        public static List<string> History = new List<string>();

        public static List<string> Comment = new List<string>();

        public static string[] Registry_List = new string[] { "prompt", "prompt_color", "start_address", "screen_w", "screen_h", "tag", "color", "cursor_size", "cursor_show", "startup" , "boot_into_clude" , "high_security", "boot_status_show" };
        public static string[] Registry_Default_Value_List = new string[] { "$pwd-> ", "white", @"D:\CludeCore\Home\", "105", "25", " CludeCore OS", "not", "1", "on", "on" , "off" , "off" , "off"};
        public static string[] Registry_Type_List = new string[] { "str", "str", "str", "int", "int", "str", "str", "int", "swt", "swt", "swt", "swt", "swt" };

        public static string[] Restore_Points_Parts = new string[] { "breakrc.brk", "error", "history", "reg", "result", "saved_history", "time", "ver" };

        public static string Address;
        public static string Default_Address = @"D:\CludeCore\";
        public static string Home_Address = Default_Address + @"Home\";
        public static string etc_Address = Default_Address + @"etc\";
        public static string breakrc_Address = etc_Address + @"breakrc.brk";
        public static string Registry_Address = etc_Address + @"Registry\";
        private static string Android_Address = @"/storage/emulated/0/download/CludeCore/";
        public static string CludeOS_Address = etc_Address + @"CludeOS_Storage\";
        public static string Memory_Address = etc_Address + @"Memory\";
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
        public static bool isDownloading;

        public static string char_word = "qwertyuiopasdfghjklzxcvbnmQWERTYUIOPASDFGHJKLZXCVBNM";
        public static string char_number = "0123456789";
        public static string char_symbol = "add more";///////////////////////////////

        public static bool Color_Is_Random;
        public static string ColorCH;
        public static string[] Color_List = new string[] { "darkblue", "darkcyan", "darkgray", "darkgreen", "darkmagenta", "darkred", "darkyellow", "blue", "cyan", "gray", "green", "magenta", "red", "white", "yellow", "random" };

        public static string[] Command_List = new string[]
        {
            "exit", "time", "date", "echo", "prompt", "color", "cd", "pwd", "clear", "ls", "hello", "version" , "ip", "tag", "beep", "paste", "wget","nslookup",
             "uname", "whoami", "break", "reboot", "history", "cal", "uptime", "cboot", "touch", "copy", "figlet", "remove", "removedir", "chdrive", "dns",
               "math", "count", "rename", "makedir", "ishere", "read", "random", "space", "spell", "reverse", "timer", "move", "registry", "loop","kill", "devlist",
               "sleep", "run", "web", "notepad", "ping", "pipe","brix","help","info", "cs", "tput", "snap", "renamedir", "grep", "zip" , "unzip","top","wssv",
        };

        //|shell|command list|help main|help|help command|shellbad|version|version command|registry full|pipe|loop|break|runtime|break help|command for break|command for break loop|
        //|prompt style|read command for break|snap help update|brix help update|security check cs|restore point|boot status text|

        private static void Main()
        {
            Kernel.Boot();
        }
        private static void Boot()
        {
            try
            {
                on_off = true;
                Console.ResetColor();
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.White;
                History.Clear();
                Comment.Clear();
                Paste = "not";
                Result = "";
                old_cursor_x = 0;
                old_cursor_y = 0;
                Paste_OG_FileName = "";
                isDownloading = false;
                Console.WriteLine();
                Security.RealTime_Scan_Repair();
                Registry_Create();
                Registry_OneTime_Load();
                Registry_Load();
                Break_Language.SetUp.new_program_set();
                if (startup_switch == "on")
                {
                    Break_Language_StartUp_Load();
                }
                if (boot_into_clude_switch == "off")
                {
                    if (boot_status_show_switch == "on")
                    {
                        Boot_Status_Show();
                    }
                    Shell.Shell_Loop();///////////////////////////////////////////////////////////               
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
        public const string ver_exit = "1.0";
        public const string ver_time = "1.1";
        public const string ver_date = "1.1";
        public const string ver_echo = "2.3";
        public const string ver_prompt = "1.7";
        public const string ver_color = "1.1";
        public const string ver_cd = "1.1";
        public const string ver_pwd = "1.0";
        public const string ver_clear = "1.0";
        public const string ver_ls = "1.3";
        public const string ver_hello = "1.0";
        public const string ver_version = "1.6";
        public const string ver_ip = "1.0.AI";
        public const string ver_tag = "1.0";
        public const string ver_beep = "1.0";
        public const string ver_paste = "1.0";
        public const string ver_uname = "1.0";
        public const string ver_whoami = "1.1";
        public const string ver_reboot= "1.8";
        public const string ver_history = "1.2";
        public const string ver_cal = "1.2.AI";
        public const string ver_uptime = "1.0.AI";
        public const string ver_cboot = "1.4";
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
        public const string ver_random = "1.5";
        public const string ver_space = "1.1";
        public const string ver_spell = "1.1";
        public const string ver_reverse = "1.0";
        public const string ver_timer = "1.0";
        public const string ver_move = "1.3";
        public const string ver_sleep = "1.0";
        public const string ver_run = "1.1";
        public const string ver_web = "1.0";
        public const string ver_notepad = "1.3";
        public const string ver_ping = "1.0.AI";
        public const string ver_pipe = "1.0";
        public const string ver_brix = "1.6";
        public const string ver_help = "1.4";
        public const string ver_info = "1.0";
        public const string ver_cs = "0.9";
        public const string ver_tput = "1.3";
        public const string ver_renamedir = "1.0";
        public const string ver_grep = "1.0.AI";
        public const string ver_zip = "1.1";
        public const string ver_unzip = "1.0";
        public const string ver_registry = "1.2";
        public const string ver_loop = "1.1";
        public const string ver_wget = "1.1";
        public const string ver_top = "1.0.AI";
        public const string ver_kill = "1.0.AI";
        public const string ver_dns = "1.0.AI";
        public const string ver_nslookup = "1.0.AI";
        public const string ver_wssv = "1.0";
        public const string ver_devlist = "1.0.AI";


        #region Registry 
        public static void Registry_Load()
        {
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
                Screen_w = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_w").Trim()); }
            catch (FormatException) { reg_def_screen_w(); Screen_w = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_w")); }
            try{
                Screen_h = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_h").Trim());}
            catch (FormatException) { reg_def_screen_h(); Screen_h = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_h")); }

            if (Screen_w >= 1 && Screen_w <= Console.LargestWindowWidth) { } else { reg_def_screen_w(); Screen_w = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_w")); }
            if (Screen_h >= 1 && Screen_h <= Console.LargestWindowHeight) { } else { reg_def_screen_h(); Screen_h = Convert.ToInt32(File.ReadAllText(Registry_Address + "screen_h")); }
            if (Console.WindowWidth == 211 && Console.WindowHeight == 49) { }
            else { Console.WindowWidth = Screen_w; Console.WindowHeight = Screen_h; }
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
                    Color_Is_Random = false;
                    ColorCH = "not";
                    break;
                    #endregion
            }
            #endregion
            #region cursor
            try
            {
                cursor_size = Convert.ToInt32(File.ReadAllText(Registry_Address + "cursor_size").Trim());}
            catch (FormatException) { reg_def_cursor_size(); cursor_size = Convert.ToInt32(File.ReadAllText(Registry_Address + "cursor_size")); }
            cursor_show = File.ReadAllText(Registry_Address + "cursor_show").Trim().ToLower();
            if (cursor_size >= 1 && cursor_size <= 100) { } else { reg_def_cursor_size(); cursor_size = Convert.ToInt32(File.ReadAllText(Registry_Address + "cursor_size")); }
            switch (cursor_show)
            {
                case "on":
                case "1":
                case "true":
                case "t":
                case "y":
                case "":
                default:
                    cursor_show = "true";
                    break;
                case "off":
                case "0":
                case "false":
                case "f":
                case "n":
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
                    high_security_switch = "on";
                    break;
                case "off":
                case "0":
                case "false":
                case "f":
                case "n":
                case "":
                default:
                    high_security_switch = "off";
                    break;
            }
            #endregion
        }
        public static void Registry_OneTime_Load()
        {
            #region address
            Address = File.ReadAllText(Registry_Address + "start_address").Trim();
            if (Directory.Exists(Address) == true && Address != "") { } else { reg_def_start_address(); Address = File.ReadAllText(Registry_Address + "start_address"); }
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
                case "":
                default:
                    startup_switch = "on";
                    break;
                case "off":
                case "0":
                case "false":
                case "f":
                case "n":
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
                    boot_into_clude_switch = "on";
                    break;
                case "":
                default:
                case "off":
                case "0":
                case "false":
                case "f":
                case "n":
                    boot_into_clude_switch = "off";
                    break;
            }
            #endregion
            #region boot status show
            boot_status_show_switch = File.ReadAllText(Registry_Address + "boot_status_show").Trim().ToLower();
            switch (boot_status_show_switch)
            {
                case "on":
                case "1":
                case "true":
                case "t":
                case "y":
                    boot_status_show_switch = "on";
                    break;
                case "":
                default:
                case "off":
                case "0":
                case "false":
                case "f":
                case "n":
                    boot_status_show_switch = "off";
                    break;
            }
            #endregion
        }

        public static void Registry_Create()
        {
            if (File.Exists(Registry_Address + "prompt") == true) { }
            else { reg_def_prompt(); }
            if (File.Exists(Registry_Address + "prompt_color") == true) { }
            else { reg_def_prompt_color(); }
            if (File.Exists(Registry_Address + "start_address") == true) { }
            else { reg_def_start_address(); }          
            if (File.Exists(Registry_Address + "screen_w") == true) { }
            else { reg_def_screen_w(); }
            if (File.Exists(Registry_Address + "screen_h") == true) { }
            else { reg_def_screen_h(); }
            if (File.Exists(Registry_Address + "tag") == true) { }
            else { reg_def_tag(); }
            if (File.Exists(Registry_Address + "color") == true) { }
            else { reg_def_color(); }
            if (File.Exists(Registry_Address + "cursor_size") == true) { }
            else { reg_def_cursor_size(); }
            if (File.Exists(Registry_Address + "cursor_show") == true) { }
            else { reg_def_cursor_show(); }
            if (File.Exists(Registry_Address + "startup") == true) { }
            else { reg_def_startup(); }
            if (File.Exists(Registry_Address + "boot_into_clude") == true) { }
            else { reg_def_boot_into_clude(); }
            if (File.Exists(Registry_Address + "high_security") == true) { }
            else { reg_def_high_security(); }
            if (File.Exists(Registry_Address + "boot_status_show") == true) { }
            else { reg_def_boot_status_show(); }
        }

        public static void reg_def_boot_status_show()
        {
            File.WriteAllText(Registry_Address + "boot_status_show", Registry_Default_Value_List[Array.IndexOf(Registry_List, "boot_status_show")]);
        }
        public static void reg_def_high_security()
        {
            File.WriteAllText(Registry_Address + "high_security", Registry_Default_Value_List[Array.IndexOf(Registry_List, "high_security")]);
        }
        public static void reg_def_boot_into_clude()
        {
            File.WriteAllText(Registry_Address + "boot_into_clude", Registry_Default_Value_List[Array.IndexOf(Registry_List, "boot_into_clude")]);
        }
        public static void reg_def_startup()
        {
            File.WriteAllText(Registry_Address + "startup", Registry_Default_Value_List[Array.IndexOf(Registry_List, "startup")]);
        }
        public static void reg_def_prompt()
        {
            File.WriteAllText(Registry_Address + "prompt", Registry_Default_Value_List[Array.IndexOf(Registry_List, "prompt")]);
        }
        public static void reg_def_prompt_color()
        {
            File.WriteAllText(Registry_Address + "prompt_color", Registry_Default_Value_List[Array.IndexOf(Registry_List, "prompt_color")]);
        }
        public static void reg_def_start_address()
        {
            File.WriteAllText(Registry_Address + "start_address", Registry_Default_Value_List[Array.IndexOf(Registry_List, "start_address")]);
        }
        public static void reg_def_screen_w()
        {
            File.WriteAllText(Registry_Address + "screen_w", Registry_Default_Value_List[Array.IndexOf(Registry_List, "screen_w")]);
        }
        public static void reg_def_screen_h()
        {
            File.WriteAllText(Registry_Address + "screen_h", Registry_Default_Value_List[Array.IndexOf(Registry_List, "screen_h")]);
        }
        public static void reg_def_tag()
        {
            File.WriteAllText(Registry_Address + "tag", Registry_Default_Value_List[Array.IndexOf(Registry_List, "tag")]);
        }
        public static void reg_def_color()
        {
            File.WriteAllText(Registry_Address + "color", Registry_Default_Value_List[Array.IndexOf(Registry_List, "color")]);
        }
        public static void reg_def_cursor_size()
        {
            File.WriteAllText(Registry_Address + "cursor_size", Registry_Default_Value_List[Array.IndexOf(Registry_List, "cursor_size")]);
        }
        public static void reg_def_cursor_show()
        {
            File.WriteAllText(Registry_Address + "cursor_show", Registry_Default_Value_List[Array.IndexOf(Registry_List, "cursor_show")]);
        }


        public static void Registry_Add(string reg_name, string value)
        {
            reg_name = reg_name.Trim().ToLower();
            if (Directory.Exists(Registry_Address) == true)
            {
                File.WriteAllText(Registry_Address + reg_name, value);
            }
            else
            {
                Security.Repair(Registry_Address);
            }
        }

        private static void Registry_All_Default_Tool()
        {
            for (int i = 0; i < Registry_List.Length; i++)
            {
                File.WriteAllText(Registry_Address + Registry_List[i], Registry_Default_Value_List[i]);
            }
        }
        public static void Registry_Editor_Default_All()
        {
            History.Add("registry");
            Registry_All_Default_Tool();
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
            History.Add("registry");
            if (Directory.Exists(Registry_Address) == true)
            {
                Registry_Create();
                string[] arg = input.Trim().Split(' ');
                if (arg.Length == 2)
                {
                    string reg_name = arg[0].Trim().ToLower();
                    string value = arg[1];
                    if (Registry_List.Contains(reg_name) == true)
                    {
                        Registry_Add(reg_name,value);
                        Registry_Load();
                    }
                    else
                    {
                        if (reg_name == "default")
                        {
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
            else
            {
                Security.Repair(Registry_Address);
            }
        }

        public static void Registry_Editor(int pointer)
        {
            if (Directory.Exists(Registry_Address) == true)
            {
                Console.ResetColor();     
                History.Add("registry");
                Registry_Create();
                Registry_Load();
                on_off = false;
                while (on_off == false)
                {
                    banner_registry();
                    Console.WriteLine("Name                   Type                Value     ");
                    string line = "";
                    for (int i = 0; i < Console.WindowWidth; i++)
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
                    Console.WriteLine("Press '!' To Exit.");
                    Console.WriteLine();
                    Console.SetCursorPosition(0, 0);
                    Console.CursorVisible = false;
                    string input = Console.ReadKey().Key.ToString().Trim();
                    if (input == ConsoleKey.Enter.ToString())
                    {
                        Console.CursorVisible = true;
                        banner_registry();
                        Console.WriteLine();
                        Console.WriteLine("Current Value: " + File.ReadAllText(Registry_Address + Registry_List[pointer]));
                        Console.WriteLine("Default Value: " + Registry_Default_Value_List[Array.IndexOf(Registry_List, Registry_List[pointer])]);
                        Console.WriteLine("Registry Type: " + Registry_Type_List[Array.IndexOf(Registry_List, Registry_List[pointer])]);
                        Console.WriteLine();
                        Console.Write("Set Value For '{0}': ", Registry_List[pointer]);
                        string value_of_reg = Console.ReadLine();
                        File.WriteAllText(Registry_Address + Registry_List[pointer], value_of_reg);
                        Registry_Load();
                        on_off = true;
                        Console.Clear();
                        Console.WriteLine();
                    }
                    if (input == ConsoleKey.DownArrow.ToString())
                    {
                        if (pointer + 1 >= Registry_List.Length) { }
                        else { pointer = pointer + 1; }
                    }
                    if (input == ConsoleKey.UpArrow.ToString())
                    {
                        if (pointer - 1 <= -1) { }
                        else { pointer = pointer - 1; }
                    }
                    if (input == ConsoleKey.F.ToString())
                    {
                        Registry_All_Default_Tool();
                        on_off = true;
                        Console.Clear();
                        Console.WriteLine();
                        Registry_Load();
                    }
                    if (input == ConsoleKey.D1.ToString())
                    {
                        on_off = true;
                        Console.Clear();
                        Console.WriteLine();
                        Registry_Load();
                    }
                    if (input != ConsoleKey.Enter.ToString() && input != ConsoleKey.UpArrow.ToString() && input != ConsoleKey.DownArrow.ToString() && input != ConsoleKey.F.ToString() && input != ConsoleKey.D1.ToString())
                    {
                        Registry_Editor(pointer);
                    }
                }               
            }
            else
            {
                Security.Repair(Registry_Address);
            }
        }

        #endregion
        #region Reboot
        public static void Reboot()
        {
            Kernel.Boot();
        }
        private static void Boot_Status_Show()
        {
            Console.WriteLine("Kernel:   Starting...");
            Console.WriteLine("Kernel:   Clearing Screen And Colors...");
            Console.WriteLine("Kernel:   Reseting History And Comments...");
            Console.WriteLine("Kernel:   Setup Paste And Result...");
            Console.WriteLine("Kernel:   Change Cursor Positions...");
            Console.WriteLine("Security: RealTime Scan Starting...");
            Console.WriteLine("Security: All Resources Checkup...");
            Console.WriteLine("Kernel:   Registry OneTime Loading...");
            Console.WriteLine("Kernel:   Registry Load...");
            Console.WriteLine("Break:    Startup File Loading...");
            Console.WriteLine("Break:    Break Language Setuping New Program...");
            Console.WriteLine("Security: RealTime Error Protection In Running...");
            Console.WriteLine("Kernel:   Check For Clude Boot...");
            Console.WriteLine("Kernel:   Boot Successful.");
            Console.WriteLine();
        }
#endregion
        #region Exit
        public static void exit()
        {
            on_off = false;
            Environment.Exit(0);
        }
        #endregion
        #region Break Language System
        public static void Break_Language_Edit()
        {
            Break_Language.Code.Break();
        }
        public static void Break_Language_Load(string filename)
        {
            filename = filename.Trim();
            string[] arg = filename.Split(' ');
            if (arg.Length == 1)
            {
                if (File.Exists(Address + filename))
                {
                    if (filename.EndsWith(".brk"))
                    {
                        if (high_security_switch == "on")
                        {
                            string scan = Security.CS_Break_Scan(Address + filename);
                            string[] parts = scan.Split('|');
                            if(parts.Length == 1)
                            {
                                Break_Language.RunTimeEnvironment.Load(filename, "basic");
                            }
                            else if (parts.Length == 2)
                            {                                
                                string text = parts[1];
                                text = text.Trim();
                                int index = text.Trim().LastIndexOf(",");
                                text = text.Remove(index);
                                text += ".";
                                switch (ColorCH)
                                {
                                    case "red":
                                        Console.ForegroundColor = ConsoleColor.DarkRed;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        break;
                                }
                                Console.Write(" CludeCore: Cant Load This Break File When High Security Mode Is On Because This File Is Dangerous: Can " + text);
                                Console.WriteLine();
                                Console.WriteLine();
                                Console.ForegroundColor = ConsoleColor.White;
                            }
                        }
                        else
                        {
                            Break_Language.RunTimeEnvironment.Load(filename, "basic");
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
            else if (arg.Length == 2)
            {
                if (arg[0].ToLower() == "tostartup")
                {
                    if (File.Exists(Address + arg[1].Trim()))
                    {
                        if (arg[1].Trim().EndsWith(".brk"))
                        {
                            File.WriteAllText(breakrc_Address, "");
                            List<string> text = new List<string>();
                            text.AddRange(File.ReadAllLines(Address + arg[1].Trim()));
                            int length = text.Count();
                            for (int i = 0; i < length; i++)
                            {
                                File.AppendAllText(breakrc_Address, text[i] + Environment.NewLine);
                            }
                        }
                        else
                        {
                            Error.FormatNotSupported();
                        }

                    }
                    else
                    {
                        Error.FileNotFound(arg[1].Trim());
                    }
                }
                else
                {
                    Error.BadUsage("break");
                }
            }
            else
            {
                Error.BadUsage("break");
            }
        }
        public static void Break_Language_StartUp_Load()
        {           
            if (File.Exists(breakrc_Address))
            {
                Break_Language.RunTimeEnvironment.Load("breakrc.brk","startup");
                Kernel.Result = "";
            }
            else
            {
                Error.FileNotFound(breakrc_Address);
            }
        }
#endregion
        #region Random Colors System
        public static void prompt_color_random_system()
        {
            Random rnd = new Random();
            sbyte n = Convert.ToSByte(rnd.Next(14));
            switch (n)
            {
                #region colors
                case 0:
                    Shell_Prompt_Color = "blue";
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
                case 1:
                    Shell_Prompt_Color = "cyan";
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
                case 2:
                    Shell_Prompt_Color = "darkblue";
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
                case 3:
                    Shell_Prompt_Color = "darkcyan";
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
                case 4:
                    Shell_Prompt_Color = "darkgray";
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
                case 5:
                    Shell_Prompt_Color = "darkgreen";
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
                case 6:
                    Shell_Prompt_Color = "darkmagenta";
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
                case 7:
                    Shell_Prompt_Color = "darkred";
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
                case 8:
                    Shell_Prompt_Color = "darkyellow";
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
                case 9:
                    Shell_Prompt_Color = "gray";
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
                case 10:
                    Shell_Prompt_Color = "green";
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
                case 11:
                    Shell_Prompt_Color = "magenta";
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
                case 12:
                    Shell_Prompt_Color = "red";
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
                case 13:
                    Shell_Prompt_Color = "yellow";
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    break;
                    #endregion
            }
        }
        public static void color_random_system()
        {
            Random rnd = new Random();
            sbyte n = Convert.ToSByte(rnd.Next(14));
            switch (n)
            {
                #region colors
                case 0:
                    ColorCH = "blue";
                    Console.BackgroundColor = ConsoleColor.Blue;
                    break;
                case 1:
                    ColorCH = "cyan";
                    Console.BackgroundColor = ConsoleColor.Cyan;
                    break;
                case 2:
                    ColorCH = "darkblue";
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    break;
                case 3:
                    ColorCH = "darkcyan";
                    Console.BackgroundColor = ConsoleColor.DarkCyan;
                    break;
                case 4:
                    ColorCH = "darkgray";
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                    break;
                case 5:
                    ColorCH = "darkgreen";
                    Console.BackgroundColor = ConsoleColor.DarkGreen;
                    break;
                case 6:
                    ColorCH = "darkmagenta";
                    Console.BackgroundColor = ConsoleColor.DarkMagenta;
                    break;
                case 7:
                    ColorCH = "darkred";
                    Console.BackgroundColor = ConsoleColor.DarkRed;
                    break;
                case 8:
                    ColorCH = "darkyellow";
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    break;
                case 9:
                    ColorCH = "gray";
                    Console.BackgroundColor = ConsoleColor.Gray;
                    break;
                case 10:
                    ColorCH = "green";
                    Console.BackgroundColor = ConsoleColor.Green;
                    break;
                case 11:
                    ColorCH = "magenta";
                    Console.BackgroundColor = ConsoleColor.Magenta;
                    break;
                case 12:
                    ColorCH = "red";
                    Console.BackgroundColor = ConsoleColor.Red;
                    break;
                case 13:
                    ColorCH = "yellow";
                    Console.BackgroundColor = ConsoleColor.Yellow;
                    break;
                    #endregion
            }
        }
        public static void text_color_random_system()
        {
            Random rnd = new Random();
            sbyte n = Convert.ToSByte(rnd.Next(14));
            switch (n)
            {
                #region colors
                case 0:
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
                case 1:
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
                case 2:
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
                case 3:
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
                case 4:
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
                case 5:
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
                case 6:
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
                case 7:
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
                case 8:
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
                case 9:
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
                case 10:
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
                case 11:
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
                case 12:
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
                case 13:
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    break;
                    #endregion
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
                    case "math.comp":
                        Command.math_comp(Result);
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
                    case "random.symbol":
                        Command.random_symbol(Result);
                        break;
                    case "random.text.number":
                    case "random.number.text":
                        Command.random_text_number(Result);
                        break;
                    case "random.number.symbol":
                    case "random.symbol.number":
                        Command.random_number_symbol(Result);
                        break;
                    case "random.text.symbol":
                    case "random.symbol.text":
                        Command.random_text_symbol(Result);
                        break;
                    case "random.text.number.symbol":
                    case "random.text.symbol.number":
                    case "random.number.text.symbol":
                    case "random.number.symbol.text":
                    case "random.symbol.text.number":
                    case "random.symbol.number.text":
                        Command.random_text_number_symbol(Result);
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
                    case "snap":
                        Break_Language.Control.Snap(Result);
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
                        Error.ResultIsEmpty();
                    }
                }
                else
                {
                    if (arg[0].ToLower().Trim() == "tofile")
                    {
                        if (Result.Trim() != "")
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
            Console.WriteLine("Break: v{0}", Break_Version);
            Result = CludeCore_Version + " Patch " +Patch_Version + Environment.NewLine + Break_Version;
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
                case "snap":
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
                case "math.comp":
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
            Console.WriteLine("Break: v{0}", Break_Version);
            Result = CludeCore_Version + " Patch " + Patch_Version + Environment.NewLine + Break_Version;          
        }
        #endregion
        #region cboot 

        public static void CBoot_Page1()
        {
            on_off = false;
            Console.Clear();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            if (Console.WindowWidth == 211)
            {
                Console.Write("                                                                                                     CBoot                                                                                                         ");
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
                Console.Write(space1 + "CBoot" + space2);

            }
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            string[] check = Security.Scan_Resources();
            if (check.Length == 0)
            {
                Console.WriteLine(" *CludeCore OS");
            }
            else
            {
                Console.Write(" *CludeCore OS");
                Console.ResetColor();
                Console.Write(" *Need To Repair.");
                Console.WriteLine();
            }
            Console.ResetColor();
            if (Directory.Exists(CludeOS_Alpha.Kernel.storage_address))
            {
                Console.WriteLine("  Clude OS");
            }
            else
            {
                Console.WriteLine("  Clude OS *Need To Repair.");
            }
            for (sbyte i = 0; i <= 37; i++)
            {
                Console.WriteLine();
            }
            CBoot_Text();
            Console.SetCursorPosition(0, 0);
            Console.CursorVisible = false;
            string input = Console.ReadKey().Key.ToString().Trim();
            if (input == ConsoleKey.Enter.ToString())
            {
                Console.CursorVisible = true;
                reg_def_boot_into_clude();
                CludeCoreOS.Kernel.Reboot();
            }
            if (input == ConsoleKey.DownArrow.ToString())
            {
                Kernel.CBoot_Page2();
            }
            if (input != ConsoleKey.Enter.ToString() || input != ConsoleKey.DownArrow.ToString())
            {
                Kernel.CBoot_Page1();
            }
        }
        public static void CBoot_Page2()
        {
            on_off = false;
            Console.Clear();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.White;
            if (Console.WindowWidth == 211)
            {
                Console.Write("                                                                                                     CBoot                                                                                                         ");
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
                Console.Write(space1 + "CBoot" + space2);
            }
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            string[] check = Security.Scan_Resources();
            if (check.Length == 0)
            {
                Console.WriteLine("  CludeCore OS");
            }
            else
            {
                Console.WriteLine("  CludeCore OS *Need To Repair.");
            }
            if (Directory.Exists(CludeOS_Alpha.Kernel.storage_address))
            {
                Console.ForegroundColor = ConsoleColor.Black;
                Console.BackgroundColor = ConsoleColor.White;
                Console.WriteLine(" *Clude OS");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Black;
                Console.BackgroundColor = ConsoleColor.White;
                Console.Write(" *Clude OS");
                Console.ResetColor();
                Console.Write(" *Need To Repair.");
                Console.WriteLine();
            }
            Console.ResetColor();
            for (sbyte i = 0; i <= 37; i++)
            {
                Console.WriteLine();
            }
            CBoot_Text();
            Console.SetCursorPosition(0, 0);
            Console.CursorVisible = false;
            string input = Console.ReadKey().Key.ToString().Trim();
            if (input == ConsoleKey.Enter.ToString())
            {
                Console.CursorVisible = true;
                CludeOS_Alpha.Kernel.Reboot();
            }
            if (input == ConsoleKey.UpArrow.ToString())
            {
                Kernel.CBoot_Page1();
            }
            if (input != ConsoleKey.Enter.ToString() || input != ConsoleKey.UpArrow.ToString())
            {
                Kernel.CBoot_Page2();
            }
        }
        private static void CBoot_Text()
        {
            Console.WriteLine("                                                                           Use The Arrow Keys To Select Which Entry Is Highlighted.");
            Console.WriteLine("                                                                           Press 'Enter' To Boot The Selected OS.");
        }

        #endregion
        

       
        public static void version_changelog()
        {
            History.Add("version");
            string line = "";
            for (int i = 0; i < Console.WindowWidth; i++)
            {
                line += "-";
            }
            Console.WriteLine(@"
{0}
1.0 >> Patch 1
-Released On Windows.
{0}
1.0 >> Patch 2
-Update Command cboot,help,info.
{0}
1.0 >> Patch 3
-Fix Brix & Break Bug.
-Add New Break math.round Method.
-Boost Performance In Break math Method.
-Update Break Help Text.
{0}
1.0 >> Patch 4
-Patch Pipe System.
-Fix Bugs In notepad,cal,figlet.
-Add Jump To count Command.
{0}
1.0 >> Patch 5
-Add Jump To Loop In Break.
-Echo In Break Can Now Get Color For Loop Command That Have Count.
-Fix Some Bug In Break.
-Add Icon To Program.
{0}
1.0 >> Patch 6
-Update Break Loop, Now Loop Code Cant Get String.
-ls Command Can Get Arg Now.
{0}
1.0 >> Patch 7
-Break v1.5 Update.
-Break loop Now Can Get All CludeCore Command Available In Break.
-Break loop Now Can Get use Command.
-Update Banner System On Break.
-Now CludeCore Command On Break Can Get All Var.
-Fix All Helps Style On Break.
-Add Helps For CludeCore Command In Break.
-Fix Break Bug On Reboot CludeCore.
{0}
1.1 >> Patch 8
-Add New Security System.
-Add New Command removeuser,cs.
-Add New Option For history,removedir.
-Update Repairing, Errors, Rebooting System.
-Add cboot Repair System For Clude OS.
-Update prompt Command And Add New Prompt Style System.
-Update Command pipe,help,version And Break.
-Add New Var For echo Command.
-Fix Many Bugs And Change System To x64.
{0}
1.1 >> Patch 9
-Update Number System In Break.
-Fix Bug In Reboot And Repair System.
{0}
1.1 >> Patch 10
-Brix Update, Can Edit File Haved Text And Change Command Syntax.
-Update Style In Brix, Add New Command And Now Can Edit Break Files.
-New Command tput.
-Add Two Option For read Command.
-Command read Now Have Color Theme Syntax For Break Files.
-Add Did You Mean Error To Shell.
-Now Break Comment Can Save In Break Files.
-Fix Bug On screen, Brix And Break Loop.
-Break Update.
{0}
1.1 >> Patch 11
-Add New Var To tput Command.
-Remove Debug From Break.
{0}
1.1 >> Patch 12
-Break 1.6 Update.
-Add New Method Draw In Break.
-Add New Clude Command In Break.
-Add New Syntax In Shell For Break Load Command.
-Boost Performance In read Command.
-Add New echo Var.
-Change Syntax For num++ And num-- In Break, Now Its num.next And num.back.
-Fix Some Bugs In Break.
{0}
1.1 >> Patch 13
-Update Break Performance, Now Its Very Faster.
-Fix Performance Bug On Command count,random,space.
-Add New Options For version Command.
-Add New Color Var For echo Command.
-Add Var Arg For time,date,cal Command.
-Add New Brix Command.
-Fix Many Bugs.
{0}
1.1 >> Patch 14
-Add New Snap System, Its Project Manager For Break.
-Boost Performance In Break.
-Add New Snap Control Command.
-Change Snap Control Syntax.
-Change Prompt System, Now Can Get More Style.
-Update Random And Random Color System In Break.
-Update CludeCore Command In Break.
-Delete ?null Localvar From Break.
-Add Help For Brix And Snap Command, Can Use As Options.
-Add New Brix Command.
-Update CS Scan System.
{0}
1.1 >> Patch 15
-Removed Command startup,screen.
-Add New Var To tput For Work As screen Command.
-Add New Command In Snap And New Usage For Break For Works As startup Command.
-Add New Var In echo, Update Color System, Fix Some Bugs.
-Command pipe Can Now Save Result To New File.
-Update spell,notepad,cboot,prompt,read Command.
-Update Snap Theme.
-Add New Usage To run Command.
{0}
1.1 >> Patch 16
-Fix Bugs In Kernel And Break.
-Add Security Systems For Some Command.
-Add New Command renamedir.
-Command move Now Can Move Folders.
-Update copy Command.
-Add New Method draw.circle To Break.
-Brix Now Have Color Theme For Break Files.
-Change Syntax For CludeCore Command In Break.
-Add New Option For read Command.
{0}
1.1 >> Patch 17
-Add New Command grep And Its  Options.
-Now Command copy,ishere,makedir,touch,remove,removedir Can Get Multi Args.
-Updates Command version,brix,cs,help.
{0}
1.1 >> Patch 18
-Remove Completely User Systems.
-Deleted Command adduser,removeuser,login,logout.
-Update Security In cboot,cs.
-Update Some Commands.
{0}
1.2 >> Patch 19
-Add New System Registry And Its Commands.
-Add New Command zip,unzip,wget,loop,registry.
-Update Kernel Boot And Repair.
-Update Errors And Command help,grep,pipe.
-Add New pipe Usage.
-Boost Performance In Break.
-Fix tput Bugs.
-Add New echo Var.
{0}
1.2 >> Patch 20
-Add New Command kill,top.
-Add 7 New Options For math Command.
-Update Security, Add New High Security Mode.
-Add New Restore Point System In Security.
-Update Registry System And Add More Registry.
-Fix read,brix Bugs.
-New Syntax For Command registry,version.
-Add New Var For echo,tput.
-Update Result System In echo Command.
-Fix All High Number Bug.
-Update Some helps Text.
{0}
1.2 >> Patch 21
-Add New Commands wssv,nslookup,dns,devlist.
-Change Registry Menu, Add New Registry, Add Registry Type.
-Change Full System Of echo Command And Add More Var.
-Update Shell,ls.info,RealTime Protection.
-Update loop Command Arg System.
-Add wget Command Progress Percent.
-Remove Scan Feature Of cs Command.
-Add Desktop Address To cd Command.
{0}
1.2 >> Patch 22
-Change Syntax For Command version.oldnote And Updated.
-Better Color System In Command color,prompt.
-Update Clude OS.
-Fix Some Bugs.
{0}
", line);
        }
















    }






















}

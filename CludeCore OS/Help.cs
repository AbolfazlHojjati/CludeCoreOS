using System;
using System.Collections.Generic;
using System.Linq;

namespace CludeCoreOS
{
    public class HelpEntry
    {
        public string Name { get; set; }
        public string Usage { get; set; }
        public string Work { get; set; }
        public string Extra { get; set; }
        public string Version { get; set; }
    }
    public class Help : Kernel
    {
        public static List<HelpEntry> Entries = new List<HelpEntry>()
        {
            //new HelpEntry
            //{
            //    Name = "",
            //    Usage = @"",
            //    Work = "",
            //    Extra = @"",
            //    Version = "",
            //},
            new HelpEntry
            {
                Name = "help",
                Usage = @"help
help <commandname>",
                Work = "Show Information About Command",
                Extra = @"Option: .version|.usage|.work",
                Version = Kernel.ver_help,
            },
            new HelpEntry 
            {
                Name = "sha1x",
                Usage = @"sha1x <filename>
sha1x <hash filename>",
                Work = "Generate Sha1x Hash From Files",
                Extra = @"",
                Version = Kernel.ver_sha1x,
            },
            new HelpEntry
            {
                Name = "stat",
                Usage = @"stat <filename>
stat <foldername>",
                Work = "Show Information About File Or Folder",
                Extra = @"",
                Version = Kernel.ver_stat,
            },
            new HelpEntry
            {
                Name = "backup",
                Usage = @"backup.save <name>
backup.restore <name>",
                Work = "Backup And RestoreBackup",
                Extra = @"",
                Version = Kernel.ver_backup,
            },
            new HelpEntry
            {
                Name = "restorepoint",
                Usage = @"restorepoint save <on off> <name>
restorepoint load <name>",
                Work = "Save Or Load Restorepoint",
                Extra = @"",
                Version = Kernel.ver_restorepoint,
            },
            new HelpEntry
            {
                Name = "repairnow",
                Usage = @"repairnow",
                Work = "Repair System Resources",
                Extra = @"",
                Version = Kernel.ver_repairnow,
            },
            new HelpEntry
            {
                Name = "highsecurity",
                Usage = @"highsecurity <on off>",
                Work = "Switch HighSecurity Mode",
                Extra = @"",
                Version = Kernel.ver_highsecurity,
            },
            new HelpEntry
            {
                Name = "errorlog",
                Usage = @"errorlog",
                Work = "Show Error Log",
                Extra = @"",
                Version = Kernel.ver_errorlog,
            },
            new HelpEntry
            {
                Name = "scannow",
                Usage = @"scannow",
                Work = "Security Scan Of Scripts Files",
                Extra = @"",
                Version = Kernel.ver_scannow,
            },
            new HelpEntry
            {
                Name = "restart",
                Usage = @"restart",
                Work = "Restart CludeCore OS",
                Extra = @"",
                Version = Kernel.ver_restart,
            },
            new HelpEntry
            {
                Name = "gc",
                Usage = @"gc",
                Work = "Trigger Garbage Collector And Free Memory",
                Extra = @"",
                Version = Kernel.ver_gc,
            },
            new HelpEntry
            {
                Name = "mem",
                Usage = @"mem",
                Work = "Show System Memory Usage",
                Extra = @"",
                Version = Kernel.ver_mem,
            },
            new HelpEntry
            {
                Name = "tree",
                Usage = @"tree",
                Work = "Display Directorys As A Tree",
                Extra = @"",
                Version = Kernel.ver_tree,
            },
            new HelpEntry
            {
                Name = "filetext",
                Usage = @"filetext.add <filename> <text>
filetext.write <filename> <text>
filetext.clear <filename>",
                Work = "Edit File Text Content",
                Extra = @"",
                Version = Kernel.ver_filetext,
            },
            new HelpEntry
            {
                Name = "devlist",
                Usage = @"devlist",
                Work = "Show All Connected Devices In OS",
                Extra = @"",
                Version = Kernel.ver_devlist,
            },
            new HelpEntry
            {
                Name = "wssv",
                Usage = @"wssv <link>",
                Work = "View Html Source Code Of Website",
                Extra = @"",
                Version = Kernel.ver_wssv,
            },
            new HelpEntry
            {
                Name = "nslookup",
                Usage = @"nslookup <ip>
nslookup <hostname>",
                Work = "Resolve Hostname And IP Address To Each Others",
                Extra = @"",
                Version = Kernel.ver_nslookup,
            },
            new HelpEntry
            {
                Name = "dns",
                Usage = @"dns",
                Work = "Show DNS And Adapter Names",
                Extra = @"",
                Version = Kernel.ver_dns,
            },
            new HelpEntry
            {
                Name = "kill",
                Usage = @"kill <pid>",
                Work = "Kill A Task",
                Extra = @"",
                Version = Kernel.ver_kill,
            },
            new HelpEntry
            {
                Name = "top",
                Usage = @"top",
                Work = "Monitoring System Process",
                Extra = @"",
                Version = Kernel.ver_top,
            },
            new HelpEntry
            {
                Name = "wget",
                Usage = @"wget <link> <filename>",
                Work = "Download A File",
                Extra = @"",
                Version = Kernel.ver_wget,
            },
            new HelpEntry
            {
                Name = "loop",
                Usage = @"loop <range1>-<range2> <jump> <commandname>
loop <range1>-<range2> <jump> <commandname> <N* arg>",
                Work = "Loop From Range",
                Extra = @"Info: Use @count In arg To Use Counter Number",
                Version = Kernel.ver_loop,
            },
            new HelpEntry
            {
                Name = "registry",
                Usage = @"registry
registry <registry name> <value>
registry default <registry name>
registry export <filename>
registry import <filename>",
                Work = "Change Registry Value",
                Extra = @"Option: .default|.load",
                Version = Kernel.ver_registry,
            },
            new HelpEntry
            {
                Name = "reg",
                Usage = @"reg
reg <registry name> <value>
reg default <registry name>
reg export <filename>
reg import <filename>",
                Work = "Change Registry Value",
                Extra = @"Option: .default|.load",
                Version = Kernel.ver_registry,
            },
            new HelpEntry
            {
                Name = "unzip",
                Usage = @"unzip <filename>",
                Work = "Extract Zip File",
                Extra = @"",
                Version = Kernel.ver_unzip,
            },
            new HelpEntry
            {
                Name = "zip",
                Usage = @"zip <filename>",
                Work = "Zip A Folder Or File",
                Extra = @"",
                Version = Kernel.ver_zip,
            },
            new HelpEntry
            {
                Name = "renamedir",
                Usage = @"renamedir <oldname> <newname>",
                Work = "Rename A Folder",
                Extra = @"",
                Version = Kernel.ver_renamedir,
            },
            new HelpEntry
            {
                Name = "grep",
                Usage = @"grep <filename> <key>",
                Work = "Look For Text In File And Show The Matches",
                Extra = @"Option: .outbool|.outline|.outcount",
                Version = Kernel.ver_grep,
            },
            new HelpEntry
            {
                Name = "tput",
                Usage = @"tput cup <x> <y>
tput cuv <on off>
tput bel
tput rcup
tput cus <size>
tput scr <width> <height>
tput flash",
                Work = "Does Work According To Var",
                Extra = @"",
                Version = Kernel.ver_tput,
            },
            new HelpEntry
            {
                Name = "cs",
                Usage = @"cs
cs <tool num>",
                Work = "Clude Security Tools",
                Extra = @"",
                Version = Kernel.ver_cs,
            },
            new HelpEntry
            {
                Name = "info",
                Usage = @"info",
                Work = "Show Information About CludeCore",
                Extra = @"",
                Version = Kernel.ver_info,
            },
            new HelpEntry
            {
                Name = "whoami",
                Usage = @"whoami",
                Work = "Show System UserName",
                Extra = @"",
                Version = Kernel.ver_whoami,
            },
            new HelpEntry
            {
                Name = "web",
                Usage = @"web <site>",
                Work = "Use Chrome Browser",
                Extra = @"",
                Version = Kernel.ver_web,
            },
            new HelpEntry
            {
                Name = "version",
                Usage = @"version
version <commandname>",
                Work = "Show CludeCore Or Command Version",
                Extra = @"Option: .changelog",
                Version = Kernel.ver_version,
            },
            new HelpEntry
            {
                Name = "ver",
                Usage = @"ver
ver <commandname>",
                Work = "Show CludeCore Or Command Version",
                Extra = @"Option: .changelog",
                Version = Kernel.ver_version,
            },
            new HelpEntry
            {
                Name = "uptime",
                Usage = @"uptime",
                Work = "Show System Uptime",
                Extra = @"",
                Version = ver_uptime,
            },
            new HelpEntry
            {
                Name = "uname",
                Usage = @"uname",
                Work = "Show System Kernel Name",
                Extra = @"",
                Version = Kernel.ver_uname,
            },
            new HelpEntry
            {
                Name = "touch",
                Usage = @"touch <N*filename>",
                Work = "Create File",
                Extra = @"",
                Version = Kernel.ver_touch,
            },
            new HelpEntry
            {
                Name = "timer",
                Usage = @"timer <second>",
                Work = "Timer By Second",
                Extra = @"",
                Version = Kernel.ver_timer,
            },
            new HelpEntry
            {
                Name = "time",
                Usage = @"time
time <var>
time torch <filename>",
                Work = "Show System Time",
                Extra = @"Var: hour|minute|second",
                Version = Kernel.ver_time,
            },
            new HelpEntry
            {
                Name = "tag",
                Usage = @"tag
tag <text>",
                Work = "Change CludeCore Windows Tag",
                Extra = @"",
                Version = Kernel.ver_tag,
            },
            new HelpEntry
            {
                Name = "spell",
                Usage = @"spell <text>",
                Work = "Spelling Text And Show Text Length",
                Extra = @"",
                Version = Kernel.ver_spell,
            },
            new HelpEntry
            {
                Name = "space",
                Usage = @"space <line>",
                Work = "Print Empty Line",
                Extra = @"",
                Version = Kernel.ver_space,
            },
            new HelpEntry
            {
                Name = "sleep",
                Usage = @"sleep <second>",
                Work = "Sleep System By Second",
                Extra = @"",
                Version = Kernel.ver_sleep,
            },
            new HelpEntry
            {
                Name = "run",
                Usage = @"run <app>
run new",
                Work = "Run System App",
                Extra = @"",
                Version = Kernel.ver_run,
            },
            new HelpEntry
            {
                Name = "reverse",
                Usage = @"reverse <text>",
                Work = "Show Reverse Text",
                Extra = @"",
                Version = Kernel.ver_reverse,
            },
            new HelpEntry
            {
                Name = "rename",
                Usage = @"rename <oldname> <newname>",
                Work = "Rename A File",
                Extra = @"",
                Version = Kernel.ver_rename,
            },
            new HelpEntry
            {
                Name = "removedir",
                Usage = @"removedir <N*foldername>",
                Work = "Delete Folder",
                Extra = @"Option: .all",
                Version = ver_removedir,
            },
            new HelpEntry
            {
                Name = "remove",
                Usage = @"remove <N*filename>",
                Work = "Delete",
                Extra = @"",
                Version = ver_remove,
            },
            new HelpEntry
            {
                Name = "reboot",
                Usage = @"reboot",
                Work = "Reboot CludeCore",
                Extra = @"",
                Version = ver_reboot,
            },
            new HelpEntry
            {
                Name = "read",
                Usage = @"read <filename>",
                Work = "Show File Text Content",
                Extra = @"Option: .start|.end|.line",
                Version = ver_read,
            },
            new HelpEntry
            {
                Name = "random",
                Usage = @"random <N*arg>
random.<option> <length>
random.number <range1> <range2>",
                Work = "Many Random Works",
                Extra = @"Options: .text|.number|.char

Info: Can Mix Options",
                Version = Kernel.ver_random,
            },
            new HelpEntry
            {
                Name = "pwd",
                Usage = @"pwd",
                Work = "Show Current Working Address",
                Extra = @"",
                Version = Kernel.ver_pwd,
            },
            new HelpEntry
            {
                Name = "prompt",
                Usage = @"prompt",
                Work = "Change Shell Prompt And Color",
                Extra = @"Option: .default

Colors: random|red|blue|cyan|gray|green|yellow|magenta|white|darkred|darkblue|darkgreen|darkgray|darkyellow|darkcyan|darkmagenta",
                Version = Kernel.ver_prompt,
            },
            new HelpEntry
            {
                Name = "pipe",
                Usage = @"pipe <commandname>
pipe tofile <filename>
pipe addtofile <filename>
pipe from <filename> <commandname>",
                Work = "Use Last Command Result To New Command Input",
                Extra = @"",
                Version = Kernel.ver_pipe,
            },
            new HelpEntry
            {
                Name = "ping",
                Usage = @"ping <site>",
                Work = "Checking Access To An IP Address",
                Extra = @"",
                Version = Kernel.ver_ping,
            },
            new HelpEntry
            {
                Name = "paste",
                Usage = @"paste",
                Work = "Paste A Moved File In Address",
                Extra = @"",
                Version = Kernel.ver_paste,
            },
            new HelpEntry
            {
                Name = "notepad",
                Usage = @"notepad
notepad <filename>",
                Work = "Basic Text Editor",
                Extra = @"",
                Version = Kernel.ver_notepad,
            },
            new HelpEntry
            {
                Name = "move",
                Usage = @"move <filename>
move <foldername>",
                Work = "Move A File Or Folder",
                Extra = @"",
                Version = Kernel.ver_move,
            },
            new HelpEntry
            {
                Name = "math",
                Usage = @"math <formula>
math.avg <N*num>
math.sort <N*num>
math.parity <num>
math.abs <num>
math.sqrt <num>
math.round <num>
math.bmi <height> <weight>",
                Work = "Powerful Calculator",
                Extra = @"",
                Version = Kernel.ver_math,
            },
            new HelpEntry
            {
                Name = "makedir",
                Usage = @"makedir <N*foldername>",
                Work = "Create Folder In Address",
                Extra = @"",
                Version = Kernel.ver_makedir,
            },
            new HelpEntry
            {
                Name = "ls",
                Usage = @"ls
ls <address>",
                Work = "List Address Contents",
                Extra = @"Option: .info",
                Version = Kernel.ver_ls,
            },
            new HelpEntry
            {
                Name = "ishere",
                Usage = @"ishere <N*arg>",
                Work = "Checking Existence Of File In Address",
                Extra = @"",
                Version = Kernel.ver_ishere,
            },
            new HelpEntry
            {
                Name = "ip",
                Usage = @"ip",
                Work = "Show System IP And Hostname",
                Extra = @"",
                Version = Kernel.ver_ip,
            },
            new HelpEntry
            {
                Name = "history",
                Usage = @"history",
                Work = "Show Used Command List",
                Extra = @"Option: .clear|.save",
                Version = Kernel.ver_history,
            },          
            new HelpEntry
            {
                Name = "hello",
                Usage = @"hello",
                Work = "Say Hello World!",
                Extra = @"",
                Version = Kernel.ver_hello,
            },
            new HelpEntry
            {
                Name = "figlet",
                Usage = @"figlet <text>",
                Work = "Show Large Characters Made Up Of Ordinary Screen Characters",
                Extra = @"",
                Version = Kernel.ver_figlet,
            },
            new HelpEntry
            {
                Name = "exit",
                Usage = @"exit",
                Work = "Exit CludeCore OS",
                Extra = @"",
                Version = Kernel.ver_exit,
            },
            new HelpEntry
            {
                Name = "echo",
                Usage = @"echo <text>
echo @<color> <text>",
                Work = "Type Text And Vars",
                Extra = @"Var: @list.color|@time|@date|@shell|@user|@list.comment|@list.command|@tag|@system.version|@color|@drive|@t|@n|@prompt.color|@prompt|@runpath|@pastepath|@errorpath|@system.name|@breakrcpath|@screen|@historypath|@az|@za|@cursor.size|@screen.max|@cursor.position|@list.reg|@pid|@line

Colors: random|red|blue|cyan|gray|green|yellow|magenta|white|darkred|darkblue|darkgreen|darkgray|darkyellow|darkcyan|darkmagenta",
                Version = Kernel.ver_echo,
            },
            new HelpEntry
            {
                Name = "date",
                Usage = @"date
date <var>",
                Work = "Show System Date",
                Extra = @"Var: year|month|day|dayname",
                Version = Kernel.ver_date,
            },
            new HelpEntry
            {
                Name = "count",
                Usage = @"count <range1> <range2>
count <range1> <range2> <jump>",
                Work = "Type Numbers Between 2 Ranges",
                Extra = @"",
                Version = Kernel.ver_count,
            },
            new HelpEntry
            {
                Name = "copy",
                Usage = @"copy <N*filename>",
                Work = "Copy A File",
                Extra = @"",
                Version = Kernel.ver_copy,
            },
            new HelpEntry
            {
                Name = "color",
                Usage = @"color <colorname>
color f <colorname>
color",
                Work = "Change Color System",
                Extra = @"Option: .clear

Colors: random|red|blue|cyan|gray|green|yellow|magenta|white|darkred|darkblue|darkgreen|darkgray|darkyellow|darkcyan|darkmagenta",
                Version = Kernel.ver_color,
            },
            new HelpEntry
            {
                Name = "clear",
                Usage = @"clear",
                Work = "Clear Screen",
                Extra = @"",
                Version = Kernel.ver_clear,
            },
            new HelpEntry
            {
                Name = "chdrive",
                Usage = @"chdrive <drive>",
                Work = "Change System Working Drive",
                Extra = @"",
                Version = Kernel.ver_chdrive,
            },
            new HelpEntry
            {
                Name = "cd",
                Usage = @"cd
cd <path>
cd @desktop",
                Work = "Change System Working Directory",
                Extra = @"",
                Version = Kernel.ver_cd,
            },
            new HelpEntry
            {
                Name = "cboot",
                Usage = @"cboot",
                Work = "Boot To Clude OS",
                Extra = @"",
                Version = Kernel.ver_cboot,
            },
            new HelpEntry
            {
                Name = "cal",
                Usage = @"cal
cal <year>/<month>",
                Work = "Show The Calender",
                Extra = @"",
                Version = Kernel.ver_cal,
            },
            new HelpEntry
            {
                Name = "beep",
                Usage = @"beep
beep <frequency>",
                Work = "Make A Sound",
                Extra = @"",
                Version = Kernel.ver_beep,
            },
            new HelpEntry
            {
                Name = "brix",
                Usage = @"brix <filename>",
                Work = "Editing A File Or Create New File For Edit",
                Extra = @"Info: Advance TextEditor For CludeCore

BrixCommand: .s|.e|.ls|.cp|.p|;<line>|;start|;end|;mid|.ch|.se|.as <text>|.ae <text>|.run|.ll <range> <text>|.lw <range> <text> 

Option: .help",
                Version = Kernel.ver_brix,
            },
            new HelpEntry
            {
                Name = "torch",
                Usage = @"torch <filename>
;<filename>
torch startup <filename>
torch startup reset
torch help <methodname>
torch help byname
torch help bygroup
torch new
buffer",
                Work = "Run Torch Language Project",
                Extra = @"Info: Torch Is Programing Language On CludeCore   

Startup: Run Torch Script Before System Boot 

Buffer Commands: .run;|.exit;|.clear;|.list;",
                Version = Kernel.Torch_Version,
            },
        };


        public static void Help_Show_Command_Usage(string name)
        {
            History.Add("help");
            var entry = Help.Entries.FirstOrDefault(e => e.Name == name.Trim().ToLower());
            if (entry == null)
            {
                Error.HelpNotFound(name);
            }
            else
            {
                int usageCount = entry.Usage.Split('\n').Length;
                if (usageCount == 1)
                {
                    Console.WriteLine("Usage: " + entry.Usage);
                }
                else
                {
                    string[] usages = entry.Usage.Split('\n');
                    for (int i = 0; i < usageCount; i++)
                    {
                        Console.WriteLine("Usage" + (i + 1) + ": " + usages[i]);
                        if (i != usageCount-1)
                        {
                            Console.WriteLine();
                        }
                    }
                }
            }
        }
        public static void Help_Show_Command_Work(string name)
        {
            History.Add("help");
            var entry = Help.Entries.FirstOrDefault(e => e.Name == name.Trim().ToLower());
            if (entry == null)
            {
                Error.HelpNotFound(name);
            }
            else
            {
                Console.WriteLine("Work: " + entry.Work);
                Result = entry.Work;
            }
        }
        public static void Help_Show_Command_Version(string name)
        {
            History.Add("version");
            switch (name.Trim().ToLower())
            {
                case "break":
                case "breakshell":
                case "shell":
                    Console.WriteLine("v" + Break_Version);
                    Result = Break_Version;
                    break;
                case "clude":
                case "cludecore":
                case "cludecoreos":
                case "cludecore os":
                    Console.WriteLine("v" + CludeCore_Version);
                    Result = CludeCore_Version;
                    break;
                case "patch":
                case "cludepatch":
                case "cludecorepatch":
                    Console.WriteLine(Patch_Version);
                    Result = Patch_Version;
                    break;
                default:
                    var entry = Help.Entries.FirstOrDefault(e => e.Name == name.Trim().ToLower());
                    if (entry == null)
                    {
                        Error.VersionNotFound(name);
                    }
                    else
                    {
                        Console.WriteLine("v" + entry.Version);
                        Result = entry.Version;
                    }
                    break;
            }
        }
        public static void Help_Show_Main()
        {
            History.Add("help");
            Result = "help";
            var names = Help.Entries.Select(e => e.Name).ToList();
            names.Sort();
            foreach (var name in names)
            {
                var entry = Help.Entries.FirstOrDefault(e => e.Name == name);
                string space = "";
                for (int i = 0; i < 16 - name.Length; i++)
                {
                    space += " ";
                }
                Console.WriteLine(name+space+entry.Work);
            }
            Console.WriteLine();
            Console.WriteLine("Enter 'help <commandname>' To Show More About Command.");
            Console.WriteLine();
        }
        public static void Help_Show_Command_Full(string name)
        {
            History.Add("help");
            var entry = Help.Entries.FirstOrDefault(e => e.Name == name.Trim().ToLower());
            if (entry == null)
            {
                Error.HelpNotFound(name);
            }
            else
            {
                string line = "";
                for (int i = 0; i < Console.WindowWidth - 1; i++)
                {
                    line += "*";
                }
                Console.WriteLine(line);
                Console.WriteLine("Name: " + entry.Name);
                Console.WriteLine();
                int usageCount = entry.Usage.Split('\n').Length;
                if (usageCount == 1)
                {
                    Console.WriteLine("Usage: "+entry.Usage);
                    Console.WriteLine();
                }
                else
                {
                    string[] usages = entry.Usage.Split('\n'); 
                    for (int i = 0; i < usageCount; i++)
                    {
                        Console.WriteLine("Usage"+(i+1)+": " + usages[i]);
                        Console.WriteLine();
                    }
                }
                if (entry.Extra != "")
                {
                    Console.WriteLine(entry.Extra);
                    Console.WriteLine();
                }
                Console.WriteLine("Work: " + entry.Work);
                Console.WriteLine();
                Console.WriteLine("Version: " + entry.Version);             
                Console.WriteLine(line);
            }
        }
    }
}

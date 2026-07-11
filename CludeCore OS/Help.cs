using System;

namespace CludeCoreOS
{
    public class Help : Kernel
    {

        public static void help(string command)
        {
            History.Add("help");
            command = command.Trim();
            switch(command.Trim().ToLower())
            {
                #region command
                case "sha1x":
                    help_sha1x();
                    break;
                case "stat":
                    help_stat();
                    break;
                case "backup":
                case "backup.save":
                case "backup.restorepoint":
                    help_backup();
                    break;
                case "restorepoint":
                    help_restorepoint();
                    break;
                case "repairnow":
                    help_repairnow();
                    break;
                case "highsecurity":
                    help_highsecurity();
                    break;
                case "errorlog":
                    help_errorlog();
                    break;
                case "scannow":
                    help_scannow();
                    break;
                case "restart":
                    help_restart();
                    break;
                case "gc":
                    help_gc();
                    break;
                case "mem":
                    help_mem();
                    break;
                case "tree":
                    help_tree();
                    break;
                case "filetext":
                case "filetext.add":
                case "filetext.write":
                case "filetext.clear":
                    help_filetext();
                    break;
                case "torch":
                    help_torch();
                    break;
                case "devlist":
                    help_devlist();
                    break;
                case "wssv":
                    help_wssv();
                    break;
                case "nslookup":
                    help_nslookup();
                    break;
                case "dns":
                    help_dns();
                    break;
                case "kill":
                    help_kill();
                    break;
                case "top":
                    help_top();
                    break;
                case "wget":
                    help_wget();
                    break;
                case "loop":
                    help_loop();
                    break;
                case "registry":
                case "registry.default":
                case "reg":
                case "reg.default":
                    help_registry();
                    break;
                case "unzip":
                    help_unzip();
                    break;
                case "zip":
                    help_zip();
                    break;
                case "grep":
                case "grep.outbool":
                case "grep.outline":
                case "grep.outcount":
                    help_grep();
                    break;
                case "renamedir":
                    help_renamedir();
                    break;               
                case "tput":
                    help_tput();
                    break; 
                case "cs":
                    help_cs();
                    break;
                case "info":
                    help_info();
                    break;
                case "help":
                    help_help();
                    break;                       
                case "exit":
                    help_exit();
                    break;
                case "time":
                    help_time();
                    break;
                case "date":
                    help_date();
                    break;
                case "echo":
                    help_echo();
                    break;
                case "prompt":
                    help_prompt();
                    break;
                case "color":
                case "color.clear":
                    help_color();
                    break;
                case "cd":
                    help_cd();
                    break;
                case "pwd":
                    help_pwd();
                    break;
                case "clear":
                    help_clear();
                    break;
                case "ls":
                case "ls.info":
                    help_ls();
                    break;
                case "hello":
                    help_hello();
                    break;
                case "version":
                case "ver":
                case "version.changelog":
                case "ver.changelog":
                    help_version();
                    break;
                case "ip":
                    help_ip();
                    break;
                case "tag":
                    help_tag();
                    break;
                case "beep":
                    help_beep();
                    break;
                case "paste":
                    help_paste();
                    break;
                case "uname":
                    help_uname();
                    break;
                case "whoami":
                    help_whoami();
                    break;
                case "reboot":
                    help_reboot();
                    break;
                case "history":
                case "history.save":
                case "history.clear":
                    help_history();
                    break;
                case "cal":
                    help_cal();
                    break;
                case "uptime":
                    help_uptime();
                    break;
                case "cboot":
                    help_cboot();
                    break;
                case "touch":
                    help_touch();
                    break;
                case "copy":
                    help_copy();
                    break;
                case "figlet":
                    help_figlet();
                    break;
                case "remove":
                    help_remove();
                    break;
                case "removedir":
                case "removedir.all":
                    help_removedir();
                    break;
                case "chdrive":
                    help_chdrive();
                    break;
                case "math":
                case "math.avg":
                case "math.bmi":
                case "math.parity":
                case "math.round":
                case "math.sqrt":
                case "math.abs":
                case "math.sort":
                    help_math();
                    break;
                case "count":
                    help_count();
                    break;
                case "rename":
                    help_rename();
                    break;
                case "makedir":
                    help_makedir();
                    break;
                case "ishere":
                    help_ishere();
                    break;
                case "read":
                case "read.end":
                case "read.start":
                case "read.line":
                    help_read();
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
                    help_random();
                    break;
                case "space":
                    help_space();
                    break;
                case "spell":
                    help_spell();
                    break;
                case "reverse":
                    help_reverse();
                    break;
                case "timer":
                    help_timer();
                    break;
                case "move":
                    help_move();
                    break;
                case "sleep":
                    help_sleep();
                    break;
                case "run":
                    help_run();
                    break;
                case "web":
                    help_web();
                    break;
                case "notepad":
                    help_notepad();
                    break;
                case "ping":
                    help_ping();
                    break;
                case "pipe":
                    help_pipe();
                    break;
                case "brix":
                    help_brix();
                    break;
                default:
                case "":
                    Error.HelpNotFound(command.Trim());
                    break;
                    #endregion
            }
            Result = command.Trim();
        }
        public static void Main_Help()
        {
            History.Add("help");
            Result = "help";
            Console.WriteLine(@"backup       Backup And RestoreBackup
beep         Make A Sound
brix         Create New File For Edit
cal          Show Today Calender
cboot        Boot To Clude OS
cd           Change System Working Directory
chdrive      Change System Working Drive
clear        Clear Screen
color        Change System Color
copy         Copy A File
count        Type Number Between 2 Ranges
cs           Clude Security Tools 
date         Show System Date
devlist      Show All Connected Devices In OS
dns          Show Dns And Adapter Names
echo         Type Your Text & Echo Var
errorlog     Show Errors Log
exit         Exit CludeCore OS
figlet       Show Large Characters Made Up Of Ordinary Screen Characters
filetext     Edit File Text Content
gc           Trigger Garbage Collector And Free Memory
grep         Look For Text In File & Show The Matches
hello        Say Hello World!
help         Show Information About Command
highsecurity Switch HighSecurity Mode
history      Show Used Command List
ip           Show System IP & HostName
info         Show Information About CludeCore
ishere       Checking Existence Of File In Address
kill         Kill A Task
loop         Loop From Range
ls           List Address Contents
makedir      Create Folder In Address
math         Powerful Calculator
mem          Show System Memory Usage
move         Move A File Or Folder
notepad      Basic Text Editor
nslookup     Resolve HostName And IP Addresse To Each Others
paste        Paste A Moved File In Address
ping         Checking Access To An IP Address
pipe         Use Last Command Result To New Command Input
prompt       Change Shell Prompt Text & Color
pwd          Show Current Working Address
random       Many Random Works
read         Show File Text Content
reboot       Reboot CludeCore OS
registry     Change Registry Value
remove       Delete File
removedir    Delete Folder
rename       Rename A File
restart      Restart CludeCore OS
renamedir    Rename A Folder
repairnow    Repair System Directorys
restorepoint Save Or Load Restorepoint
reverse      Show Reversed Text
run          Run System Apps
scannow      Security Scan Of Scripts Files
sha1x        Generate Sha1x Hash From Files
sleep        Sleep System By Second
space        Print Empty Line
spell        Spelling Text & Show Text Length
stat         Show Information About File Or Folder
tag          Change CludeCore Windows Tag
time         Show System Time
timer        Timer By Second
top          Monitoring System Process
torch        Run Torch Language Project
touch        Create File
tput         Does Work According Var
tree         Display Directorys As A Tree
uname        Show System Kernel Name
unzip        Extract Zip File
uptime       Show System Uptime
version      Show CludeCore Or Command Version
web          Use Chrome Browser
wget         Download A File
whoami       Show System UserName
wssv         View Html Source Code Of WebSite
zip          Zip A Folder Or File");

            Console.WriteLine();
            Console.WriteLine("Enter 'help <commandname>' To Show More About Command.");
            Console.WriteLine();
        }




        public static void help_sha1x()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: sha1x                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: sha1x <filename>                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: sha1x <hash filename>              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Generate Sha1x Hash From Files       *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_sha1x);
            Console.WriteLine("**********************************************");
        }
        public static void help_stat()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: stat                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: stat <filename>                    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: stat <foldername>                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show Information About File Or Folder*");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_stat);
            Console.WriteLine("**********************************************");
        }
        public static void help_backup()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: backup                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: backup.save <name>                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: backup.restore <name>              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Backup And RestoreBackup             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_backup);
            Console.WriteLine("**********************************************");
        }
        public static void help_restorepoint()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: restorepoint                         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: restorepoint save <on or off>      *");
            Console.WriteLine("*         <name>                             *");
            Console.WriteLine("* Usage2: restorepoint load <name>           *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Save Or Load Restorepoint            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_restorepoint);
            Console.WriteLine("**********************************************");
        }
        public static void help_repairnow()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: repairnow                            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: repairnow                           *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Repair System Directorys             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_repairnow);
            Console.WriteLine("**********************************************");
        }
        public static void help_highsecurity()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: highsecurity                         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: highsecurity <on or off>            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Switch HighSecurity Mode             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_highsecurity);
            Console.WriteLine("**********************************************");
        }
        public static void help_errorlog()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: errorlog                             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: errorlog                            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show Errors Log                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_errorlog);
            Console.WriteLine("**********************************************");
        }
        public static void help_scannow()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: scannow                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: scannow                             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Security Scan Of Scripts Files       *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_scannow);
            Console.WriteLine("**********************************************");
        }
        public static void help_restart()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: restart                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: restart                             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Restart CludeCore OS                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_restart);
            Console.WriteLine("**********************************************");
        }
        public static void help_gc()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: gc                                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: gc                                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Trigger Garbage Collector And Free   *");
            Console.WriteLine("*       Memory                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_gc);
            Console.WriteLine("**********************************************");
        }
        public static void help_mem()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: mem                                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: mem                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show System Memory Usage             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_mem);
            Console.WriteLine("**********************************************");
        }
        public static void help_tree()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: tree                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: tree                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Display Directorys As A Tree         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                            *", ver_tree);
            Console.WriteLine("**********************************************");
        }
        public static void help_filetext()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: filetext                             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: filetext.add <filename> <text>     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: filetext.write <filename> <text>   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage3: filetext.clear <filename>          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Edit File Text Content               *");          
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_filetext);
            Console.WriteLine("**********************************************");
        }
        public static void help_devlist()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: devlist                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: devlist                             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show All Connected Devices In OS     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                            *", ver_devlist);
            Console.WriteLine("**********************************************");
        }
        public static void help_wssv()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: wssv                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: wssv <link>                         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: View Html Source Code Of WebSite     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_wssv);
            Console.WriteLine("**********************************************");
        }
        public static void help_nslookup()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: nslookup                             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: nslookup <ip>                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: nslookup <hostname>                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Resolve HostName And IP Addresse To  *");
            Console.WriteLine("*       Each Others                          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                            *", ver_nslookup);
            Console.WriteLine("**********************************************");
        }
        public static void help_dns()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: dns                                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: dns                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show Dns And Adapter Names           *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                            *", ver_dns);
            Console.WriteLine("**********************************************");
        }
        public static void help_kill()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: kill                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: kill <pid>                          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Kill A Task                          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                            *", ver_kill);
            Console.WriteLine("**********************************************");
        }
        public static void help_top()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: top                                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: top                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Monitoring System Process            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                            *", ver_top);
            Console.WriteLine("**********************************************");
        }
        public static void help_wget()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: wget                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: wget <link> <filename>              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Download A File                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_wget);
            Console.WriteLine("**********************************************");
        }
        public static void help_loop()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: loop                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: loop <range1>-<range2> <jump>      *");
            Console.WriteLine("*        <commandname>                       *");
            Console.WriteLine("* Usage2: loop <range1>-<range2> <jump>      *");
            Console.WriteLine("*        <commandname> n<arg>                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Info: Use @count In arg To Use Counter Num *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Loop From Range                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_loop);
            Console.WriteLine("**********************************************");
        }
        public static void help_registry()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: registry|reg                         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: registry                           *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: registry <registry name> <value>   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage3: registry default <registry name>   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage4: registry export <file name>        *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage5: registry import <file name>        *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Change Registry Value                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Option: .default|.load                     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_registry);
            Console.WriteLine("**********************************************");
        }
        public static void help_unzip()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: unzip                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: unzip <filename>                    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Extract Zip File                     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_unzip);
            Console.WriteLine("**********************************************");
        }
        public static void help_zip()
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: zip                                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: zip <filename>                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Zip A Folder Or File                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_zip);
            Console.WriteLine("**********************************************");
        }
        public static void help_renamedir()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: renamedir                            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: renamedir <oldname> <newname>       *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Rename A Folder                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_renamedir);
            Console.WriteLine("**********************************************");
        }
        public static void help_grep()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: grep                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: grep <filename> <key>               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Look For Text In File & Show The     *");
            Console.WriteLine("*       Matches                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Option: .outbool|.outline|.outcount        *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                            *", ver_grep);
            Console.WriteLine("**********************************************");
        }
        public static void help_tput()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: tput                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: tput cup <x> <y>                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: tput cuv <on or off>               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage3: tput bel                           *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage4: tput rcup                          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage5: tput cus <size>                    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage6: tput scr <width> <height>          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage7: tput flash                         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Does Work According Var              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_tput);
            Console.WriteLine("**********************************************");
        }
        public static void help_cs()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: cs                                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: cs                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: cs <tool num>                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Clude Security Tools                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_cs);
            Console.WriteLine("**********************************************");
        }
        public static void help_info()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: info                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: info                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show Information About CludeCore     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_info);
            Console.WriteLine("**********************************************");
        }
        public static void help_whoami()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: whoami                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: whoami                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show System UserName                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_whoami);
            Console.WriteLine("**********************************************");
        }
        public static void help_web()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: web                                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: web <site>                          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Use Chrome Browser                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_web);
            Console.WriteLine("**********************************************");
        }
        public static void help_version()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: version|ver                          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: version                            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: version <commandname>              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show CludeCore Or Command Version    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Option: .changelog                         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_version);
            Console.WriteLine("**********************************************");
        }
        public static void help_uptime()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: uptime                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: uptime                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show System Uptime                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                            *", ver_uptime);
            Console.WriteLine("**********************************************");
        }
        public static void help_uname()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: uname                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: uname                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show System Kernel Name              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_uname);
            Console.WriteLine("**********************************************");
        }
        public static void help_touch()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: touch                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: touch n<filename>                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Create File                          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_touch);
            Console.WriteLine("**********************************************");
        }
        public static void help_timer()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: timer                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: timer <second>                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Timer By Second                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_timer);
            Console.WriteLine("**********************************************");
        }
        public static void help_time()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: time                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: time                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: time <var>                         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage3: time torch <filename>              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Var: hour|minute|second                    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show System Time                     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_time);
            Console.WriteLine("**********************************************");
        }
        public static void help_tag()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: tag                                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: tag                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: tag <text>                         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Change CludeCore Windows Tag         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_tag);
            Console.WriteLine("**********************************************");
        }

        public static void help_spell()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: spell                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: spell <text>                        *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Spelling Text & Show Text Length     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_spell);
            Console.WriteLine("**********************************************");
        }
        public static void help_space()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: space                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: space <line>                        *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Print Empty Line                     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_space);
            Console.WriteLine("**********************************************");
        }
        public static void help_sleep()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: sleep                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: sleep <second>                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Sleep System By Second               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_sleep);
            Console.WriteLine("**********************************************");
        }
        
        public static void help_run()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: run                                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: run <app>                          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: run new                            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Run System Apps                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_run);
            Console.WriteLine("**********************************************");
        }
        public static void help_reverse()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: reverse                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: reverse <text>                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show Reversed Text                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_reverse);
            Console.WriteLine("**********************************************");
        }
        public static void help_rename()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: rename                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: rename <oldname> <newname>          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Rename A File                        *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_rename);
            Console.WriteLine("**********************************************");
        }
        public static void help_removedir()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: removedir                            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: removedir n<foldername>             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Delete Folder                        *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Option: .all                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_removedir);
            Console.WriteLine("**********************************************");
        }
        public static void help_remove()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: remove                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: remove n<filename>                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Delete File                          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_remove);
            Console.WriteLine("**********************************************");
        }
        public static void help_reboot()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: reboot                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: reboot                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Reboot CludeCore OS                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_reboot);
            Console.WriteLine("**********************************************");
        }
        public static void help_read()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: read                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: read <filename>                     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show File Text Content               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Option: .start|.end|.line                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_read);
            Console.WriteLine("**********************************************");
        }
        public static void help_random()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: random                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: random n<arg>                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: random.<options> <length>          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage3: random.number <range1> <range2>    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Many Random Works                    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Option: .text|.number|.char                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Info: Can Mix Options                      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_random);
            Console.WriteLine("**********************************************");
        }
        public static void help_pwd()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: pwd                                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: pwd                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show Current Working Address         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_pwd);
            Console.WriteLine("**********************************************");
        }
        public static void help_prompt()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: prompt                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: prompt                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Change Shell Prompt Text & Color     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Option: .default                           *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Colors: random|red|blue|cyan|gray|green    *");
            Console.WriteLine("*         yellow|magenta|white|darkred       *");
            Console.WriteLine("*         darkblue|darkgreen|darkgray        *");
            Console.WriteLine("*         darkyellow|darkcyan|darkmagenta    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_prompt);
            Console.WriteLine("**********************************************");
        }
        public static void help_pipe()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: ping                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: pipe <commandname>                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: pipe tofile <filename>             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage3: pipe addtofile <filename>          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage4: pipe from <filename> <commandname> *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Use Last Command Result To New       *");
            Console.WriteLine("*       Command Input                        *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_pipe);
            Console.WriteLine("**********************************************");
        }
        public static void help_ping()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: ping                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: ping <site>                         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Checking Access To An IP Address     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                            *", ver_ping);
            Console.WriteLine("**********************************************");
        }
        public static void help_paste()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: paste                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: paste                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Paste A Moved File In Address        *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_paste);
            Console.WriteLine("**********************************************");
        }
        public static void help_notepad()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: notepad                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: notepad                            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: notepad <filename>                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Basic Text Editor                    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_notepad);
            Console.WriteLine("**********************************************");
        }
        public static void help_move()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: move                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: move <filename>                    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: move <foldername>                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Move A File Or Folder                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_move);
            Console.WriteLine("**********************************************");
        }
        public static void help_math()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: math                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: math <formula>                     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: math.avg n<num>                    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage3: math.sort n<num>                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage4: math.parity <num>                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage5: math.abs <num>                     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage6: math.sqrt <num>                    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage7: math.round <num>                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage8: math.bmi <height> <weight>         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Powerful Calculator                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Option: .avg|.comp|.parity|.abs|.sqrt      *");
            Console.WriteLine("*         .round|.bmi                        *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_math);
            Console.WriteLine("**********************************************");
        }
        public static void help_makedir()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: makedir                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: makedir n<foldername>               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Create Folder In Address             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_makedir);
            Console.WriteLine("**********************************************");
        }
        public static void help_ls()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: ls                                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: ls                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: ls <address>                       *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: List Address Contents                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Option: .info                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_ls);
            Console.WriteLine("**********************************************");
        }

        public static void help_ishere()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: ishere                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: ishere n<filename>                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Checking Existence Of File In Address*");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_ishere);
            Console.WriteLine("**********************************************");
        }
        public static void help_ip()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: ip                                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: ip                                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show System IP & HostName            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                            *", ver_ip);
            Console.WriteLine("**********************************************");
        }
        public static void help_history()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: history                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: history                             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show Used Command List               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Option: .clear|.save                       *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_history);
            Console.WriteLine("**********************************************");
        }
        public static void help_help()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: help                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: help                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: help <commandname>                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show Information About Command       *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_help);
            Console.WriteLine("**********************************************");
        }
        public static void help_hello()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: hello                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: hello                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Say Hello World!                     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_hello);
            Console.WriteLine("**********************************************");
        }
        public static void help_figlet()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: figlet                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: figlet <text>                       *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show Large Characters Made Up Of     *");
            Console.WriteLine("*       Ordinary Screen Characters           *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_figlet);
            Console.WriteLine("**********************************************");
        }
        public static void help_exit()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: exit                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: exit                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Exit CludeCore OS                    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_exit);
            Console.WriteLine("**********************************************");
        }
        public static void help_echo()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: echo                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: echo <text>                        *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: echo @color <text>                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Type Your Text & Echo Var            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Var: @list.color|@time|@date|@shell|@user  *");
            Console.WriteLine("*      @list.comment|@list.command|@tag      *");
            Console.WriteLine("*      @system.version|@color|@drive|@t|@n   *");
            Console.WriteLine("*      @prompt.color|@prompt|@runpath        *");
            Console.WriteLine("*      @pastepath|@errorpath|@system.name    *");
            Console.WriteLine("*      @breakrcpath|@screen|@historypath     *");
            Console.WriteLine("*      @az|@za|@cursor.size|@screen.max      *");
            Console.WriteLine("*      @cursor.position|@list.reg|@pid|@line *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Colors: random|red|blue|cyan|gray|green    *");
            Console.WriteLine("*         yellow|magenta|white|darkred       *");
            Console.WriteLine("*         darkblue|darkgreen|darkgray        *");
            Console.WriteLine("*         darkyellow|darkcyan|darkmagenta    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_echo);
            Console.WriteLine("**********************************************");
        }
        public static void help_date()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: date                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: date                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: date <var>                         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Var: year|month|day|dayname                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show System Date                     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_date);
            Console.WriteLine("**********************************************");
        }
        public static void help_count()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: count                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: count <range1> <range2>            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: count <jump> <range1> <range2>     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Type Number Between 2 Ranges         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_count);
            Console.WriteLine("**********************************************");
        }
        public static void help_copy()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: copy                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: copy n<filename>                    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Copy A File                          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_copy);
            Console.WriteLine("**********************************************");
        }
        public static void help_color()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: color                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: color <colorname>                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: color f <colorname>                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage3: color                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Change System Color                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Option: .clear                             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Colors: random|red|blue|cyan|gray|green    *");
            Console.WriteLine("*         yellow|magenta|white|darkred       *");
            Console.WriteLine("*         darkblue|darkgreen|darkgray        *");
            Console.WriteLine("*         darkyellow|darkcyan|darkmagenta    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_color);
            Console.WriteLine("**********************************************");
        }
        public static void help_clear()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: clear                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: clear                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Clear Screen                         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_clear);
            Console.WriteLine("**********************************************");
        }
        public static void help_chdrive()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: chdrive                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: chdrive <drive>                     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Change System Working Drive          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_chdrive);
            Console.WriteLine("**********************************************");
        }
        public static void help_cd()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: cd                                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: cd                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: cd <path>                          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage3: cd @desktop                        *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Change System Working Directory      *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_cd);
            Console.WriteLine("**********************************************");
        }
        public static void help_cboot()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: cboot                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: cboot                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Boot To Clude OS                     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_cboot);
            Console.WriteLine("**********************************************");
        }
        public static void help_cal()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: cal                                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: cal                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: cal <year>/<month>                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Show Today Calender                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                            *", ver_cal);
            Console.WriteLine("**********************************************");
        }
       

        public static void help_beep()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: beep                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: beep                               *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: beep <frequency>                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Make A Sound                         *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_beep);
            Console.WriteLine("**********************************************");
        }
        public static void help_brix()
        {
           
            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: brix                                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage: brix <filename>                     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Info: Advance TextEditor For CludeCore     *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Editing A File Or Create New File    *");
            Console.WriteLine("*       For Edit                             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* BrixCommand: .s|.e|.ls|.cp|.p|;<line>      *");
            Console.WriteLine("*              ;start|;end|;mid|.ch|.se      *");
            Console.WriteLine("*              .as <text>|.ae <text>|.run    *");
            Console.WriteLine("*              .ll <range> <text>            *");
            Console.WriteLine("*              .lw <range> <text>            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Option: .help                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Version: {0}                               *", ver_brix);
            Console.WriteLine("**********************************************");
        }
       

        public static void help_torch()
        {

            Console.WriteLine("**********************************************");
            Console.WriteLine("* Name: Torch                                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage1: torch <filename>                   *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage2: ;<filename>                        *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage3: torch startup <filename>           *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage4: torch startup reset                *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage5: torch help <methodname>            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage6: torch help byname                  *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage7: torch help bygroup                 *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage8: torch new                          *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Usage9: buffer                             *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Info: Torch Is Programing Language On      *");
            Console.WriteLine("*       CludeCore                            *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Startup: Run Torch Script Before System    *");
            Console.WriteLine("*          Boot                              *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Buffer Commands: .run;|.exit;|.clear;      *");
            Console.WriteLine("*                  .list;                    *");
            Console.WriteLine("*                                            *");
            Console.WriteLine("* Work: Run Torch Language Project           *");
            Console.WriteLine("*                                            *");
            string space = "";
            for (int i = 1; i <= 34 - Torch_Version.Length; i++)
            {
                space += " ";
            }
            Console.WriteLine("* Version: {0}{1}*", Torch_Version, space);
            Console.WriteLine("**********************************************");
        }













    }
}

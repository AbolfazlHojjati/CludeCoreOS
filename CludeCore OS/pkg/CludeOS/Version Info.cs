using System;
using Shell;

namespace Version_Info
{

    public class Versions : Commands
    {

        public static void Version_Note()
        {
            ++count;
            history.Add(" -Version Note");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("*****************************************************************");
            Console.WriteLine(" *Update {0} Patch {1} Notes", CludeOS_Version, Patch_Version);
            Console.WriteLine();
            Console.WriteLine(" -Update CBoot Command.");
            Console.WriteLine(" -Remove Shortcut At All.");
            Console.WriteLine(" -Update All Help Texts.");
            Console.WriteLine(" -Better Performance In Shell");
            Console.WriteLine(" -Fix Some Security Bug.");
            Console.WriteLine("*****************************************************************");
            Shell.Shell.Break();
        }
        public static void Version()
        {
            ++count;
            history.Add(" -Version");
            Console.WriteLine();
            string bit;
            if (Environment.Is64BitOperatingSystem) { bit = "64"; }
            else { bit = "32"; }
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" Alpha v{0} >> Patch {1}", CludeOS_Version, Patch_Version);
            Console.WriteLine();
            Console.WriteLine(" Shell: Break Shell v{0}", Shell_Version);
            Console.WriteLine();
            Console.WriteLine(" Security: CS v{0}", Security_Version);
            Console.WriteLine();
            Console.WriteLine(" System: {0} & {1} Bit", Environment.OSVersion.Version, bit);
            Shell.Shell.Break();
        }
        public static void Version_CludeOS()
        {
            ++count;
            history.Add(" -Version");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" Alpha v{0} >> Patch {1}", CludeOS_Version, Patch_Version);
            Shell.Shell.Break();
        }
        public static void Version_Shell()
        {
            ++count;
            history.Add(" -Version");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" Shell: Break Shell v{0}", Shell_Version);
            Shell.Shell.Break();
        }
        public static void Version_Security()
        {
            ++count;
            history.Add(" -Version");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" Security: CS v{0}", Security_Version);
            Shell.Shell.Break();
        }
        public static void Version_System()
        {
            ++count;
            history.Add(" -Version");
            Console.WriteLine();
            string bit;
            if (Environment.Is64BitOperatingSystem) { bit = "64"; }
            else { bit = "32"; }
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" System: {0} & {1} Bit", Environment.OSVersion.Version, bit);
            Shell.Shell.Break();
        }

        public static void ver_command_date()
        {
            Console.WriteLine();
            Console.WriteLine(" Date Version: {0}", ver_date);
            Shell.Shell.Break();
        }
        public static void ver_command_counter()
        {
            Console.WriteLine();
            Console.WriteLine(" Counter Version: {0}", ver_counter);
            Shell.Shell.Break();
        }
        public static void ver_command_comparator()
        {
            Console.WriteLine();
            Console.WriteLine(" Comparator Version: {0}", ver_comparator);
            Shell.Shell.Break();
        }
        public static void ver_command_coin()
        {
            Console.WriteLine();
            Console.WriteLine(" Coin Version: {0}", ver_coin);
            Shell.Shell.Break();
        }
        public static void ver_command_clearall()
        {
            Console.WriteLine();
            Console.WriteLine(" Clear All Version: {0}", ver_clearall);
            Shell.Shell.Break();
        }
        public static void ver_command_clear()
        {
            Console.WriteLine();
            Console.WriteLine(" Clear Version: {0}", ver_clear);
            Shell.Shell.Break();
        }
        public static void ver_command_character()
        {
            Console.WriteLine();
            Console.WriteLine(" Character Version: {0}", ver_character);
            Shell.Shell.Break();
        }
        public static void ver_command_calculator()
        {
            Console.WriteLine();
            Console.WriteLine(" Calculator Version: {0}", ver_calculator);
            Shell.Shell.Break();
        }
        public static void ver_command_bmi()
        {
            Console.WriteLine();
            Console.WriteLine(" Bmi Version: {0}", ver_bmi);
            Shell.Shell.Break();
        }
        public static void ver_command_bigtosmall()
        {
            Console.WriteLine();
            Console.WriteLine(" Big To Small Version: {0}", ver_bigtosmall);
            Shell.Shell.Break();
        }
        public static void ver_command_banner()
        {
            Console.WriteLine();
            Console.WriteLine(" Banner Version: {0}", ver_banner);
            Shell.Shell.Break();
        }
        public static void ver_command_average()
        {
            Console.WriteLine();
            Console.WriteLine(" Average Version: {0}", ver_average);
            Shell.Shell.Break();
        }
        public static void ver_command_dice()
        {
            Console.WriteLine();
            Console.WriteLine(" Dice Version: {0}", ver_dice);
            Shell.Shell.Break();
        }
        public static void ver_command_division()
        {
            Console.WriteLine();
            Console.WriteLine(" Division Version: {0}", ver_division);
            Shell.Shell.Break();
        }
        public static void ver_command_echo()
        {
            Console.WriteLine();
            Console.WriteLine(" Echo Version: {0}", ver_echo);
            Shell.Shell.Break();
        }
        public static void ver_command_odd()
        {
            Console.WriteLine();
            Console.WriteLine(" Odd & Even Version: {0}", ver_odd);
            Shell.Shell.Break();
        }
        public static void ver_command_exit()
        {
            Console.WriteLine();
            Console.WriteLine(" Exit Version: {0}", ver_exit);
            Shell.Shell.Break();
        }
        public static void ver_command_familyname()
        {
            Console.WriteLine();
            Console.WriteLine(" FamilyName Version: {0}", ver_familyname);
            Shell.Shell.Break();
        }
        public static void ver_command_game()
        {
            Console.WriteLine();
            Console.WriteLine(" Game Version: {0}", ver_game);
            Shell.Shell.Break();
        }
        public static void ver_command_help()
        {
            Console.WriteLine();
            Console.WriteLine(" Help Version: {0}", ver_help);
            Shell.Shell.Break();
        }
        public static void ver_command_home()
        {
            Console.WriteLine();
            Console.WriteLine(" Home Version: {0}", ver_home);
            Shell.Shell.Break();
        }
        public static void ver_command_info()
        {
            Console.WriteLine();
            Console.WriteLine(" Info Version: {0}", ver_info);
            Shell.Shell.Break();
        }
        public static void ver_command_letter()
        {
            Console.WriteLine();
            Console.WriteLine(" Letter Version: {0}", ver_letter);
            Shell.Shell.Break();
        }
        public static void ver_command_luckydraw()
        {
            Console.WriteLine();
            Console.WriteLine(" Lucky Draw Version: {0}", ver_luckydraw);
            Shell.Shell.Break();
        }
        public static void ver_command_math()
        {
            Console.WriteLine();
            Console.WriteLine(" Math Version: {0}", ver_math);
            Shell.Shell.Break();
        }
        public static void ver_command_mathpower()
        {
            Console.WriteLine();
            Console.WriteLine(" Math Power Version: {0}", ver_mathpower);
            Shell.Shell.Break();
        }
        public static void ver_command_multiplication()
        {
            Console.WriteLine();
            Console.WriteLine(" Multiplication Version: {0}", ver_multiplication);
            Shell.Shell.Break();
        }
        public static void ver_command_pause()
        {
            Console.WriteLine();
            Console.WriteLine(" Pause Version: {0}", ver_pause);
            Shell.Shell.Break();
        }
        public static void ver_command_percen()
        {
            Console.WriteLine();
            Console.WriteLine(" Percen Version: {0}", ver_percen);
            Shell.Shell.Break();
        }
        public static void ver_command_print()
        {
            Console.WriteLine();
            Console.WriteLine(" Print Version: {0}", ver_print);
            Shell.Shell.Break();
        }
        public static void ver_command_prompt()
        {
            Console.WriteLine();
            Console.WriteLine(" Prompt Version: {0}", ver_prompt);
            Shell.Shell.Break();
        }
        public static void ver_command_randomgame()
        {
            Console.WriteLine();
            Console.WriteLine(" Random Game Version: {0}", ver_randomgame);
            Shell.Shell.Break();
        }
        public static void ver_command_randomletter()
        {
            Console.WriteLine();
            Console.WriteLine(" Random Letter Version: {0}", ver_randomletter);
            Shell.Shell.Break();
        }
        public static void ver_command_randomnumber()
        {
            Console.WriteLine();
            Console.WriteLine(" Random Number Version: {0}", ver_randomnumber);
            Shell.Shell.Break();
        }
        public static void ver_command_rps()
        {
            Console.WriteLine();
            Console.WriteLine(" Rps Version: {0}", ver_rps);
            Shell.Shell.Break();
        }
        public static void ver_command_spin()
        {
            Console.WriteLine();
            Console.WriteLine(" Spin Version: {0}", ver_spin);
            Shell.Shell.Break();
        }
        public static void ver_command_time()
        {
            Console.WriteLine();
            Console.WriteLine(" Time Version: {0}", ver_time);
            Shell.Shell.Break();
        }
        public static void ver_command_timer()
        {
            Console.WriteLine();
            Console.WriteLine(" Timer Version: {0}", ver_timer);
            Shell.Shell.Break();
        }
        public static void ver_command_version()
        {
            Console.WriteLine();
            Console.WriteLine(" Version Version: {0}", ver_version);
            Shell.Shell.Break();
        }
        public static void ver_command_space()
        {
            Console.WriteLine();
            Console.WriteLine(" Space Version: {0}", ver_space);
            Shell.Shell.Break();
        }
        public static void ver_command_color()
        {
            Console.WriteLine();
            Console.WriteLine(" Color Version: {0}", ver_color);
            Shell.Shell.Break();
        }
        public static void ver_command_password()
        {
            Console.WriteLine();
            Console.WriteLine(" Password Version: {0}", ver_password);
            Shell.Shell.Break();
        }
        public static void ver_command_geometry()
        {
            Console.WriteLine();
            Console.WriteLine(" Geometry Version: {0}", ver_geometry);
            Shell.Shell.Break();
        }
        public static void ver_command_agecalc()
        {
            Console.WriteLine();
            Console.WriteLine(" Age Calc Version: {0}", ver_agecalc);
            Shell.Shell.Break();
        }
        public static void ver_command_versionnote()
        {
            Console.WriteLine();
            Console.WriteLine(" Version Note Version: {0}", ver_versionnote);
            Shell.Shell.Break();
        }
        public static void ver_command_persiandate()
        {
            Console.WriteLine();
            Console.WriteLine(" Persian Date Version: {0}", ver_persiandate);
            Shell.Shell.Break();
        }
        public static void ver_command_spell()
        {
            Console.WriteLine();
            Console.WriteLine(" Spell Version: {0}", ver_spell);
            Shell.Shell.Break();
        }
        public static void ver_command_history()
        {
            Console.WriteLine();
            Console.WriteLine(" History Version: {0}", ver_history);
            Shell.Shell.Break();
        }
        public static void ver_command_notepad()
        {
            Console.WriteLine();
            Console.WriteLine(" NotePad Version: {0}", ver_notepad);
            Shell.Shell.Break();
        }
        public static void ver_command_clearhistory()
        {
            Console.WriteLine();
            Console.WriteLine(" Clear History Version: {0}", ver_clearhistory);
            Shell.Shell.Break();
        }
        public static void ver_command_reboot()
        {
            Console.WriteLine();
            Console.WriteLine(" Reboot Version: {0}", ver_reboot);
            Shell.Shell.Break();
        }
        public static void ver_command_file()
        {
            Console.WriteLine();
            Console.WriteLine(" File Version: {0}", ver_file);
            Shell.Shell.Break();
        }
        public static void ver_command_whoami()
        {
            Console.WriteLine();
            Console.WriteLine(" Whoami Version: {0}", ver_whoami);
            Shell.Shell.Break();
        }
        public static void ver_command_hello()
        {
            Console.WriteLine();
            Console.WriteLine(" Hello Version: {0}", ver_hello);
            Shell.Shell.Break();
        }
        public static void ver_command_uname()
        {
            Console.WriteLine();
            Console.WriteLine(" Uname Version: {0}", ver_uname);
            Shell.Shell.Break();
        }
        public static void ver_command_sqrt()
        {
            Console.WriteLine();
            Console.WriteLine(" Sqrt Version: {0}", ver_sqrt);
            Shell.Shell.Break();
        }
        public static void ver_command_round()
        {
            Console.WriteLine();
            Console.WriteLine(" Round Version: {0}", ver_round);
            Shell.Shell.Break();
        }
        public static void ver_command_pwd()
        {
            Console.WriteLine();
            Console.WriteLine(" Pwd Version: {0}", ver_pwd);
            Shell.Shell.Break();
        }
        public static void ver_command_war()
        {
            Console.WriteLine();
            Console.WriteLine(" War Version: {0}", ver_war);
            Shell.Shell.Break();
        }
        public static void ver_command_tag()
        {
            Console.WriteLine();
            Console.WriteLine(" Tag Version: {0}", ver_tag);
            Shell.Shell.Break();
        }
        public static void ver_command_music()
        {
            Console.WriteLine();
            Console.WriteLine(" Music Version: {0}", ver_music);
            Shell.Shell.Break();
        }
        public static void ver_command_paint()
        {
            Console.WriteLine();
            Console.WriteLine(" Paint Version: {0}", ver_paint);
            Shell.Shell.Break();
        }
        public static void ver_command_sleep()
        {
            Console.WriteLine();
            Console.WriteLine(" Sleep Version: {0}", ver_sleep);
            Shell.Shell.Break();
        }
        public static void ver_command_web()
        {
            Console.WriteLine();
            Console.WriteLine(" Web Version: {0}", ver_web);
            Shell.Shell.Break();
        }


        public static string ver_date = "1.3";
        public static string ver_counter = "1.1";
        public static string ver_comparator = "1.4";
        public static string ver_coin = "1.2";
        public static string ver_clearall = "1.0.1";
        public static string ver_clear = "1.4";
        public static string ver_character = "1.0";
        public static string ver_calculator = "1.0";
        public static string ver_bmi = "1.3";
        public static string ver_bigtosmall = "1.3";
        public static string ver_banner = "1.1";
        public static string ver_average = "1.1";
        public static string ver_dice = "1.0.2";
        public static string ver_division = "1.2";
        public static string ver_echo = "1.7";
        public static string ver_odd = "1.2";
        public static string ver_exit = "1.5";
        public static string ver_familyname = "1.3";
        public static string ver_game = "1.0";
        public static string ver_help = "1.4.2";
        public static string ver_home = "2.0";
        public static string ver_info = "2.1";
        public static string ver_letter = "1.3";
        public static string ver_luckydraw = "1.2";
        public static string ver_math = "1.6";
        public static string ver_mathpower = "1.3";
        public static string ver_multiplication = "1.2";
        public static string ver_pause = "1.2";
        public static string ver_percen = "1.1";
        public static string ver_print = "1.5.3";
        public static string ver_prompt = "2.0.1";
        public static string ver_randomgame = "1.3";
        public static string ver_randomnumber = "1.3";
        public static string ver_randomletter = "1.1";
        public static string ver_rps = "1.1";
        public static string ver_spin = "1.4";
        public static string ver_time = "1.3";
        public static string ver_timer = "1.1";
        public static string ver_version = "1.7";
        public static string ver_space = "1.0";
        public static string ver_color = "1.4.3";
        public static string ver_password = "1.0";
        public static string ver_geometry = "1.0";
        public static string ver_agecalc = "1.3";
        public static string ver_versionnote = "1.1";
        public static string ver_persiandate = "1.1";
        public static string ver_spell = "1.0";
        public static string ver_history = "2.0";
        public static string ver_notepad = "1.5";
        public static string ver_clearhistory = "1.0";
        public static string ver_reboot = "1.1";
        public static string ver_file = "1.7.0";
        public static string ver_whoami = "1.1";
        public static string ver_hello = "1.0.2";
        public static string ver_uname = "1.1";
        public static string ver_sqrt = "1.0";
        public static string ver_round = "1.0";
        public static string ver_pwd = "1.1";
        public static string ver_war = "1.1";
        public static string ver_tag = "1.3";
        public static string ver_music = "1.0";
        public static string ver_paint = "1.0";
        public static string ver_sleep = "1.0";
        public static string ver_web = "2.0";
    }
}





/*
//////////////////////////////////////////////////////////////////////////
   Patch 3.7
   -We Fixed Typed Bug on *Average*Bmi*Odd&Even*Math*Comparator.
   -Echo command bug Fixed.
   -and Change Comparator Command.
//////////////////////////////////////////////////////////////////////////
   v1.9.9m >> Patch 3.7   
   -add New command MathPower.
//////////////////////////////////////////////////////////////////////////
   Patch 3.8
   -add Power 8,9,10 for MathPower Command.
   -Fix Typed Bug on MathPower.
   -and Change Bmi command.
//////////////////////////////////////////////////////////////////////////
   Patch 4.0
   -add New Proposal Option.
//////////////////////////////////////////////////////////////////////////
   v1.10 >> Patch 4.0
   -add New command Big to Small.
   -add New command Small to Big.
//////////////////////////////////////////////////////////////////////////
   Alpha v2.0 >> Patch 5.0
   -add New Command Division,Multiplication,Timer,Percen,Spin,Game,Print
    Boost,Counter,Character,Rps,FamilyName,Calculator,Home,ClearAll
    Random Number,Random Letter,LuckyDraw,Exit.
   -Fix all Error.
   -Change Break Shell Style.
   -Smalling Some Command.
   -New Shortcut Command.
   -Change Big to Small Command.
   -Litte Change Math,Coin,Dice,Letters Command.
   -Delete Flip Command.
   -add Error Numbers.
   -Fix Bug Pause Command.
   -Version Command Update.
   -Change invalid Command Style.
   -Change Help Command.
   -add New Help Mode & Commands.
   -More Bug Fix & Change.
//////////////////////////////////////////////////////////////////////////
   Alpha v2.1 >> Patch 5.1
   -add New Command Space.
   -Fix bugs in RandomGame,RandomNumber,FamilyName Commands.
   -add Did You Mean Errors.
   -Change Exit Command.
   -add Content Word & Time To FamilyName Command.
//////////////////////////////////////////////////////////////////////////
   Patch 5.2
   -New Comparator Command System & Style.
//////////////////////////////////////////////////////////////////////////
   Patch 5.3
   -Change Commands Style for Helps,Home,Clear.
   -Fix Empty Line Bugs in echo,Luckydraw,Prompt,Print.
   -Fix Bug in Bmi.
   -Fix Bug for Long Command in Shell.
//////////////////////////////////////////////////////////////////////////
   Patch 5.3.1
   -add Black Color In Echo.
//////////////////////////////////////////////////////////////////////////
   Patch 5.4
   -Fix Crash Bug.
   -Change Commands Style for Break,ShortCut,Prompt.
   -Fix Bug in Long Command.
   -Fix Some Bug.
//////////////////////////////////////////////////////////////////////////
   v2.2 >> Patch 5.5
   -add New Command Color.
   -add Option Command for Color,Home,Date,Time,Echo In Shell.
   -Change Command Style for Help.
   -Change Letters Code Now Letter. 
   -add More Commands for Rps,Big to Small,Small to Big.
   -New Errors.
   -Change Errors Commands.
   -Fix Errors Bug.
   -Change Some Things.
//////////////////////////////////////////////////////////////////////////
   Patch 5.5.1
   -Deleted 158 Empty Line Code.
   -Change Color Menu.
   -add Green Color & Delete Cyan2 Color for Echo.
   -add Color & Change Some Things in LuckyDraw.
   -add Color Option for Print.
   -Fix Bug on ShortCut.
   -Fix Bugs In Print.
//////////////////////////////////////////////////////////////////////////
   v2.3 >> Patch 5.6
   -add New Command File,Password,Age Clac,Geometry,Version Note,Persian Date,
    Spell,History,NotePad,ClearHistory,Reboot.
   -add History Options.
   -Fix Bug in Odd,Even,Echo,Print,Counter,Spin.
   -Fix Bug in Random Game,Random Number.   
   -add Security. 
   -New Errors.
   -New Prompt Command.
   -Fix Command Class Name.  
   -Update Command Date & Date,Time Options.  
   -Fix Many Bugs.
//////////////////////////////////////////////////////////////////////////
   Patch 5.7
   -add Geometry Options.
   -add Persian Date Options.
   -add History For Help,Color,Geometry Options.
   -Change Command Style for Errors & Did.
   -Fix Exit Bug In Some Commands (Part 1).
   -Delete Home Options.
   -Change Options Symbol.
   -Fix Some Bugs.     
//////////////////////////////////////////////////////////////////////////
   Patch 5.7.1
   -add List To File Command.
   -Fix Bug In Rename on File Command.
   -add System Version To Version Command.
   -add File Options To History.
   -Fix All Names In Clude OS Codes.
   -Fix Bug In Long Commands.
   -add MultiLine Text For File Read Command.
//////////////////////////////////////////////////////////////////////////
   v2.3.1 >> Patch 5.7.2
   -Fix Many Bugs. 
   -Optimization all Command & More Performance.
   -add New Command Web,Whoami.
   -Change History Mode For Some Command.
   -add Version Options.
   -Change Versions Format.
   -Fix Exit Bug In Some Commands (Part 2).
   -add Break To Color Command.
   -Change Banner Command.
   -Update File Read & File Write.
   -Change Boost Command. 
   -Update Security.
//////////////////////////////////////////////////////////////////////////
   v2.3.2 >> Patch 5.8
   -add New Commands Uname,Sqrt,Round.
   -Update Info Command.
   -add Info Options.
   -Fix All Bugs On ShortCut.
   -Update Hello Command.
   -Change Odd & Even Command.
   -Update Shell & ShortCut Empthy Code.
   -Change Long Command Error.
   -Update Helps Texts.
   -add System Bit On Versions.
   -add System OS On Whoami.
   -add Options Info On Help Command.
   -Fix MathPower,Math Codes.
   -Fix Some Bug.
//////////////////////////////////////////////////////////////////////////
   v2.3.3 >> Patch 5.9
   -add New Command Tag,Pwd,Uptime,War.
   -add 32,64,128 Bit Mode For Math.
   -add Power To Math 64 Bit.
   -Change Clude OS Storage Format & Address.
   -Delete File List.
   -Fix Bug On ClearAll.
   -add New Name For Calculator.
   -Fix Bug On File Write.
//////////////////////////////////////////////////////////////////////////
   v2.3.4 >> Patch 5.10
   -add New Command Stop.
   -Update Exit Command.
   -Update Pause Command.
//////////////////////////////////////////////////////////////////////////
   Patch 5.11
   -add Options For Age Calc,Letter,Math,NotePad,Rps,Whoami.
   -Fix Bug On File Create.
   -Fix Bug On File Rename.
   -add New Number Of Note In NotePad.
   -Update NotePad Command. 
//////////////////////////////////////////////////////////////////////////
   v2.3.5 >> Patch 5.12
   -add New Command Ram.
   -add Options For Ram.
   -Update Security.
   -add Exit For Security Menu.
   -Update Colors Command.
   -Update Whoami Text.
   -Delete Boost Command.
//////////////////////////////////////////////////////////////////////////
   v2.3.6 >> Patch 6.0
   -add New Command Music.
   -add Option For Music.
   -Update Time Command.
   -Update Timer Command.
   -Update Control Panel Time.
   -Math 32 Bit Now Can Get Float Number.
   -add Power To Math 32 Bit.
//////////////////////////////////////////////////////////////////////////
   v2.4 >> Patch 6.1
   -Release Android Version.
   -Fix Bugs On Print,War,RandomGame,Tag,Reboot,
    FamilyName.
   -Add New Error.
   -Update Some Helps Text.
   -Fix Some Permissions for Android Version.
   -Deleted Black Color For All Command.
   -add New Color DarkCyan.
   -Fix Cyan Color Bug On CludeOS Text.
   -Fix Many Bugs.
//////////////////////////////////////////////////////////////////////////
   Patch 6.2
   -add New Colors.
   -add Game Options.
   -add Calculator Options.
   -Update Security.
   -Update Shell.
   -Little Change Odd Or Even.
//////////////////////////////////////////////////////////////////////////
   v2.4.1 >> Patch 6.3
   -add New Command Paint.
   -Update Break Shell.
   -Invalid System Update.
   -add Prompt Color.
   -Fix Colors Bug On Bmi,Luckydraw,Color,ControlPanel,
    Invalid.
   -Update Command Time,Date,Coin,Echo,Stop,Info,Spin,
    Persian Date & More
   -Update Color Menu.
   -Fix Many Bug.
//////////////////////////////////////////////////////////////////////////
   v2.5 >> Patch 6.4
   -Optimizing Interface And Command For PC.
   -Many Change For PC Version.
   -Deleted Ram,Uptime,Stop Command.
   -Random Color For Prompt,Paint.
   -New Random Color System.
   -New Command Sleep,CBoot.
   -Update Help,Security,Dice,Echo,File,Pwd.
   -Fix Shell Number Command.
   -Deleted ShorCut Number For Clear Command.
   -Add ShortCut Numbers For Helps.
   -Fix Security Cant Create Folder.
   -New Print Mode.
   -Fixing All Color Bugs.
   -Add Version To All Command On Help Or Use Version [.Command].
   -Fix Many Bug.
//////////////////////////////////////////////////////////////////////////
   v2.5 >> Patch 6.5
   -Update Boot System.    
   -Update Home Banner Line.
//////////////////////////////////////////////////////////////////////////
  v2.5 >> Patch 6.6
   -Update CBoot Command.    
   -Remove Shortcut At All.
   -Update All Help Texts.
   -Better Performance In Shell
   -Fix Some Security Bug.
//////////////////////////////////////////////////////////////////////////
*/

using System;
using Shell;
using Version_Info;

namespace Helps
{

    public class Helps : Commands
    {
        public static void Help()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine(" Age Calc           (37)   +         Convert Age to Other Times.");
            Console.WriteLine(" Average            (1)              Average Between 2 Number.");
            Console.WriteLine(" Banner             (2)              Show Clude OS Banner.");
            Console.WriteLine(" Big To Small       (3)              Sort 3 Number.");
            Console.WriteLine(" Bmi                (4)              Calculate Your Bmi.");
            Console.WriteLine(" Break              (00)             Open Break Shell & Close Some Command.");
            Console.WriteLine(" Calculator         (5)    +         Go To Calculator Folder.");
            Console.WriteLine(" CBoot              (#)              Open a CBoot To Boot OS.");
            Console.WriteLine(" Character          (6)              Show Your Text Character.");
            Console.WriteLine(" Clear              (#)              Clear The Screen.");
            Console.WriteLine(" Clear All          (#)              Clear The Total Screen.");
            Console.WriteLine(" Clear History      (#)              Clear Commands History.");
            Console.WriteLine(" Coin               (7)              Flip a Coin Game.");
            Console.WriteLine(" Color              (34)   +         Change Clude OS Color.");
            Console.WriteLine(" Comparator         (8)              Comparator Between 2 Number.");
            Console.WriteLine(" Counter            (9)              Counter Number.");
            Console.WriteLine(" Date               (10)   +         Show Your System Date Now.");
            Console.WriteLine(" Dice               (11)             Dice Rolling Game.");
            Console.WriteLine(" Division           (12)             Division Your Number.");
            Console.WriteLine(" Echo               (13)   +         Show Text With Random Color.");
            Console.WriteLine(" Even               (14)             Show Your Number Is Odd Or Even.");
            Console.WriteLine(" Exit               (#)              Exit Clude OS.");
            Console.WriteLine(" FamilyName         (15)             FamilyName Game.");
            Console.WriteLine(" File               (42)   +         Many Work With File.");
            Console.WriteLine(" Game               (16)   +         Go To Game Folder.");
            Console.WriteLine(" Geometry           (36)   +         Calculation Of P & S of ​​Shapes.");
            Console.WriteLine(" Hello              (#)              Print a Friendly Text.");
            Console.WriteLine(" Help               (#)              Show All Commands Names.");
            Console.WriteLine(" History            (#)              Show You History Of Used Commands.");
            Console.WriteLine(" Home               (#)              Clear Screen & Go to Home Menu.");
            Console.WriteLine(" Info               (17)   +         More About Clude OS.");
            Console.WriteLine(" Letter             (18)   +         Show All English Letters.");
            Console.WriteLine(" Lucky Draw         (19)             Lucky Draw Game.");
            Console.WriteLine(" Math               (20)   +         Calculator Works.");
            Console.WriteLine(" MathPower          (21)             Show Your Number Powers.");
            Console.WriteLine(" Multiplication     (22)             Multiplication Your Number.");
            Console.WriteLine(" Music              (46)   +         Plays Sounds.");
            Console.WriteLine(" NotePad            (41)   +         Create and Show Your Notes.");
            Console.WriteLine(" Odd                (14)             Show Your Number Is Odd Or Even.");
            Console.WriteLine(" Paint              (47)             Create Pixel Picture.");
            Console.WriteLine(" Password           (35)             Generate Random Password.");
            Console.WriteLine(" Pause              (#)              Pause Clude OS.");
            Console.WriteLine(" Percen             (23)             Show Percen for Your Number.");
            Console.WriteLine(" Persian Date       (39)   +         Show Your System Persian Date Now.");
            Console.WriteLine(" Print              (24)             Print & Copy Your Text.");
            Console.WriteLine(" Prompt             (25)             Set a New Prompt for Shell.");
            Console.WriteLine(" Pwd                (#)              Show Your Name Of Curent Directory.");
            Console.WriteLine(" Random Game        (26)             Guess a Number Game.");
            Console.WriteLine(" Random Letter      (27)             Creat Random Text.");
            Console.WriteLine(" Random Number      (28)             Creat Random Number.");
            Console.WriteLine(" Reboot             (#)              Reboot System & Clear All Data.");
            Console.WriteLine(" Round              (44)             Round Your Number.");
            Console.WriteLine(" Rps                (29)   +         Rock Paper Scissors Game.");
            Console.WriteLine(" ShourtCut          (#)              Open ShortCut Commands.");
            Console.WriteLine(" Sleep              (48)             Sleep Clude OS.");
            Console.WriteLine(" Small To Big       (3)              Sort 3 Number.");
            Console.WriteLine(" Space              (#)              Print Empty Line For Space.");
            Console.WriteLine(" Spell              (40)             It Breaks The Words of Your Text");
            Console.WriteLine(" Spin               (30)             Game to Get 2 Same Number.");
            Console.WriteLine(" Sqrt               (43)             Sqrt Your Number.");
            Console.WriteLine(" Tag                (#)              Show Your Tag On Clude Control Panel.");
            Console.WriteLine(" Time               (31)   +         Show Your System Time Now.");
            Console.WriteLine(" Timer              (32)             Timer Work.");
            Console.WriteLine(" Uname              (#)              Show Your System Platform Name.");
            Console.WriteLine(" Version            (33)   +         Show Clude OS & Shell & Security & System Versions.");
            Console.WriteLine(" Version Note       (38)             It Show Features Of New Version.");
            Console.WriteLine(" War                (45)             Play Action Game.");
            Console.WriteLine(" Web                (49)             Open Google Browser.");
            Console.WriteLine(" Whoami             (#)    +         Show Your System OS & UserName & HostName.");
            Console.WriteLine();
            Console.WriteLine(" Enter Help[.Command] To Show More About");
            Console.WriteLine(" Command.");
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }

        public static void help_cboot()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: CBoot");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Open a CBoot To Boot OS.");
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_web()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Web");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 49");
            Console.WriteLine();
            Console.WriteLine(" Works: Open Google Browser.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_web);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_sleep()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Sleep");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 48");
            Console.WriteLine();
            Console.WriteLine(" Works: Sleep Clude OS.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Time.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_sleep);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_paint()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Paint");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 47");
            Console.WriteLine();
            Console.WriteLine(" Works: Create Pixel Picture.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Any Line To Create Picture.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_paint);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_music()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Music");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 46");
            Console.WriteLine();
            Console.WriteLine(" Works: Plays Sounds.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Any KeyBoard Key.");
            Console.WriteLine();
            Console.WriteLine(" Option: .Custom [.KeyBoard Keys]");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_music);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_tag()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Tag");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Your Tag On Clude Control");
            Console.WriteLine("        Panel.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Your Tag.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_tag);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_war()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: War");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 45");
            Console.WriteLine();
            Console.WriteLine(" Works: Play Action Game.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Your Choose, Attack Or Heal.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_war);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_pwd()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Pwd");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Your Name Of Curent Directory.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_pwd);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_round()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Round");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 44");
            Console.WriteLine();
            Console.WriteLine(" Works: Round Your Number.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Your Number.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_round);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_sqrt()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Sqrt");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 43");
            Console.WriteLine();
            Console.WriteLine(" Works: Sqrt Your Number.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Your Number.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_sqrt);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_uname()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Uname");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Your System Platform Name.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_uname);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_hello()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Hello|Hi");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Print a Friendly Text.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_hello);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_whoami()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Whoami");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Your System OS & UserName &");
            Console.WriteLine("        HostName.");
            Console.WriteLine();
            Console.WriteLine(" Option: .UserName .HostName");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_whoami);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_file()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: File");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 42");
            Console.WriteLine();
            Console.WriteLine(" Works: Many Work With File.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Your Work With File.");
            Console.WriteLine();
            Console.WriteLine(" Option: .New .Search .Write .Read .Delete");
            Console.WriteLine("         .Rename .Copy .Info [.Number]");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_file);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_reboot()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Reboot");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Reboot System & Clear All Data.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_reboot);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_clearhistory()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Clear History");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Clear Commands History.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_clearhistory);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_notepad()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: NotePad");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 41");
            Console.WriteLine();
            Console.WriteLine(" Works: Create and Show Your Notes.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Your Text for Save.");
            Console.WriteLine();
            Console.WriteLine(" Option: .New .Show .Delete .Number");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_notepad);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_history()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: History");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Show You History Of Used Commands.");
            Console.WriteLine();
            Console.WriteLine(" Option: .Clear");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_history);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_spell()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Spell");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 40");
            Console.WriteLine();
            Console.WriteLine(" Works: It Breaks The Words of Your Text.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Your Text.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_spell);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_persian_date()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Persian Date");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 39");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Your System Persian Date Now.");
            Console.WriteLine();
            Console.WriteLine(" Option: .D .M .Y [.Dates]");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_persiandate);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_version_note()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Version Note");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 38");
            Console.WriteLine();
            Console.WriteLine(" Works: It Show Features Of New Version.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_versionnote);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_age_calc()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Age Calc|Age Calculator");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 37");
            Console.WriteLine();
            Console.WriteLine(" History: Yes");
            Console.WriteLine();
            Console.WriteLine(" Works: Convert Age to Other Times.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Your Age.");
            Console.WriteLine();
            Console.WriteLine(" Option: .Month .Week .Day .Hour .Minute ");
            Console.WriteLine("         .Second");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_agecalc);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_geometry()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Geometry");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 36");
            Console.WriteLine();
            Console.WriteLine(" Works: Calculation Of P & S of ​​Shapes.");
            Console.WriteLine();
            Console.WriteLine(" ?: Select P or S & Next Enter Number Of");
            Console.WriteLine("    Side.");
            Console.WriteLine();
            Console.WriteLine(" Option: [.Shapes] [.Number]");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_geometry);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_password()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Password");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 35");
            Console.WriteLine();
            Console.WriteLine(" Works: Generate Random Password.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_password);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_color()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Color");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 34");
            Console.WriteLine();
            Console.WriteLine(" Works: Change Clude OS Color.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Your Color.");
            Console.WriteLine();
            Console.WriteLine(" Option: .Not [.Colors] [.Numbers]");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_color);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_space()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Space");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Print Empty Line For Space.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Number Of Line.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_space);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_version()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Ver|Version");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 33");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Clude OS,Shell,Security,System");
            Console.WriteLine("        Versions.");
            Console.WriteLine();
            Console.WriteLine(" Option: .CludeOS .Shell .Security .System");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_version);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_timer()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Timer");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 32");
            Console.WriteLine();
            Console.WriteLine(" Works: Timer Work.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Your Time for Timer.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_timer);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_time()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Time");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 31");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Your System Time Now.");
            Console.WriteLine();
            Console.WriteLine(" Option: .S .M .H [.Times]");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_time);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_spin()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Spin");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 30");
            Console.WriteLine();
            Console.WriteLine(" Works: Game to Get 2 Same Number.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Any Key To Spin.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_spin);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_shortcut()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: S|ShortCut");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Open ShortCut Commands.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Number of Command.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Shell_Version);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_rps()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Rps|Rock Paper Scissors");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 29");
            Console.WriteLine();
            Console.WriteLine(" Works: Rock Paper Scissors Game.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Rock,Paper,Scissors To Play.");
            Console.WriteLine();
            Console.WriteLine(" Option: .Rock .Paper .Scissors");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_rps);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_random_number()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Random Number");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 28");
            Console.WriteLine();
            Console.WriteLine(" Works: Creat Random Number.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter 2 Number & Creat Random Between 2");
            Console.WriteLine("    Number.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_randomnumber);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_random_letter()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Random Letter");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 27");
            Console.WriteLine();
            Console.WriteLine(" Works: Creat Random Text.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Numbers of Letter.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_randomletter);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_random_game()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Random Game");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 26");
            Console.WriteLine();
            Console.WriteLine(" Works: Guess a Number Game.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter 2 Number & Guess 3 Time Between 2");
            Console.WriteLine("    Numbers.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_randomgame);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_prompt()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Prompt");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 25");
            Console.WriteLine();
            Console.WriteLine(" Works: Set a New Prompt for Shell.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter New Prompt & Prompt Color.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_prompt);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_print()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Print");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 24");
            Console.WriteLine();
            Console.WriteLine(" Works: Print & Copy Your Text.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Text & Number of Copy.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_print);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_percen()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Percen");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 23");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Percen for Your Number.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Number & Show.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_percen);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_pause()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Pause");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Pause Clude OS.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Key To Continue.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_pause);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_multiplication()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Multiplication");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 22");
            Console.WriteLine();
            Console.WriteLine(" Works: Multiplication Your Number.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Number & Multiplication.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_multiplication);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_math_power()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: MathPower|MPower");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 21");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Your Number Powers.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Number & Show Powers.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_mathpower);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_math()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Math");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 20");
            Console.WriteLine();
            Console.WriteLine(" Works: Calculator Works.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter 2 Number & Calculatored.");
            Console.WriteLine();
            Console.WriteLine(" Option: .Plus .Minus .Multiplication ");
            Console.WriteLine("         .Division .Power [.+ .- .* ./ .**]");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_math);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_lucky_draw()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Lucky Draw");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 19");
            Console.WriteLine();
            Console.WriteLine(" Works: Lucky Draw Game.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter 5 Name & Test Your Luck.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_luckydraw);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_letter()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Letter");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 18");
            Console.WriteLine();
            Console.WriteLine(" Works: Show All English Letters.");
            Console.WriteLine();
            Console.WriteLine(" Option: .Total [.Letters] [.Number]");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_letter);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_info()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Info");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 17");
            Console.WriteLine();
            Console.WriteLine(" Works: More About Clude OS.");
            Console.WriteLine();
            Console.WriteLine(" Option: .1 .2 .3 .4");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_info);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_home()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Home");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Clear Screen & Go to Home Menu.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_home);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_help()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Help|#");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Show All Commands Names.");
            Console.WriteLine();
            Console.WriteLine(" Option: [.Commands]");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_help);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_game()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Game");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 16");
            Console.WriteLine();
            Console.WriteLine(" Works: Go To Game Folder.");
            Console.WriteLine();
            Console.WriteLine(" ?: Select Your Game Command.");
            Console.WriteLine();
            Console.WriteLine(" Option: [.Games Command] [.Numbers]");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_game);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_familyname()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: FamilyName");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 15");
            Console.WriteLine();
            Console.WriteLine(" Works: FamilyName Game.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter FirstName,LastName,Food,Color,");
            Console.WriteLine("    Fruit,City/Country,Animal,Thing.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_familyname);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_exit()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Exit");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Exit Clude OS.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_exit);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_odd()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Odd|Even");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 14");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Your Number Is Odd Or Even.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Number & Show.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_odd);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_even()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Even|Odd");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 14");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Your Number Is Odd Or Even.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Number & Show.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_odd);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_echo()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Echo");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 13");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Text With Random Color.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Your Text.");
            Console.WriteLine();
            Console.WriteLine(" Option: [.Colors]");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_echo);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_division()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Division");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 12");
            Console.WriteLine();
            Console.WriteLine(" Works: Division Your Number.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Number & Division.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_division);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_dice()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Dice");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 11");
            Console.WriteLine();
            Console.WriteLine(" History: Yes");
            Console.WriteLine();
            Console.WriteLine(" Works: Dice Rolling Game.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_dice);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_average()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Average");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 1");
            Console.WriteLine();
            Console.WriteLine(" History: Yes");
            Console.WriteLine();
            Console.WriteLine(" Works: Average Between 2 Number.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter 2 Number & Show Average.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_average);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_banner()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Banner");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 2");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Clude OS Banner.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_banner);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_bigtosmall()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Big To Small|Small To Big");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 3");
            Console.WriteLine();
            Console.WriteLine(" History: Yes");
            Console.WriteLine();
            Console.WriteLine(" Works: Sort 3 Number.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter 3 Number & Sort.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_bigtosmall);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_smalltobig()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Small To Big|Big To Small");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 3");
            Console.WriteLine();
            Console.WriteLine(" History: Yes");
            Console.WriteLine();
            Console.WriteLine(" Works: Sort 3 Number.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter 3 Number & Sort.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_bigtosmall);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_bmi()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Bmi");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 4");
            Console.WriteLine();
            Console.WriteLine(" History: Yes");
            Console.WriteLine();
            Console.WriteLine(" Works: Calculate Your Bmi.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Height & Weight to Work.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_bmi);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_break()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Break");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 00");
            Console.WriteLine();
            Console.WriteLine(" Works: Open Break Shell & Close Some");
            Console.WriteLine("        Command.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Shell_Version);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_calculator()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Calculator|Calc");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 5");
            Console.WriteLine();
            Console.WriteLine(" Works: Go To Calculator Folder.");
            Console.WriteLine();
            Console.WriteLine(" ?: Select Your Calculator Command.");
            Console.WriteLine();
            Console.WriteLine(" Option: [.Calculators Command] [.Numbers]");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_calculator);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_character()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Character|Char");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 6");
            Console.WriteLine();
            Console.WriteLine(" History: Yes");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Your Text Character.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Text & Show You.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_character);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_clear()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Clear|Cls");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Clear The Screen.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_clear);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_clearall()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Clear All");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: No");
            Console.WriteLine();
            Console.WriteLine(" Works: Clear The Total Screen.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Home, Clear, Cls, 01 to Back");
            Console.WriteLine("    Terminal.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_clearall);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_coin()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Coin");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 7");
            Console.WriteLine();
            Console.WriteLine(" History: Yes");
            Console.WriteLine();
            Console.WriteLine(" Works: Flip a Coin Game.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_coin);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_comparator()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Commands: Comparator|Comp");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 8");
            Console.WriteLine();
            Console.WriteLine(" History: Yes");
            Console.WriteLine();
            Console.WriteLine(" Works: Comparator Between 2 Number.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter 2 Number & Show.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_comparator);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_counter()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Counter");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 9");
            Console.WriteLine();
            Console.WriteLine(" History: Yes");
            Console.WriteLine();
            Console.WriteLine(" Works: Counter Number.");
            Console.WriteLine();
            Console.WriteLine(" ?: Enter Any Key to add Number & Break to");
            Console.WriteLine("    Exit.");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_counter);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }
        public static void help_date()
        {
            ++count;
            history.Add(" -Help");
            Console.WriteLine();
            Console.WriteLine("*******************************************");
            Console.WriteLine(" Command: Date");
            Console.WriteLine();
            Console.WriteLine(" Short Cut: 10");
            Console.WriteLine();
            Console.WriteLine(" Works: Show Your System Date Now.");
            Console.WriteLine();
            Console.WriteLine(" Option: .D .M .Y [.Dates]");
            Console.WriteLine();
            Console.WriteLine(" Version: {0}", Versions.ver_date);
            Console.WriteLine("*******************************************");
            Shell.Shell.Break();
        }

    }
}


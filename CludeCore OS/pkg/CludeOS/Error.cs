
using System;
using Shell;
using System.Threading;

namespace Error
{

    public class Errors : Commands
    {
        public static void error_option()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" *Error271* Please Enter Your Option.");
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }
        public static void error_NoteNotFound()
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write("*Error228* Note Not Found.");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Shell.Shell.Break();
        }
        public static void error_TypeNumber()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" *Error223* Please Type Number.");
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }
        public static void error_EnterNameForFile()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" *Error647* Please Enter Name For File.");
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }
        public static void error_NumberNoLimite()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" *Error431* Your Number Not Limit Number.");
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }
        public static void error_DefaultText()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" *Error124* Please Type Default Text.");
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }
        public static void error_FileNotFound()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" *Error814* File Not Found.");
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }
        public static void error_ForHelp()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" *Error682* Please Enter Command for Help.");
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }
        public static void error_EnterTag()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" *Error725* Please Enter Tag.");
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }







        public static void did_Q_Y_J_K_Z_X()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found.");
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }
        public static void did_U()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Uname");
            Shell.Shell.Break();
        }
        public static void did_A()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Age Calc");
            Console.WriteLine(" -Average");
            Shell.Shell.Break();
        }
        public static void did_W()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -War");
            Console.WriteLine(" -Web");
            Console.WriteLine(" -Whoami");
            Shell.Shell.Break();
        }
        public static void did_E()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Echo");
            Console.WriteLine(" -Even");
            Console.WriteLine(" -Exit");
            Shell.Shell.Break();
        }
        public static void did_N()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -NotePad");
            Shell.Shell.Break();
        }
        public static void did_R()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Random Game");
            Console.WriteLine(" -Random Letter");
            Console.WriteLine(" -Random Number");
            Console.WriteLine(" -Reboot");
            Console.WriteLine(" -Round");
            Console.WriteLine(" -Rps");
            Shell.Shell.Break();
        }
        public static void did_T()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Tag");
            Console.WriteLine(" -Time");
            Console.WriteLine(" -Timer");
            Shell.Shell.Break();
        }
        public static void did_I()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Info");
            Shell.Shell.Break();
        }
        public static void did_O()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Odd");
            Shell.Shell.Break();
        }
        public static void did_P()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Paint");
            Console.WriteLine(" -Password");
            Console.WriteLine(" -Pause");
            Console.WriteLine(" -Percen");
            Console.WriteLine(" -Persian Date");
            Console.WriteLine(" -Print");
            Console.WriteLine(" -Prompt");
            Console.WriteLine(" -Pwd");
            Shell.Shell.Break();
        }
        public static void did_D()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Date");
            Console.WriteLine(" -Dice");
            Console.WriteLine(" -Division");
            Shell.Shell.Break();
        }
        public static void did_F()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -FamilyName");
            Console.WriteLine(" -File");
            Shell.Shell.Break();
        }
        public static void did_G()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Game");
            Console.WriteLine(" -Geometry");
            Shell.Shell.Break();
        }
        public static void did_H()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Hello");
            Console.WriteLine(" -Help");
            Console.WriteLine(" -History");
            Console.WriteLine(" -Home");
            Shell.Shell.Break();
        }
        public static void did_L()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Letters");
            Console.WriteLine(" -Lucky Draw");
            Shell.Shell.Break();
        }
        public static void did_C()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Calculator");
            Console.WriteLine(" -CBoot");
            Console.WriteLine(" -Character");
            Console.WriteLine(" -Clear");
            Console.WriteLine(" -Clear All");
            Console.WriteLine(" -Clear History");
            Console.WriteLine(" -Coin");
            Console.WriteLine(" -Color");
            Console.WriteLine(" -Comparator");
            Console.WriteLine(" -Counter");
            Shell.Shell.Break();
        }
        public static void did_V()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Version");
            Console.WriteLine(" -Version Note");
            Shell.Shell.Break();
        }
        public static void did_B()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Banner");
            Console.WriteLine(" -Big To Small");
            Console.WriteLine(" -Bmi");
            Console.WriteLine(" -Break");
            Shell.Shell.Break();
        }
        public static void did_M()
        {
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Command Not Found. Did You Mean:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine(" -Math");
            Console.WriteLine(" -MathPower");
            Console.WriteLine(" -Multiplication");
            Console.WriteLine(" -Music");
            Shell.Shell.Break();
        }
    }
}


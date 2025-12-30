using System;
using Shell;


namespace Home_Clear
{
    public class Homes : Commands
    {
        public static void Proposal()
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Random rnd = new Random();
            ushort N = 57;
            ushort T = Convert.ToUInt16(rnd.Next(N));
            switch (T)
            {
                case 0:
                    Console.WriteLine(" Proposal Command = Version");
                    break;
                case 1:
                    Console.WriteLine(" Proposal Command = Time");
                    break;
                case 2:
                    Console.WriteLine(" Proposal Command = Date");
                    break;
                case 3:
                    Console.WriteLine(" Proposal Command = Echo");
                    break;
                case 4:
                    Console.WriteLine(" Proposal Command = Math");
                    break;
                case 5:
                    Console.WriteLine(" Proposal Command = Average");
                    break;
                case 6:
                    Console.WriteLine(" Proposal Command = Odd");
                    break;
                case 7:
                    Console.WriteLine(" Proposal Command = Even");
                    break;
                case 8:
                    Console.WriteLine(" Proposal Command = Comparator");
                    break;
                case 9:
                    Console.WriteLine(" Proposal Command = Banner");
                    break;
                case 10:
                    Console.WriteLine(" Proposal Command = Letter");
                    break;
                case 11:
                    Console.WriteLine(" Proposal Command = Coin");
                    break;
                case 12:
                    Console.WriteLine(" Proposal Command = Math");
                    break;
                case 13:
                    Console.WriteLine(" Proposal Command = Bmi");
                    break;
                case 14:
                    Console.WriteLine(" Proposal Command = Dice");
                    break;
                case 15:
                    Console.WriteLine(" Proposal Command = Prompt");
                    break;
                case 16:
                    Console.WriteLine(" Proposal Command = MathPower");
                    break;
                case 17:
                    Console.WriteLine(" Proposal Command = Big To Small");
                    break;
                case 18:
                    Console.WriteLine(" Proposal Command = Small To Big");
                    break;
                case 19:
                    Console.WriteLine(" Proposal Command = Character");
                    break;
                case 20:
                    Console.WriteLine(" Proposal Command = Counter");
                    break;
                case 21:
                    Console.WriteLine(" Proposal Command = Random Game");
                    break;
                case 22:
                    Console.WriteLine(" Proposal Command = Timer");
                    break;
                case 23:
                    Console.WriteLine(" Proposal Command = Division");
                    break;
                case 24:
                    Console.WriteLine(" Proposal Command = Multiplication");
                    break;
                case 25:
                    Console.WriteLine(" Proposal Command = Percen");
                    break;
                case 26:
                    Console.WriteLine(" Proposal Command = FamilyName");
                    break;
                case 27:
                    Console.WriteLine(" Proposal Command = Game");
                    break;
                case 28:
                    Console.WriteLine(" Proposal Command = Rps");
                    break;
                case 29:
                    Console.WriteLine(" Proposal Command = Spin");
                    break;
                case 30:
                    Console.WriteLine(" Proposal Command = Calculator");
                    break;
                case 31:
                    Console.WriteLine(" Proposal Command = Print");
                    break;
                case 32:
                    Console.WriteLine(" Proposal Command = Random Number");
                    break;
                case 33:
                    Console.WriteLine(" Proposal Command = Random Letter");
                    break;
                case 34:
                    Console.WriteLine(" Proposal Command = Lucky Draw");
                    break;
                case 35:
                    Console.WriteLine(" Proposal Command = Color ");
                    break;
                case 36:
                    Console.WriteLine(" Proposal Command = Password ");
                    break;
                case 37:
                    Console.WriteLine(" Proposal Command = Age Calc ");
                    break;
                case 38:
                    Console.WriteLine(" Proposal Command = Geometry ");
                    break;
                case 39:
                    Console.WriteLine(" Proposal Command = Version Note ");
                    break;
                case 40:
                    Console.WriteLine(" Proposal Command = Persian Date ");
                    break;
                case 41:
                    Console.WriteLine(" Proposal Command = Spell");
                    break;
                case 42:
                    Console.WriteLine(" Proposal Command = History");
                    break;
                case 43:
                    Console.WriteLine(" Proposal Command = NotePad");
                    break;
                case 44:
                    Console.WriteLine(" Proposal Command = File");
                    break;
                case 45:
                    Console.WriteLine(" Proposal Command = Whoami");
                    break;
                case 46:
                    Console.WriteLine(" Proposal Command = Uname");
                    break;
                case 47:
                    Console.WriteLine(" Proposal Command = Hello");
                    break;
                case 48:
                    Console.WriteLine(" Proposal Command = Sqrt");
                    break;
                case 49:
                    Console.WriteLine(" Proposal Command = Round");
                    break;
                case 50:
                    Console.WriteLine(" Proposal Command = Pwd");
                    break;
                case 51:
                    Console.WriteLine(" Proposal Command = War");
                    break;
                case 52:
                    Console.WriteLine(" Proposal Command = Tag");
                    break;
                case 53:
                    Console.WriteLine(" Proposal Command = Music");
                    break;
                case 54:
                    Console.WriteLine(" Proposal Command = Paint");
                    break;
                case 55:
                    Console.WriteLine(" Proposal Command = Sleep");
                    break;
                case 56:
                    Console.WriteLine(" Proposal Command = Web");
                    break;
            }
            Console.ForegroundColor = ConsoleColor.White;
            string line = "";
            for (int i = 0; i < Console.WindowWidth; i++)
            {
                line += "-";
            }
            Console.WriteLine(line);
        }
        public static void Home()
        {
            Console.Clear();
            switch (colorCH)
            {
                case "cyan":
                    Console.ForegroundColor = ConsoleColor.Blue;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    break;
            }
            Console.Write("  CLUDE OS Alpha           ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            string line = "";
            for (int i = 0; i < Console.WindowWidth-1; i++)
            {
                line += "-";
            }
            Console.WriteLine(line);
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.Write("  *");
            Console.ForegroundColor = ConsoleColor.Gray;
            string hour = Convert.ToString(DateTime.Now.Hour);
            string minute = Convert.ToString(DateTime.Now.Minute);
            string time = hour + ":" + minute;
            Console.WriteLine(" You Opened Clude OS In = " + time);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(line);
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.Write("  *");
            Homes.Proposal();
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }
        public static void Clear()
        {
            ++count;
            history.Add(" -Clear");
            Console.Clear();
            switch (colorCH)
            {
                case "cyan":
                    Console.ForegroundColor = ConsoleColor.Blue;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    break;
            }
            Console.Write("  CLUDE OS Alpha           ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            string line = "";
            for (int i = 0; i < Console.WindowWidth-1; i++)
            {
                line += "-";
            }
            Console.WriteLine(line);
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.Write("  *");
            Console.ForegroundColor = ConsoleColor.Gray;
            string hour = Convert.ToString(DateTime.Now.Hour);
            string minute = Convert.ToString(DateTime.Now.Minute);
            string time = hour + ":" + minute;
            Console.WriteLine(" You Restart Clude OS In = " + time);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(line);
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.Write("  *");
            Homes.Proposal();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" Screen Cleared!  ");
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }
        public static void Home_Tag()
        {
            Console.Clear();
            switch (colorCH)
            {
                case "cyan":
                    Console.ForegroundColor = ConsoleColor.Blue;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    break;
            }
            Console.Write("  CLUDE OS Alpha           ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            string line = "";
            for (int i = 0; i < Console.WindowWidth-1; i++)
            {
                line += "-";
            }
            Console.WriteLine(line);
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.Write("  *");
            Console.ForegroundColor = ConsoleColor.Gray;
            string hour = Convert.ToString(DateTime.Now.Hour);
            string minute = Convert.ToString(DateTime.Now.Minute);
            string time = hour + ":" + minute;
            Console.WriteLine(" You Opened Clude OS In = " + time);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(line);
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.Write("  *");
            Homes.Proposal();
            Console.ForegroundColor = ConsoleColor.White;
            switch (colorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.Write("  *");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine(" Tag = " + tag_text);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(line);
            Console.ForegroundColor = ConsoleColor.White;
            Shell.Shell.Break();
        }
    }
}







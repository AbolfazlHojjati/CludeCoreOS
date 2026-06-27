using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {      
        public static void color(string input)
        {
            History.Add("color");
            Registry.Registry_Create();
            string[] arg = input.Trim().ToLower().Split(' ');
            if (arg.Length == 2)
            {
                if (arg[0].Trim().ToLower() == "f")
                {
                    color_engine(arg[1]);
                    Registry.Registry_Load();
                    Console.Clear();
                    Result = arg[1].Trim().ToLower();
                }
                else
                {
                    Error.BadUsage("color");
                }
            }
            else if (arg.Length == 1)
            {
                color_engine(arg[0]);
                Registry.Registry_Load();
                Result = arg[0].Trim().ToLower();
            }
            else
            {
                Error.BadUsage("color");
            }
        }


        public static void color()
        {
            History.Add("color");
            Registry.Registry_Create();
            Console.WriteLine("[1]:  DarkBlue");
            Console.WriteLine("[2]:  DarkCyan");
            Console.WriteLine("[3]:  DarkGray");
            Console.WriteLine("[4]:  DarkGreen");
            Console.WriteLine("[5]:  DarkMagenta");
            Console.WriteLine("[6]:  DarkRed");
            Console.WriteLine("[7]:  DarkYellow");
            Console.WriteLine("[8]:  Blue");
            Console.WriteLine("[9]:  Cyan");
            Console.WriteLine("[10]: Gray");
            Console.WriteLine("[11]: Green");
            Console.WriteLine("[12]: Magenta");
            Console.WriteLine("[13]: Red");
            Console.WriteLine("[14]: Yellow");
            Console.WriteLine("[15]: White");
            Console.WriteLine("[R]:  Random");
            Console.WriteLine("[C]:  Clear");
            Console.WriteLine("[Q]:  Exit");
            Console.WriteLine();
            Console.Write("Enter: ");
            string color = Console.ReadLine().Trim().ToLower();
            switch (color)
            {
                case "1":
                case "darkblue":
                    Registry.Registry_Add("color", "darkblue");
                    break;
                case "2":
                case "darkcyan":
                    Registry.Registry_Add("color", "darkcyan");
                    break;
                case "3":
                case "darkgray":
                    Registry.Registry_Add("color", "darkgray");
                    break;
                case "4":
                case "darkgreen":
                    Registry.Registry_Add("color", "darkgreen");
                    break;
                case "5":
                case "darkmagenta":
                    Registry.Registry_Add("color", "darkmagenta");
                    break;
                case "6":
                case "darkred":
                    Registry.Registry_Add("color", "darkred");
                    break;
                case "7":
                case "darkyellow":
                    Registry.Registry_Add("color", "darkyellow");
                    break;
                case "8":
                case "blue":
                    Registry.Registry_Add("color", "blue");
                    break;
                case "9":
                case "cyan":
                    Registry.Registry_Add("color", "cyan");
                    break;
                case "10":
                case "gray":
                    Registry.Registry_Add("color", "gray");
                    break;
                case "11":
                case "green":
                    Registry.Registry_Add("color", "green");
                    break;
                case "12":
                case "magenta":
                    Registry.Registry_Add("color", "magenta");
                    break;
                case "13":
                case "red":
                    Registry.Registry_Add("color", "red");
                    break;
                case "14":
                case "yellow":
                    Registry.Registry_Add("color", "yellow");
                    break;
                case "15":
                case "white":
                    Registry.Registry_Add("color", "white");
                    break;
                case "r":
                case "random":
                    Registry.Registry_Add("color", "random");
                    break;
                case "c":
                case "clear":
                    Registry.Registry_SetRegDefault("color");
                    break;
                case "q":
                case "!":
                case "exit":
                    Console.WriteLine();
                    break;
                case "":
                default:
                    Error.PleaseSelectOption();
                    break;
            }
            Registry.Registry_Load();
        }
        private static void color_engine(string color)
        {
            switch (color.ToLower().Trim())
            {
                #region colors
                case "blue":
                case "cyan":
                case "darkblue":
                case "darkcyan":
                case "darkgray":
                case "darkgreen":
                case "darkmagenta":
                case "darkred":
                case "darkyellow":
                case "gray":
                case "green":
                case "magenta":
                case "red":
                case "white":
                case "yellow":
                case "random":
                    Registry.Registry_Add("color", color.Trim().ToLower());
                    break;
                default:
                    Error.ColorNotFound();
                    break;
                    #endregion
            }
        }

        public static void color_clear()
        {
            History.Add("color");
            Registry.Registry_Create();
            Registry.Registry_SetRegDefault("color");
            Registry.Registry_Load();
            Console.ResetColor();
        }
    }
}

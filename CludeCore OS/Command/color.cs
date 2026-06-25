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

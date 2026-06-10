using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void color(string color)
        {
            History.Add("color");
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
                    Registry_Add("color", color.Trim().ToLower());
                    break;
                default:
                    Error.ColorNotFound();
                    break;
                    #endregion
            }
            Registry_Load();
            Result = color.Trim().ToLower();
        }
        public static void color_clear()
        {
            History.Add("color");
            reg_def_color();
            Registry_Load();
            Console.ResetColor();
        }
    }
}

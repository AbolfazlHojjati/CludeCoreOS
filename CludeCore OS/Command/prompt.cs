using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {

        public static void prompt()
        {
            History.Add("prompt");
            Registry_Create();
            Console.WriteLine("Special Character: @time  @pwd  @date  @drive  @newline  @hostname");
            Console.WriteLine();
            Console.Write("Enter Prompt: ");
            string prompt = Console.ReadLine();
            Registry_Add("prompt", prompt);
            if (prompt.Trim() == "")
            {
                Registry_Add("prompt_color", "not");
            }
            else
            {
                Console.Write("Enter Prompt Color: ");
                string color = Console.ReadLine().Trim().ToLower();
                switch (color)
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
                    case "yellow":
                    case "random":
                        Registry_Add("prompt_color", color);
                        break;
                    case "white":
                    case "":
                        Registry_Add("prompt_color", "white");
                        break;
                    default:
                        Error.ColorNotFound();
                        break;
                        #endregion
                }
            }
            Registry_Load();
        }
        public static void prompt_default()
        {
            History.Add("prompt");
            Registry_Create();
            Registry_SetRegDefault("prompt");
            Registry_SetRegDefault("prompt_color");
            Registry_Load();
        }






    }
}

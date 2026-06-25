using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {

        public static void prompt()
        {
            History.Add("prompt");
            Registry.Registry_Create();
            Console.WriteLine("Special Character: @time  @pwd  @date  @drive  @newline  @hostname");
            Console.WriteLine();
            Console.Write("Enter Prompt: ");
            string prompt = Console.ReadLine();
            Registry.Registry_Add("prompt", prompt);
            if (prompt.Trim() == "")
            {
                Registry.Registry_Add("prompt_color", "not");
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
                        Registry.Registry_Add("prompt_color", color);
                        break;
                    case "white":
                    case "":
                        Registry.Registry_Add("prompt_color", "white");
                        break;
                    default:
                        Error.ColorNotFound();
                        break;
                        #endregion
                }
            }
            Registry.Registry_Load();
        }
        public static void prompt_default()
        {
            History.Add("prompt");
            Registry.Registry_Create();
            Registry.Registry_SetRegDefault("prompt");
            Registry.Registry_SetRegDefault("prompt_color");
            Registry.Registry_Load();
        }






    }
}

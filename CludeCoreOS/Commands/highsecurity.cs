using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void highsecurity(string input)
        {
            History.Add("highsecurity");
            switch (input.Trim().ToLower())
            {
                case "on":
                case "1":
                case "true":
                case "t":
                case "y":
                case "yes":
                    Registry.Registry_Add("high_security", "on");
                    break;
                case "off":
                case "0":
                case "false":
                case "f":
                case "n":
                case "no":
                    Registry.Registry_Add("high_security", "off");
                    break;
                case "":
                default:
                    Error.PleaseEnterOption();
                    break;
            }
            Registry.Registry_Load();
        }
    }
}

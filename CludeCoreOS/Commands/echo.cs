using System;
using System.Diagnostics;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public enum echoMode
        {
            reverse,
            tochar,
            nospace,
            normal
        };
        public static void echo(string text, echoMode mode)
        {
            History.Add("echo");

            #region color
            if (text.Trim().ToLower().StartsWith("@darkblue "))
            {
                switch (ColorCH)
                {
                    case "darkblue":
                        Console.ForegroundColor = ConsoleColor.Blue;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@darkblue");
                text = text.Trim().Remove(n, n + 10);
            }
            else if (text.Trim().ToLower().StartsWith("@darkcyan "))
            {
                switch (ColorCH)
                {
                    case "darkcyan":
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@darkcyan");
                text = text.Trim().Remove(n, n + 10);
            }
            else if (text.Trim().ToLower().StartsWith("@darkgray "))
            {
                switch (ColorCH)
                {
                    case "darkgray":
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@darkgray");
                text = text.Trim().Remove(n, n + 10);
            }
            else if (text.Trim().ToLower().StartsWith("@darkgreen "))
            {
                switch (ColorCH)
                {
                    case "darkgreen":
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@darkgreen");
                text = text.Trim().Remove(n, n + 11);
            }
            else if (text.Trim().ToLower().StartsWith("@darkmagenta "))
            {
                switch (ColorCH)
                {
                    case "darkmagenta":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@darkmagenta");
                text = text.Trim().Remove(n, n + 13);
            }
            else if (text.Trim().ToLower().StartsWith("@darkred "))
            {
                switch (ColorCH)
                {
                    case "darkred":
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@darkred");
                text = text.Trim().Remove(n, n + 8);
            }
            else if (text.Trim().ToLower().StartsWith("@darkyellow "))
            {
                switch (ColorCH)
                {
                    case "darkyellow":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@darkyellow");
                text = text.Trim().Remove(n, n + 12);
            }
            else if (text.Trim().ToLower().StartsWith("@blue "))
            {
                switch (ColorCH)
                {
                    case "blue":
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Blue;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@blue");
                text = text.Trim().Remove(n, n + 6);
            }
            else if (text.Trim().ToLower().StartsWith("@cyan "))
            {
                switch (ColorCH)
                {
                    case "cyan":
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@cyan");
                text = text.Trim().Remove(n, n + 6);
            }
            else if (text.Trim().ToLower().StartsWith("@gray "))
            {
                switch (ColorCH)
                {
                    case "gray":
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@gray");
                text = text.Trim().Remove(n, n + 6);
            }
            else if (text.Trim().ToLower().StartsWith("@green "))
            {
                switch (ColorCH)
                {
                    case "green":
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@green");
                text = text.Trim().Remove(n, n + 7);
            }
            else if (text.Trim().ToLower().StartsWith("@white "))
            {
                switch (ColorCH)
                {
                    case "white":
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@white");
                text = text.Trim().Remove(n, n + 7);
            }
            else if (text.Trim().ToLower().StartsWith("@magenta "))
            {
                switch (ColorCH)
                {
                    case "magenta":
                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@magenta");
                text = text.Trim().Remove(n, n + 9);
            }
            else if (text.Trim().ToLower().StartsWith("@red "))
            {
                switch (ColorCH)
                {
                    case "red":
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@red");
                text = text.Trim().Remove(n, n + 5);
            }
            else if (text.Trim().ToLower().StartsWith("@yellow "))
            {
                switch (ColorCH)
                {
                    case "yellow":
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@yellow");
                text = text.Trim().Remove(n, n + 8);
            }
            else if (text.Trim().ToLower().StartsWith("@cyan "))
            {
                switch (ColorCH)
                {
                    case "cyan":
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                }
                int n = text.Trim().ToLower().IndexOf("@cyan");
                text = text.Trim().Remove(n, n + 6);
            }
            else if (text.Trim().ToLower().StartsWith("@random "))
            {
                echo_color_random_system();
                int n = text.Trim().ToLower().IndexOf("@random");
                text = text.Trim().Remove(n, n + 8);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
            }
            #endregion

            if (text.Trim().ToLower().Contains("@list.comment"))
            {
                string t = "";
                foreach (var item in Comment)
                {
                    t += item + "\n";
                }
                text = text.Replace("@list.comment", t);
            }
            if (text.Trim().ToLower().Contains("@list.command"))
            {
                Command_List.Sort();
                string t = "";
                foreach (var name in Command_List)
                {
                    t += name + "\n";
                }
                text = text.Replace("@list.command", t);
            }
            if (text.Trim().ToLower().Contains("@list.reg"))
            {
                string t = "";
                foreach (var item in Registry_List)
                {
                    t += item + "\n";
                }
                text = text.Replace("@list.reg", t);
            }
            if (text.Trim().ToLower().Contains("@list.color"))
            {
                string t = "";
                foreach (var item in Color_List)
                {
                    t += item + "\n";
                }
                text = text.Replace("@list.color", t);
            }
            if (text.Trim().ToLower().Contains("@time"))
            {
                text = text.Replace("@time", DateTime.Now.ToLongTimeString());
            }
            if (text.Trim().ToLower().Contains("@tag"))
            {
                if (OperatingSystem.IsWindows())
                {
                    text = text.Replace("@tag", Console.Title);
                }
                else
                {
                    text = text.Replace("@tag", "?");
                }
            }
            if (text.Trim().ToLower().Contains("@user"))
            {
                text = text.Replace("@user", Environment.UserName);
            }
            if (text.Trim().ToLower().Contains("@t"))
            {
                text = text.Replace("@t", "     ");
            }
            if (text.Trim().ToLower().Contains("@n"))
            {
                text = text.Replace("@n", "\n");
            }
            if (text.Trim().ToLower().Contains("@line"))
            {
                string line = "";
                for (int i = 0; i < Console.WindowWidth; i++)
                {
                    line += "-";
                }
                text = text.Replace("@line", line);
            }
            if (text.Trim().ToLower().Contains("@pid"))
            {
                int currentPID = Process.GetCurrentProcess().Id;
                text = text.Replace("@pid", currentPID.ToString());
            }
            if (text.Trim().ToLower().Contains("@date"))
            {
                text = text.Replace("@date", DateTime.Now.ToLongDateString());
            }
            if (text.Trim().ToLower().Contains("@shell"))
            {
                text = text.Replace("@shell", "Break");
            }
            if (text.Trim().ToLower().Contains("@system.version"))
            {
                string bit;
                if (Environment.Is64BitOperatingSystem) { bit = "64"; }
                else { bit = "32"; }
                text = text.Replace("@system.version", Environment.OSVersion + " & " + bit + " bit");
            }
            if (text.Trim().ToLower().Contains("@color"))
            {
                string color;
                if (Color_Is_Random == true)
                {
                    color = "random: " + ColorCH;
                }
                else
                {
                    color = ColorCH;
                }
                text = text.Replace("@color", color);
            }
            if (text.Trim().ToLower().Contains("@prompt.color"))
            {
                string color;
                if (Shell_Prompt_Color_Is_Random == true)
                {
                    color = "random: " + Shell_Prompt_Color;
                }
                else
                {
                    color = Shell_Prompt_Color;
                }
                text = text.Replace("@prompt.color", color);
            }
            if (text.Trim().ToLower().Contains("@prompt"))
            {
                text = text.Replace("@prompt", Shell_Prompt);
            }
            if (text.Trim().ToLower().Contains("@drive"))
            {
                string drive = Address.Remove(3);
                text = text.Replace("@drive", drive);
            }
            if (text.Trim().ToLower().Contains("@runpath"))
            {
                text = text.Replace("@runpath", Environment.CommandLine);
            }
            if (text.Trim().ToLower().Contains("@pastepath"))
            {
                text = text.Replace("@pastepath", Paste);
            }
            if (text.Trim().ToLower().Contains("@screen.max"))
            {
                text = text.Replace("@screen.max", Console.LargestWindowWidth + "," + Console.LargestWindowHeight);
            }
            if (text.Trim().ToLower().Contains("@screen"))
            {
                text = text.Replace("@screen", Console.WindowWidth + "," + Console.WindowHeight);
            }
            if (text.Trim().ToLower().Contains("@system.name"))
            {
                text = text.Replace("@system.name", Environment.MachineName);
            }
            if (text.Trim().ToLower().Contains("@breakrcpath"))
            {
                text = text.Replace("@breakrcpath", breakrc_Address);
            }
            if (text.Trim().ToLower().Contains("@historypath"))
            {
                text = text.Replace("@historypath", Core_Address + "history.txt");
            }
            if (text.Trim().ToLower().Contains("@errorpath"))
            {
                text = text.Replace("@errorpath", Core_Address + "error.txt");
            }
            if (text.Trim().ToLower().Contains("@az"))
            {
                text = text.Replace("@az", "A-B-C-D-E-F-G-H-I-J-K-L-M-N-O-P-Q-R-S-T-U-V-W-X-Y-Z");
            }
            if (text.Trim().ToLower().Contains("@za"))
            {
                text = text.Replace("@za", "Z-Y-X-W-V-U-T-S-R-Q-P-O-N-M-L-K-J-I-H-G-F-E-D-C-B-A");
            }
            if (text.Trim().ToLower().Contains("@cursor.position"))
            {
                text = text.Replace("@cursor.position", Console.CursorLeft + "," + Console.CursorTop);
            }
            if (text.Trim().ToLower().Contains("@cursor.size"))
            {
                text = text.Replace("@cursor.size", Console.CursorSize.ToString());
            }
            
            if (text.Trim() == "") { Result = ""; }
            else
            {
                switch(mode)
                {
                    case echoMode.normal:
                        Console.WriteLine(text);
                        Result = text;
                        break;
                    case echoMode.reverse:
                        char[] words1 = text.ToCharArray();                       
                        string text_reverse = "";
                        for (int i = text.Length; i > 0; i--)
                        {
                            text_reverse += words1[i - 1];
                        }
                        Console.WriteLine(text_reverse);
                        Result = text_reverse;
                        break;
                    case echoMode.tochar:
                        string text_tochar = "";                       
                        char[] words2 = text.ToCharArray();
                        foreach (var ch in words2)
                        {
                            text_tochar += ch + "\n";
                        }
                        Console.WriteLine(text_tochar);
                        Result = text_tochar;
                        break;
                    case echoMode.nospace:
                        Console.WriteLine(text.Replace(" ",""));
                        Result = text.Replace(" ", "");
                        break;
                }
                
                
            }
            Console.ForegroundColor = ConsoleColor.White;
        }






        private static void echo_color_random_system()
        {
            //this part only work for echo no where else
            int num = Kernel.RandomNumberGeneratorSystem(0, 13);
            switch (num)
            {
                #region colors
                case 0:
                    switch (ColorCH)
                    {
                        case "blue":
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                    }
                    break;
                case 1:
                    switch (ColorCH)
                    {
                        case "cyan":
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                    }
                    break;
                case 2:
                    switch (ColorCH)
                    {
                        case "darkblue":
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            break;
                    }
                    break;
                case 3:
                    switch (ColorCH)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    break;
                case 4:
                    switch (ColorCH)
                    {
                        case "darkgray":
                            Console.ForegroundColor = ConsoleColor.Gray;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            break;
                    }
                    break;
                case 5:
                    switch (ColorCH)
                    {
                        case "darkgreen":
                            Console.ForegroundColor = ConsoleColor.Green;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            break;
                    }
                    break;
                case 6:
                    switch (ColorCH)
                    {
                        case "darkmagenta":
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkMagenta;
                            break;
                    }
                    break;
                case 7:
                    switch (ColorCH)
                    {
                        case "darkred":
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                    }
                    break;
                case 8:
                    switch (ColorCH)
                    {
                        case "darkyellow":
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                    }
                    break;
                case 9:
                    switch (ColorCH)
                    {
                        case "gray":
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Gray;
                            break;
                    }
                    break;
                case 10:
                    switch (ColorCH)
                    {
                        case "green":
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Green;
                            break;
                    }
                    break;
                case 11:
                    switch (ColorCH)
                    {
                        case "magenta":
                            Console.ForegroundColor = ConsoleColor.DarkMagenta;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            break;
                    }
                    break;
                case 12:
                    switch (ColorCH)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    break;
                case 13:
                    switch (ColorCH)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    break;
                    #endregion
            }
        }

        public static void echo()
        {
            History.Add("echo");
            Console.WriteLine();
        }
    }
}

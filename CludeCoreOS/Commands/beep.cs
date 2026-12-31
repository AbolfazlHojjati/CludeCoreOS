using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void beep()
        {
            History.Add("beep");
            if (OperatingSystem.IsWindows())
            {
                string input = "";
                string keys = "";
                Console.WriteLine("Press Any Key To Beep, Type '!' For Exit.");
                Console.Write("> ");
                while (input.Trim().ToLower() != "!")
                {
                    input = Convert.ToString(Console.ReadKey().KeyChar);
                    keys += input;
                    #region keys
                    switch (input)
                    {
                        case "1":
                            Console.Beep(100, 50);
                            break;
                        case "2":
                        case "@":
                            Console.Beep(200, 50);
                            break;
                        case "3":
                        case "#":
                            Console.Beep(300, 50);
                            break;
                        case "4":
                        case "$":
                            Console.Beep(400, 50);
                            break;
                        case "5":
                        case "%":
                            Console.Beep(500, 50);
                            break;
                        case "6":
                        case "^":
                            Console.Beep(600, 50);
                            break;
                        case "7":
                        case "&":
                            Console.Beep(700, 50);
                            break;
                        case "8":
                        case "*":
                            Console.Beep(800, 50);
                            break;
                        case "9":
                        case "(":
                            Console.Beep(900, 50);
                            break;
                        case "0":
                        case ")":
                            Console.Beep(1000, 50);
                            break;
                        case "q":
                            Console.Beep(1100, 50);
                            break;
                        case "w":
                            Console.Beep(1200, 50);
                            break;
                        case "e":
                            Console.Beep(1300, 50);
                            break;
                        case "r":
                            Console.Beep(1400, 50);
                            break;
                        case "t":
                            Console.Beep(1500, 50);
                            break;
                        case "y":
                            Console.Beep(1600, 50);
                            break;
                        case "u":
                            Console.Beep(1700, 50);
                            break;
                        case "i":
                            Console.Beep(1800, 50);
                            break;
                        case "o":
                            Console.Beep(1900, 50);
                            break;
                        case "p":
                            Console.Beep(2000, 50);
                            break;
                        case "a":
                            Console.Beep(2100, 50);
                            break;
                        case "s":
                            Console.Beep(2200, 50);
                            break;
                        case "d":
                            Console.Beep(2300, 50);
                            break;
                        case "f":
                            Console.Beep(2400, 50);
                            break;
                        case "g":
                            Console.Beep(2500, 50);
                            break;
                        case "h":
                            Console.Beep(2600, 50);
                            break;
                        case "j":
                            Console.Beep(2700, 50);
                            break;
                        case "k":
                            Console.Beep(2800, 50);
                            break;
                        case "l":
                            Console.Beep(2900, 50);
                            break;
                        case "z":
                            Console.Beep(3000, 50);
                            break;
                        case "x":
                            Console.Beep(3100, 50);
                            break;
                        case "c":
                            Console.Beep(3200, 50);
                            break;
                        case "v":
                            Console.Beep(3300, 50);
                            break;
                        case "b":
                            Console.Beep(3400, 50);
                            break;
                        case "n":
                            Console.Beep(3500, 50);
                            break;
                        case "m":
                            Console.Beep(3600, 50);
                            break;
                        case ",":
                        case "<":
                            Console.Beep(3700, 50);
                            break;
                        case ".":
                        case ">":
                            Console.Beep(3800, 50);
                            break;
                        case "?":
                        case "/":
                            Console.Beep(3900, 50);
                            break;
                        case ":":
                        case ";":
                            Console.Beep(4000, 50);
                            break;
                        case "'":
                            Console.Beep(4100, 50);
                            break;
                        case "{":
                        case "[":
                            Console.Beep(4200, 50);
                            break;
                        case "}":
                        case "]":
                            Console.Beep(4300, 50);
                            break;
                        case "-":
                        case "_":
                            Console.Beep(4400, 50);
                            break;
                        case "=":
                        case "+":
                            Console.Beep(4500, 50);
                            break;
                        case "`":
                        case "~":
                            Console.Beep(4600, 50);
                            break;
                    }
                    #endregion
                }
                Result = keys;
                Console.WriteLine();
            }
            else
            {
                Error.ThisFeatureOnlySupportedOnWindows();
            }
        }
        public static void beep(string num)
        {
            History.Add("beep");
            if (OperatingSystem.IsWindows())
            {
                try
                {
                    double number = Convert.ToDouble(num);
                    Console.Beep((int)number, 100);
                    Result = ((int)number).ToString();
                }
                catch (FormatException)
                {
                    Error.EnterNumber();
                }
                catch (Exception)
                {
                    Error.NumberNotLimited();
                }
            }
            else
            {
                Error.ThisFeatureOnlySupportedOnWindows();
            }
        }
    }
}

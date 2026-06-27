using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void tput(string input)
        {
            History.Add("tput");
            input = input.Trim();
            int check = 0;
            string[] arg = input.Split(' ');
            switch (arg[0].ToLower().Trim())
            {
                case "cup":
                    #region code 
                    if (arg.Length == 3)
                    {
                        try
                        {
                            double x = Convert.ToDouble(arg[1]);
                            double y = Convert.ToDouble(arg[2]);
                            check++;
                            if (check == 1)
                            {
                                if ((int)x >= Console.WindowWidth) { check++; }
                                if ((int)y >= Console.WindowHeight) { check++; }
                                if (check == 1)
                                {
                                    if ((int)x >= 0 && (int)y >= 0)
                                    {
                                        old_cursor_x = Console.CursorLeft;
                                        old_cursor_y = Console.CursorTop;
                                        Console.SetCursorPosition((int)x, (int)y);
                                        Result = (int)x + " " + (int)y;
                                    }
                                    else
                                    {
                                        Error.NumberNotLimited();
                                    }
                                }
                            }
                        }
                        catch (FormatException)
                        {
                            Error.EnterNumber();
                        }
                        catch (OverflowException)
                        {
                            Error.NumberNotLimited();
                        }
                    }
                    else
                    {
                        Error.BadUsage("tput");
                    }
                    #endregion
                    break;
                case "bel":
                    #region code
                    if (arg.Length == 1)
                    {
                        Console.Beep(800, 500);
                        Result = "bel";
                    }
                    else
                    {
                        Error.BadUsage("tput");
                    }
                    #endregion
                    break;
                case "cuv":
                    #region code
                    if (arg.Length == 2)
                    {
                        Registry.Registry_Create();
                        switch (arg[1].Trim().ToLower())
                        {
                            case "on":
                            case "1":
                            case "true":
                            case "t":
                            case "y":
                            case "yes":
                            case "":
                            default:
                                Registry.Registry_Add("cursor_show", "true");
                                Result = arg[1].Trim();
                                break;
                            case "off":
                            case "0":
                            case "false":
                            case "f":
                            case "n":
                            case "no":
                                Registry.Registry_Add("cursor_show", "false");
                                Result = arg[1].Trim();
                                break;
                        }
                        Registry.Registry_Load();
                    }
                    else
                    {
                        Error.BadUsage("tput");
                    }
                    #endregion
                    break;
                case "rcup":
                    #region code
                    if (arg.Length == 1)
                    {
                        if (old_cursor_x >= 0 && old_cursor_y >= 1)
                        {
                            Console.SetCursorPosition(old_cursor_x, old_cursor_y - 1);
                            int old_cursory = old_cursor_y - 1;
                            Result = old_cursor_x + " " + old_cursory;
                        }
                    }
                    else
                    {
                        Error.BadUsage("tput");
                    }
                    #endregion                    
                    break;
                case "cus":
                    #region code
                    if (arg.Length == 2)
                    {
                        try
                        {
                            double size = Convert.ToDouble(arg[1].Trim());
                            if ((int)size >= 1 && (int)size <= 100)
                            {
                                Registry.Registry_Create();
                                Registry.Registry_Add("cursor_size", ((int)size).ToString());
                                Registry.Registry_Load();
                                Result = ((int)size).ToString();
                            }
                            else
                            {
                                Error.NumberNotLimited();
                            }
                        }
                        catch (FormatException)
                        {
                            Error.EnterNumber();
                        }
                        catch (OverflowException)
                        {
                            Error.NumberNotLimited();
                        }
                    }
                    else
                    {
                        Error.BadUsage("tput");
                    }
                    #endregion                    
                    break;
                case "scr":
                    #region code
                    if (arg.Length == 3)
                    {
                        try
                        {
                            int check_scr = 0;
                            double w = Convert.ToDouble(arg[1]);
                            double h = Convert.ToDouble(arg[2]);
                            check_scr++;
                            if (check_scr == 1)
                            {
                                if ((int)w >= 1 && (int)w <= Console.LargestWindowWidth && (int)h >= 1 && (int)h <= Console.LargestWindowHeight)
                                {
                                    Registry.Registry_Create();
                                    Registry.Registry_Add("screen_w", ((int)w).ToString());
                                    Registry.Registry_Add("screen_h", ((int)h).ToString());
                                    Registry.Registry_Load();
                                }
                                else
                                {
                                    Error.NumberNotLimited();
                                }
                                Registry.Registry_Load();
                                Result = (int)w + " " + (int)h;
                            }
                        }
                        catch (FormatException)
                        {
                            Error.EnterNumber();
                        }
                        catch (ArgumentOutOfRangeException)
                        {
                            Error.NumberNotLimited();
                        }
                        catch (OverflowException)
                        {
                            Error.NumberNotLimited();
                        }
                    }
                    else if (arg.Length == 1)
                    {
                        Registry.Registry_Create();
                        Registry.Registry_SetRegDefault("screen_w");
                        Registry.Registry_SetRegDefault("screen_h");
                        Registry.Registry_Load();
                    }
                    else
                    {
                        Error.BadUsage("tput");
                    }
                    #endregion
                    break;
                case "flash":
                    #region code
                    if (arg.Length == 1)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.Clear();
                        Console.ResetColor();
                        Console.Clear();
                        Console.WriteLine();
                        Result = "flash";

                    }
                    else
                    {
                        Error.BadUsage("tput");
                    }
                    #endregion
                    break;
                case "":
                default:
                    Error.BadUsage("tput");
                    break;
            }
        }
    }
}

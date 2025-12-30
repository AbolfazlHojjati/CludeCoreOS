using System;
using System.Security.Cryptography;


namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {

        public static void color_bg_set()
        {
            if (color_bg_is_random == true)
            {
                color_bg_value = color_random();
            }
            switch (color_bg_value.Trim())
            {
                case "blue":
                    Console.BackgroundColor = ConsoleColor.Blue;
                    break;
                case "cyan":
                    Console.BackgroundColor = ConsoleColor.Cyan;
                    break;
                case "darkblue":
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    break;
                case "darkcyan":
                    Console.BackgroundColor = ConsoleColor.DarkCyan;
                    break;
                case "darkgray":
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                    break;
                case "darkgreen":
                    Console.BackgroundColor = ConsoleColor.DarkGreen;
                    break;
                case "darkmagenta":
                    Console.BackgroundColor = ConsoleColor.DarkMagenta;
                    break;
                case "darkred":
                    Console.BackgroundColor = ConsoleColor.DarkRed;
                    break;
                case "darkyellow":
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    break;
                case "gray":
                    Console.BackgroundColor = ConsoleColor.Gray;
                    break;
                case "green":
                    Console.BackgroundColor = ConsoleColor.Green;
                    break;
                case "magenta":
                    Console.BackgroundColor = ConsoleColor.Magenta;
                    break;
                case "red":
                    Console.BackgroundColor = ConsoleColor.Red;
                    break;
                case "white":
                    Console.BackgroundColor = ConsoleColor.White;
                    break;
                case "yellow":
                    Console.BackgroundColor = ConsoleColor.Yellow;
                    break;
                case "not":
                default:                    
                    break;
            }
        }
        public static void color_fg_set()
        {
            if (color_fg_is_random == true)
            {
                color_fg_value = color_random();
            }
            switch (color_fg_value.Trim())
            {
                case "blue":
                    switch (color_bg_value)
                    {
                        case "blue":
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                    }
                    break;
                case "cyan":
                    switch (color_bg_value)
                    {
                        case "cyan":
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                    }
                    break;
                case "darkblue":
                    switch (color_bg_value)
                    {
                        case "darkblue":
                            Console.ForegroundColor = ConsoleColor.Blue;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkBlue;
                            break;
                    }
                    break;
                case "darkcyan":
                    switch (color_bg_value)
                    {
                        case "darkcyan":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            break;
                    }
                    break;
                case "darkgray":
                    switch (color_bg_value)
                    {
                        case "darkgray":
                            Console.ForegroundColor = ConsoleColor.Gray;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            break;
                    }
                    break;
                case "darkgreen":
                    switch (color_bg_value)
                    {
                        case "darkgreen":
                            Console.ForegroundColor = ConsoleColor.Green;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            break;
                    }
                    break;
                case "darkmagenta":
                    switch (color_bg_value)
                    {
                        case "darkmagenta":
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkMagenta;
                            break;
                    }
                    break;
                case "darkred":
                    switch (color_bg_value)
                    {
                        case "darkred":
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                    }
                    break;
                case "darkyellow":
                    switch (color_bg_value)
                    {
                        case "darkyellow":
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                    }
                    break;
                case "gray":
                    switch (color_bg_value)
                    {
                        case "gray":
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Gray;
                            break;
                    }
                    break;
                case "green":
                    switch (color_bg_value)
                    {
                        case "green":
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Green;
                            break;
                    }
                    break;
                case "magenta":
                    switch (color_bg_value)
                    {
                        case "magenta":
                            Console.ForegroundColor = ConsoleColor.DarkMagenta;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Magenta;
                            break;
                    }
                    break;
                case "red":
                    switch (color_bg_value)
                    {
                        case "red":
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                    }
                    break;
                case "white":
                case "not":
                default:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case "yellow":
                    switch (color_bg_value)
                    {
                        case "yellow":
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                    }
                    break;
            }
        }
        public static string color_random()
        {
            Random rnd = new Random();
            int num = 0;
            byte[] randombyte = new byte[4];
            RandomNumberGenerator.Create().GetBytes(randombyte);
            int randomvalue = BitConverter.ToInt32(randombyte, 0) & int.MaxValue;
            num = 0 + (randomvalue % (13 + 1 - 0));
            switch (num)
            {
                case 0:
                    return "blue";
                    break;
                case 1:
                    return "cyan";
                    break;
                case 2:
                    return "darkblue";
                    break;
                case 3:
                    return "darkcyan";
                    break;
                case 4:
                    return "darkgray";
                    break;
                case 5:
                    return "darkgreen";
                    break;
                case 6:
                    return "darkmagenta";
                    break;
                case 7:
                    return "darkred";
                    break;
                case 8:
                    return "darkyellow";
                    break;
                case 9:
                    return "gray";
                    break;
                case 10:
                    return "green";
                    break;
                case 11:
                    return "magenta";
                    break;
                case 12:
                    return "red";
                    break;
                case 13:
                    return "yellow";
                    break;
                default:
                    return "not";
                    break;
            }

        }

        public static void color_fg(string color_name)
        {
            if (Is_Value_Empty(color_name)) { Console.WriteLine("error wls"); }
            else
            {
                color_name = Replace_Variable_With_Value(color_name);
                switch (color_name.Trim())
                {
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
                        color_fg_value = color_name.Trim();
                        color_fg_is_random = false;
                        break;
                    case "random":
                        color_fg_is_random = true;
                        break;
                    case "white":
                        color_fg_value = "not";
                        color_fg_is_random = false;
                        break;
                    default:
                        color_fg_value = "not";
                        color_fg_is_random = false;
                        Console.WriteLine("error color not found");
                        break;
                }
            }
        }
        public static void color_bg(string color_name)
        {
            if (Is_Value_Empty(color_name)) { Console.WriteLine("error wls"); }
            else
            {
                color_name = Replace_Variable_With_Value(color_name);
                switch (color_name.Trim())
                {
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
                    case "white":
                        color_bg_value = color_name.Trim();
                        color_bg_is_random = false;
                        break;
                    case "random":
                        color_bg_is_random = true;
                        break;
                    default:
                        color_bg_value = "not";
                        color_bg_is_random = false;
                        Console.WriteLine("error color not found");
                        break;
                }
            }
        }
        public static void color_clear()
        {
            color_fg_value = "not";
            color_fg_is_random = false;
            color_bg_value = "not";
            color_bg_is_random = false;
            Console.ResetColor();
        }












    }



}

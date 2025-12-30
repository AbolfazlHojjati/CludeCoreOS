using System;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void screen_clear()
        {
            Console.Clear();
        }
        public static void screen_cursor_visible(string input)
        {
            if (Is_Value_Empty(input)) { Console.WriteLine("error wls"); }
            else
            {
                input = Replace_Variable_With_Value(input);
                if (input.Trim() == "true")
                {
                    Console.CursorVisible = true;
                }
                else if (input.Trim() == "false")
                {
                    Console.CursorVisible = false;
                }
                else
                {
                    Console.WriteLine("error");
                }
            }
        }
        public static void screen_cursor_size(string input)
        {
            try
            {
                if (Is_Value_Empty(input)) { Console.WriteLine("error wls"); }
                else
                {
                    double size = Convert.ToDouble(Replace_Variable_With_Value(input));
                    if (size >= 1 && size <= 100)
                    {
                        Console.CursorSize = (int)size;
                    }
                    else
                    {
                        Console.WriteLine("error limit");
                    }
                }
            }
            catch (Exception)
            {
                Console.WriteLine("error num");
            }
        }
        public static void screen_cursor_pos(string input)
        {
            try
            {
                if (Is_Value_Empty(input)) { Console.WriteLine("error wls"); }
                else
                {
                    string[] nums = input.Trim().Split(',');
                    if (nums.Length == 2)
                    {
                        double pos_x = Convert.ToDouble(Replace_Variable_With_Value(nums[0]));
                        double pos_y = Convert.ToDouble(Replace_Variable_With_Value(nums[1]));
                        if (pos_x >= 0 && pos_x <= Console.LargestWindowWidth && pos_y >= 0 && pos_y <= Console.LargestWindowHeight)
                        {
                            Console.SetCursorPosition((int)pos_x, (int)pos_y);
                        }
                        else
                        {
                            Console.WriteLine("error limit");
                        }
                    }
                    else
                    {
                        Console.WriteLine("eror 2 num need");
                    }
                }
            }
            catch (Exception)
            {
                Console.WriteLine("error");
            }
        }

        public static string screen_get_cursor_visible(string input)
        {
            if (Is_Value_Empty(input))
            {
                return Console.CursorVisible.ToString().ToLower();
            }
            else
            {
                Console.WriteLine("error wls");
                return "false";
            }
        }
        public static string screen_get_cursor_size(string input)
        {
            if (Is_Value_Empty(input))
            {
                return Console.CursorSize.ToString();
            }
            else
            {
                Console.WriteLine("error wls");
                return "1";
            }
        }
        public static string screen_get_cursor_posx(string input)
        {
            if (Is_Value_Empty(input))
            {
                return Console.CursorLeft.ToString();
            }
            else
            {
                Console.WriteLine("error wls");
                return "0";
            }
        }
        public static string screen_get_cursor_posy(string input)
        {
            if (Is_Value_Empty(input))
            {
                return Console.CursorTop.ToString();
            }
            else
            {
                Console.WriteLine("error wls");
                return "0";
            }
        }
        public static void screen_window_tag(string input)
        {
            Console.Title = Replace_Variable_With_Value(input);
        }
        public static string screen_get_window_tag(string input)
        {
            if (Is_Value_Empty(input))
            {
                return Console.Title.ToString();
            }
            else
            {
                Console.WriteLine("error wls");
                return "?";
            }
        }

        public static void screen_window_size(string input)
        {
            try
            {
                if (Is_Value_Empty(input)) { Console.WriteLine("error wls"); }
                else
                {
                    string[] nums = input.Trim().Split(',');
                    if (nums.Length == 2)
                    {
                        double size_x = Convert.ToDouble(Replace_Variable_With_Value(nums[0]));
                        double size_y = Convert.ToDouble(Replace_Variable_With_Value(nums[1]));
                        if (size_x >= 0 && size_x <= Console.LargestWindowWidth && size_y >= 0 && size_y <= Console.LargestWindowHeight)
                        {
                            Console.SetWindowSize((int)size_x, (int)size_y);
                        }
                        else
                        {
                            Console.WriteLine("error limit");
                        }
                    }
                    else
                    {
                        Console.WriteLine("eror 2 num need");
                    }
                }
            }
            catch (Exception)
            {
                Console.WriteLine("error");
            }
        }
        public static string screen_get_window_sizex(string input)
        {
            if (Is_Value_Empty(input))
            {
                return Console.WindowWidth.ToString();
            }
            else
            {
                Console.WriteLine("error wls");
                return "1";
            }
        }
        public static string screen_get_window_sizey(string input)
        {
            if (Is_Value_Empty(input))
            {
                return Console.WindowHeight.ToString();
            }
            else
            {
                Console.WriteLine("error wls");
                return "1";
            }
        }
        public static string screen_get_window_max_sizex(string input)
        {
            if (Is_Value_Empty(input))
            {
                return Console.LargestWindowWidth.ToString();
            }
            else
            {
                Console.WriteLine("error wls");
                return "1";
            }
        }
        public static string screen_get_window_max_sizey(string input)
        {
            if (Is_Value_Empty(input))
            {
                return Console.LargestWindowHeight.ToString();
            }
            else
            {
                Console.WriteLine("error wls");
                return "1";
            }
        }

    }
}

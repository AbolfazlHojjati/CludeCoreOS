using System;

namespace Torch
{
    public partial class StandardLibrary : RunTimeEnvironment
    {
        public static void screen_clear(string input)
        {
            if (!Is_Value_Empty(input)) { Error.Show(Error.Message.MethodDontNeedArgButEntered); }
            else
            {
                Console.Clear();
            }
        }
        public static void screen_cursor_visible(string input)
        {
            if (Is_Value_Empty(input)) { Error.Show(Error.Message.WSLMethodNeedArg); }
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
                    Error.Show(Error.Message.EnterBool);
                }
            }
        }
        public static void screen_cursor_size(string input)
        {
            try
            {
                if (Is_Value_Empty(input)) { Error.Show(Error.Message.WSLMethodNeedArg); }
                else
                {
                    double size = Convert.ToDouble(Replace_Variable_With_Value(input));
                    if (size >= 1 && size <= 100)
                    {
                        if (OperatingSystem.IsWindows())
                        {
                            Console.CursorSize = (int)size;
                        }
                        else
                        {
                            Error.Show(Error.Message.ThisFeatureOnlySupportedOnWindows);
                        }    
                    }
                    else
                    {
                        Error.Show(Error.Message.NumberLimit);
                    }
                }
            }
            catch (Exception)
            {
                Error.Show(Error.Message.EnterNumber);
            }
        }
        public static void screen_cursor_pos(string input)
        {
            try
            {
                if (Is_Value_Empty(input)) { Error.Show(Error.Message.WSLMethodNeedArg); }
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
                            Error.Show(Error.Message.NumberLimit);
                        }
                    }
                    else
                    {
                        Error.Show(Error.Message.NotEnoughArgEntered);
                    }
                }
            }
            catch (Exception)
            {
                Error.Show(Error.Message.EnterNumber);
            }
        }

        public static string screen_get_cursor_visible(string input)
        {
            if (Is_Value_Empty(input))
            {
                if (OperatingSystem.IsWindows())
                {
                    return Console.CursorVisible.ToString().ToLower();
                }
                else
                {
                    Error.Show(Error.Message.ThisFeatureOnlySupportedOnWindows);
                    return "?";
                }
            }
            else
            {
                Error.Show(Error.Message.MethodDontNeedArgButEntered);
                return "?";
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
                Error.Show(Error.Message.MethodDontNeedArgButEntered);
                return "?";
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
                Error.Show(Error.Message.MethodDontNeedArgButEntered);
                return "?";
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
                Error.Show(Error.Message.MethodDontNeedArgButEntered);
                return "?";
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
                if (OperatingSystem.IsWindows())
                {
                    return Console.Title.ToString();
                }
                else
                {
                    Error.Show(Error.Message.ThisFeatureOnlySupportedOnWindows);
                    return "?";
                }
            }
            else
            {
                Error.Show(Error.Message.MethodDontNeedArgButEntered);
                return "?";
            }
        }

        public static void screen_window_size(string input)
        {
            try
            {
                if (Is_Value_Empty(input)) { Error.Show(Error.Message.WSLMethodNeedArg); }
                else
                {
                    string[] nums = input.Trim().Split(',');
                    if (nums.Length == 2)
                    {
                        double size_x = Convert.ToDouble(Replace_Variable_With_Value(nums[0]));
                        double size_y = Convert.ToDouble(Replace_Variable_With_Value(nums[1]));
                        if (size_x >= 0 && size_x <= Console.LargestWindowWidth && size_y >= 0 && size_y <= Console.LargestWindowHeight)
                        {
                            if (OperatingSystem.IsWindows())
                            {
                                Console.SetWindowSize((int)size_x, (int)size_y);
                            }
                            else
                            {
                                Error.Show(Error.Message.ThisFeatureOnlySupportedOnWindows);
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.NumberLimit);
                        }
                    }
                    else
                    {
                        Error.Show(Error.Message.NotEnoughArgEntered);
                    }
                }
            }
            catch (Exception)
            {
                Error.Show(Error.Message.EnterNumber);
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
                Error.Show(Error.Message.MethodDontNeedArgButEntered);
                return "?";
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
                Error.Show(Error.Message.MethodDontNeedArgButEntered);
                return "?";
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
                Error.Show(Error.Message.MethodDontNeedArgButEntered);
                return "?";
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
                Error.Show(Error.Message.MethodDontNeedArgButEntered);
                return "?";
            }
        }

    }
}

using System;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static string input(string value)
        {
            if (Is_Value_Empty(value) == false)
            {
                Console.Write(Replace_Variable_With_Value(value));
            }
            string result = Console.ReadLine();
            if (result.Trim() != "")
            {
                return result;
            }
            else
            {
                Console.WriteLine("error");
                return "?";
            }
        }

        public static void input_anykey()
        {
            Console.ReadKey();
        }
        public static string input_keypressed(string value)
        {
            value = Replace_Variable_With_Value(value);
            value = value.Trim();
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return "false"; }
            else
            {
                if (value.Length == 1)
                {
                    var key = Console.ReadKey(true).KeyChar;
                    if (key == Convert.ToChar(value))
                    {
                        return "true";
                    }
                    else
                    {
                        return "false";
                    }
                }
                else
                {
                    Console.WriteLine("error");
                    return "false";
                }
            }
        }




    }
}

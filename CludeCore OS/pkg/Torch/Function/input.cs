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
                Error.Show(Error.Message.NothingEntered);
                return "?";
            }
        }

        public static void input_anykey(string input)
        {
            if (!Is_Value_Empty(input)) { Error.Show(Error.Message.MethodDontNeedArgButEntered); }
            else
            {
                Console.ReadKey();
            }
        }
        public static string input_keypressed(string value)
        {
            value = Replace_Variable_With_Value(value);
            value = value.Trim();
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "false"; }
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
                    Error.Show(Error.Message.EnterKey);
                    return "false";
                }
            }
        }




    }
}

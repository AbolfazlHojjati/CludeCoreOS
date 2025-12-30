using System;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void echo(string arg)
        {
            arg = Replace_Variable_With_Value(arg);
            if (arg.Trim() == "")
            {
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine(arg);
            }
        }
        public static void echow(string arg)
        {
            arg = Replace_Variable_With_Value(arg);
            Console.Write(arg);
        }
        public static void echo()
        {
            Console.WriteLine();
        }
    }
}

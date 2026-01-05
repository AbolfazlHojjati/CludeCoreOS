using System;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void echo(string arg)
        {
            arg = Replace_Variable_With_Value(arg);
            if (Is_Value_Empty(arg))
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
            Console.Write(Replace_Variable_With_Value(arg));
        }
        public static void echo()
        {
            Console.WriteLine();
        }
    }
}

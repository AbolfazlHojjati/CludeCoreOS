using System;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {

        public static void beep(string input)
        {
            if (Is_Value_Empty(input)) { Console.WriteLine("error wls"); }
            else
            {
                string[] arg = input.Trim().Split(',');
                if (arg.Length == 2)
                {
                    try
                    {
                        arg[0] = Replace_Variable_With_Value(arg[0].Trim());
                        arg[1] = Replace_Variable_With_Value(arg[1].Trim());
                        double freq = Convert.ToDouble(arg[0]);
                        double time = Convert.ToDouble(arg[1]);
                        if (freq >= 100 && freq <= 4000 && time >= 50 && time <= 2000)
                        {
                            Console.Beep((int)freq, (int)time);
                        }
                        else
                        {
                            Console.WriteLine("error num limite");
                        }
                    }
                    catch(Exception)
                    {
                        Console.WriteLine("error");
                    }
                }
                else
                {
                    Console.WriteLine("error2");
                }
            }
        }
    }
}

using System;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {

        public static void beep(string input)
        {
            if (Is_Value_Empty(input)) { Error.Show(Error.Message.WSLMethodNeedArg); }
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
                            Error.Show(Error.Message.NumberLimit);
                        }
                    }
                    catch(Exception)
                    {
                        Error.Show(Error.Message.EnterNumber);
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                }
            }
        }
    }
}

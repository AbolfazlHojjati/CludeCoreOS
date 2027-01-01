using System;

namespace Torch
{
    public partial class StandardLibrary : RunTimeEnvironment
    {

        public static void beep(string input)
        {
            if (Is_Value_Empty(input)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                try
                {
                    input = Replace_Variable_With_Value(input.Trim());
                    double freq = Convert.ToDouble(input);
                    if (freq >= 100 && freq <= 4000)
                    {
                        if (OperatingSystem.IsWindows())
                        {
                            Console.Beep((int)freq, 100);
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
                catch (Exception)
                {
                    Error.Show(Error.Message.EnterNumber);
                }
            }
        }
    }
}

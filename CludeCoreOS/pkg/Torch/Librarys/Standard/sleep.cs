using System;
using System.Threading;

namespace Torch
{
    public partial class StandardLibrary : RunTimeEnvironment
    {
        public static void sleep(string time)
        {
            time = Replace_Variable_With_Value(time).Trim();
            if (time.Trim() == "")
            {
                Error.Show(Error.Message.ValueIsEmpty);
            }
            else
            {
                try
                {
                    double sec = Convert.ToDouble(time) * 1000;
                    if (sec >= 100)
                    {
                        Thread.Sleep((int)sec);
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
        }

    }
}

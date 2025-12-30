using System;
using System.Threading;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void sleep(string time)
        {
            time = Replace_Variable_With_Value(time).Trim();
            if (time.Trim() == "")
            {
                Console.WriteLine("error");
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
                        Console.WriteLine("error limit");
                    }                  
                }
                catch(Exception)
                {
                    Console.WriteLine("errror");
                }
            }
        }

    }
}

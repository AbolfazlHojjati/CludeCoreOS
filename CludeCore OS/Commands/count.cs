using System;
using System.Text;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void count(string input)
        {          
            count_engine(input);          
            Kernel.RunGC();
        }       
        public static void count_engine(string input)
        {
            History.Add("count");
            StringBuilder sb = new StringBuilder(100_000);
            input = input.Trim();
            string[] arg = input.Split(' ');
            if (arg.Length == 2)
            {
                try
                {
                    long iteration = 0;
                    double num1 = Convert.ToDouble(arg[0]);
                    double num2 = Convert.ToDouble(arg[1]);
                    if ((int)num1 > (int)num2)
                    {
                        for (int i = (int)num1; i >= (int)num2; i--)
                        {
                            iteration++;
                            if (iteration > 1_000_000_000)
                            {
                                Flush_StringBuilder(sb);
                                Error.LoopIsTerminateBecauseItertion();
                                return;
                            }
                            sb.Append(i.ToString() + "\n");
                            if (sb.Length >= 100_000)
                            {
                                Flush_StringBuilder(sb);
                            }
                        }
                        Flush_StringBuilder(sb);
                    }
                    if ((int)num1 < (int)num2)
                    {
                        for (int i = (int)num1; i <= (int)num2; i++)
                        {
                            iteration++;
                            if (iteration > 1_000_000_000)
                            {
                                Flush_StringBuilder(sb);
                                Error.LoopIsTerminateBecauseItertion();
                                return;
                            }
                            sb.Append(i.ToString() + "\n");
                            if (sb.Length >= 100_000)
                            {
                                Flush_StringBuilder(sb);
                            }
                        }
                        Flush_StringBuilder(sb);
                    }
                    if ((int)num1 == (int)num2)
                    {
                        Console.WriteLine((int)num1);
                    }
                }
                catch (FormatException)
                {
                    Error.EnterNumber();
                }
                catch (OverflowException)
                {
                    Error.NumberNotLimited();
                }
                catch (OutOfMemoryException)
                {
                    Error.NotEnoughMemory();
                }
            }
            else
            {
                if (arg.Length == 3)
                {
                    try
                    {
                        long iteration = 0;
                        double jump = Convert.ToDouble(arg[2]);
                        double num1 = Convert.ToDouble(arg[0]);
                        double num2 = Convert.ToDouble(arg[1]);
                        if ((int)jump <= 0)
                        {
                            Error.NumberNotLimited();
                        }
                        else
                        {
                            if ((int)num1 > (int)num2)
                            {
                                for (int i = (int)num1; i >= (int)num2; i = i - (int)jump)
                                {
                                    iteration++;
                                    if (iteration > 1_000_000_000)
                                    {
                                        Flush_StringBuilder(sb);
                                        Error.LoopIsTerminateBecauseItertion();
                                        return;
                                    }
                                    sb.Append(i.ToString() + "\n");
                                    if (sb.Length >= 100_000)
                                    {
                                        Flush_StringBuilder(sb);
                                    }
                                }
                                Flush_StringBuilder(sb);
                            }
                            if ((int)num1 < (int)num2)
                            {
                                for (int i = (int)num1; i <= (int)num2; i = i + (int)jump)
                                {
                                    iteration++;
                                    if (iteration > 1_000_000_000)
                                    {
                                        Flush_StringBuilder(sb);
                                        Error.LoopIsTerminateBecauseItertion();
                                        return;
                                    }
                                    sb.Append(i.ToString() + "\n");
                                    if (sb.Length >= 100_000)
                                    {
                                        Flush_StringBuilder(sb);
                                    }
                                }
                                Flush_StringBuilder(sb);
                            }
                            if ((int)num1 == (int)num2)
                            {
                                Console.WriteLine((int)num1);
                            }
                        }
                    }
                    catch (FormatException)
                    {
                        Error.EnterNumber();
                    }
                    catch (OverflowException)
                    {
                        Error.NumberNotLimited();
                    }
                    catch (OutOfMemoryException)
                    {
                        Error.NotEnoughMemory();
                    }
                }
                else
                {
                    Error.BadUsage("count");
                }
            }
        }
    }
}

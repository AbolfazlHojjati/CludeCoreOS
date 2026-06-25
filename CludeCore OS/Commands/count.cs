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
            StringBuilder sb = new StringBuilder();
            input = input.Trim();
            string[] arg = input.Split(' ');
            if (arg.Length == 2)
            {
                try
                {
                    double num1 = Convert.ToDouble(arg[0]);
                    double num2 = Convert.ToDouble(arg[1]);
                    if ((int)num1 <= 9999999 && (int)num1 >= -9999999 && (int)num2 <= 9999999 && (int)num2 >= -9999999)
                    {
                        if ((int)num1 > (int)num2)
                        {
                            for (int i = (int)num1; i >= (int)num2; i--)
                            {
                                sb.Append(i + Environment.NewLine);
                            }
                        }
                        if ((int)num1 < (int)num2)
                        {
                            for (int i = (int)num1; i <= (int)num2; i++)
                            {
                                sb.Append(i + Environment.NewLine);
                            }
                        }
                        if ((int)num1 == (int)num2)
                        {
                            sb.Append((int)num1 + Environment.NewLine);
                        }
                        Console.WriteLine(sb);
                        sb.Clear();
                        sb = null;
                    }
                    else
                    {
                        Error.NumberNotLimited();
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
                        double jump = Convert.ToDouble(arg[0]);
                        double num1 = Convert.ToDouble(arg[1]);
                        double num2 = Convert.ToDouble(arg[2]);
                        if ((int)num1 <= 9999999 && (int)num1 >= -9999999 && (int)num2 <= 9999999 && (int)num2 >= -9999999)
                        {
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
                                        sb.Append(i + Environment.NewLine);
                                    }
                                }
                                if ((int)num1 < (int)num2)
                                {
                                    for (int i = (int)num1; i <= (int)num2; i = i + (int)jump)
                                    {
                                        sb.Append(i + Environment.NewLine);
                                    }
                                }
                                if ((int)num1 == (int)num2)
                                {
                                    sb.Append((int)num1 + Environment.NewLine);
                                }
                                Console.WriteLine(sb);
                                sb.Clear();
                                sb = null;
                            }
                        }
                        else
                        {
                            Error.NumberNotLimited();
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

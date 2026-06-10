using System;
using System.Text;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void count(string input)
        {
            History.Add("count");
            StringBuilder sb = new StringBuilder();
            input = input.Trim();
            string[] arg = input.Split(' ');
            if (arg.Length == 2)
            {
                try
                {
                    int num1 = Convert.ToInt32(arg[0]);
                    int num2 = Convert.ToInt32(arg[1]);
                    if (num1 > num2)
                    {
                        for (int i = num1; i >= num2; i--)
                        {
                            sb.Append(i + Environment.NewLine);
                        }
                    }
                    if (num1 < num2)
                    {
                        for (int i = num1; i <= num2; i++)
                        {
                            sb.Append(i + Environment.NewLine);
                        }
                    }
                    if (num1 == num2)
                    {
                        sb.Append(num1 + Environment.NewLine);
                    }
                    Console.WriteLine(sb);
                    Result = sb.ToString();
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
                        int jump = Convert.ToInt32(arg[0]);
                        int num1 = Convert.ToInt32(arg[1]);
                        int num2 = Convert.ToInt32(arg[2]);
                        if (jump <= 0)
                        {
                            Error.NumberNotLimited();
                        }
                        else
                        {
                            if (num1 > num2)
                            {
                                for (int i = num1; i >= num2; i = i - jump)
                                {
                                    sb.Append(i + Environment.NewLine);
                                }
                            }
                            if (num1 < num2)
                            {
                                for (int i = num1; i <= num2; i = i + jump)
                                {
                                    sb.Append(i + Environment.NewLine);
                                }
                            }
                            if (num1 == num2)
                            {
                                sb.Append(num1 + Environment.NewLine);
                            }
                            Console.WriteLine(sb);
                            Result = sb.ToString();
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

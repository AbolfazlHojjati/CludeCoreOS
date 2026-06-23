using System;
using System.Text;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void random(string input)
        {
            History.Add("random");
            string[] arg = input.Trim().Split(' ');
            Random rnd = new Random();
            int number = rnd.Next(0, arg.Length);
            Console.WriteLine(arg[number]);
            Result = arg[number];
        }

        public static void random_text(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            try
            {
                double range = Convert.ToDouble(input);
                if ((int)range >= 1)
                {
                    Random rnd = new Random();
                    StringBuilder sb = new StringBuilder();
                    int num;
                    for (int i = 0; i < (int)range; i++)
                    {
                        num = rnd.Next(0, Kernel.char_word.Length);
                        sb.Append(Kernel.char_word[num]);
                    }
                    Console.WriteLine(sb.ToString());
                    Result = sb.ToString();
                    sb.Clear();
                    sb = null;
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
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
        }
        public static void random_number(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            string[] arg = input.Split(' ');
            if (arg.Length == 1)
            {
                try
                {
                    double range = Convert.ToDouble(input);
                    if ((int)range >= 1)
                    {
                        Random rnd = new Random();
                        StringBuilder sb = new StringBuilder();
                        int num;
                        for (int i = 0; i < (int)range; i++)
                        {
                            num = rnd.Next(0, Kernel.char_number.Length);
                            sb.Append(Kernel.char_number[num]);
                        }
                        if (sb[0].ToString() == "0")
                        {
                            sb[0] = (char)('0' + rnd.Next(1, 10));
                        }
                        Console.WriteLine(sb.ToString());
                        Result = sb.ToString();
                        sb.Clear();
                        sb = null;
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        GC.Collect();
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
            }
            else if (arg.Length == 2)
            {
                try
                {
                    double range1 = Convert.ToDouble(arg[0]);
                    double range2 = Convert.ToDouble(arg[1]);
                    int n;
                    Random rnd = new Random();
                    if ((int)range1 < (int)range2)
                    {
                        n = rnd.Next((int)range1, (int)range2 + 1);
                    }
                    else
                    {
                        n = rnd.Next((int)range2, (int)range1 + 1);
                    }
                    Console.WriteLine(n);
                    Result = n.ToString();
                }
                catch (FormatException)
                {
                    Error.EnterNumber();
                }
                catch (OverflowException)
                {
                    Error.NumberNotLimited();
                }

            }
            else 
            {
                Error.BadUsage("random");
            }
        }
        public static void random_symbol(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            try
            {
                double range = Convert.ToDouble(input);
                if ((int)range >= 1)
                {
                    Random rnd = new Random();
                    StringBuilder sb = new StringBuilder();
                    int num;
                    for (int i = 0; i < (int)range; i++)
                    {
                        num = rnd.Next(0, Kernel.char_symbol.Length);
                        sb.Append(Kernel.char_symbol[num]);
                    }
                    Console.WriteLine(sb.ToString());
                    Result = sb.ToString();
                    sb.Clear();
                    sb = null;
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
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
        }
        public static void random_text_number(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            try
            {
                double range = Convert.ToDouble(input);
                if ((int)range >= 1)
                {
                    Random rnd = new Random();
                    StringBuilder sb = new StringBuilder();
                    int num;
                    string sum = char_word + char_number;
                    for (int i = 0; i < (int)range; i++)
                    {
                        num = rnd.Next(0, sum.Length);
                        sb.Append(sum[num]);
                    }
                    Console.WriteLine(sb.ToString());
                    Result = sb.ToString();
                    sb.Clear();
                    sb = null;
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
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
        }
        public static void random_number_symbol(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            try
            {
                double range = Convert.ToDouble(input);
                if ((int)range >= 1)
                {
                    Random rnd = new Random();
                    StringBuilder sb = new StringBuilder();
                    int num;
                    string sum = char_symbol + char_number;
                    for (int i = 0; i < (int)range; i++)
                    {
                        num = rnd.Next(0, sum.Length);
                        sb.Append(sum[num]);
                    }
                    Console.WriteLine(sb.ToString());
                    Result = sb.ToString();
                    sb.Clear();
                    sb = null;
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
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
        }
        public static void random_text_symbol(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            try
            {
                double range = Convert.ToDouble(input);
                if ((int)range >= 1)
                {
                    Random rnd = new Random();
                    StringBuilder sb = new StringBuilder();
                    int num;
                    string sum = char_word + char_symbol;
                    for (int i = 0; i < (int)range; i++)
                    {
                        num = rnd.Next(0, sum.Length);
                        sb.Append(sum[num]);
                    }
                    Console.WriteLine(sb.ToString());
                    Result = sb.ToString();
                    sb.Clear();
                    sb = null;
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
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
        }
        public static void random_text_number_symbol(string input)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            try
            {
                double range = Convert.ToDouble(input);
                if ((int)range >= 1)
                {
                    Random rnd = new Random();
                    StringBuilder sb = new StringBuilder();
                    int num;
                    string sum = char_word + char_number + char_symbol;
                    for (int i = 0; i < (int)range; i++)
                    {
                        num = rnd.Next(0, sum.Length);
                        sb.Append(sum[num]);
                    }
                    Console.WriteLine(sb.ToString());
                    Result = sb.ToString();
                    sb.Clear();
                    sb = null;
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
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
        }
    }
}

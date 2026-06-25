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
            int number = Kernel.RandomNumberGeneratorSystem(0,arg.Length-1);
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
                    StringBuilder sb = new StringBuilder();
                    int num;
                    for (int i = 0; i < (int)range; i++)
                    {
                        num = Kernel.RandomNumberGeneratorSystem(0, Kernel.char_word.Length-1);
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
                        StringBuilder sb = new StringBuilder();
                        int num;
                        for (int i = 0; i < (int)range; i++)
                        {
                            num = Kernel.RandomNumberGeneratorSystem(0, Kernel.char_number.Length - 1);
                            sb.Append(Kernel.char_number[num]);
                        }
                        if (sb[0].ToString() == "0")
                        {
                            sb[0] = (char)('0' + Kernel.RandomNumberGeneratorSystem(1,10));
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
                    int n = Kernel.RandomNumberGeneratorSystem((int)range1, (int)range2);
                    Console.WriteLine(n);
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
                    StringBuilder sb = new StringBuilder();
                    int num;
                    for (int i = 0; i < (int)range; i++)
                    {
                        num = Kernel.RandomNumberGeneratorSystem(0, Kernel.char_symbol.Length - 1);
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
                    StringBuilder sb = new StringBuilder();
                    int num;
                    string sum = char_word + char_number;
                    for (int i = 0; i < (int)range; i++)
                    {
                        num = Kernel.RandomNumberGeneratorSystem(0, sum.Length - 1);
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
                    StringBuilder sb = new StringBuilder();
                    int num;
                    string sum = char_symbol + char_number;
                    for (int i = 0; i < (int)range; i++)
                    {
                        num = Kernel.RandomNumberGeneratorSystem(0, sum.Length - 1);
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
                    StringBuilder sb = new StringBuilder();
                    int num;
                    string sum = char_word + char_symbol;
                    for (int i = 0; i < (int)range; i++)
                    {
                        num = Kernel.RandomNumberGeneratorSystem(0, sum.Length - 1);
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
                    StringBuilder sb = new StringBuilder();
                    int num;
                    string sum = char_word + char_number + char_symbol;
                    for (int i = 0; i < (int)range; i++)
                    {
                        num = Kernel.RandomNumberGeneratorSystem(0, sum.Length - 1);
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

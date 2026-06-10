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
                int range = Convert.ToInt32(input);
                if (range >= 1)
                {
                    Random rnd = new Random();
                    StringBuilder sb = new StringBuilder();
                    int num;
                    for (int i = 0; i < range; i++)
                    {
                        num = rnd.Next(0, Kernel.char_word.Length);
                        sb.Append(Kernel.char_word[num]);
                    }
                    Console.WriteLine(sb.ToString());
                    Result = sb.ToString();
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
                    int range = Convert.ToInt32(input);
                    if (range >= 1)
                    {
                        Random rnd = new Random();
                        StringBuilder sb = new StringBuilder();
                        int num;
                        for (int i = 0; i < range; i++)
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
            if (arg.Length == 2)
            {
                try
                {
                    int range1 = Convert.ToInt32(arg[0]);
                    int range2 = Convert.ToInt32(arg[1]);
                    int n;
                    Random rnd = new Random();
                    if (range1 < range2)
                    {
                        n = rnd.Next(range1, range2 + 1);
                    }
                    else
                    {
                        n = rnd.Next(range2, range1 + 1);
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
            if (arg.Length != 2 && arg.Length != 1)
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
                int range = Convert.ToInt32(input);
                if (range >= 1)
                {
                    Random rnd = new Random();
                    StringBuilder sb = new StringBuilder();
                    int num;
                    for (int i = 0; i < range; i++)
                    {
                        num = rnd.Next(0, Kernel.char_symbol.Length);
                        sb.Append(Kernel.char_symbol[num]);
                    }
                    Console.WriteLine(sb.ToString());
                    Result = sb.ToString();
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
                int range = Convert.ToInt32(input);
                if (range >= 1)
                {
                    Random rnd = new Random();
                    StringBuilder sb = new StringBuilder();
                    int num;
                    string sum = char_word + char_number;
                    for (int i = 0; i < range; i++)
                    {
                        num = rnd.Next(0, sum.Length);
                        sb.Append(sum[num]);
                    }
                    Console.WriteLine(sb.ToString());
                    Result = sb.ToString();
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
                int range = Convert.ToInt32(input);
                if (range >= 1)
                {
                    Random rnd = new Random();
                    StringBuilder sb = new StringBuilder();
                    int num;
                    string sum = char_symbol + char_number;
                    for (int i = 0; i < range; i++)
                    {
                        num = rnd.Next(0, sum.Length);
                        sb.Append(sum[num]);
                    }
                    Console.WriteLine(sb.ToString());
                    Result = sb.ToString();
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
                int range = Convert.ToInt32(input);
                if (range >= 1)
                {
                    Random rnd = new Random();
                    StringBuilder sb = new StringBuilder();
                    int num;
                    string sum = char_word + char_symbol;
                    for (int i = 0; i < range; i++)
                    {
                        num = rnd.Next(0, sum.Length);
                        sb.Append(sum[num]);
                    }
                    Console.WriteLine(sb.ToString());
                    Result = sb.ToString();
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
                int range = Convert.ToInt32(input);
                if (range >= 1)
                {
                    Random rnd = new Random();
                    StringBuilder sb = new StringBuilder();
                    int num;
                    string sum = char_word + char_number + char_symbol;
                    for (int i = 0; i < range; i++)
                    {
                        num = rnd.Next(0, sum.Length);
                        sb.Append(sum[num]);
                    }
                    Console.WriteLine(sb.ToString());
                    Result = sb.ToString();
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

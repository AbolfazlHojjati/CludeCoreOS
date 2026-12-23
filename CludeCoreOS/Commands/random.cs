using System;
using System.Text;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void random(string input)
        {
            History.Add("random");
            string[] arg = input.Trim().Split(new char[] {' '},StringSplitOptions.RemoveEmptyEntries);           
            int number = Kernel.RandomNumberGeneratorSystem(0,arg.Length-1);
            Console.WriteLine(arg[number]);
            Result = arg[number];
        }


        public static void random(string input, bool text, bool number, bool chars)
        {
            History.Add("random");
            input = input.Trim().ToLower();
            string[] arg = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (arg.Length == 1)
            {
                try
                {
                    double range = Convert.ToDouble(input);
                    if ((int)range >= 1)
                    {
                        StringBuilder sb = new StringBuilder(100_000);
                        int num;
                        string list = "";
                        if (text) { list += Kernel.char_word; }
                        if (number) { list += Kernel.char_number; }
                        if (chars) { list += Kernel.char_chars; }
                        for (int i = 0; i < (int)range; i++)
                        {
                            if (i > 1_000_000_000)
                            {
                                Flush_StringBuilder(sb);
                                Error.LoopIsTerminateBecauseItertion();
                                return;
                            }
                            num = Kernel.RandomNumberGeneratorSystem(0, list.Length - 1);
                            sb.Append(list[num]);
                            if (sb.Length > 100_000)
                            {
                                Flush_StringBuilder(sb);
                            }
                        }
                        Flush_StringBuilder(sb);                                          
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
                    if (text == true || chars == true)
                    {
                        Error.RandomOnlyNumberOptionWorkForRange();
                    }
                    else
                    {
                        double range1 = Convert.ToDouble(arg[0]);
                        double range2 = Convert.ToDouble(arg[1]);
                        int num = Kernel.RandomNumberGeneratorSystem((int)range1, (int)range2);
                        Console.WriteLine(num);
                        Result = num.ToString();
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
            else
            {
                Error.BadUsage("random");
            }
        }


      
       
        
    }
}

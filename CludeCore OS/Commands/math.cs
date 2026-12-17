using System;
using System.Data;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void math(string number)
        {
            History.Add("math");
            try
            {
                DataTable table = new DataTable();
                double result = Convert.ToDouble(table.Compute(number, string.Empty));
                Console.WriteLine(result);
                Result = result.ToString();
            }
            catch (EvaluateException)
            {
                Error.EnterNumber();
            }
            catch(OverflowException)
            {
                Error.SomethingWrong("math");
            } 
            catch(InvalidCastException)
            {
               Error.CantSolveThisMathFunction();
            }
            catch(SyntaxErrorException)
            {
                Error.CantSolveThisMathFunction();
            }
        }
        public static void math_avg(string input)
        {
            History.Add("math");
            try
            {
                string[] arg = input.Trim().Split(new char[] {' '}, StringSplitOptions.RemoveEmptyEntries);
                double num = 0;
                for (int i = 0; i < arg.Length; i++)
                {
                    num += Convert.ToDouble(arg[i]);
                }
                num = num / arg.Length;
                Console.WriteLine(num);
                Result = num.ToString();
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
        public static void math_bmi(string input)
        {
            History.Add("math");
            try
            {
                string[] arg = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (arg.Length == 2)
                {
                    double height = Convert.ToDouble(arg[0].Trim()) / 100;
                    double weight = Convert.ToDouble(arg[1].Trim());
                    double bmi = weight / (height * height);
                    bmi = Math.Round(bmi, 1);
                    Console.WriteLine(bmi);
                    Result = bmi.ToString();
                    if (bmi <= 18.4 ) { Console.WriteLine("Low Weight"); }
                    if (bmi >= 18.5 && bmi <= 24.9 ){ Console.WriteLine("Normal Weight"); }
                    if (bmi >= 25.0 && bmi <= 29.9 ){ Console.WriteLine("High Weight"); }
                    if (bmi >= 30.0 && bmi <= 34.9 ){ Console.WriteLine("Fat"); }
                    if (bmi >= 35.0) { Console.WriteLine("Very Fat"); }
                }
                else
                {
                    Error.BadUsage("math");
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
        public static void math_parity(string num)
        {
            History.Add("math");
            try
            {
                double number = Convert.ToDouble(num.Trim());
                if (number % 2 == 1)
                {
                    Console.WriteLine("Number Is Odd.");
                    Result = "odd";
                }
                else
                {
                    Console.WriteLine("Number Is Even.");
                    Result = "even";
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
        public static void math_round(string num)
        {
            History.Add("math");
            try
            {
                double number = Convert.ToDouble(num.Trim());
                double round = Math.Round(number);
                Console.WriteLine(round);
                Result = round.ToString();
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
        public static void math_sqrt(string num)
        {
            History.Add("math");
            try
            {
                double number = Convert.ToDouble(num.Trim());
                if (number < 0)
                {
                    Error.NumberNotLimited();
                }
                else
                {
                    double sqrt = Math.Sqrt(number);
                    Console.WriteLine(sqrt);
                    Result = sqrt.ToString();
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
        public static void math_abs(string num)
        {
            History.Add("math");
            try
            {
                double number = Convert.ToDouble(num.Trim());
                double abs = Math.Abs(number);
                Console.WriteLine(abs);
                Result = abs.ToString();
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
        public static void math_sort(string input)
        {
            History.Add("math");
            try
            {
                string text = "";
                string[] str_num = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                double[] num = Array.ConvertAll(str_num, double.Parse);
                Array.Sort(num);
                foreach (var item in num)
                {
                    text += item + " ";
                }
                Console.WriteLine(text);
                Result = text;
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

        public static void math_sum(string input)
        {
            History.Add("math");
            try
            {
                string[] arg = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                double num = 0;
                for (int i = 0; i < arg.Length; i++)
                {
                    num += Convert.ToDouble(arg[i]);
                }               
                Console.WriteLine(num);
                Result = num.ToString();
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

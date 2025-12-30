using System;
using System.Text;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static string random_stringbuilder(string length)
        {
            if (Is_Value_Empty(length)) { Console.WriteLine("error wls"); return "?"; }
            else
            {             
                try
                {
                    double length1 = Convert.ToDouble(Replace_Variable_With_Value(length));
                    Random rnd = new Random();
                    StringBuilder sb = new StringBuilder();
                    if ((int)length1 >= 1)
                    {
                        int num;
                        for (int i = 0; i < (int)length1; i++)
                        {
                            num = rnd.Next(0, CludeCoreOS.Kernel.char_word.Length);
                            sb.Append(CludeCoreOS.Kernel.char_word[num]);
                        }
                        return sb.ToString();
                    }
                    else
                    {
                        Console.WriteLine("error");
                        return "?";
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("error");
                    return "?";
                }
            }
        }

        public static string random_number(string ranges)
        {
            if (Is_Value_Empty(ranges)) { Console.WriteLine("error wls"); return "0"; }
            else
            {
                try
                {
                    string[] range = ranges.Trim().Split(',');
                    if (range.Length == 2)
                    {
                        range[0] = Replace_Variable_With_Value(range[0]);
                        range[1] = Replace_Variable_With_Value(range[1]);
                        double range1 = Convert.ToDouble(range[0]);
                        double range2 = Convert.ToDouble(range[1]);
                        int num;
                        Random rnd = new Random();
                        if (range1 < range2)
                        {
                            num = rnd.Next((int)range1, (int)range2 + 1);
                        }
                        else
                        {
                            num = rnd.Next((int)range2, (int)range1 + 1);
                        }
                        return num.ToString();
                    }
                    else
                    {
                        Console.WriteLine("error 2nedd");
                        return "0";
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("error");
                    return "0";
                }
            }
        }

        public static string random_take(string input)
        {
            if (Is_Value_Empty(input)) { Console.WriteLine("error wls"); return input; }
            else
            {
                sbyte check = 0;
                input = Replace_Variable_With_Value(input);
                string[] parts = input.Trim().Split(',');
                foreach (var item in parts)
                {
                    if (item.Trim() == "")
                    {
                        check++;
                    }
                }
                if (check == 0)
                {
                    Random rnd = new Random();
                    return parts[rnd.Next(0, parts.Length)];
                }
                else
                {
                    Console.WriteLine("error");
                    return input;
                }
            }
        }

    }
}

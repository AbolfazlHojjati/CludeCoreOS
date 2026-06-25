using System;
using System.Text;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static string random_stringbuilder(string length)
        {
            if (Is_Value_Empty(length)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {             
                try
                {
                    double length1 = Convert.ToDouble(Replace_Variable_With_Value(length));
                    StringBuilder sb = new StringBuilder();
                    if ((int)length1 >= 1)
                    {
                        int num;
                        for (int i = 0; i < (int)length1; i++)
                        {
                            num = CludeCoreOS.Kernel.RandomNumberGeneratorSystem(0, CludeCoreOS.Kernel.char_word.Length - 1); ;
                            sb.Append(CludeCoreOS.Kernel.char_word[num]);
                        }
                        return sb.ToString();
                        sb.Clear();
                        sb = null;
                        CludeCoreOS.Kernel.RunGC();
                    }
                    else
                    {
                        Error.Show(Error.Message.EnterNumber);
                        return "?";
                    }
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.NumberLimit);
                    return "?";
                }
               
            }
        }

        public static string random_number(string ranges)
        {
            if (Is_Value_Empty(ranges)) { Error.Show(Error.Message.WSLMethodNeedArg); return "0"; }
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
                        if (range1 < range2)
                        {
                            //num = rnd.Next((int)range1, (int)range2 + 1);
                            num = CludeCoreOS.Kernel.RandomNumberGeneratorSystem((int)range1,(int)range2);
                        }
                        else
                        {
                            num = CludeCoreOS.Kernel.RandomNumberGeneratorSystem((int)range2, (int)range1);
                        }
                        return num.ToString();
                    }
                    else
                    {
                        Error.Show(Error.Message.NotEnoughArgEntered);
                        return "0";
                    }
                }
                catch (Exception)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "0";
                }
            }
        }

        public static string random_take(string input)
        {
            if (Is_Value_Empty(input)) { Error.Show(Error.Message.WSLMethodNeedArg); return input; }
            else
            {
                int check = 0;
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
                    return parts[CludeCoreOS.Kernel.RandomNumberGeneratorSystem(0, parts.Length-1)];
                    //return parts[rnd.Next(0, parts.Length)];
                }
                else
                {
                    Error.Show(Error.Message.ValueIsEmpty);
                    return input;
                }
            }
        }

    }
}

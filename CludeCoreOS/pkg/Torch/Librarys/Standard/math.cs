using System;
using System.Data;
using System.Text.RegularExpressions;

namespace Torch
{
    public partial class StandardLibrary : RunTimeEnvironment
    {
        public static string math_set(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    DataTable table = new DataTable();
                    value = Replace_Variable_With_Value(value).Trim();                   
                    double result = Convert.ToDouble(table.Compute(value, string.Empty));
                    return result.ToString();                   
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
                catch (EvaluateException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
                catch (SyntaxErrorException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
                catch (InvalidCastException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }
        public static string math_sqrt(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    value = Replace_Variable_With_Value(value).Trim();
                    if (Convert.ToInt32(value) < 0)
                    {
                        Error.Show(Error.Message.NumberLimit);
                        return "?";
                    }
                    else
                    {
                        return Math.Sqrt(Convert.ToDouble(value)).ToString();
                    }
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }
        public static string math_pow(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    string[] nums = value.Split(',');
                    if (nums.Length == 2)
                    {
                        nums[0] = Replace_Variable_With_Value(nums[0]);
                        nums[1] = Replace_Variable_With_Value(nums[1]);
                        return Math.Pow(Convert.ToDouble(nums[0]), Convert.ToDouble(nums[1])).ToString();
                    }
                    else
                    {
                        Error.Show(Error.Message.NotEnoughArgEntered);
                        return "?";
                    }
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }
        public static string math_abs(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    value = Replace_Variable_With_Value(value).Trim();
                    return Math.Abs(Convert.ToDouble(value)).ToString();
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }
        public static string math_round(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    value = Replace_Variable_With_Value(value).Trim();
                    return Math.Round(Convert.ToDouble(value)).ToString();
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }
        public static string math_avg(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    string[] nums = value.Split(',');
                    for (int i = 0; i < nums.Length; i++)
                    {
                        nums[i] = Replace_Variable_With_Value(nums[i]);
                    }
                    double num = 0;
                    for (int i = 0; i < nums.Length; i++)
                    {
                        num += Convert.ToDouble(nums[i]);
                    }
                    return (num / nums.Length).ToString();
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }

        public static string math_sum(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    string[] nums = value.Split(',');
                    for (int i = 0; i < nums.Length; i++)
                    {
                        nums[i] = Replace_Variable_With_Value(nums[i]);
                    }
                    double num = 0;
                    for (int i = 0; i < nums.Length; i++)
                    {
                        num += Convert.ToDouble(nums[i]);
                    }
                    return num.ToString();
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }

        public static string math_getbiggest(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    string[] nums = value.Split(',');
                    for (int i = 0; i < nums.Length; i++)
                    {
                        nums[i] = Replace_Variable_With_Value(nums[i]);
                    }
                    double[] num = Array.ConvertAll(nums, double.Parse);
                    Array.Sort(num);
                    return num[num.Length - 1].ToString();
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }
        public static string math_getsmallest(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    string[] nums = value.Split(',');
                    for (int i = 0; i < nums.Length; i++)
                    {
                        nums[i] = Replace_Variable_With_Value(nums[i]);
                    }
                    double[] num = Array.ConvertAll(nums, double.Parse);
                    Array.Sort(num);
                    return num[0].ToString();
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }

        public static string math_toint(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    value = Replace_Variable_With_Value(value);
                    double num = Convert.ToDouble(value.Trim());
                    num = (int)num;
                    return num.ToString();
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }
        public static string isdecimal(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    value = Replace_Variable_With_Value(value);
                    double num1 = Convert.ToDouble(value.Trim());
                    int num2 = (int)num1;
                    if (num1.ToString().Trim() == num2.ToString().Trim())
                    {
                        return "false";
                    }
                    else
                    {
                        return "true";
                    }
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }
        public static string compare(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    string[] arg = { "" }; string operator1 = ""; double num1 = 0; double num2 = 0;
                    value = value.Trim();
                    if (value.Contains("<="))
                    {
                        operator1 = "<=";
                        arg = Regex.Split(value, Regex.Escape("<="));
                    }
                    else if (value.Contains(">="))
                    {
                        operator1 = ">=";
                        arg = Regex.Split(value, Regex.Escape(">="));
                    }
                    else if (value.Contains("=="))
                    {
                        operator1 = "==";
                        arg = Regex.Split(value, Regex.Escape("=="));
                    }
                    else if (value.Contains("!="))
                    {
                        operator1 = "!=";
                        arg = Regex.Split(value, Regex.Escape("!="));
                    }
                    else if (value.Contains(">"))
                    {
                        operator1 = ">";
                        arg = value.Split('>');
                    }
                    else if (value.Contains("<"))
                    {
                        operator1 = "<";
                        arg = value.Split('<');
                    }
                    if (arg.Length == 2)
                    {
                        try
                        {
                            arg[0] = Replace_Variable_With_Value(arg[0]);
                            arg[1] = Replace_Variable_With_Value(arg[1]);
                            if (operator1 == ">=" || operator1 == "<=" || operator1 == "==" || operator1 == "!=")
                            {
                                arg[1] = arg[1].Trim().Replace("=", "");
                            }
                            num1 = Convert.ToDouble(arg[0]);
                            num2 = Convert.ToDouble(arg[1]);
                            if (operator1 == ">")
                            {
                                if (num1 > num2)
                                {
                                    return "true";
                                }
                                else
                                {
                                    return "false";
                                }
                            }
                            else if (operator1 == "<")
                            {
                                if (num1 < num2)
                                {
                                    return "true";
                                }
                                else
                                {
                                    return "false";
                                }
                            }
                            else if (operator1 == "<=")
                            {
                                if (num1 <= num2)
                                {
                                    return "true";
                                }
                                else
                                {
                                    return "false";
                                }
                            }
                            else if (operator1 == ">=")
                            {
                                if (num1 >= num2)
                                {
                                    return "true";
                                }
                                else
                                {
                                    return "false";
                                }
                            }
                            else if (operator1 == "!=")
                            {
                                if (num1 != num2)
                                {
                                    return "true";
                                }
                                else
                                {
                                    return "false";
                                }
                            }
                            else
                            {
                                if (num1 == num2)
                                {
                                    return "true";
                                }
                                else
                                {
                                    return "false";
                                }
                            }
                        }
                        catch (Exception)
                        {
                            Error.Show(Error.Message.EnterNumber);
                            return "?";
                        }
                    }
                    else
                    {
                        Error.Show(Error.Message.NotEnoughArgEntered);
                        return "?";
                    }
                }
                catch (Exception)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }
        public static string math_sin(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    value = Replace_Variable_With_Value(value).Trim();
                    return Math.Sin(Convert.ToDouble(value) * Math.PI / 180).ToString();
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }
        public static string math_cos(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    value = Replace_Variable_With_Value(value).Trim();
                    return Math.Cos(Convert.ToDouble(value) * Math.PI / 180).ToString();
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }
        public static string math_tan(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    value = Replace_Variable_With_Value(value).Trim();
                    double deg = Convert.ToDouble(value);
                    double d = deg % 180;
                    if (Math.Abs(d - 90) < 1e-10 || Math.Abs(d + 90) < 1e-10)
                    {
                        Error.Show(Error.Message.NumberLimit);
                        return "?";
                    }
                    else
                    {
                        return Math.Tan(deg * Math.PI / 180).ToString();
                    }
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }
        public static string math_cot(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    value = Replace_Variable_With_Value(value).Trim();
                    double deg = Convert.ToDouble(value);
                    if (Math.Abs(deg % 180) < 1e-10)
                    {
                        Error.Show(Error.Message.NumberLimit);
                        return "?";
                    }
                    else
                    {
                        return (1 / (Math.Tan(deg * Math.PI / 180))).ToString();
                    }
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }

        public static string math_pi(string value)
        {
            if (Is_Value_Empty(value))
            {
                return Math.PI.ToString();
            }
            else
            {
                try
                {
                    value = Replace_Variable_With_Value(value.Trim()).Trim();
                    int decimalPlaces = Convert.ToInt32(value);
                    if (decimalPlaces >= 1)
                    {
                        return Math.PI.ToString($"F{decimalPlaces}");
                    }
                    else
                    {
                        Error.Show(Error.Message.NumberLimit);
                        return "?";
                    }
                }
                catch(FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }


        public static string biggerthanzero(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    value = Replace_Variable_With_Value(value);
                    double num = Convert.ToDouble(value.Trim());
                    if (num > 0)
                    {
                        return "true";
                    }
                    else
                    {
                        return "false";
                    }
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }
        public static string lessthanzero(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                try
                {
                    value = Replace_Variable_With_Value(value);
                    double num = Convert.ToDouble(value.Trim());
                    if (num < 0)
                    {
                        return "true";
                    }
                    else
                    {
                        return "false";
                    }
                }
                catch (FormatException)
                {
                    Error.Show(Error.Message.EnterNumber);
                    return "?";
                }
            }
        }



    }
}

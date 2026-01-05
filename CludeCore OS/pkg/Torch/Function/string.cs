using System;
using System.Text;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static string string_set(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                value = Replace_Variable_With_Value(value);
                return value;
            }
        }
        public static string string_lower(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                value = Replace_Variable_With_Value(value);
                return value.ToLower();
            }
        }
        public static string string_upper(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                value = Replace_Variable_With_Value(value);
                return value.ToUpper();
            }
        }
        public static string string_trim(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                value = Replace_Variable_With_Value(value);
                return value.Trim();
            }
        }
        public static string string_trimstart(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                value = Replace_Variable_With_Value(value);
                return value.TrimStart();
            }
        }
        public static string string_trimend(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                value = Replace_Variable_With_Value(value);
                return value.TrimEnd();
            }
        }
        public static string string_reverse(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                value = Replace_Variable_With_Value(value);
                char[] word = value.ToCharArray();
                string string_reverse = "";
                for (int i = value.Length; i > 0; i--)
                {
                    string_reverse += word[i - 1];
                }
                return string_reverse;
            }
        }
        public static string string_length(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                value = Replace_Variable_With_Value(value).Trim();
                return value.Length.ToString();
            }
        }

        public static string string_startwith(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "false"; }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    parts[0] = Replace_Variable_With_Value(parts[0]);
                    parts[1] = Replace_Variable_With_Value(parts[1]);
                    if (parts[0].Trim().StartsWith(parts[1].Trim()) == true)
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
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "false";
                }
            }
        }

        public static string string_endwith(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "false"; }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    parts[0] = Replace_Variable_With_Value(parts[0]);
                    parts[1] = Replace_Variable_With_Value(parts[1]);
                    if (parts[0].Trim().EndsWith(parts[1].Trim()) == true)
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
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "false";
                }
            }
        }

        public static string string_firstindex(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "-1"; }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    parts[0] = Replace_Variable_With_Value(parts[0]);
                    parts[1] = Replace_Variable_With_Value(parts[1]);
                    return parts[0].Trim().IndexOf(parts[1].Trim()).ToString();
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "-1";
                }
            }
        }
        public static string string_lastindex(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "-1"; }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    parts[0] = Replace_Variable_With_Value(parts[0]);
                    parts[1] = Replace_Variable_With_Value(parts[1]);
                    return parts[0].Trim().LastIndexOf(parts[1].Trim()).ToString();
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "-1";
                }
            }
        }
        public static string string_replace(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 3)
                {
                    string sorce = Replace_Variable_With_Value(parts[0]);
                    string old_text = Replace_Variable_With_Value(parts[1]);
                    string new_text = Replace_Variable_With_Value(parts[2]);
                    if (sorce.Trim() != "" && old_text.Trim() != "")
                    {
                        return sorce.Replace(old_text,new_text);
                    }
                    else
                    {
                        Error.Show(Error.Message.ValueIsEmpty);
                        return value;
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return value;
                }
            }
        }
        public static string string_remove(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 3)
                {
                    try
                    {
                        string sorce = Replace_Variable_With_Value(parts[0]);
                        double start_index = Convert.ToDouble(Replace_Variable_With_Value(parts[1]));
                        double count = Convert.ToDouble(Replace_Variable_With_Value(parts[2]));
                        if (start_index >= 0 && start_index <= sorce.Length && count >= 1 && count <= sorce.Length)
                        {
                            return sorce.Remove((int)start_index, (int)count);
                        }
                        else
                        {
                            Error.Show(Error.Message.NumberLimit);
                            return value;
                        }
                    }
                    catch(Exception)
                    {
                        Error.Show(Error.Message.EnterNumber);
                        return value;
                    }
                }
                else if (parts.Length == 2)
                {
                    try
                    {
                        string sorce = Replace_Variable_With_Value(parts[0]);
                        double start_index = Convert.ToDouble(Replace_Variable_With_Value(parts[1]));
                        if (start_index >= 0 && start_index <= sorce.Length)
                        {
                            return sorce.Remove((int)start_index);
                        }
                        else
                        {
                            Error.Show(Error.Message.NumberLimit);
                            return value;
                        }
                    }
                    catch (Exception)
                    {
                        Error.Show(Error.Message.EnterNumber);
                        return value;
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return value;
                }
            }
        }
        public static string string_removeindex(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 3)
                {
                    try
                    {
                        string sorce = Replace_Variable_With_Value(parts[0]);
                        double start_index = Convert.ToDouble(Replace_Variable_With_Value(parts[1]));
                        double end_index = Convert.ToDouble(Replace_Variable_With_Value(parts[2]));
                        if (start_index >= 0 && start_index <= sorce.Length && end_index >= 1 && end_index <= sorce.Length && start_index <= end_index)
                        {
                            return sorce.Remove((int)start_index, (int)end_index - (int)start_index +1);
                        }
                        else
                        {
                            Error.Show(Error.Message.NumberLimit);
                            return value;
                        }
                    }
                    catch (Exception)
                    {
                        Error.Show(Error.Message.EnterNumber);
                        return value;
                    }
                }
                else if (parts.Length == 2)
                {
                    try
                    {
                        string sorce = Replace_Variable_With_Value(parts[0]);
                        double start_index = Convert.ToDouble(Replace_Variable_With_Value(parts[1]));
                        if (start_index >= 0 && start_index <= sorce.Length)
                        {
                            return sorce.Remove((int)start_index, 1);
                        }
                        else
                        {
                            Error.Show(Error.Message.NumberLimit);
                            return value;
                        }
                    }
                    catch (Exception)
                    {
                        Error.Show(Error.Message.EnterNumber);
                        return value;
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return value;
                }
            }
        }


        public static string string_include(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "false"; }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    parts[0] = Replace_Variable_With_Value(parts[0]);
                    parts[1] = Replace_Variable_With_Value(parts[1]);
                    if (parts[0].Trim() != "" && parts[1].Trim() != "")
                    {
                        if (parts[0].Trim().Contains(parts[1].Trim()) == true)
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
                        Error.Show(Error.Message.ValueIsEmpty);
                        return "false";
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "false";
                }
            }
        }


        public static string string_line(string value)
        {
            value = Replace_Variable_With_Value(value);
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                string line = "";
                for (int i = 0; i < Console.WindowWidth; i++)
                {
                    line += value.Trim();
                }
                return line;
            }
        }

        public static string string_startedchar(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                value = Replace_Variable_With_Value(value);
                if (value.Trim() != "")
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(value[0]);
                    return sb.ToString();
                }
                else
                {
                    Error.Show(Error.Message.ValueIsEmpty);
                    return value;
                }
            }
        }
        public static string string_endedchar(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return value; }
            else
            {
                value = Replace_Variable_With_Value(value);
                if (value.Trim() != "")
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(value[value.Length-1]);
                    return sb.ToString();
                }
                else
                {
                    Error.Show(Error.Message.ValueIsEmpty);
                    return value;
                }
            }
        }

        public static string string_getbyline(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                string[] parts = value.Split(',');
                if (parts.Length == 2)
                {
                    try
                    {
                        parts[0] = Replace_Variable_With_Value(parts[0]).Trim();
                        parts[1] = Replace_Variable_With_Value(parts[1]).Trim();
                        if (parts[1] != "" && parts[0] != "")
                        {
                            double line = Convert.ToDouble(parts[0]);
                            string[] texts = parts[1].Split('\n');
                            if ((int)line >= 1 && (int)line <= texts.Length)
                            {
                                return texts[(int)line - 1];
                            }
                            else
                            {
                                Error.Show(Error.Message.NumberLimit);
                                return "?";
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.ValueIsEmpty);
                            return "?";
                        }
                    }
                    catch(FormatException)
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
        }






    }
}

using System;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void tobool(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    value = value.Substring(1);
                    if (VariableEngine.Variable_Memory.ContainsKey(value.Trim()))
                    {
                        string type = GetVariableType(value.Trim());
                        if (type == "bool") { }
                        else if (type == "string")
                        {
                            Variable var = VariableEngine.Variable_Memory[value.Trim()];
                            string value_ = var.Value.Trim();
                            if (value_ == "true" || value_ == "false")
                            {
                                var.Type = "bool";
                            }
                            else
                            {
                                Error.Show(Error.Message.VariableFormat);
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.CantConvertNumToBool);
                        }
                    }
                    else
                    {
                        Error.Show(Error.Message.VariableNotFound);
                    }
                }
                else
                {
                    Error.Show(Error.Message.EnterVariableForMethod);
                }
            }
        }
        public static void tonum(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    value = value.Substring(1);
                    if (VariableEngine.Variable_Memory.ContainsKey(value.Trim()))
                    {
                        string type = GetVariableType(value.Trim());
                        if (type == "num") { }
                        else if (type == "string")
                        {
                            try
                            {
                                Variable var = VariableEngine.Variable_Memory[value.Trim()];
                                double value_ = Convert.ToDouble(var.Value.Trim());
                                var.Type = "num";
                            }
                            catch (FormatException)
                            {
                                Error.Show(Error.Message.VariableFormat);
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.CantConvertBoolToNum);
                        }
                    }
                    else
                    {
                        Error.Show(Error.Message.VariableNotFound);
                    }
                }
                else
                {
                    Error.Show(Error.Message.EnterVariableForMethod);
                }
            }
        }
        public static void tostring(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    value = value.Substring(1);
                    if (VariableEngine.Variable_Memory.ContainsKey(value.Trim()))
                    {
                        string type = GetVariableType(value.Trim());
                        if (type == "string") { }
                        else
                        {
                            Variable var = VariableEngine.Variable_Memory[value.Trim()];
                            var.Type = "string";
                        }
                    }
                    else
                    {
                        Error.Show(Error.Message.VariableNotFound);
                    }
                }
                else
                {
                    Error.Show(Error.Message.EnterVariableForMethod);
                }
            }
        }

        public static string typeof_method(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    value = value.Substring(1);
                    if (VariableEngine.Variable_Memory.ContainsKey(value.Trim()))
                    {
                        return GetVariableType(value.Trim());
                    }
                    else
                    {
                        Error.Show(Error.Message.VariableNotFound);
                        return "?";
                    }
                }
                else
                {
                    Error.Show(Error.Message.EnterVariableForMethod);
                    return "?";
                }
            }
        }
        public static string isnum_variable(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    value = value.Substring(1);
                    if (VariableEngine.Variable_Memory.ContainsKey(value.Trim()))
                    {
                        if (GetVariableType(value.Trim()) == "num")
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
                        Error.Show(Error.Message.VariableNotFound);
                        return "?";
                    }
                }
                else
                {
                    Error.Show(Error.Message.EnterVariableForMethod);
                    return "?";
                }
            }
        }
        public static string isbool_variable(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    value = value.Substring(1);
                    if (VariableEngine.Variable_Memory.ContainsKey(value.Trim()))
                    {
                        if (GetVariableType(value.Trim()) == "bool")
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
                        Error.Show(Error.Message.VariableNotFound);
                        return "?";
                    }
                }
                else
                {
                    Error.Show(Error.Message.EnterVariableForMethod);
                    return "?";
                }
            }
        }

       




    }
}

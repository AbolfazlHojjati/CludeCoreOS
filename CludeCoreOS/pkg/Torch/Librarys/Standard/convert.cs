using System;

namespace Torch
{
    public partial class StandardLibrary : RunTimeEnvironment
    {
        public static void tobool(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    value = value.Substring(1);
                    if (VariableEngine.GetVariable(value.Trim()) != null)
                    {
                        Variable.Types type = VariableEngine.GetVariableType(value.Trim());
                        if (type == Variable.Types.Bool) { }
                        else if (type == Variable.Types.String)
                        {
                            Variable var = VariableEngine.GetVariable(value.Trim());
                            string value_ = var.Value.Trim();
                            if (value_ == "true" || value_ == "false")
                            {
                                var.Type = Variable.Types.Bool;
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
                    if (VariableEngine.GetVariable(value.Trim()) != null)
                    {
                        Variable.Types type = VariableEngine.GetVariableType(value.Trim());
                        if (type == Variable.Types.Num) { }
                        else if (type == Variable.Types.String)
                        {
                            try
                            {
                                Variable var = VariableEngine.GetVariable(value.Trim());
                                double value_ = Convert.ToDouble(var.Value.Trim());
                                var.Type = Variable.Types.Num;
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
                    if (VariableEngine.GetVariable(value.Trim()) != null)
                    {
                        Variable.Types type = VariableEngine.GetVariableType(value.Trim());
                        if (type == Variable.Types.String) { }
                        else
                        {
                            Variable var = VariableEngine.GetVariable(value.Trim());
                            var.Type = Variable.Types.String;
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
                    if (VariableEngine.GetVariable(value.Trim()) != null)
                    {
                        return VariableEngine.GetVariableType(value.Trim()).ToString().ToLower();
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
                    if (VariableEngine.GetVariable(value.Trim()) != null)
                    {
                        if (VariableEngine.GetVariableType(value.Trim()) == Variable.Types.Num)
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
                    if (VariableEngine.GetVariable(value.Trim()) != null)
                    {
                        if (VariableEngine.GetVariableType(value.Trim()) == Variable.Types.Bool)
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

        public static string nameof_method(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    value = value.Substring(1);
                    if (VariableEngine.GetVariable(value.Trim()) != null)
                    {
                        return value.Trim();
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

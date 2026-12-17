using System;
using System.Linq;
using System.Data;
using System.Collections.Generic;

namespace Torch
{  
    public class Variable
    {
        public string Name;
        public string Type;
        public string Value;
        public bool IsSet;
    }
    public class VariableEngine : Core
    {
        public static Dictionary<string, Variable> Variable_Memory;        

       
        public static void MakeVariable(string name, string type, bool BeforeRun)
        {
            string[] names = name.Trim().Split(' ');
            foreach (var var_name in names)
            {
                if (var_name.Trim() == "") { }
                else
                {
                    if (var_name.Trim().ToLower() == "string" || var_name.Trim().ToLower() == "num" || var_name.Trim().ToLower() == "bool")
                    {
                        Error.Show(Error.Message.NamingProblem);
                    }
                    else
                    {
                        if (CludeCoreOS.Kernel.System_Variables.Contains(var_name.Trim().ToLower()))
                        {
                            Error.Show(Error.Message.VariableReservedBySystemCantCreate);
                        }
                        else
                        {
                            if (Variable_Memory.ContainsKey(var_name.Trim()))
                            {
                                Error.Show(Error.Message.VariableAlreadyExist);
                            }
                            else
                            {
                                if (Scan_Name_For_Special_Char(var_name.Trim()))
                                {
                                    Error.Show(Error.Message.NamingProblem);
                                }
                                else
                                {
                                    Variable var = new Variable
                                    {
                                        Name = var_name.Trim(),
                                        Type = type,
                                        Value = GetDefaultValue(type),
                                        IsSet = false
                                    };
                                    Variable_Memory[var_name.Trim()] = var;
                                    if (BeforeRun == true) { }
                                    else
                                    {
                                        List_Var.Add(var_name.Trim());
                                    }
                                    Sort_List_Variable();
                                }
                            }
                        }
                    }
                }
            }           
        }

        public static void UseVariable_RunTime(string input)
        {
            input = input.Substring(1);
            string var_name = List_Var.FirstOrDefault(p => input.StartsWith(p));
            if (var_name != null)
            {
                if (input.Length <= var_name.Length)
                {
                    Error.Show(Error.Message.Syntax);
                }
                else
                {
                    string value = input.Substring(var_name.Length);
                    value = value.TrimStart();
                    if (value.StartsWith("= "))
                    {
                        value = value.Substring(2);
                        VariableRunTime.variable_set_value(var_name, value, false, GetVariableType(var_name));
                    }
                    else if (value.StartsWith("+= "))
                    {
                        if (GetVariableType(var_name) == "bool")
                        {
                            Error.Show(Error.Message.VariableFormat);
                        }
                        else
                        {
                            value = value.Substring(3);
                            VariableRunTime.variable_set_value(var_name, value, true, GetVariableType(var_name));
                        }
                    }
                    else
                    {
                        Error.Show(Error.Message.Syntax);
                    }
                }
            }
            else
            {
                Error.Show(Error.Message.VariableNotFound);
            }
        }
        private static string GetDefaultValue(string type)
        {
            if (type == "string")
            {
                return "";
            }
            else if (type == "num")
            {
                return "0";
            }
            else
            {
                return "false";
            }
        }
        private static bool IsVariableTypeCorrect(string type, string value, string name)
        {
            switch (type.Trim().ToLower())
            {
                case "num":
                    try
                    {
                        DataTable table = new DataTable();
                        var result = table.Compute(value, string.Empty);
                        if (result != DBNull.Value && result.ToString() != "?" && result.ToString() != "\u221E" && result.ToString() != "NaN" && IsNumber(result.ToString()) == true)
                        {
                            Variable var1 = Variable_Memory[name];
                            var1.Value = result.ToString();
                            return true;
                        }
                        else
                        {
                            Error.Show(Error.Message.EnterNumberOrValidOperation);
                            return false;
                        }
                    }
                    catch (Exception)
                    {
                        return false;
                    }
                case "bool":
                    if (value.Trim() == "true" || value.Trim() == "false")
                    {
                        Variable var2 = Variable_Memory[name];
                        var2.Value = value.Trim();
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                default:
                case "string":
                    Variable var3 = Variable_Memory[name];
                    var3.Value = value;
                    return true;
            }
        }

        public static void Set_Value_For_Variable(string name, string type, string value, bool add)
        {
            if (add == true)
            {
                Variable var1 = Variable_Memory[name];
                if (IsVariableTypeCorrect(type, var1.Value, name) == true)
                {
                    if (GetVariableType(name) == "num")
                    {
                        if (var1.IsSet == true)
                        {
                            try
                            {
                                DataTable table = new DataTable();
                                var result = table.Compute(value, string.Empty);
                                if (result != DBNull.Value && result.ToString() != "?" && result.ToString() != "\u221E" && result.ToString() != "NaN" && IsNumber(result.ToString()) == true)
                                {
                                    double num = Convert.ToDouble(var1.Value) + Convert.ToDouble(result);
                                    var1.Value = num.ToString();
                                    var1.IsSet = true;
                                }
                                else
                                {
                                    Error.Show(Error.Message.EnterNumberOrValidOperation);
                                }
                            }
                            catch (Exception)
                            {
                                Error.Show(Error.Message.EnterNumber);
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.NotSetVariableIsUsed);
                        }
                    }
                    else
                    {
                        Variable var2 = Variable_Memory[name];
                        if (var2.IsSet == true)
                        {
                            var2.Value = var2.Value + value;
                            var2.IsSet = true;
                        }
                        else
                        {
                            Error.Show(Error.Message.NotSetVariableIsUsed);
                        }
                    }
                }
                else
                {
                    Error.Show(Error.Message.VariableFormat);
                }
            }
            else
            {
                if (IsVariableTypeCorrect(type, value, name) == true)
                {                   
                    Variable var = Variable_Memory[name];
                    var.IsSet = true;
                }
                else
                {
                    Error.Show(Error.Message.VariableFormat);
                }
            }
        }












    }
}


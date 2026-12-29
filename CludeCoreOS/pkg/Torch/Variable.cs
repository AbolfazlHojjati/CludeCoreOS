using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace Torch
{  
    public class Variable
    {
        public string Name;
        public Types  Type;
        public string Value;
        public bool   IsSet;
        public Scope  scope;

        public enum Types
        {
            String,
            Num,
            Bool
        };
        public enum Scope
        {
            Global,
            Local
        };

        public const string def_string_value = "";
        public const string def_num_value = "0";
        public const string def_bool_value = "false";
    }
    public class VariableEngine : RunTimeEnvironment
    {
        public static Dictionary<string, Variable> Variable_Memory;
        public static Stack<Variable> Local_Variable_Memory = new Stack<Variable>();
        public static Stack<int> Local_Variable_Scope_Stack = new Stack<int>();

        private static Dictionary<string, Func<string, string>> VariableMethods = new Dictionary<string, Func<string, string>>
        {
                    { "string.lower", function_class.string_lower },
                    { "string.upper", function_class.string_upper },
                    { "string.trim", function_class.string_trim },
                    { "string.trimstart", function_class.string_trimstart },
                    { "string.trimend", function_class.string_trimend },
                    { "string.reverse", function_class.string_reverse },
                    { "string.length", function_class.string_length },
                    { "string.startwith", function_class.string_startwith },
                    { "string.endwith", function_class.string_endwith },
                    { "string.firstindex", function_class.string_firstindex },
                    { "string.lastindex", function_class.string_lastindex },
                    { "string", function_class.string_set },
                    { "string.replace", function_class.string_replace },
                    { "string.remove", function_class.string_remove },
                    { "string.removeindex", function_class.string_removeindex },
                    { "string.include", function_class.string_include },
                    { "string.line", function_class.string_line },
                    { "string.startedchar", function_class.string_startedchar },
                    { "string.endedchar", function_class.string_endedchar },
                    { "string.getbyline", function_class.string_getbyline },
                    { "file.exist", function_class.file_exist },
                    { "file.read", function_class.file_read },
                    { "file.read.byline", function_class.file_read_byline },
                    { "file.info.size", function_class.file_info_size },
                    { "file.info.creationtime", function_class.file_info_creationtime },
                    { "file.info.foldername", function_class.file_info_foldername },
                    { "file.info.extension", function_class.file_info_extension },
                    { "file.info.name", function_class.file_info_name },
                    { "folder.exist", function_class.folder_exist },
                    { "folder.info.creationtime", function_class.folder_info_creationtime },
                    { "folder.info.name", function_class.folder_info_name },
                    { "folder.info.parentname", function_class.folder_info_parentname },
                    { "folder.info.drivename", function_class.folder_info_drivename },
                    { "input.keypressed", function_class.input_keypressed },
                    { "input", function_class.input },
                    { "math", function_class.math_set },
                    { "math.sqrt", function_class.math_sqrt },
                    { "math.pow", function_class.math_pow },
                    { "math.abs", function_class.math_abs },
                    { "math.avg", function_class.math_avg },
                    { "math.sum", function_class.math_sum },
                    { "math.round", function_class.math_round },
                    { "math.sin", function_class.math_sin },
                    { "math.cos", function_class.math_cos },
                    { "math.tan", function_class.math_tan },
                    { "math.cot", function_class.math_cot },
                    { "math.getbiggest", function_class.math_getbiggest },
                    { "math.getsmallest", function_class.math_getsmallest },
                    { "math.toint", function_class.math_toint },
                    { "math.pi", function_class.math_pi },
                    { "isdecimal", function_class.isdecimal },
                    { "biggerthanzero", function_class.biggerthanzero },
                    { "lessthanzero", function_class.lessthanzero },
                    { "compare", function_class.compare },
                    { "screen.get.cursor.visible", function_class.screen_get_cursor_visible },
                    { "screen.get.cursor.size", function_class.screen_get_cursor_size },
                    { "screen.get.cursor.posx", function_class.screen_get_cursor_posx },
                    { "screen.get.cursor.posy", function_class.screen_get_cursor_posy },
                    { "screen.get.window.tag", function_class.screen_get_window_tag},
                    { "screen.get.window.sizex", function_class.screen_get_window_sizex},
                    { "screen.get.window.sizey", function_class.screen_get_window_sizey},
                    { "screen.get.window.max.sizex", function_class.screen_get_window_max_sizex},
                    { "screen.get.window.max.sizey", function_class.screen_get_window_max_sizey},
                    { "typeof", function_class.typeof_method },
                    { "isnum", function_class.isnum_variable },
                    { "isbool", function_class.isbool_variable },
                    { "and", function_class.and },
                    { "or", function_class.or },
                    { "not", function_class.not },
                    { "xor", function_class.xor },
                    { "nand", function_class.nand },
                    { "nor", function_class.nor },
                    { "xnor", function_class.xnor },
                    { "equal", function_class.equal },
                    { "equal.ignorecase", function_class.equal_ignorecase },
                    { "equal.type", function_class.equal_type },
                    { "datetime.time", function_class.time_full },
                    { "datetime.time.second", function_class.time_second },
                    { "datetime.time.minute", function_class.time_minute },
                    { "datetime.time.hour", function_class.time_hour },
                    { "datetime.date", function_class.date_full },
                    { "datetime.date.dayname", function_class.date_dayname },
                    { "datetime.date.day", function_class.date_day },
                    { "datetime.date.month", function_class.date_month },
                    { "datetime.date.year", function_class.date_year },
                    { "random.stringbuilder", function_class.random_stringbuilder },
                    { "random.take", function_class.random_take },
                    { "random.number", function_class.random_number }
        };
  
        public static void MakeVariable(string name, Variable.Types type)
        {
            string[] names = name.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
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
                        if (Core.Optional_ReservedVariable().Contains(var_name.Trim().ToLower()) || var_name.Trim().ToLower() == "pwd")
                        {
                            Error.Show(Error.Message.VariableReservedBySystem);
                        }
                        else
                        {
                            if (!RunTimeEnvironment.InMethodStatus)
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
                                            IsSet = false,
                                            scope = Variable.Scope.Global
                                        };
                                        Variable_Memory[var_name.Trim()] = var;
                                    }
                                }
                            }
                            else
                            {
                                int scopeStart = Local_Variable_Scope_Stack.Count > 0 ? Local_Variable_Scope_Stack.Peek() : 0;
                                int scopeCount = Local_Variable_Memory.Count - scopeStart;
                                if (Local_Variable_Memory.Take(scopeCount).Any(v => v.Name == var_name.Trim()))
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
                                            IsSet = false,
                                            scope = Variable.Scope.Local
                                        };
                                        Local_Variable_Memory.Push(var);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public static void UseVariable(string input)
        {
            input = input.Substring(1);
            string var_name = null;
            if (RunTimeEnvironment.InMethodStatus)
            {
                var_name = VariableEngine.Local_Variable_Memory.OrderByDescending(p => p.Name.Length).FirstOrDefault(p => input.StartsWith(p.Name))?.Name;
            }
            else
            {
                var_name = VariableEngine.Variable_Memory.Keys.OrderByDescending(p => p.Length).FirstOrDefault(p => input.StartsWith(p));
            }
            if (var_name != null)
            {
                if (input.Length <= var_name.Length)
                {                
                    Error.Show(Error.Message.Syntax);
                }
                else
                {
                    string value = input.Substring(var_name.Length);
                    value = value.TrimStart().TrimEnd('\r', '\n');
                    if (value.StartsWith("= "))
                    {
                        value = value.Substring(2);
                        GetVariableValueByMethods(var_name, value, false, GetVariableType(var_name));
                    }
                    else if (value.StartsWith("+= "))
                    {
                        if (GetVariableType(var_name) == Variable.Types.Bool)
                        {
                            Error.Show(Error.Message.VariableFormat);
                        }
                        else
                        {
                            value = value.Substring(3);
                            GetVariableValueByMethods(var_name, value, true, GetVariableType(var_name));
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
        private static void GetVariableValueByMethods(string name, string value, bool add, Variable.Types type)
        {
            var match = Regex.Match(value.Trim(), @"^([a-zA-Z_]+(?:\.[a-zA-Z_]+)*)\((.*)\)$");
            if (match.Success)
            {
                string function = match.Groups[1].Value;
                string arg = match.Groups[2].Value;
                Func<string, string> handler;
                if (VariableMethods.TryGetValue(function, out handler))
                {
                    value = handler(arg);
                    if (value.Trim() == "?" && Core.OffSystem == true) { }
                    else
                    {
                        VariableEngine.Set_Value_For_Variable(name, type, value, add);
                    }
                }
                else
                {
                    value = Replace_Variable_With_Value(value);
                    if (Is_Value_Empty(value))
                    {
                        Error.Show(Error.Message.ValueIsEmpty);
                    }
                    else
                    {
                        VariableEngine.Set_Value_For_Variable(name, type, value, add);
                    }
                }
            }
            else
            {
                value = Replace_Variable_With_Value(value);
                if (Is_Value_Empty(value))
                {
                    Error.Show(Error.Message.ValueIsEmpty);
                }
                else
                {
                    VariableEngine.Set_Value_For_Variable(name, type, value, add);
                }
            }
        }
        private static string GetDefaultValue(Variable.Types type)
        {
            if (type == Variable.Types.String)
            {
                return Variable.def_string_value;
            }
            else if (type == Variable.Types.Num)
            {
                return Variable.def_num_value;
            }
            else
            {
                return Variable.def_bool_value;
            }
        }
        private static bool IsVariableTypeCorrect(Variable.Types type, string value, string name)
        {
            switch (type)
            {
                case Variable.Types.Num:
                    try
                    {
                        DataTable table = new DataTable();
                        var result = table.Compute(value, string.Empty);
                        if (IsNumberVariable(result.ToString()) == true && result != DBNull.Value && result.ToString() != "?" && result.ToString() != "\u221E" && result.ToString() != "NaN")
                        {
                            if (!RunTimeEnvironment.InMethodStatus)
                            {
                                Variable var = Variable_Memory[name];
                                var.Value = result.ToString();
                                return true;
                            }
                            else
                            {
                                Variable var = Local_Variable_Memory.FirstOrDefault(v => v.Name == name);
                                var.Value = result.ToString();
                                return true;
                            }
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
                case Variable.Types.Bool:
                    if (value.Trim() == "true" || value.Trim() == "false")
                    {
                        if (!RunTimeEnvironment.InMethodStatus)
                        {
                            Variable var = Variable_Memory[name];
                            var.Value = value.Trim();
                            return true;
                        }
                        else
                        {
                            Variable var = Local_Variable_Memory.FirstOrDefault(v => v.Name == name);
                            var.Value = value.Trim();
                            return true;
                        }
                    }
                    else
                    {
                        return false;
                    }
                default:
                case Variable.Types.String:
                    if (!RunTimeEnvironment.InMethodStatus)
                    {
                        Variable var = Variable_Memory[name];
                        var.Value = value;
                        return true;
                    }
                    else
                    {
                        Variable var = Local_Variable_Memory.FirstOrDefault(v => v.Name == name);
                        var.Value = value;
                        return true;
                    }
            }
        }

        private static void Set_Value_For_Variable(string name, Variable.Types type, string value, bool add)
        {
            if (add == true)
            {
                Variable var1 = null;
                if (!RunTimeEnvironment.InMethodStatus)
                {
                    var1 = Variable_Memory[name];
                }
                else
                {
                    var1 = Local_Variable_Memory.FirstOrDefault(v => v.Name == name);
                }
                
                if (IsVariableTypeCorrect(type, var1.Value, name) == true)
                {
                    if (GetVariableType(name) == Variable.Types.Num)
                    {
                        if (var1.IsSet == true)
                        {
                            try
                            {
                                DataTable table = new DataTable();
                                var result = table.Compute(value, string.Empty);
                                if (IsNumberVariable(result.ToString()) == true && result != DBNull.Value && result.ToString() != "?" && result.ToString() != "\u221E" && result.ToString() != "NaN")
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
                        Variable var2 = null;
                        if (!RunTimeEnvironment.InMethodStatus)
                        {
                            var2 = Variable_Memory[name];
                        }
                        else
                        {
                            var2 = Local_Variable_Memory.FirstOrDefault(v => v.Name == name);
                        }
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
                    Variable var = null;
                    if (!RunTimeEnvironment.InMethodStatus)
                    {
                        var = Variable_Memory[name];
                    }
                    else
                    {
                        var = Local_Variable_Memory.FirstOrDefault(v => v.Name == name);
                    }
                    var.IsSet = true;
                }
                else
                {
                    Error.Show(Error.Message.VariableFormat);
                }
            }
        }
        private static bool IsNumberVariable(string value)
        {
            return double.TryParse(value, out _);
        }

        public static Variable GetVariable(string name)
        {
            Variable var = null;
            if (RunTimeEnvironment.InMethodStatus)
            {
                var = Local_Variable_Memory.FirstOrDefault(v => v.Name == name);
                if (var == null)
                {
                    var = Variable_Memory[name];
                }
            }
            else
            {
                var = Variable_Memory[name];
            }
            return var;
            //if (RunTimeEnvironment.InMethodStatus)
            //{
            //    Variable local = Local_Variable_Memory.FirstOrDefault(v => v.Name == name);

            //    if (local != null)
            //        return local;
            //}

            //Variable global;
            //if (Variable_Memory.TryGetValue(name, out global))
            //    return global;

            //return null;
        }

    }
}


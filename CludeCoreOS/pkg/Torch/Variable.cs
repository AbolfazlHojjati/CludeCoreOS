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
        public static Dictionary<string, Variable> Global_Variable_Memory;
        public static Stack<Variable> Local_Variable_Memory = new Stack<Variable>();
        public static Stack<int> Local_Variable_Scope_Stack = new Stack<int>();

        private static Dictionary<string, Func<string, string>> VariableMethods = new Dictionary<string, Func<string, string>>
        {
                    { "string.lower", StandardLibrary.string_lower },
                    { "string.upper", StandardLibrary.string_upper },
                    { "string.trim", StandardLibrary.string_trim },
                    { "string.trimstart", StandardLibrary.string_trimstart },
                    { "string.trimend", StandardLibrary.string_trimend },
                    { "string.reverse", StandardLibrary.string_reverse },
                    { "string.length", StandardLibrary.string_length },
                    { "string.startwith", StandardLibrary.string_startwith },
                    { "string.endwith", StandardLibrary.string_endwith },
                    { "string.firstindex", StandardLibrary.string_firstindex },
                    { "string.lastindex", StandardLibrary.string_lastindex },
                    { "string", StandardLibrary.string_set },
                    { "string.replace", StandardLibrary.string_replace },
                    { "string.remove", StandardLibrary.string_remove },
                    { "string.removeindex", StandardLibrary.string_removeindex },
                    { "string.include", StandardLibrary.string_include },
                    { "string.line", StandardLibrary.string_line },
                    { "string.startedchar", StandardLibrary.string_startedchar },
                    { "string.endedchar", StandardLibrary.string_endedchar },
                    { "string.getbyline", StandardLibrary.string_getbyline },
                    { "file.exist", StandardLibrary.file_exist },
                    { "file.read", StandardLibrary.file_read },
                    { "file.read.byline", StandardLibrary.file_read_byline },
                    { "file.info.size", StandardLibrary.file_info_size },
                    { "file.info.creationtime", StandardLibrary.file_info_creationtime },
                    { "file.info.foldername", StandardLibrary.file_info_foldername },
                    { "file.info.extension", StandardLibrary.file_info_extension },
                    { "file.info.name", StandardLibrary.file_info_name },
                    { "folder.exist", StandardLibrary.folder_exist },
                    { "folder.info.creationtime", StandardLibrary.folder_info_creationtime },
                    { "folder.info.name", StandardLibrary.folder_info_name },
                    { "folder.info.parentname", StandardLibrary.folder_info_parentname },
                    { "folder.info.drivename", StandardLibrary.folder_info_drivename },
                    { "input.keypressed", StandardLibrary.input_keypressed },
                    { "input", StandardLibrary.input },
                    { "math", StandardLibrary.math_set },
                    { "math.sqrt", StandardLibrary.math_sqrt },
                    { "math.pow", StandardLibrary.math_pow },
                    { "math.abs", StandardLibrary.math_abs },
                    { "math.avg", StandardLibrary.math_avg },
                    { "math.sum", StandardLibrary.math_sum },
                    { "math.round", StandardLibrary.math_round },
                    { "math.sin", StandardLibrary.math_sin },
                    { "math.cos", StandardLibrary.math_cos },
                    { "math.tan", StandardLibrary.math_tan },
                    { "math.cot", StandardLibrary.math_cot },
                    { "math.getbiggest", StandardLibrary.math_getbiggest },
                    { "math.getsmallest", StandardLibrary.math_getsmallest },
                    { "math.toint", StandardLibrary.math_toint },
                    { "math.pi", StandardLibrary.math_pi },
                    { "isdecimal", StandardLibrary.isdecimal },
                    { "biggerthanzero", StandardLibrary.biggerthanzero },
                    { "lessthanzero", StandardLibrary.lessthanzero },
                    { "compare", StandardLibrary.compare },
                    { "screen.get.cursor.visible", StandardLibrary.screen_get_cursor_visible },
                    { "screen.get.cursor.size", StandardLibrary.screen_get_cursor_size },
                    { "screen.get.cursor.posx", StandardLibrary.screen_get_cursor_posx },
                    { "screen.get.cursor.posy", StandardLibrary.screen_get_cursor_posy },
                    { "screen.get.window.tag", StandardLibrary.screen_get_window_tag},
                    { "screen.get.window.sizex", StandardLibrary.screen_get_window_sizex},
                    { "screen.get.window.sizey", StandardLibrary.screen_get_window_sizey},
                    { "screen.get.window.max.sizex", StandardLibrary.screen_get_window_max_sizex},
                    { "screen.get.window.max.sizey", StandardLibrary.screen_get_window_max_sizey},
                    { "typeof", StandardLibrary.typeof_method },
                    { "nameof", StandardLibrary.nameof_method },
                    { "isnum", StandardLibrary.isnum_variable },
                    { "isbool", StandardLibrary.isbool_variable },
                    { "and", StandardLibrary.and },
                    { "or", StandardLibrary.or },
                    { "not", StandardLibrary.not },
                    { "xor", StandardLibrary.xor },
                    { "nand", StandardLibrary.nand },
                    { "nor", StandardLibrary.nor },
                    { "xnor", StandardLibrary.xnor },
                    { "equal", StandardLibrary.equal },
                    { "equal.ignorecase", StandardLibrary.equal_ignorecase },
                    { "equal.type", StandardLibrary.equal_type },
                    { "datetime.time", StandardLibrary.time_full },
                    { "datetime.time.second", StandardLibrary.time_second },
                    { "datetime.time.minute", StandardLibrary.time_minute },
                    { "datetime.time.hour", StandardLibrary.time_hour },
                    { "datetime.date", StandardLibrary.date_full },
                    { "datetime.date.dayname", StandardLibrary.date_dayname },
                    { "datetime.date.day", StandardLibrary.date_day },
                    { "datetime.date.month", StandardLibrary.date_month },
                    { "datetime.date.year", StandardLibrary.date_year },
                    { "random.stringbuilder", StandardLibrary.random_stringbuilder },
                    { "random.take", StandardLibrary.random_take },
                    { "random.number", StandardLibrary.random_number }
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
                                if (Global_Variable_Memory.ContainsKey(var_name.Trim()))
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
                                        Global_Variable_Memory[var_name.Trim()] = var;
                                    }
                                }
                            }
                            else
                            {
                                if (CurrentLocals().Any(v => v.Name == var_name.Trim()))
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
                var_name = VariableEngine.CurrentLocals().Select(p => p.Name).Concat(VariableEngine.Global_Variable_Memory.Keys).OrderByDescending(p => p.Length).FirstOrDefault(p => input.StartsWith(p));
            }
            else
            {
                var_name = VariableEngine.Global_Variable_Memory.Keys.OrderByDescending(p => p.Length).FirstOrDefault(p => input.StartsWith(p));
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
            var match = Regex.Match(value.Trim(), @"^([a-zA-Z_][a-zA-Z0-9_]*(?:\.[a-zA-Z_][a-zA-Z0-9_]*)*)\((.*)\)$", RegexOptions.Singleline);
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
        public static Variable.Types GetVariableType(string name)
        {
            Variable var = VariableEngine.GetVariable(name);
            return var.Type;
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
                            Variable var1 = GetVariable(name);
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
                case Variable.Types.Bool:
                    if (value.Trim() == "true" || value.Trim() == "false")
                    {
                        Variable var2 = GetVariable(name);
                        var2.Value = value.Trim();
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                default:
                case Variable.Types.String:
                    Variable var3 = GetVariable(name);
                    var3.Value = value;
                    return true;
            }
        }

        private static void Set_Value_For_Variable(string name, Variable.Types type, string value, bool add)
        {
            if (add == true)
            {
                Variable var1 = GetVariable(name);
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
                        Variable var2 = GetVariable(name);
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
                    Variable var3 = GetVariable(name);
                    var3.IsSet = true;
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
            if (RunTimeEnvironment.InMethodStatus)
            {
                Variable var = CurrentLocals().FirstOrDefault(v => v.Name == name);

                if (var != null)
                    return var;
            }
            Global_Variable_Memory.TryGetValue(name, out Variable global);
            return global;
        }
        public static IEnumerable<Variable> CurrentLocals()
        {
            int scopeStart = Local_Variable_Scope_Stack.Count > 0 ? Local_Variable_Scope_Stack.Peek() : 0;
            return Local_Variable_Memory.Take(Local_Variable_Memory.Count - scopeStart);
        }
    }
}


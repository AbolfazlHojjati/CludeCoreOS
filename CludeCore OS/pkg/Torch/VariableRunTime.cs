using System;
using System.Data;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Torch
{
    public class VariableRunTime : RunTimeEnvironment
    {
        public static void variable_set_value(string name, string value, bool add, string type)
        {
            var match = Regex.Match(value.Trim(), @"^([a-zA-Z]+(?:\.[a-zA-Z]+)*)\((.*)\)$");
            if (match.Success)
            {
                string function = match.Groups[1].Value;
                string arg = match.Groups[2].Value;
                var handlers = new Dictionary<string, Func<string, string>> 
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
                    { "math.sqrt", function_class.math_sqrt },
                    { "math.pow", function_class.math_pow },
                    { "math.abs", function_class.math_abs },
                    { "math.avg", function_class.math_avg },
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
                Func<string, string> handler;
                if (handlers.TryGetValue(function, out handler))
                {
                    value = handler(arg);
                    value = Replace_Variable_With_Value(value);
                    Set_Value_For_Variable(name, type, value, add);
                }
                else
                {
                    value = Replace_Variable_With_Value(value);
                    if (Is_Value_Empty(value))
                    {
                        Console.WriteLine("error2");
                    }
                    else
                    {
                        Set_Value_For_Variable(name, type, value, add);
                    }
                }
            }
            else
            {
                value = Replace_Variable_With_Value(value);
                if (Is_Value_Empty(value))
                {
                    Console.WriteLine("error3");
                }
                else
                {
                    Set_Value_For_Variable(name, type, value, add);
                }
            }                       
        }
       
        public static void Set_Value_For_Variable(string name, string type, string value, bool add)
        {
            if (add == true)
            {
                Variable var1 = VariableEngine.Variable_Memory[name];
                if (VariableEngine.IsVariableTypeCorrect(type, var1.Value, name) == true)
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
                                    Console.WriteLine("error enter number or use valid operation");
                                }
                            }
                            catch(Exception)
                            {
                                Console.WriteLine("error enter number");
                            }
                        }
                        else
                        {
                            Console.WriteLine("error!!@@");
                        }
                    }
                    else
                    {
                        Variable var2 = VariableEngine.Variable_Memory[name];
                        if (var2.IsSet == true)
                        {
                            var2.Value = var2.Value + value;
                            var2.IsSet = true;
                        }
                        else
                        {
                            Console.WriteLine("error!!@@");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("errror format3");
                }
            }
            else
            {
                if (VariableEngine.IsVariableTypeCorrect(type, value, name) == true)
                {
                    Variable var = VariableEngine.Variable_Memory[name];
                    var.IsSet = true;
                }
                else
                {
                    Console.WriteLine("errror format4");
                }
            }
        }

       



    }
}

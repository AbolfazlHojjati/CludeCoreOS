using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.IO;

namespace Torch
{ 
    public class RunTimeEnvironment : Core
    {
        public static void Run(int max_length, List<string> code, bool isMethod)
        {
            for (int i = 0; i < max_length; i++)
            {
                try
                {
                    function_class.color_bg_set();
                    function_class.color_fg_set();
                    string input = code[i].TrimStart();
                    switch (input.Trim())
                    {
                        case "":
                            break;
                        case "end":
                            i = max_length;
                            break;
                        case ".debug;":
                            Core.Debug();
                            break;
                                                      
                        case "string":
                        case "num":
                        case "bool":
                        case "fn":
                            Console.WriteLine("syntax error 21");
                            break;

                        case "echo()":
                            function_class.echo();
                            break;
                        case "screen.clear()":
                            function_class.screen_clear();
                            break;
                        case "color.clear()":
                            function_class.color_clear();
                            break;
                        case "input.anykey()":
                            function_class.input_anykey();
                            break;

                        default:
                            if (input.StartsWith("#")) { }
                            else if (input.StartsWith("$"))
                            {
                                UseVariable(input);
                            }
                            else if (input.StartsWith("@"))
                            {
                                UseMethod(input);
                            }
                            else if (input.StartsWith("fn "))
                            {
                                #region CreateMethod
                                input = input.Trim().Substring(3);
                                var match = Regex.Match(input.Trim(), @"^([a-zA-Z]+(?:\.[a-zA-Z]+)*)\((.*)\)$");
                                if (match.Success && Is_Value_Empty(match.Groups[2].Value))
                                {
                                    string name = match.Groups[1].Value;
                                    name = name.Trim();
                                    if (List_Method.Contains(name) == false)
                                    {                                       
                                        if (Scan_Name_For_Special_Char(name) == false || name.Contains(" ") == false)
                                        {
                                            List_Method.Add(name);
                                            int method_end = 0;
                                            int method_start = i;
                                            sbyte check = 0;
                                            for (int j = i; j < max_length; j++)
                                            {
                                                if (code[j].TrimStart() == "end.fn")
                                                {
                                                    method_end = j;
                                                    check++;
                                                    break;
                                                }
                                            }
                                            if (check == 1)
                                            {
                                                File.WriteAllText(address_method + name, "");
                                                for (int t = method_start + 1; t < method_end; t++)
                                                {
                                                    if (code[t].TrimStart().StartsWith("fn"))
                                                    {
                                                        Console.WriteLine("error method contain other method");
                                                    }
                                                    else
                                                    {
                                                        File.AppendAllText(address_method + name, code[t].TrimStart() + Environment.NewLine);
                                                        code[t] = "";
                                                    }
                                                }
                                                code[method_start] = "";
                                                code[method_end] = "";
                                                i = method_end;
                                            }
                                            else
                                            {
                                                Console.WriteLine("error 2 method find");
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("error naming");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("error method already exist");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("error syntax 8");
                                }
                                #endregion
                            }
                            else if (input.StartsWith("string "))
                            {
                                VariableEngine.MakeVariable(input.Substring(7), "string");
                            }
                            else if (input.StartsWith("num "))
                            {
                                VariableEngine.MakeVariable(input.Substring(4), "num");
                            }
                            else if (input.StartsWith("bool "))
                            {
                                VariableEngine.MakeVariable(input.Substring(5), "bool");
                            }
                            else
                            {
                                var match = Regex.Match(input.Trim(), @"^([a-zA-Z]+(?:\.[a-zA-Z]+)*)\((.*)\)$");
                                if (match.Success)
                                {
                                    string function = match.Groups[1].Value;
                                    string argument = match.Groups[2].Value;
                                    var methods = new Dictionary<string, Action<string>>
                                    {
                                        { "echo", arg => function_class.echo(arg) },
                                        { "echow", arg => function_class.echow(arg) },
                                        { "file.make", arg => function_class.file_make(arg) },
                                        { "file.remove", arg => function_class.file_remove(arg) },
                                        { "file.copy", arg => function_class.file_copy(arg) },
                                        { "file.move", arg => function_class.file_move(arg) },
                                        { "folder.make", arg => function_class.folder_make(arg) },
                                        { "folder.remove", arg => function_class.folder_remove(arg) },
                                        { "folder.move", arg => function_class.folder_move(arg) },
                                        { "open.app", arg => function_class.open_app(arg) },
                                        { "open.link", arg => function_class.open_link(arg) },
                                        { "color.fg", arg => function_class.color_fg(arg) },
                                        { "color.bg", arg => function_class.color_bg(arg) },
                                        { "command", arg => function_class.command(arg) },
                                        { "beep", arg => function_class.beep(arg) },
                                        { "screen.cursor.visible", arg => function_class.screen_cursor_visible(arg) },
                                        { "screen.cursor.size", arg => function_class.screen_cursor_size(arg) },
                                        { "screen.cursor.pos", arg => function_class.screen_cursor_pos(arg) },
                                        { "screen.window.tag", arg => function_class.screen_window_tag(arg) },
                                        { "screen.window.size", arg => function_class.screen_window_size(arg) },
                                        { "tostring", arg => function_class.tostring(arg) },
                                        { "tonum", arg => function_class.tonum(arg) },
                                        { "tobool", arg => function_class.tobool(arg) },
                                        { "free", arg => function_class.free(arg) },
                                        { "sleep", arg => function_class.sleep(arg) }
                                    };
                                    Action<string> handler;
                                    if (methods.TryGetValue(function, out handler))
                                    {
                                        handler(argument);
                                    }
                                    else
                                    {
                                        Console.WriteLine("syntax error");
                                        i = max_length;
                                        break;
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("syntax error");
                                    i = max_length;
                                    break;
                                }
                            }                          
                            break;
                    }

                    //loop here/////////////////////////////////////////

                }
                catch (Exception ex)
                {
                    Console.WriteLine("error, not sopport" + ex.Message);
                    i = max_length;
                    break;
                }
            }
            if (isMethod == false)
            {
                Core.Exit_Protecol();
            }
        }



        private static void UseMethod(string input)
        {
            input = input.Substring(1);
            var match = Regex.Match(input.Trim(), @"^([a-zA-Z]+(?:\.[a-zA-Z]+)*)\((.*)\)$");
            if (match.Success && Is_Value_Empty(match.Groups[2].Value))
            {
                string method = match.Groups[1].Value;
                if (List_Method.Contains(method.Trim()))
                {
                    List<string> method_code = new List<string>();
                    method_code.AddRange(File.ReadAllLines(address_method + method.Trim()));
                    Run(method_code.Count, method_code, true);
                }
                else
                {
                    Console.WriteLine("error, method not found");
                }
            }
            else
            {
                Console.WriteLine("error syntax 23");
            }
        }
        private static void UseVariable(string input)
        {
            input = input.Substring(1);
            string var_name = List_Var.FirstOrDefault(p => input.StartsWith(p));
            if (var_name != null)
            {
                string value = input.Substring(var_name.Length + 1);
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
                        Console.WriteLine("error format");
                    }
                    else
                    {
                        value = value.Substring(3);
                        VariableRunTime.variable_set_value(var_name, value, true, GetVariableType(var_name));
                    }
                }
                else
                {
                    Console.WriteLine("error, syntax3");
                }
            }
            else
            {
                Console.WriteLine("error, var not found");
            }
        }




    }
}

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Torch
{ 
    public class RunTimeEnvironment : Core
    {
        public static string program_name_;
        private static bool shell_isused = false;
        public static int line_cache;



        private static Dictionary<string, Action<string>> Methods = new Dictionary<string, Action<string>>
        { 
            { "echo", arg => function_class.echo(arg) },
            { "echow", arg => function_class.echow(arg) },
            { "file.make", arg => function_class.file_make(arg) },
            { "file.remove", arg => function_class.file_remove(arg) },
            { "file.copy", arg => function_class.file_copy(arg) },
            { "file.move", arg => function_class.file_move(arg) },
            { "file.addtext", arg => function_class.file_addtext(arg) },
            { "file.writetext", arg => function_class.file_writetext(arg) },
            { "file.cleartext", arg => function_class.file_cleartext(arg) },
            { "folder.make", arg => function_class.folder_make(arg) },
            { "folder.remove", arg => function_class.folder_remove(arg) },
            { "folder.move", arg => function_class.folder_move(arg) },
            { "open.app", arg => function_class.open_app(arg) },
            { "open.link", arg => function_class.open_link(arg) },
            { "color.fg", arg => function_class.color_fg(arg) },
            { "color.bg", arg => function_class.color_bg(arg) },
            { "color.clear", arg => function_class.color_clear(arg) },
            { "beep", arg => function_class.beep(arg) },
            { "input.anykey", arg => function_class.input_anykey(arg) },
            { "screen.cursor.visible", arg => function_class.screen_cursor_visible(arg) },
            { "screen.cursor.size", arg => function_class.screen_cursor_size(arg) },
            { "screen.cursor.pos", arg => function_class.screen_cursor_pos(arg) },
            { "screen.window.tag", arg => function_class.screen_window_tag(arg) },
            { "screen.window.size", arg => function_class.screen_window_size(arg) },
            { "screen.clear", arg => function_class.screen_clear(arg) },
            { "tostring", arg => function_class.tostring(arg) },
            { "tonum", arg => function_class.tonum(arg) },
            { "tobool", arg => function_class.tobool(arg) },
            { "free", arg => function_class.free(arg) },
            { "sleep", arg => function_class.sleep(arg) }
        };

        public static void Run(int max_length, List<string> code, bool inMethod, string program_name)
        {
            for (int i = 0; i < max_length; i++)
            {
                try
                {
                    if (!OffSystem)
                    {
                        function_class.color_bg_set();
                        function_class.color_fg_set();

                        //loop here/////////////////////////////////////////
                        program_name_ = program_name;
                        if (program_name_ == "shell")
                        {
                            Core.Line = program_name;
                        }
                        else
                        {
                            if (inMethod)
                            {
                                Core.Line = i.ToString() + "][" + program_name;
                            }
                            else
                            {
                                Core.Line = (i + 1).ToString() + "][" + program_name;
                            }
                        }
                        //loop here/////////////////////////////////////////

                        string input = code[i].TrimStart();
                        switch (input.Trim())
                        {
                            case "":
                                break;
                            case "end":
                                i = max_length;
                                break;
                            case ".debug;":
                                Debug.debug(max_length);
                                break;

                            case "string":
                            case "num":
                            case "bool":
                                break;

                            case "fn":
                                if (program_name == "shell")
                                {
                                    CludeCoreOS.Error.Command_Not_Found(input);
                                }
                                else
                                {
                                    Error.Show(Error.Message.Syntax);
                                }
                                break;

                            default:
                                if (input.StartsWith("#")) { }
                                else if (input.StartsWith("$"))
                                {
                                    VariableEngine.UseVariable_RunTime(input);
                                }
                                else if (input.StartsWith("@"))
                                {
                                    MethodEngine.UseMethod_RunTime(input);
                                }
                                else if (input.StartsWith(">"))
                                {
                                    RunTimeEnvironment.Shell_RunTime(input, program_name);
                                }
                                else if (input.StartsWith("fn "))
                                {
                                    MethodEngine.ForPassMethod(code, i, max_length);
                                    i = line_cache;
                                }
                                else if (input.StartsWith("loop("))
                                {
                                    Loop.MakeLoop(input.Substring(5), i, code, max_length, program_name);
                                    i = line_cache;
                                }
                                else if (input.StartsWith("string "))
                                {
                                    VariableEngine.MakeVariable(input.Substring(7), "string", false);
                                }
                                else if (input.StartsWith("num "))
                                {
                                    VariableEngine.MakeVariable(input.Substring(4), "num", false);
                                }
                                else if (input.StartsWith("bool "))
                                {
                                    VariableEngine.MakeVariable(input.Substring(5), "bool", false);
                                }
                                else
                                {
                                    var match = Regex.Match(input.Trim(), @"^([a-zA-Z]+(?:\.[a-zA-Z]+)*)\((.*)\)$");
                                    if (match.Success)
                                    {
                                        string function = match.Groups[1].Value;
                                        string argument = match.Groups[2].Value;
                                        Action<string> handler;
                                        if (RunTimeEnvironment.Methods.TryGetValue(function, out handler))
                                        {
                                            handler(argument);
                                        }
                                        else
                                        {
                                            if (program_name == "shell")
                                            {
                                                CludeCoreOS.Error.Command_Not_Found(input);
                                            }
                                            else
                                            {
                                                Error.Show(Error.Message.Syntax);
                                            }
                                            i = max_length;
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (program_name == "shell")
                                        {
                                            CludeCoreOS.Error.Command_Not_Found(input);
                                        }
                                        else
                                        {
                                            Error.Show(Error.Message.Syntax);
                                        }
                                        i = max_length;
                                        break;
                                    }
                                }
                                break;
                        }
                        //loop here/////////////////////////////////////////

                        //loop here/////////////////////////////////////////
                    }
                    else
                    {
                        i = max_length;
                        Core.Exit_Protecol();
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Error.NotSupportedError(ex.Message);
                    i = max_length;
                    Core.Exit_Protecol();
                    break;
                }
            }
            if (inMethod == true)
            {
                MethodRunTime_Stack.Pop();
            }
            if (inMethod == false)
            {
                if (program_name == "shell") { }
                else
                {
                    Core.Exit_Protecol();
                }
            }
        }

        public static void BeforRun(int max_length, List<string> code, bool inMethod, string program_name, string program_address)
        {
            List<string> cache_varname = new List<string>();
            for (int i = 0; i < max_length; i++)
            {
                try
                {
                    if (!OffSystem)
                    {
                        program_name_ = program_name;
                        if (program_name_ == "shell")
                        {
                            Core.Line = program_name;
                        }
                        else
                        {
                            if (inMethod)
                            {
                                Core.Line = i.ToString() + "][" + program_name;
                            }
                            else
                            {
                                Core.Line = (i + 1).ToString() + "][" + program_name;
                            }
                        }
                        string input = code[i].TrimStart();
                        switch (input.Trim())
                        {
                            case "string":
                            case "num":
                            case "bool":
                            case "fn":
                                if (program_name == "shell")
                                {
                                    CludeCoreOS.Error.Command_Not_Found(input);
                                }
                                else
                                {
                                    Error.Show(Error.Message.Syntax);
                                }
                                break;
                            case "":
                                break;
                            case ".debug;":
                                if (program_address == breakrc_Address)
                                {
                                    Error.Show(Error.Message.DebugNotAvailable);
                                }
                                break;
                            default:
                                if (input.StartsWith("string "))
                                {
                                    VariableEngine.MakeVariable(input.Substring(7), "string", true);
                                    input = input.Trim().Remove(0, 6);
                                    string[] vars = input.Split(' ');
                                    foreach (var item in vars)
                                    {
                                        cache_varname.Add(item.Trim());
                                    }
                                }
                                else if (input.StartsWith("num "))
                                {
                                    VariableEngine.MakeVariable(input.Substring(4), "num", true);
                                    input = input.Trim().Remove(0, 3);
                                    string[] vars = input.Split(' ');
                                    foreach (var item in vars)
                                    {
                                        cache_varname.Add(item.Trim());
                                    }
                                }
                                else if (input.StartsWith("bool "))
                                {
                                    VariableEngine.MakeVariable(input.Substring(5), "bool", true);
                                    input = input.Trim().Remove(0, 4);
                                    string[] vars = input.Split(' ');
                                    foreach (var item in vars)
                                    {
                                        cache_varname.Add(item.Trim());
                                    }
                                }
                                else if (input.StartsWith("fn "))
                                {
                                    MethodEngine.MakeMethod(input, code, i, max_length);
                                    i = line_cache;
                                }
                                break;
                        }
                    }
                    else
                    {
                        i = max_length;
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Error.NotSupportedError(ex.Message);
                    i = max_length;
                    break;
                }
            }
            if (OffSystem == false)
            {
                Core.Line = "0";
                foreach (string key in cache_varname)
                {
                    VariableEngine.Variable_Memory.Remove(key);
                }
                cache_varname.Clear();
                Run(max_length, code, inMethod, program_name);                
            }
        }


        public static void Shell_RunTime(string input, string program_name)
        {
            if (shell_isused == false)
            {
                shell_isused = true;
                function_class.shell(input.Remove(0, 1));
                shell_isused = false;
            }
            else
            {
                if (program_name == "shell")
                {
                    CludeCoreOS.Error.Command_Not_Found(input);
                }
                else
                {
                    Error.Show(Error.Message.Syntax);
                }
            }
        }


        public static void Loop_RunTime(int max_length, List<string> code, string program_name)
        {
            for (int i = 0; i < max_length; i++)
            {
                if (!OffSystem)
                {
                    function_class.color_bg_set();
                    function_class.color_fg_set();

                    program_name_ = program_name;
                    if (program_name_ == "shell")
                    {
                        Core.Line = program_name;
                    }
                    else
                    {
                        Core.Line = i.ToString() + "][" + program_name;
                    }

                    string input = code[i].TrimStart();
                    switch (input.Trim())
                    {
                        case "":
                            break;
                        case "end":
                            i = max_length;
                            break;
                        case ".debug;":
                            Debug.debug(max_length);
                            break;

                        case "string":
                        case "num":
                        case "bool":
                        case "fn":
                            if (program_name == "shell")
                            {
                                CludeCoreOS.Error.Command_Not_Found(input);
                            }
                            else
                            {
                                Error.Show(Error.Message.Syntax);
                            }
                            break;

                        default:
                            if (input.StartsWith("#")) { }
                            else if (input.StartsWith("$"))
                            {
                                VariableEngine.UseVariable_RunTime(input);
                            }
                            else if (input.StartsWith("@"))
                            {
                                MethodEngine.UseMethod_RunTime(input);
                            }
                            else if (input.StartsWith(">"))
                            {
                                RunTimeEnvironment.Shell_RunTime(input, program_name);
                            }
                            else if (input.StartsWith("string "))
                            {
                                VariableEngine.MakeVariable(input.Substring(7), "string", false);
                            }
                            else if (input.StartsWith("num "))
                            {
                                VariableEngine.MakeVariable(input.Substring(4), "num", false);
                            }
                            else if (input.StartsWith("bool "))
                            {
                                VariableEngine.MakeVariable(input.Substring(5), "bool", false);
                            }
                            else
                            {
                                var match = Regex.Match(input.Trim(), @"^([a-zA-Z]+(?:\.[a-zA-Z]+)*)\((.*)\)$");
                                if (match.Success)
                                {
                                    string function = match.Groups[1].Value;
                                    string argument = match.Groups[2].Value;
                                    Action<string> handler;
                                    if (RunTimeEnvironment.Methods.TryGetValue(function, out handler))
                                    {
                                        handler(argument);
                                    }
                                    else
                                    {
                                        if (program_name == "shell")
                                        {
                                            CludeCoreOS.Error.Command_Not_Found(input);
                                        }
                                        else
                                        {
                                            Error.Show(Error.Message.Syntax);
                                        }
                                        i = max_length;
                                        break;
                                    }
                                }
                                else
                                {
                                    if (program_name == "shell")
                                    {
                                        CludeCoreOS.Error.Command_Not_Found(input);
                                    }
                                    else
                                    {
                                        Error.Show(Error.Message.Syntax);
                                    }
                                    i = max_length;
                                    break;
                                }
                            }
                            break;
                    }
                }
                else
                {
                    i = max_length;
                    break;
                }
            }
        }

    }
}

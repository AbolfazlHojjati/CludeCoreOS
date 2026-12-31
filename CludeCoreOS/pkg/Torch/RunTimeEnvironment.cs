using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Torch
{ 
    public class RunTimeEnvironment : Core
    {
        public static string program_name_;
        public static bool InMethodStatus;
        public static int line_cache;

        public static string[] ReservedMethods = { "free","assert", "sleep", "screen.clear", "tostring", "tonum", "tobool", "beep", "input.anykey", "screen.cursor.visible", "screen.cursor.size", "screen.cursor.pos", "screen.window.tag", "screen.window.size", "folder.make", "folder.remove", "folder.move", "open.app", "open.link", "color.fg", "color.bg", "color.clear", "echo", "echow", "file.make", "file.remove", "file.copy", "file.move", "file.addtext", "file.appendtext", "file.cleartext", "file.writetext" };

        public static Dictionary<string, Action<string>> Methods = new Dictionary<string, Action<string>>
        { 
            { "echo", arg => function_class.echo(arg) },
            { "echow", arg => function_class.echow(arg) },
            { "file.make", arg => function_class.file_make(arg) },
            { "file.remove", arg => function_class.file_remove(arg) },
            { "file.copy", arg => function_class.file_copy(arg) },
            { "file.move", arg => function_class.file_move(arg) },
            { "file.addtext", arg => function_class.file_add_append_write_text(arg,"add") },
            { "file.appendtext", arg => function_class.file_add_append_write_text(arg,"append") },
            { "file.writetext", arg => function_class.file_add_append_write_text(arg,"write") },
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
            { "assert", arg => Debug.Assert(arg) },
            { "sleep", arg => function_class.sleep(arg) }
        };

        public static void Run(int max_length, List<string> code, bool inMethod, string program_name, string program_address, int startNumberFotCoreLine)
        {
            if (program_name == "shell" && !inMethod)
            {
                if (OffSystem == true)
                {
                    OffSystem = false;
                }
            }
            if (!inMethod)
            {
                GetAllMethods(max_length, code, program_name, program_address, startNumberFotCoreLine);
            }
            for (int i = 0; i < max_length; i++)
            {
                try
                {
                    if (!OffSystem)
                    {
                        function_class.color_bg_set();
                        function_class.color_fg_set();

                        InMethodStatus = inMethod;
                        program_name_ = program_name;
                        if (program_name_ == "shell")
                        {
                            Core.Line = program_name;
                        }
                        else
                        {
                            int line_result = (i - startNumberFotCoreLine) + 1;
                            if (line_result <= 0)
                            {
                                line_result = i - 1;
                            }
                            if (line_result <= 0)
                            {
                                line_result = i;
                            }
                            Core.Line = line_result.ToString() + "][" + program_name;
                        }

                        //loop here/////////////////////////////////////////

                        //loop here/////////////////////////////////////////

                        string input = code[i].TrimStart();
                        Debug.Trace(input);
                        switch (input.Trim())
                        {
                            case "":
                                break;
                            case "end":
                                i = max_length;
                                break;
                            case ".debug;":
                                Debug.debug(max_length, program_address);
                                break;
                            case "fn":
                            case "string":
                            case "num":
                            case "bool":
                                HandleOutputSyntaxErrorMethod(program_name, input);
                                break;
                            case ".debug.trace.on;":
                                TraceOn = true;
                                break;
                            case ".debug.trace.off;":
                                TraceOn = false;
                                break;
                            default:
                                if (input.StartsWith("#")) { }
                                else if (input.StartsWith("$"))
                                {
                                    VariableEngine.UseVariable(input);
                                }
                                else if (input.StartsWith("import "))
                                {
                                    function_class.import(input.Substring(7), startNumberFotCoreLine);
                                }
                                else if (input.StartsWith(">"))
                                {
                                    function_class.shell(input.Remove(0, 1), program_name);
                                }
                                else if (input.StartsWith("fn "))
                                {
                                    MethodEngine.ForPassMethod(code, i, max_length);
                                    i = line_cache;
                                }
                                else if (input.StartsWith("loop("))
                                {
                                    Loop.MakeLoop(input.Substring(5), i, code, max_length, program_name, inMethod, program_address, startNumberFotCoreLine);
                                    Loop.ResetUsedVariable();
                                    i = line_cache;
                                }
                                else if (input.StartsWith("string "))
                                {
                                    VariableEngine.MakeVariable(input.Substring(7), Variable.Types.String);
                                }
                                else if (input.StartsWith("num "))
                                {
                                    VariableEngine.MakeVariable(input.Substring(4), Variable.Types.Num);
                                }
                                else if (input.StartsWith("bool "))
                                {
                                    VariableEngine.MakeVariable(input.Substring(5), Variable.Types.Bool);
                                }
                                else if (input.StartsWith(".debug."))
                                {
                                    if (!inMethod)
                                    {
                                        Debug.Debug_ForMethodCode(input);
                                    }
                                    else
                                    {
                                        Error.Show(Error.Message.DebugNotAvailable);
                                        i = max_length;
                                        break;
                                    }
                                }
                                else
                                {
                                    var match = Regex.Match(input.Trim(), @"^([a-zA-Z_][a-zA-Z0-9_]*(?:\.[a-zA-Z_][a-zA-Z0-9_]*)*)\((.*)\)$", RegexOptions.Singleline);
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
                                            HandleOutputSyntaxErrorMethod(program_name, input);
                                            i = max_length;
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        HandleOutputSyntaxErrorMethod(program_name, input);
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
                        if (program_name != "shell")
                        {
                            if (!inMethod)
                            {
                                Core.Exit_Protecol();
                            }
                        }
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Error.NotSupportedError(ex.Message);
                    i = max_length;
                    if (program_name != "shell")
                    { 
                        if (!inMethod)
                        {
                            Core.Exit_Protecol();
                        }
                    }
                    break;
                }
            }

            if (inMethod)
            {
                MethodRunTime_Stack.Pop();
            }
            else
            {
                if (program_name != "shell")
                {
                    Core.Exit_Protecol();
                }
            }
        }
        
        private static void GetAllMethods(int max_length, List<string> code, string program_name, string program_address, int startNumberFotCoreLine)
        {
            for (int i = 0; i < max_length; i++)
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
                        int line_result = (i - startNumberFotCoreLine) + 1;
                        if (line_result <= 0)
                        {
                            line_result = i - 1;
                        }
                        if (line_result <= 0)
                        {
                            line_result = i;
                        }
                        Core.Line = line_result.ToString() + "][" + program_name;
                    }
                    string input = code[i].Trim();
                    if (input.StartsWith("fn "))
                    {
                        MethodEngine.MakeMethod(input, code, i, max_length);
                        i = line_cache;
                    }
                }
                else
                {
                    i = max_length;
                    break;
                }
            }
            foreach (var method in MethodEngine.Method_Memory)
            {
                Methods.TryAdd(method.Value.Name, arg => MethodEngine.UseMethod(method.Value.Name + "(" + arg + ")", program_address));
            }
        }



        public static void SmallCode_RunTime(int max_length, List<string> code, string program_name, bool inMethod, string program_address, int startNumberFotCoreLine)
        {
            for (int i = 0; i < max_length; i++)
            {
                if (!OffSystem)
                {
                    function_class.color_bg_set();
                    function_class.color_fg_set();
                    InMethodStatus = inMethod;
                    program_name_ = program_name;
                    if (program_name_ == "shell")
                    {
                        Core.Line = program_name;
                    }
                    else
                    {
                        int line_result = (i - startNumberFotCoreLine);
                        if (line_result <= 0)
                        {
                            line_result = i;
                        }
                        Core.Line = line_result.ToString() + "][" + program_name;
                    }
                    string input = code[i].TrimStart();
                    Debug.Trace(input);
                    switch (input.Trim())
                    {
                        case "":
                            break;
                        case "end":
                            i = max_length;
                            break;
                        case ".debug;":
                            Debug.debug(max_length, program_address);
                            break;
                        case "fn":
                        case "string":
                        case "num":
                        case "bool":
                            HandleOutputSyntaxErrorMethod(program_name, input);
                            break;
                        case ".debug.trace.on;":
                            TraceOn = true;
                            break;
                        case ".debug.trace.off;":
                            TraceOn = false;
                            break;
                        default:
                            if (input.StartsWith("#")) { }
                            else if (input.StartsWith("$"))
                            {
                                VariableEngine.UseVariable(input);
                            }
                            else if (input.StartsWith("import "))
                            {
                                function_class.import(input.Substring(7), startNumberFotCoreLine);
                            }
                            else if (input.StartsWith(">"))
                            {
                                function_class.shell(input.Remove(0, 1), program_name);
                            }
                            else if (input.StartsWith("loop("))
                            {
                                Loop.MakeLoop(input.Substring(5), i, code, max_length, program_name, inMethod, program_address, startNumberFotCoreLine);
                                i = line_cache;
                            }
                            else if (input.StartsWith("string "))
                            {
                                VariableEngine.MakeVariable(input.Substring(7), Variable.Types.String);
                            }
                            else if (input.StartsWith("num "))
                            {
                                VariableEngine.MakeVariable(input.Substring(4), Variable.Types.Num);
                            }
                            else if (input.StartsWith("bool "))
                            {
                                VariableEngine.MakeVariable(input.Substring(5), Variable.Types.Bool);
                            }
                            else if (input.StartsWith(".debug."))
                            {
                                if (!inMethod)
                                {
                                    Debug.Debug_ForMethodCode(input);
                                }
                                else
                                {
                                    Error.Show(Error.Message.DebugNotAvailable);
                                    i = max_length;
                                    break;
                                }
                            }
                            else
                            {
                                var match = Regex.Match(input.Trim(), @"^([a-zA-Z_][a-zA-Z0-9_]*(?:\.[a-zA-Z_][a-zA-Z0-9_]*)*)\((.*)\)$", RegexOptions.Singleline);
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
                                        HandleOutputSyntaxErrorMethod(program_name, input);
                                        i = max_length;
                                        break;
                                    }
                                }
                                else
                                {
                                    HandleOutputSyntaxErrorMethod(program_name, input);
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

        private static void HandleOutputSyntaxErrorMethod(string program_name, string input)
        {
            if (program_name == "shell")
            {
                Optional_ShellCommandNotFoundErrorHandler?.Invoke(input);
            }
            else
            {
                Error.Show(Error.Message.Syntax);
            }
        }

    }
}

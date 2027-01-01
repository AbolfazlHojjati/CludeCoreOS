using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Torch
{ 
    public class RunTimeEnvironment : Core
    {
        public static string program_name_;
        public static bool InMethodStatus;
        public static int line_cache;
    
        public static Dictionary<string, Action<string>> Methods = new Dictionary<string, Action<string>>
        { 
            { "echo", arg => StandardLibrary.echo(arg) },
            { "echow", arg => StandardLibrary.echow(arg) },
            { "file.make", arg => StandardLibrary.file_make(arg) },
            { "file.remove", arg => StandardLibrary.file_remove(arg) },
            { "file.copy", arg => StandardLibrary.file_copy(arg) },
            { "file.move", arg => StandardLibrary.file_move(arg) },
            { "file.addtext", arg => StandardLibrary.file_add_append_write_text(arg,"add") },
            { "file.appendtext", arg => StandardLibrary.file_add_append_write_text(arg,"append") },
            { "file.writetext", arg => StandardLibrary.file_add_append_write_text(arg,"write") },
            { "file.cleartext", arg => StandardLibrary.file_cleartext(arg) },
            { "folder.make", arg => StandardLibrary.folder_make(arg) },
            { "folder.remove", arg => StandardLibrary.folder_remove(arg) },
            { "folder.move", arg => StandardLibrary.folder_move(arg) },
            { "open.app", arg => StandardLibrary.open_app(arg) },
            { "open.link", arg => StandardLibrary.open_link(arg) },
            { "color.fg", arg => StandardLibrary.color_fg(arg) },
            { "color.bg", arg => StandardLibrary.color_bg(arg) },
            { "color.clear", arg => StandardLibrary.color_clear(arg) },
            { "beep", arg => StandardLibrary.beep(arg) },
            { "input.anykey", arg => StandardLibrary.input_anykey(arg) },
            { "screen.cursor.visible", arg => StandardLibrary.screen_cursor_visible(arg) },
            { "screen.cursor.size", arg => StandardLibrary.screen_cursor_size(arg) },
            { "screen.cursor.pos", arg => StandardLibrary.screen_cursor_pos(arg) },
            { "screen.window.tag", arg => StandardLibrary.screen_window_tag(arg) },
            { "screen.window.size", arg => StandardLibrary.screen_window_size(arg) },
            { "screen.clear", arg => StandardLibrary.screen_clear(arg) },
            { "tostring", arg => StandardLibrary.tostring(arg) },
            { "tonum", arg => StandardLibrary.tonum(arg) },
            { "tobool", arg => StandardLibrary.tobool(arg) },
            { "free", arg => StandardLibrary.free(arg) },
            { "assert", arg => Debug.Assert(arg) },
            { "sleep", arg => StandardLibrary.sleep(arg) }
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
                        StandardLibrary.color_bg_set();
                        StandardLibrary.color_fg_set();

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
                                    StandardLibrary.import(input.Substring(7), startNumberFotCoreLine);
                                }
                                else if (input.StartsWith(">"))
                                {
                                    StandardLibrary.shell(input.Remove(0, 1), program_name);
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
                    Error.NotSupportedError(ex.GetBaseException().Message);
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
                    StandardLibrary.color_bg_set();
                    StandardLibrary.color_fg_set();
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
                                StandardLibrary.import(input.Substring(7), startNumberFotCoreLine);
                            }
                            else if (input.StartsWith(">"))
                            {
                                StandardLibrary.shell(input.Remove(0, 1), program_name);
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

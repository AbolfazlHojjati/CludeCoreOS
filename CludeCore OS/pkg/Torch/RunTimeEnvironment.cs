using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Torch
{ 
    public class RunTimeEnvironment : Core
    {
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
                        Core.Line = (i+1).ToString()+"]["+program_name;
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
                                Core.Debug();
                                break;

                            case "string":
                            case "num":
                            case "bool":
                            case "fn":
                                Error.Show(Error.Message.Syntax);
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
                                    VariableEngine.UseVariable_RunTime(input);
                                }
                                else if (input.StartsWith("@"))
                                {
                                    MethodEngine.UseMethod_RunTime(input);
                                }
                                else if (input.StartsWith("fn "))
                                {
                                    MethodEngine.MakeMethod(input, code, i, max_length);
                                    i = Core.i_methodline_end;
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
                                        { "use", arg => Core.Use(arg) },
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
                                            Error.Show(Error.Message.Syntax);
                                            i = max_length;
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        Error.Show(Error.Message.Syntax);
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
                        Core.Exit_Protecol();///////////check it work
                        break;                       
                    }
                }
                catch (Exception ex)
                {
                    Error.NotSupportedError(ex.Message, i);
                    i = max_length;
                    Core.Exit_Protecol();///////////check it work
                    break;
                }
            }
            if (inMethod == false)
            {
                Core.Exit_Protecol();
            }
        }



      
       




    }
}

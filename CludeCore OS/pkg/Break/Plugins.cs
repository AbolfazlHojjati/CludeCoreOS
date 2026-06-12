using System;
using System.IO;

namespace Break_Language
{
    class Plugins : CludeCoreOS.Kernel
    {
        public static void Break_Language_Edit()
        {
            Break_Language.Code.Break();
        }
        public static void Break_Language_Load(string filename)
        {
            filename = filename.Trim();
            if (File.Exists(Address + filename))
            {
                if (filename.EndsWith(".brk"))
                {
                    if (high_security_switch == "on")
                    {
                        string scan = Break_Language.Security.Break_SecurityScan(filename);
                        string[] parts = scan.Split('|');
                        int securityLevel = Convert.ToInt32(parts[0]);
                        if (securityLevel == 0)
                        {
                            Break_Language.RunTimeEnvironment.Load(filename);
                        }
                        else 
                        {
                            string result_text = "";
                            result_text = parts[1].Trim();
                            int index = result_text.Trim().LastIndexOf(",");
                            result_text = result_text.Remove(index);
                            result_text += ".";
                            switch (ColorCH)
                            {
                                case "red":
                                    Console.ForegroundColor = ConsoleColor.DarkRed;
                                    break;
                                default:
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    break;
                            }
                            Console.Write(" CludeCore: Cant Load This Break File When High Security Mode Is On Because This File Is Dangerous: Can " + result_text);
                            Console.WriteLine();
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                    }
                    else
                    {
                        Break_Language.RunTimeEnvironment.Load(filename);
                    }
                }
                else
                {
                    CludeCoreOS.Error.FormatNotSupported();
                }

            }
            else
            {
                CludeCoreOS.Error.FileNotFound(filename);
            }
        }
         public static void Snap(string command)
        {
            switch(command.Trim())
            {
                case ".help.draw.circle":
                    Help.draw_circle_help();
                    break;
                case ".help.command":
                    Help.snap_command_help();
                    break;
                case ".load":
                    RunTimeEnvironment.Load_In_Break(Code.save);
                    break;
                case ".save":
                    Save.SaveToFile();
                    break;
                case ".help":
                    Help.help_text();
                    break;
                case ".version":
                    Control.version_control();
                    break;
                case ".time":
                    Control.time_control();
                    break;
                case ".new":
                    Control.new_project_control();
                    break;             
                case ".change.random.range":
                    Control.random_number_range_control();
                    break;
                case ".change.line.char":
                    Control.line_char_control();
                    break;
                case ".change.draw.char":
                    Control.draw_char_control();
                    break;
                case ".change.random.range.default":
                    Control.random_number_default_localvar();
                    break;
                case ".change.line.char.default":
                    Control.line_char_default_localvar();
                    break;
                case ".change.draw.char.default":
                    Control.draw_char_default_localvar();
                    break;
                case ".source":
                    Control.source_control();
                    break;
                case ".exit":
                    Error.snap_command_not_work_here();
                    break;
                case ".help.draw.line.random":
                    Help.draw_line_random_help();
                    break;
                case ".help.draw.line":
                    Help.draw_line_help();
                    break;
                case ".help.use":
                    Help.use_help();
                    break;
                case ".help.echo":
                case ".help.echo.line":
                    Help.echo_line_help();
                    break;
                case ".help.echo.write":
                    Help.echo_write_help();
                    break;
                case ".help.echo.empty":
                    Help.echo_empty_help();
                    break;              
                case ".help.sleep":
                    Help.sleep_help();
                    break;              
                case ".help.loop":
                    Help.loop_help();
                    break;
                case ".help.open.link":
                    Help.open_link_help();
                    break;
                case ".help.open.app":
                    Help.open_app_help();
                    break;
                case ".help.color":
                    Help.color_help();
                    break;
                case ".help.color.reset":
                    Help.color_reset_help();
                    break;
                case ".help.end":
                    Help.end_help();
                    break;             
                default:
                case "":
                    Error.command_is_not_defind_in_snap();
                    break;
            }
        }



















    }
}

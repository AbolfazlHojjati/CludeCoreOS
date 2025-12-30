using System;
using System.Linq;
using System.IO;


namespace Break_Language
{
    public class Save : Code
    {
        public static void Build()
        {
            #region code
            try
            {
                save.Clear();
                for (uint i = 1; i <= count; i++)
                {
                    switch (code_name[i])
                    {
                        #region echo.empty
                        case "echo.empty":
                            save.Add("echo.empty");
                            break;
                        #endregion
                        #region echo.line
                        case "echo.line":
                            if (echo_list[i] == "")
                            {
                                save.Add("echo.line||white");
                            }
                            else
                            {
                                save.Add("echo.line|" + echo_list[i] + "|" + echo_colorCH[i]);
                            }
                            break;
                        #endregion
                        #region echo.write
                        case "echo.write":
                            if (echo_list[i] == "")
                            {
                                save.Add("echo.write||white");
                            }
                            else
                            {
                                save.Add("echo.write|" + echo_list[i] + "|" + echo_colorCH[i]);
                            }
                            break;
                        #endregion
                        #region sleep
                        case "sleep":
                            if (sleep_list[i] == -1000)
                            {
                                save.Add("sleep|random");
                            }
                            else
                            {
                                save.Add("sleep|" + sleep_list[i]);
                            }
                            break;
                        #endregion
                        #region loop
                        case "loop":
                            if (loop_range_list[i] == 0)
                            {
                                save.Add("loop| |0| | |1| ");
                            }
                            else
                            {
                                if (loop_code_list[i] == "echo.empty")
                                {
                                    save.Add("loop|echo.empty|" + loop_range_list[i] + "| | |" + loop_jump_list[i] + "| ");
                                }
                                else
                                {
                                    if (loop_code_list[i] == "not")
                                    {
                                        save.Add("loop|not|" + loop_range_list[i] + "| | |" + loop_jump_list[i] + "| ");
                                    }
                                    else
                                    {
                                        if (echo_list[i] == "")
                                        {
                                            save.Add("loop|" + loop_code_list[i] + "|" + loop_range_list[i] + "||white|" + loop_jump_list[i] + "|" + loop_arg_list[i]);
                                        }
                                        else
                                        {
                                            save.Add("loop|" + loop_code_list[i] + "|" + loop_range_list[i] + "|" + echo_list[i] + "|" + echo_colorCH[i] + "|" + loop_jump_list[i] + "|" + loop_arg_list[i]);
                                        }
                                    }
                                }
                            }
                            break;
                        #endregion
                        #region opne.link
                        case "open.link":
                            if (open_link_list[i] == "")
                            {
                                save.Add("open.link| ");
                            }
                            else
                            {
                                save.Add("open.link|" + open_link_list[i]);
                            }
                            break;
                        #endregion
                        #region open.app
                        case "open.app":
                            if (open_app_list[i] == "")
                            {
                                save.Add("open.app| ");
                            }
                            else
                            {
                                save.Add("open.app|" + open_app_list[i]);
                            }
                            break;
                        #endregion
                        #region color
                        case "color":
                            save.Add("color|" + color[i]);
                            break;
                        case "color.reset":
                            save.Add("color|reset");
                            break;
                        #endregion
                        #region end
                        case "end":
                            save.Add("end");
                            break;
                        #endregion
                        #region command
                        case "command":
                            save.Add("command|" + command_code[i] + "|" + command_arg[i]);
                            break;
                        #endregion
                        #region comments
                        default:
                            if (code_name[i].StartsWith("#"))
                            {
                                save.Add(code_name[i]);
                            }
                            break;
                        #endregion
                        #region draw.line
                        case "draw.line":
                            save.Add("draw|line|" + draw_line_x1_list[i] + "|" + draw_line_y1_list[i] + "|" + draw_line_x2_list[i] + "|" + draw_line_y2_list[i] + "|" + draw_line_color_list[i]);
                            break;
                        #endregion
                        #region draw.line.random
                        case "draw.line.random":
                            save.Add("draw|line.random|" + draw_line_random_range_list[i] + "|" + draw_line_random_color_list[i]);
                            break;
                        #endregion
                        #region draw.circle
                        case "draw.circle":
                            save.Add("draw|circle|" + draw_circle_x1_list[i] + "|" + draw_circle_y1_list[i] + "|" + draw_circle_radius_list[i] + "|" + draw_circle_color_list[i]);
                            break;
                            #endregion
                    }
                }
            }
            catch (IndexOutOfRangeException) { }
            catch (NullReferenceException) { }
            #endregion
        }
        public static void SaveToFile()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter Name: ");
            string name = Console.ReadLine().Trim();
            if (name != "")
            {
                if (name.EndsWith(".brk")) { }
                else
                {                    
                    name = name + ".brk";
                }
                if (File.Exists(CludeCoreOS.Kernel.Address + name))
                {
                    CludeCoreOS.Error.FileWithSameName();
                }
                else
                {
                    Build();
                    File.WriteAllText(CludeCoreOS.Kernel.Address + name, "");
                    int num = save.Count();
                    for (int i = 0; i < num; i++)
                    {
                        File.AppendAllText(CludeCoreOS.Kernel.Address + name, save[i] + Environment.NewLine);
                    }
                    SetUp.new_program_set();
                    input = "";
                    Console.WriteLine();
                    CludeCoreOS.Shell.Shell_Loop();
                }
            }
            else
            {
                Error.enter_name();
            }
        }
        public static void SaveAsStartup()
        {
            Build();
            File.WriteAllText(CludeCoreOS.Kernel.breakrc_Address, "");
            int num = save.Count();
            for (int i = 0; i < num; i++)
            {
                File.AppendAllText(CludeCoreOS.Kernel.breakrc_Address , save[i] + Environment.NewLine);
            }
        }

    }   
}
/*
   echo.line|text|color
   echo.write|text|color
   echo.empty
   sleep|time
   open.link|link
   open.app|appname
   color|colorname
   end
   loop|code|range|text|color|jump|cludecorecommandarg
   command|name|arg 
   #comments
   draw|line|x1|y1|x2|y2|color
   draw|line.random|range|color
   draw|circle|x1|y1|radius|color



*/
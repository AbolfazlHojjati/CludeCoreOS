using System;
using System.Security.Cryptography;

namespace Break_Language
{
    public class SetUp : Code
    {
        public static void new_program_set()
        {
            count = 0;
            input = "";
            Array.Clear(code_name, 0, 9999);
            Array.Clear(echo_colorCH, 0, 9999);
            Array.Clear(echo_list, 0, 9999);
            Array.Clear(sleep_list, 0, 9999);
            Array.Clear(loop_code_list, 0, 9999);
            Array.Clear(loop_range_list, 0, 9999);
            Array.Clear(loop_jump_list, 0, 9999);
            Array.Clear(loop_arg_list, 0, 9999);
            Array.Clear(open_link_list, 0, 9999);
            Array.Clear(open_app_list, 0, 9999);
            Array.Clear(color, 0, 9999);
            Array.Clear(draw_line_x1_list, 0, 9999);
            Array.Clear(draw_line_x2_list, 0, 9999);
            Array.Clear(draw_line_y1_list, 0, 9999);
            Array.Clear(draw_line_y2_list, 0, 9999);
            Array.Clear(draw_line_color_list, 0, 9999);
            Array.Clear(draw_line_random_color_list, 0, 9999);
            Array.Clear(draw_line_random_range_list, 0, 9999);
            Array.Clear(draw_circle_x1_list, 0, 9999);
            Array.Clear(draw_circle_y1_list, 0, 9999);
            Array.Clear(draw_circle_color_list, 0, 9999);
            Array.Clear(draw_circle_radius_list, 0, 9999);
            LocalVar.random_number_range1 = 0;
            LocalVar.random_number_range2 = 64000;
            LocalVar.line_char = "-";
            LocalVar.draw_char = "█";
            save.Clear();
        }
        public static void start_banner()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void banner(string code, sbyte space)
        {
            string text = "";
            for (sbyte i = 0; i < space; i++)
            {
                text += " ";
            }
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(text+"<");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write(code);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;           
        }
       
    }
    public class Control : Code
    {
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
                    RunTimeEnvironment.Load_In_Break(save);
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
       
        public static void version_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Version: {0}", version);
            Console.WriteLine();
        }
        public static void time_control()
        {
            string hour = Convert.ToString(DateTime.Now.Hour);
            string minute = Convert.ToString(DateTime.Now.Minute);
            string second = Convert.ToString(DateTime.Now.Second);
            int day = DateTime.Now.Day;
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;
            string time = hour + ":" + minute + ":" + second + " " + year + "/" + month + "/" + day;
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Time: {0}", time);
            Console.WriteLine();
        }
        

        public static void random_number_range_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter Range 1 Number: ");
            int range1;
            bool flag1 = int.TryParse(Console.ReadLine(), out range1);
            if (flag1 == true)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write(" >>");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("snap");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("> ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Enter Range 2 Number: ");
                int range2;
                bool flag2 = int.TryParse(Console.ReadLine(), out range2);
                if (flag2 == true)
                {
                    if (range1 < range2)
                    {
                        LocalVar.random_number_range1 = range1;
                        LocalVar.random_number_range2 = range2;
                    }
                    else
                    {
                        LocalVar.random_number_range1 = range2;
                        LocalVar.random_number_range2 = range1;
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine(" Type Number For Range!");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine(" Type Number For Range!");
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
        public static void line_char_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter Line Char: ");
            string character = Console.ReadLine().Trim();
            if (character != "")
            {
                if (character.Trim() == "|")
                {
                    LocalVar.line_char = "-";
                }
                else
                {
                    LocalVar.line_char = character;
                }

            }
            else
            {
                Error.type_character();
            }
        }
        public static void draw_char_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter Draw Char: ");
            string character = Console.ReadLine().Trim();
            if (character != "")
            {
                if (character.Trim() == "|")
                {
                    LocalVar.draw_char = "█";
                }
                else
                {
                    LocalVar.draw_char = character;
                }

            }
            else
            {
                Error.type_character();
            }
        }
        public static void source_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Save.Build();
            Console.WriteLine();
            Break_Language.Plugins.Break_Theme(save.Count,save.ToArray(), "read");
            Console.WriteLine();
        }
        public static void new_project_control()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(" >>");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("snap");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("> ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Create New Project.");
            Console.WriteLine();
            SetUp.new_program_set();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void random_number_default_localvar()
        {
            LocalVar.random_number_range1 = 0;
            LocalVar.random_number_range2 = 64000;
        }
        public static void line_char_default_localvar()
        {
            LocalVar.line_char = "-";
        }
        public static void draw_char_default_localvar()
        {
            LocalVar.draw_char = "█";
        }
    }


    public class LocalVar : Code
    {
        public const double var_pi_number = Math.PI;
        public static int var_random_number = 0;
        public static int random_number_range1 = 0;
        public static int random_number_range2 = 64000;
        public static string line_char = "-";
        public static string var_date_full;
        public static string var_date_day;
        public static string var_date_dayname;
        public static string var_date_month;
        public static string var_date_year;
        public static string var_time_full;
        public static string var_time_second;
        public static string var_time_minute;
        public static string var_time_hour;
        public static string var_line;
        public static string draw_char = "█";

        public static void time_full_localvar()
        {
            string hour = Convert.ToString(DateTime.Now.Hour);
            string minute = Convert.ToString(DateTime.Now.Minute);
            string second = Convert.ToString(DateTime.Now.Second);
            string time = hour + ":" + minute + ":" + second;
            var_time_full = time;
        }
        public static void time_second_localvar()
        {
            string second = Convert.ToString(DateTime.Now.Second);
            var_time_second = second;
        }
        public static void time_minute_localvar()
        {
            string minute = Convert.ToString(DateTime.Now.Minute);
            var_time_minute = minute;
        }
        public static void time_hour_localvar()
        {
            string hour = Convert.ToString(DateTime.Now.Hour);
            var_time_hour = hour;
        }
        public static void date_full_localvar()
        {
            int day = DateTime.Now.Day;
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;
            string date_full = year + "/" + month + "/" + day;
            var_date_full = date_full;
        }
        public static void date_day_localvar()
        {
            int day = DateTime.Now.Day;
            string date_day = day.ToString();
            var_date_day = date_day;
        }
        public static void date_month_localvar()
        {
            int month = DateTime.Now.Month;
            string date_month = month.ToString();
            var_date_month = date_month;
        }
        public static void date_year_localvar()
        {
            int year = DateTime.Now.Year;
            string date_year = year.ToString();
            var_date_year = date_year;
        }
        public static void date_dayname_localvar()
        {
            string day = DateTime.Now.DayOfWeek.ToString();
            string date_dayname = day;
            var_date_dayname = date_dayname;
        }
        public static void random_number_localvar()
        {
            if (random_number_range1 == random_number_range2)
            {
                var_random_number = random_number_range1;
            }
            else
            {
                int num = 0;
                byte[] randombyte = new byte[4];
                RandomNumberGenerator.Create().GetBytes(randombyte);
                int randomvalue = BitConverter.ToInt32(randombyte, 0) & int.MaxValue;
                num = random_number_range1 + (randomvalue % (random_number_range2 + 1 - random_number_range1));
                var_random_number = num;
            }
        }
        
        public static void line_localvar()
        {
            string line = "";
            for (int i = 0; i < Console.WindowWidth; i++)
            {
                line += line_char;
            }
            var_line = line;
        }


    }

    public class Error : Exception
    {
      
        public static void type_time_for_sleep()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Time Number For Sleep!");
            Console.ForegroundColor = ConsoleColor.White;
        }
      
        public static void type_something()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Somethings!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void type_number_for_range()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Number For Range!");
            Console.ForegroundColor = ConsoleColor.White;
        }
     
        public static void type_character()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Character!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void number_is_not_limited_number()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Number Is Not Limited Number!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void name_is_not_defind_in_loop()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Name Is Not Defined In Loop!");
            Console.ForegroundColor = ConsoleColor.White;
        }
       
       
        public static void type_number_for_points()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Number For Points!");
            Console.ForegroundColor = ConsoleColor.White;
        }
      
        public static void type_name_of_app()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Type Name Of App!");
            Console.ForegroundColor = ConsoleColor.White;
        }
      
       
        public static void enter_name()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Enter Name For File!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void snap_command_not_work_here()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" This Snap Command Not Working Here!");
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void command_is_not_defind_in_snap()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(" Command Is Not Defined In Snap!");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }




























}



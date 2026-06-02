using System;
using System.IO;

namespace Break_Language
{

    public class loop_class : Code
    {
        static int loop_range = 0;
        public static void loop_method()
        {
            SetUp.banner("loop", 1);
            Console.Write("Enter Range Number: ");
            sbyte check = 0;
            int range = 0;
            int jump = 0;
            string select = Console.ReadLine().Trim();
            switch (select)
            {
                default:
                    try
                    {
                        range = Convert.ToInt32(select);
                        check++;
                    }
                    catch (FormatException)
                    {
                        Error.type_number_for_range();
                    }
                    break;
              
                case "$$random":
                    LocalVar.random_number_localvar();
                    range = LocalVar.var_random_number;
                    check++;
                    break;
                case "$$pi":
                    range = Convert.ToInt32(LocalVar.var_pi_number);
                    check++;
                    break;
            }
            if (check == 1)
            {
                if (range <= 1)
                {
                    Error.number_is_not_limited_number();
                }
                else
                {
                    loop_range_list[count] = range;
                    SetUp.banner("loop", 3);
                    Console.Write("Enter Jump Number: ");
                    string select1 = Console.ReadLine().Trim();
                    switch (select1)
                    {
                        default:
                            try
                            {
                                jump = Convert.ToInt32(select1);
                                check++;
                            }
                            catch (FormatException)
                            {
                                jump = 1;
                                check++;
                            }
                            break;
                     
                        case "$$random":
                            LocalVar.random_number_localvar();
                            jump = LocalVar.var_random_number;
                            check++;
                            break;
                        case "$$pi":
                            jump = Convert.ToInt32(LocalVar.var_pi_number);
                            check++;
                            break;
                    }
                    if (check == 2)
                    {
                        if (jump <= 0)
                        {
                            jump = 1;
                        }
                        loop_jump_list[count] = jump;
                        SetUp.banner("loop", 5);
                        Console.Write("Enter Code: ");
                        string code = Console.ReadLine().Trim();
                        switch (code.Trim())
                        {
                            case "echo":
                            case "echo.line":
                                loop_code_list[count] = "echo.line";
                                echo_class.echo_method();
                                break;
                            case "echo.write":
                                loop_code_list[count] = "echo.write";
                                echo_class.echo_method();
                                break;
                            case "echo.write.endcount.right":
                                loop_code_list[count] = "echo.write.endcount.right";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.line.endcount.right":
                            case "echo.endcount.right":
                                loop_code_list[count] = "echo.endcount.right";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.write.startcount.right":
                                loop_code_list[count] = "echo.write.startcount.right";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.line.startcount.right":
                            case "echo.startcount.right":
                                loop_code_list[count] = "echo.startcount.right";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.write.endcount.left":
                                loop_code_list[count] = "echo.write.endcount.left";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.line.endcount.left":
                            case "echo.endcount.left":
                                loop_code_list[count] = "echo.endcount.left";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.write.startcount.left":
                                loop_code_list[count] = "echo.write.startcount.left";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.line.startcount.left":
                            case "echo.startcount.left":
                                loop_code_list[count] = "echo.startcount.left";
                                echo_class.echo_colored_for_loop_method();
                                break;
                            case "echo.empty":
                                loop_code_list[count] = "echo.empty";
                                break;
                            case "use":
                                loop_code_list[count] = "command.break.load";
                                loop_code_use();
                                break;





                            case "color.clear;":
                            case "history;":
                            case "time;":
                            case "date;":
                            case "pwd;":
                            case "ls;":
                            case "ls.info;":
                            case "hello;":
                            case "ip;":
                            case "paste;":
                            case "uname;":
                            case "whoami;":
                            case "cal;":
                            case "uptime;":
                            case "clear;":
                            case "version.changelog;":
                            case "ver.changelog;":
                            case "info;":
                            case "top;":
                            case "dns;":
                            case "devlist;":
                                code = code.Trim().Remove(code.Length - 1);
                                loop_code_list[count] = "command." + code;
                                break;

                            case "echo;":
                            case "color;":
                            case "cd;":
                            case "touch;":
                            case "copy;":
                            case "figlet;":
                            case "remove;":
                            case "removedir;":
                            case "removedir.all;":
                            case "version;":
                            case "ver;":
                            case "chdrive;":
                            case "math;":
                            case "math.avg;":
                            case "math.bmi;":
                            case "math.parity;":
                            case "math.round;":
                            case "math.sqrt;":
                            case "math.abs;":
                            case "math.comp;":
                            case "count;":
                            case "kill;":
                            case "rename;":
                            case "makedir;":
                            case "ishere;":
                            case "read;":
                            case "beep;":
                            case "random;":
                            case "random.text;":
                            case "random.number;":
                            case "random.symbol;":
                            case "random.text.number;":
                            case "random.number.text;":
                            case "random.number.symbol;":
                            case "random.symbol.number;":
                            case "random.text.symbol;":
                            case "random.symbol.text;":
                            case "random.text.number.symbol;":
                            case "random.text.symbol.number;":
                            case "random.number.text.symbol;":
                            case "random.number.symbol.text;":
                            case "random.symbol.text.number;":
                            case "random.symbol.number.text;":
                            case "space;":
                            case "spell;":
                            case "reverse;":
                            case "timer;":
                            case "move;":
                            case "run;":
                            case "web;":
                            case "ping;":
                            case "help;":
                            case "read.end;":
                            case "read.start;":
                            case "tput;":
                            case "pipe;":
                            case "renamedir;":
                            case "read.line;":
                            case "grep;":
                            case "grep.outbool;":
                            case "grep.outline;":
                            case "grep.outcount;":
                            case "zip;":
                            case "unzip;":
                            case "loop;":
                            case "wget;":
                            case "nslockup;":
                            case "wssv;":
                                code = code.Trim().Remove(code.Length - 1);
                                loop_code_list[count] = "command." + code;
                                loop_code_cludecore();
                                break;


                            default:
                                Error.name_is_not_defind_in_loop();
                                loop_code_list[count] = "not";////                               
                                break;
                        }

                    }
                }
            }
        }







        public static void loop_code_use()
        {
            SetUp.banner("use", 7);
            Console.Write("Enter Break File Name: ");
            string input = Console.ReadLine().Trim();
            switch (input)
            {
               
                default:
                    if (input != "")
                    {
                        if (File.Exists(CludeCoreOS.Kernel.Address + input))
                        {
                            loop_arg_list[count] = input;
                        }
                        else
                        {
                            loop_arg_list[count] = input;
                            CludeCoreOS.Error.FileNotFound(input);
                        }
                    }
                    else
                    {
                        Error.type_something();
                    }
                    break;
            }

        }

        public static void loop_code_cludecore()
        {
            SetUp.banner("cludecore", 7);
            Console.Write("Enter Input: ");
            string input = Console.ReadLine();
            switch (input.Trim())
            {
                
                case "$$pi":
                    loop_arg_list[count] = Convert.ToString(LocalVar.var_pi_number);
                    break;
            
                default:
                    loop_arg_list[count] = input;
                    break;
            }

        }






        





























    }
}

using System;
using System.Linq;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        
        private static void loop_engine(double range1, double range2, double jump, string command, string arg)
        {
            try
            {           
                string og_arg = arg;
                for (int i = (int)range1; i <= (int)range2; i += (int)jump)
                {
                    string currentArg = og_arg;
                    if (currentArg.Contains("@count"))
                    {
                        currentArg = currentArg.Replace("@count", i.ToString());
                    }
                    bool found = loop_not_run_commands.Any(cmd => command.Trim().ToLower().StartsWith(cmd));
                    if (found)
                    {
                        Error.CommandNotSupportedInLoop(command);
                    }
                    else
                    {
                        Shell.Break(command + " " + currentArg);
                    }
                }
                Result = command;
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }
        private static void loop_engine(double range1, double range2, double jump, string command)
        {
            try
            {
                for (int i = (int)range1; i <= (int)range2; i = i + (int)jump)
                {
                    bool found = loop_not_run_commands.Any(cmd => command.Trim().ToLower().StartsWith(cmd));
                    if (found)
                    {
                        Error.CommandNotSupportedInLoop(command);
                    }
                    else
                    {
                        Shell.Break(command);
                    }
                }
                Result = command;
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }

        public static void loop(string input)
        {
            History.Add("loop");
            string[] arg = input.Trim().Split(' ');
            if (arg.Length == 3 || arg.Length == 4)
            {
                if (arg[0].Contains("-"))
                {
                    string[] range = arg[0].Trim().Split('-');
                    if (range.Length == 2)
                    {
                        try
                        {
                            double range1 = Convert.ToDouble(range[0]);
                            double range2 = Convert.ToDouble(range[1]);
                            double jump = Convert.ToDouble(arg[1].Trim());      
                            if ((int)jump >= 1 && (int)range1 >= 0 && (int)range2 >= 0)
                            {
                                if (arg.Length == 3)
                                {
                                    if ((int)range1 > (int)range2)
                                    {
                                        loop_engine((int)range2, (int)range1, (int)jump, arg[2].Trim().ToLower());
                                    }
                                    else if ((int)range2 >= (int)range1)
                                    {
                                        loop_engine((int)range1, (int)range2, (int)jump, arg[2].Trim().ToLower());
                                    }
                                }
                                else
                                {
                                    if ((int)range1 > (int)range2)
                                    {
                                        loop_engine((int)range2, (int)range1, (int)jump, arg[2].Trim().ToLower(), arg[3].Trim());
                                    }
                                    else if ((int)range2 >= (int)range1)
                                    {
                                        loop_engine((int)range1, (int)range2, (int)jump, arg[2].Trim().ToLower(), arg[3].Trim());
                                    }
                                }
                            }
                            else
                            {
                                Error.NumberNotLimited();
                            }
                        }
                        catch (FormatException)
                        {
                            Error.EnterNumber();
                        }
                        catch (OverflowException)
                        {
                            Error.NumberNotLimited();
                        }
                    }
                    else
                    {
                        Error.BadUsage("loop");
                    }
                }
                else
                {
                    Error.BadUsage("loop");
                }
            }
            else if (arg.Length >= 5)
            {
                if (arg[0].Contains("-"))
                {
                    string[] range = arg[0].Trim().Split('-');
                    if (range.Length == 2)
                    {
                        try
                        {
                            double range1 = Convert.ToDouble(range[0]);
                            double range2 = Convert.ToDouble(range[1]);
                            double jump = Convert.ToDouble(arg[1].Trim());
                            if ((int)jump >= 1 && (int)range1 >= 0 && (int)range2 >= 0)
                            {
                                string arg_command = "";
                                for (int i = 3; i < arg.Length; i++)
                                {
                                    arg_command += arg[i].Trim() + " ";
                                }
                                if ((int)range1 > (int)range2)
                                {
                                    loop_engine((int)range2, (int)range1, (int)jump, arg[2].Trim().ToLower(), arg_command);
                                }
                                else if ((int)range2 >= (int)range1)
                                {
                                    loop_engine((int)range1, (int)range2, (int)jump, arg[2].Trim().ToLower(), arg_command);
                                }
                            }
                            else
                            {
                                Error.NumberNotLimited();
                            }
                        }
                        catch (FormatException)
                        {
                            Error.EnterNumber();
                        }
                        catch (OverflowException)
                        {
                            Error.NumberNotLimited();
                        }
                    }
                    else
                    {
                        Error.BadUsage("loop");
                    }
                }
                else
                {
                    Error.BadUsage("loop");
                }
            }
            else
            {
                Error.BadUsage("loop");
            }
        }









    }
}

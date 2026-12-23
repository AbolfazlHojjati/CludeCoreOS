using System;
using System.Linq;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        private static int Max_Iteration = 10_000_000;
        private static void loop_engine(double range1, double range2, double jump, string command, string arg)
        {
            try
            {
                int iteration = 0;
                if (range1 < range2 && jump <= 0)
                {
                    Error.LoopIsTerminateToPreventInfinite();
                }
                else if (range1 > range2 && jump >= 0)
                {
                    Error.LoopIsTerminateToPreventInfinite();
                }
                else
                {
                    if (range1 > range2)
                    {
                        for (int i = (int)range1; i >= (int)range2; i += (int)jump)
                        {
                            iteration++;
                            if (iteration > Max_Iteration)
                            {
                                Error.LoopIsTerminateBecauseItertion();
                                return;
                            }
                            string currentArg = arg;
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
                    }
                    else
                    {
                        for (int i = (int)range1; i <= (int)range2; i += (int)jump)
                        {
                            iteration++;
                            if (iteration > Max_Iteration)
                            {
                                Error.LoopIsTerminateBecauseItertion();
                                return;
                            }
                            string currentArg = arg;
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
                    }
                }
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
                int iteration = 0;
                if (range1 < range2 && jump <= 0)
                {
                    Error.LoopIsTerminateToPreventInfinite();
                }
                else if (range1 > range2 && jump >= 0)
                {
                    Error.LoopIsTerminateToPreventInfinite();
                }
                else
                {
                    if (range1 > range2)
                    {
                        for (int i = (int)range1; i >= (int)range2; i = i + (int)jump)
                        {
                            iteration++;
                            if (iteration > Max_Iteration)
                            {
                                Error.LoopIsTerminateBecauseItertion();
                                return;
                            }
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
                    }
                    else
                    {
                        for (int i = (int)range1; i <= (int)range2; i = i + (int)jump)
                        {
                            iteration++;
                            if (iteration > Max_Iteration)
                            {
                                Error.LoopIsTerminateBecauseItertion();
                                return;
                            }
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
                    }
                }
            }
            catch (OverflowException)
            {
                Error.NumberNotLimited();
            }
        }

       
        public static void loop(string input)
        {
            History.Add("loop");
            string[] arg = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (arg.Length == 4)
            {
                try
                {
                    double range1 = Convert.ToDouble(arg[0].Trim());
                    double range2 = Convert.ToDouble(arg[1].Trim());
                    double jump = Convert.ToDouble(arg[2].Trim());
                    if ((int)jump != 0)
                    {
                        loop_engine((int)range1, (int)range2, (int)jump, arg[3].Trim().ToLower());     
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
            else if (arg.Length >= 5)
            {
                try
                {
                    double range1 = Convert.ToDouble(arg[0].Trim());
                    double range2 = Convert.ToDouble(arg[1].Trim());
                    double jump = Convert.ToDouble(arg[2].Trim());
                    if ((int)jump != 0)
                    {
                        string arg_command = "";
                        for (int i = 4; i < arg.Length; i++)
                        {
                            arg_command += arg[i].Trim() + " ";
                        }
                        loop_engine((int)range1, (int)range2, (int)jump, arg[3].Trim().ToLower(), arg_command);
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








    }
}

using System;
using System.Collections.Generic;

namespace Torch
{
    public class Loop : Core
    {
        private static int Max_Iteration = 100_000_000;
        public static void MakeLoop(string input, int loop_start, List<string> code, int max_length, string program_name)
        {
            int loop_end = 0;
            try
            {
                input = input.Trim();
                if (input.EndsWith(")"))
                {
                    input = input.Remove(input.Length - 1);
                    if (!Is_Value_Empty(input))
                    {
                        string[] args = input.Split(':');
                        if (args.Length == 3)
                        {
                            if (args[0].Trim().StartsWith("$"))
                            {
                                args[0] = args[0].Substring(1);
                                if (List_Var.Contains(args[0].Trim()))
                                {
                                    string variable = args[0].Trim();
                                    string check_for_set_variable = Replace_Variable_With_Value("$" + variable);
                                    double range = Convert.ToDouble(Replace_Variable_With_Value(args[1].Trim()));
                                    double adder_num = Convert.ToDouble(Replace_Variable_With_Value(args[2].Trim()));
                                    if ((int)adder_num != 0)
                                    {
                                        bool found = false;
                                        for (int i = loop_start; i < max_length; i++)
                                        {
                                            if (code[i].Trim() == "end.loop")
                                            {
                                                loop_end = i;
                                                found = true;
                                                break;
                                            }
                                        }
                                        if (found)
                                        {
                                            List<string> loop_code = new List<string>();
                                            loop_code.Add("");
                                            for (int t = loop_start + 1; t < loop_end; t++)
                                            {
                                                if (code[t].TrimStart().StartsWith("fn"))
                                                {
                                                    Error.Show(Error.Message.CantCreateMethodInLoop);
                                                    break;
                                                }
                                                else
                                                {
                                                    loop_code.Add(code[t].TrimStart() + "\n");
                                                }
                                            }
                                            SetUp_Loop_RunTime(variable, (int)range, (int)adder_num, loop_code, "loop-" + program_name);
                                        }
                                        else
                                        {
                                            Error.Show(Error.Message.LoopDontHaveEnd);

                                        }
                                    }
                                    else
                                    {
                                        Error.Show(Error.Message.NumberLimit);
                                    }
                                }
                                else
                                {
                                    Error.Show(Error.Message.VariableNotFound);
                                }
                            }
                            else
                            {
                                Error.Show(Error.Message.EnterVariableForLoop);
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.NotEnoughArgEntered);
                        }
                    }
                    else
                    {
                        Error.Show(Error.Message.Syntax);
                    }
                }
                else
                {
                    Error.Show(Error.Message.Syntax);
                }
            }
            catch (FormatException)
            {
                Error.Show(Error.Message.EnterNumber);
            }
            RunTimeEnvironment.line_cache = loop_end;
        }



        private static void SetUp_Loop_RunTime(string var_name, int range, int adder, List<string> loop_code, string program_name)
        {
            double start_number = Convert.ToDouble(Replace_Variable_With_Value("$" + var_name));
            int i = (int)start_number;
            long iteration = 0;
            if (i == range)
            {
                loop_code[0] = ("$" + var_name + " = " + i);
                RunTimeEnvironment.Loop_RunTime(loop_code.Count, loop_code, program_name);
                loop_code[0] = "";
            }
            else
            {
                if (i < range && adder <= 0)
                {
                    Error.Show(Error.Message.LoopIsTerminateToPreventInfinite);
                }
                else if (i > range && adder >= 0)
                {
                    Error.Show(Error.Message.LoopIsTerminateToPreventInfinite);
                }
                else
                {
                    if (i <= range)
                    {
                        for (; i <= range; i += adder)
                        {
                            iteration++;
                            if (iteration > Max_Iteration)
                            {
                                Error.Show(Error.Message.LoopIsTerminateBecauseItertion);
                                return;
                            }
                            loop_code[0] = ("$" + var_name + " = " + i);
                            RunTimeEnvironment.Loop_RunTime(loop_code.Count, loop_code, program_name);
                            loop_code[0] = "";
                        }
                    }
                    else
                    {
                        for (; i >= range; i += adder)
                        {
                            iteration++;
                            if (iteration > Max_Iteration)
                            {
                                Error.Show(Error.Message.LoopIsTerminateBecauseItertion);
                                return;
                            }
                            loop_code[0] = ("$" + var_name + " = " + i);
                            RunTimeEnvironment.Loop_RunTime(loop_code.Count, loop_code, program_name);
                            loop_code[0] = "";
                        }
                    }
                }
            }
        }






        
    }
}

using System;
using System.Collections.Generic;

namespace Torch
{
    public class Loop : Core
    {
        public static Dictionary<string, string> UsedVariable = new Dictionary<string, string>();
        private static int Max_Iteration = 100_000_000;
        public static void MakeLoop(string input, int loop_start, List<string> code, int max_length, string program_name, bool inMethod, string program_address, int startNumberFotCoreLine)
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
                                if (VariableEngine.Variable_Memory.ContainsKey(args[0].Trim()))
                                {
                                    string variable = args[0].Trim();
                                    string check_for_set_variable = Replace_Variable_With_Value("$" + variable);
                                    double range = Convert.ToDouble(Replace_Variable_With_Value(args[1].Trim()));
                                    double adder_num = Convert.ToDouble(Replace_Variable_With_Value(args[2].Trim()));
                                    if ((int)adder_num != 0)
                                    {
                                        bool found = false;
                                        uint depth = 0;
                                        for (int i = loop_start; i < max_length; i++)
                                        {                                           
                                            if (code[i].Trim().StartsWith("loop("))
                                            {
                                                depth++;
                                            }
                                            if (code[i].Trim() == "end.loop")
                                            {
                                                depth--;
                                            }
                                            if (depth == 0)
                                            {
                                                loop_end = i;
                                                found = true;
                                                break;
                                            }    
                                        }
                                        if (found)
                                        {
                                            int check2 = 0;
                                            List<string> loop_code = new List<string>();
                                            loop_code.Add("");
                                            for (int t = loop_start + 1; t < loop_end; t++)
                                            {
                                                if (code[t].TrimStart().StartsWith("fn"))
                                                {
                                                    check2++;
                                                    UsedVariable.Clear();
                                                    Error.Show(Error.Message.CantCreateMethodInLoop);
                                                    break;
                                                }
                                                else
                                                {
                                                    loop_code.Add(code[t].TrimStart() + "\n");
                                                }
                                            }
                                            if (check2 == 0)
                                            {
                                                SetUp_Loop_RunTime(variable, (int)range, (int)adder_num, loop_code, "loop-" + program_name, inMethod, program_address, startNumberFotCoreLine);
                                            }
                                        }
                                        else
                                        {
                                            UsedVariable.Clear();
                                            Error.Show(Error.Message.LoopDontHaveEnd);
                                        }
                                    }
                                    else
                                    {
                                        UsedVariable.Clear();
                                        Error.Show(Error.Message.NumberLimit);
                                    }
                                }
                                else
                                {
                                    UsedVariable.Clear();
                                    Error.Show(Error.Message.VariableNotFound);
                                }
                            }
                            else
                            {
                                UsedVariable.Clear();
                                Error.Show(Error.Message.EnterVariableForLoop);
                            }
                        }
                        else
                        {
                            UsedVariable.Clear();
                            Error.Show(Error.Message.NotEnoughArgEntered);
                        }
                    }
                    else
                    {
                        UsedVariable.Clear();
                        Error.Show(Error.Message.Syntax);
                    }
                }
                else
                {
                    UsedVariable.Clear();
                    Error.Show(Error.Message.Syntax);
                }
            }
            catch (FormatException)
            {
                UsedVariable.Clear();
                Error.Show(Error.Message.EnterNumber);
            }
            RunTimeEnvironment.line_cache = loop_end;
        }



        private static void SetUp_Loop_RunTime(string var_name, int range, int adder, List<string> loop_code, string program_name, bool inMethod, string program_address, int startNumberFotCoreLine)
        {
            double start_number = Convert.ToDouble(Replace_Variable_With_Value("$" + var_name));
            if (UsedVariable.ContainsKey(var_name)) { }
            else
            {
                UsedVariable.Add(var_name, range.ToString());
            }
            loop_code.Add("");
            Variable var = VariableEngine.Variable_Memory[var_name];
            int i = (int)start_number;
            long iteration = 0;
            if (i == range)
            {
                var.Value = i.ToString();
                RunTimeEnvironment.SmallCode_RunTime(loop_code.Count, loop_code, program_name, inMethod, program_address, startNumberFotCoreLine);
                var.Value = start_number.ToString();
            }
            else
            {
                if (i < range && adder <= 0)
                {
                    UsedVariable.Clear();
                    Error.Show(Error.Message.LoopIsTerminateToPreventInfinite);
                }
                else if (i > range && adder >= 0)
                {
                    UsedVariable.Clear();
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
                                UsedVariable.Clear();
                                Error.Show(Error.Message.LoopIsTerminateBecauseItertion);
                                return;
                            }
                            var.Value = i.ToString();
                            RunTimeEnvironment.SmallCode_RunTime(loop_code.Count, loop_code, program_name, inMethod, program_address, startNumberFotCoreLine);
                            var.Value = start_number.ToString();
                        }
                    }
                    else
                    {
                        for (; i >= range; i += adder)
                        {
                            iteration++;
                            if (iteration > Max_Iteration)
                            {
                                UsedVariable.Clear();
                                Error.Show(Error.Message.LoopIsTerminateBecauseItertion);
                                return;
                            }
                            var.Value = i.ToString();
                            RunTimeEnvironment.SmallCode_RunTime(loop_code.Count, loop_code, program_name, inMethod, program_address, startNumberFotCoreLine);
                            var.Value = start_number.ToString();
                        }
                    }
                }
            }
        }


        public static void ResetUsedVariable()
        {
            foreach (var variable in Loop.UsedVariable)
            {
                if (VariableEngine.Variable_Memory.ContainsKey(variable.Key))
                {
                    Variable var = VariableEngine.Variable_Memory[variable.Key];
                    var.Value = variable.Value;
                }
            }
            Loop.UsedVariable.Clear();
        }



        
    }
}

using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;

namespace Torch
{
    public class Method
    {
        public string Name;
        public List<string> Codes;
        public bool IsGetArg;
        public int ArgsCount;
        public string[] Args;
    }
    public class MethodEngine : Core
    {
        public static Dictionary<string, Method> Method_Memory;       

        public static void MakeMethod(string input, List<string> code, int i, int max_length)
        {
            int method_end = 0;
            input = input.Trim().Substring(3);    
            var match = Regex.Match(input.Trim(), @"^([a-zA-Z_]+(?:\.[a-zA-Z_]+)*)\((.*)\)$");
            if (match.Success)
            {
                string name = match.Groups[1].Value.Trim();
                string arg = "";
                bool is_get_arg = false;
                string[] args = { "" };
                if (Is_Value_Empty(match.Groups[2].Value)) { }
                else
                {
                    arg = match.Groups[2].Value.Trim();
                    is_get_arg = true;
                    args = arg.Split(',');
                    for (int w = 0; w < args.Length; w++)
                    {
                        args[w] = args[w].Trim();
                    }
                }
                if (Scan_Name_For_Special_Char(name) == false && name.Contains(" ") == false && Is_Value_Empty(name) == false)
                {
                    if (Method_Memory.ContainsKey(name))
                    {
                        Error.Show(Error.Message.MethodAlreadyExist);
                    }
                    else
                    {
                        if (!RunTimeEnvironment.ReservedMethods.Contains(name) && !Core.Optional_ReservedMethod().Contains(name))
                        {
                            int method_start = i;
                            int check = 0;
                            for (int j = i; j < max_length; j++)
                            {
                                if (code[j].Trim() == "end.fn")
                                {
                                    method_end = j;
                                    check++;
                                    break;
                                }
                            }
                            if (check == 1)
                            {
                                List<string> method_code = new List<string>();
                                for (int t = method_start + 1; t < method_end; t++)
                                {
                                    if (code[t].TrimStart().StartsWith("fn"))
                                    {
                                        Error.Show(Error.Message.CantCreateMethodInMethod);
                                        check++;
                                        break;
                                    }
                                    else if (code[t].TrimStart().StartsWith(@"@" + name + "("))
                                    {
                                        Error.Show(Error.Message.MethodSelfInvocation);
                                        check++;
                                        break;
                                    }
                                    else
                                    {
                                        method_code.Add(code[t].TrimStart() + "\n");
                                    }
                                }
                                if (check == 1)
                                {
                                    if (is_get_arg == true)
                                    {
                                        int ok_args = 0;
                                        foreach (var item in args)
                                        {
                                            if (item.StartsWith("$"))
                                            {
                                                string var_name = item.Substring(1);
                                                if (VariableEngine.Variable_Memory.ContainsKey(var_name))
                                                {
                                                    ok_args++;
                                                }
                                                else
                                                {
                                                    Error.Show(Error.Message.VariableNotFound);
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                Error.Show(Error.Message.EnterVariableForMethod);
                                                break;
                                            }
                                        }
                                        if (ok_args == args.Length)
                                        {
                                            Method method = new Method
                                            {
                                                Name = name,
                                                Codes = method_code,
                                                IsGetArg = true,
                                                ArgsCount = ok_args,
                                                Args = args
                                            };
                                            Method_Memory[name] = method;
                                        }
                                    }
                                    else
                                    {
                                        Method method = new Method
                                        {
                                            Name = name,
                                            Codes = method_code,
                                        };
                                        Method_Memory[name] = method;
                                    }
                                }
                            }
                            else
                            {
                                Error.Show(Error.Message.MethodDontHaveEnd);
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.MethodNameIsReserved);
                        }
                    }
                }
                else
                {
                    Error.Show(Error.Message.NamingProblem);
                }
            }
            else
            {
                Error.Show(Error.Message.Syntax);
            }
            RunTimeEnvironment.line_cache = method_end;
        }

        public static void UseMethod_RunTime(string input, string program_address)
        {
            var match = Regex.Match(input.Trim(), @"^([a-zA-Z_]+(?:\.[a-zA-Z_]+)*)\((.*)\)$");
            if (match.Success)
            {
                string name = match.Groups[1].Value.Trim();
                string[] args = { "" };
                if (MethodEngine.Method_Memory.Keys.Contains(name))
                {
                    Method method = MethodEngine.Method_Memory[name];
                    if (method.IsGetArg == true)
                    {
                        if (Is_Value_Empty(match.Groups[2].Value))
                        {
                            Error.Show(Error.Message.MethodNeedArgButNotEntered);
                        }
                        else
                        {
                            args = match.Groups[2].Value.Split(',');
                            if (args.Length == method.ArgsCount)
                            {
                                int check = 0;
                                for (int i = 0; i < args.Length; i++)
                                {
                                    args[i] = Replace_Variable_With_Value(args[i]);
                                    if (Is_Value_Empty(args[i]))
                                    {
                                        check++;
                                        break;
                                    }
                                }
                                if (check == 0)
                                {
                                    List<string> codes = new List<string>();
                                    for (int i = 0; i < args.Length; i++)
                                    {
                                        codes.Add(method.Args[i] + " = " + args[i]);
                                    }
                                    codes.AddRange(method.Codes);
                                    if (MethodRunTime_Stack.Contains(method.Name.Trim())) { Error.Show(Error.Message.ExecutionTerminatedInfLoop); }
                                    else
                                    {
                                        MethodRunTime_Stack.Push(method.Name.Trim());
                                        if (RunTimeEnvironment.program_name_ == "shell")
                                        {
                                            RunTimeEnvironment.Run(codes.Count, codes, true, "shell", program_address, method.ArgsCount);
                                        }
                                        else
                                        {
                                            RunTimeEnvironment.Run(codes.Count, codes, true, method.Name.Trim(), program_address, method.ArgsCount);
                                        }
                                    }
                                }
                                else
                                {
                                    Error.Show(Error.Message.ValueIsEmpty);
                                }
                            }
                            else
                            {
                                Error.Show(Error.Message.NotEnoughArgEntered);
                            }
                        }
                    }
                    else
                    {
                        if (Is_Value_Empty(match.Groups[2].Value))
                        {
                            if (MethodRunTime_Stack.Contains(method.Name.Trim())) { Error.Show(Error.Message.ExecutionTerminatedInfLoop); }
                            else
                            {
                                MethodRunTime_Stack.Push(method.Name.Trim());
                                if (RunTimeEnvironment.program_name_ == "shell")
                                {
                                    RunTimeEnvironment.Run(method.Codes.Count, method.Codes, true, "shell", program_address, 0);
                                }
                                else
                                {
                                    RunTimeEnvironment.Run(method.Codes.Count, method.Codes, true, method.Name.Trim(), program_address, 0);
                                }
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.MethodDontNeedArgButEntered);
                        }
                    }
                }
                else
                {
                    Error.Show(Error.Message.MethodNotFound);
                }
            }
            else
            {
                Error.Show(Error.Message.Syntax);
            }
        }

        public static void ForPassMethod(List<string> code, int i, int max_length)
        {
            int method_end = 0;         
            int method_start = i;
            for (int j = i; j < max_length; j++)
            {
                if (code[j].Trim() == "end.fn")
                {
                    method_end = j;
                    break;
                }
            }
            RunTimeEnvironment.line_cache = method_end;
        }






    }
}
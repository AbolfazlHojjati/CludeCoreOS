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
            var match = Regex.Match(input.Trim(), @"^([a-zA-Z]+(?:\.[a-zA-Z]+)*)\((.*)\)$");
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
                }
                if (Scan_Name_For_Special_Char(name) == false && name.Contains(" ") == false && Is_Value_Empty(name) == false)
                {
                    if (MethodEngine.Method_Memory.ContainsKey(name))
                    {
                        Console.WriteLine("error method already exist");///////////////////////fix this error really bad
                    }
                    else
                    {
                        int method_start = i;
                        sbyte check = 0;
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
                                    Console.WriteLine("error method contain other method");
                                    check++;
                                    break;
                                }
                                else if (code[t].TrimStart().StartsWith(@"@" + name + "("))
                                {
                                    Console.WriteLine("error cant recall self method in self");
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
                                    sbyte ok_args = 0;
                                    foreach (var item in args)
                                    {
                                        if (item.StartsWith("$"))
                                        {
                                            string var_name = item.Substring(1);
                                            if (List_Var.Contains(var_name))
                                            {
                                                ok_args++;
                                            }
                                            else
                                            {
                                                Console.WriteLine("error var not found for arg");
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("error enter var for method args");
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
                            Console.WriteLine("error method have not end");
                            ///////////////////////fix this error really bad
                        }
                    }
                }
                else
                {
                    Console.WriteLine("error naming");
                    ///////////////////////fix this error really bad
                }
            }
            else
            {
                Console.WriteLine("error syntax 8");
                ///////////////////////fix this error really bad
            }
            i_methodline_end = method_end;
        }

        public static void UseMethod_RunTime(string input)
        {
            input = input.Substring(1);
            var match = Regex.Match(input.Trim(), @"^([a-zA-Z]+(?:\.[a-zA-Z]+)*)\((.*)\)$");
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
                            Console.WriteLine("error method need arg but not entered");
                        }
                        else
                        {
                            args = match.Groups[2].Value.Split(',');
                            if (args.Length == method.ArgsCount)
                            {
                                sbyte check = 0;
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
                                    RunTimeEnvironment.Run(codes.Count, codes, true);
                                }
                                else
                                {
                                    Console.WriteLine("error value for arg is empty");
                                }
                            }
                            else
                            {
                                Console.WriteLine("error not enough arg entered");
                            }
                        }
                    }
                    else
                    {
                        if (Is_Value_Empty(match.Groups[2].Value))
                        {
                            RunTimeEnvironment.Run(method.Codes.Count, method.Codes, true);
                        }
                        else
                        {
                            Console.WriteLine("error method dont need arg but arg entered");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("error method not found");
                }
            }
            else
            {
                Console.WriteLine("error syntax 23");
            }
        }








    }
}
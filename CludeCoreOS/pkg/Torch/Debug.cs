using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Torch
{
    public class Debug : Core
    {
        public static void debug(int max_lenght, string address)
        {
            if (Required_GetCurrentAddress == null)
            {
                Error.Show(Error.Message.CallbackNotInitialized);
            }
            else
            {
                Console.WriteLine();
                YellowColor();
                string name = RunTimeEnvironment.program_name_;
                Console.WriteLine("torch_version=" + Torch_Version);
                if (name != "shell")
                {
                    Console.WriteLine("script_runpath=" + address);
                }
                Console.WriteLine("script_name=" + name);
                Console.WriteLine("working_address=" + Required_GetCurrentAddress());
                if (name != "shell") 
                {
                    try
                    {
                        FileInfo info = new FileInfo(address);
                        long filesize = info.Length;
                        string size_formate = " Byte";
                        if (filesize > 1024 && filesize < 1000000)
                        {
                            filesize = filesize / 1024;
                            size_formate = " KB";
                        }
                        if (filesize >= 1000000)
                        {
                            filesize = filesize / (1024 * 1024);
                            size_formate = " MB";
                        }
                        Console.WriteLine("script_size=" + filesize + size_formate);
                    }
                    catch (Exception) { }
                }
                long bytes = Process.GetCurrentProcess().WorkingSet64;
                Console.WriteLine("memory_usage=" + (bytes / 1024 / 1024) + " MB");
                if (name != "shell")
                { 
                    Console.WriteLine("script_lines=" + max_lenght);
                    try
                    {
                        TorchSecurity security = TorchSecurity.SecurityScan(address);
                        int cs_level = security.securityLevel;
                        string cs_result = security.securityResult;
                        Console.WriteLine("security_level=" + cs_level);
                        if (cs_level >= 1)
                        {
                            Console.WriteLine("security_result=This File Can Be Dangerous Because: Can " + cs_result);
                        }
                        else
                        {
                            Console.WriteLine("security_result=This File Is Safe.");
                        }
                    }
                    catch (Exception) { }
                }
                if (!RunTimeEnvironment.InMethodStatus)
                {
                    Console.WriteLine("variable_counts=" + VariableEngine.Global_Variable_Memory.Count);
                }
                else
                {
                    Console.WriteLine("variable_counts=" + (VariableEngine.Global_Variable_Memory.Count + VariableEngine.CurrentLocals().Count()));
                }
                if (!RunTimeEnvironment.InMethodStatus)
                {
                    if (VariableEngine.Global_Variable_Memory.Count != 0)
                    {
                        Console.WriteLine();
                        foreach (var var in VariableEngine.Global_Variable_Memory)
                        {
                            Console.WriteLine("variable=[global][" + var.Value.Name + "=" + var.Value.Value + "][" + var.Value.Type.ToString().ToLower() + "][" + var.Value.IsSet + "]");
                        }
                    }
                }
                else
                {
                    if (VariableEngine.Global_Variable_Memory.Count != 0)
                    {
                        Console.WriteLine();
                        foreach (var var in VariableEngine.Global_Variable_Memory)
                        {
                            Console.WriteLine("variable=[global][" + var.Value.Name + "=" + var.Value.Value + "][" + var.Value.Type.ToString().ToLower() + "][" + var.Value.IsSet + "]");
                        }
                    }
                    if (VariableEngine.Local_Variable_Memory.Count != 0)
                    {
                        Console.WriteLine();
                        foreach (var var in VariableEngine.CurrentLocals())
                        {
                            Console.WriteLine("variable=[local][" + var.Name + "=" + var.Value + "][" + var.Type.ToString().ToLower() + "][" + var.IsSet + "]");
                        }
                    }
                }
                if (MethodEngine.Method_Memory.Count != 0)
                {
                    Console.WriteLine();
                    foreach (var method in MethodEngine.Method_Memory)
                    {
                        if (method.Value.IsGetArg)
                        {
                            string args = "";
                            foreach (var arg in method.Value.ArgsName)
                            {
                                args += arg + "|";
                            }
                            args = args.Remove(args.Length - 1, 1);
                            Console.WriteLine("method=[" + method.Value.Name + "][For See Method Source Use '.debug." + method.Value.Name + ";'][" + args + "]");

                        }
                        else
                        {
                            Console.WriteLine("method=[" + method.Value.Name + "][For See Method Source Use '.debug." + method.Value.Name + ";']");
                        }
                    }
                }
                Console.ResetColor();
                Console.WriteLine();
            }
        }


        public static void Debug_ForMethodCode(string input)
        {           
            input = input.Substring(7);
            if (input.EndsWith(";"))
            {
                input = input.Remove(input.Length - 1,1);
                if (MethodEngine.Method_Memory.ContainsKey(input))
                {
                    Console.WriteLine();
                    YellowColor();
                    var method = MethodEngine.Method_Memory[input];
                    string args = "";
                    if (method.IsGetArg)
                    {
                        foreach (var arg in method.ArgsName)
                        {
                            args += arg + ",";
                        }
                        args = args.Remove(args.Length - 1, 1); 
                    }
                    List<string> codes = new List<string>();
                    string argResult = "";
                    if (method.ArgsCount != 0)
                    {
                        for (int i = 0; i < method.ArgsCount; i++)
                        {
                            argResult += method.ArgsType[i] + " " + method.ArgsName[i] + ",";
                        }
                        argResult = argResult.Remove(argResult.Length - 1, 1);
                    }
                    codes.Add("fn " + method.Name + "(" + argResult + ")");
                    codes.AddRange(method.Codes);
                    codes[codes.Count-1] = codes[codes.Count-1] + "end.fn";                    
                    foreach (var code in codes)
                    {
                        if (code.Trim() == "") { }
                        else
                        {
                            Console.WriteLine(code);
                        }
                    }
                    Console.ResetColor();
                    Console.WriteLine();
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

        public static void Trace(string input)
        {
            string text = input.Trim();
            if (!TraceOn || text == "" || text.StartsWith("#")) return; 
            YellowColor();
            Console.WriteLine("["+Core.Line+"] "+ text);
            Console.ResetColor();
            StandardLibrary.color_bg_set();
            StandardLibrary.color_fg_set();
        }
        public static void Assert(string boolean)
        {
            if (Is_Value_Empty(boolean)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                boolean = Replace_Variable_With_Value(boolean.Trim()).Trim();
                if (boolean == "true" || boolean == "false")
                {
                    if (boolean == "false")
                    {
                        Error.Show(Error.Message.AssertionFailed);
                    }
                }
                else
                {
                    Error.Show(Error.Message.VariableFormat);
                }
            }
        }





















        private static void YellowColor()
        {
            switch (Core.color_bg_value)
            {
                case "yellow":
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
            }
        }















    }
}

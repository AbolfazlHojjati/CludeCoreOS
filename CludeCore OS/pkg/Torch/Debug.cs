using System;
using System.IO;
using System.Diagnostics;

using CludeCoreOS;
using System.Collections.Generic;

namespace Torch
{
    public class Debug : Core
    {
        public static void debug(int max_lenght)
        {
            Console.WriteLine();
            YellowColor();
            string name = RunTimeEnvironment.program_name_;
            Console.WriteLine("torch_version=" + Torch_Version);
            if (name == "shell") { }
            else
            {
                Console.WriteLine("script_runpath=" + Address + name);
            }
            Console.WriteLine("script_name=" + name);
            Console.WriteLine("working_address=" + Address);
            if (name == "shell") { }
            else
            {
                try
                {
                    FileInfo info = new FileInfo(Address + Path.GetFileName(name));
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
            if (name == "shell") { }
            else
            {
                Console.WriteLine("script_lines=" + max_lenght);
                try {
                    string output = "";
                    output = Security.Torch_SecurityScan(name, false);
                    string[] args = output.Split('|');
                    string cs_level = args[0];
                    string cs_result = args[1];
                    Console.WriteLine("security_level=" + cs_level);
                    if (Convert.ToInt32(cs_level) >= 1)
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
            Console.WriteLine("variable_counts=" + VariableEngine.Variable_Memory.Count);
            if (VariableEngine.Variable_Memory.Count != 0)
            {
                Console.WriteLine();
                foreach (var var in VariableEngine.Variable_Memory)
                {
                    Console.WriteLine("variable=[" + var.Value.Name + "=" + var.Value.Value + "][" + var.Value.Type.ToString().ToLower() + "][" + var.Value.IsSet + "]");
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
                        foreach (var arg in method.Value.Args)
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
                        foreach (var arg in method.Args)
                        {
                            args += arg + ",";
                        }
                        args = args.Remove(args.Length - 1, 1); 
                    }
                    List<string> codes = new List<string>();
                    codes.Add("fn " + method.Name + "(" + args + ")");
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

        private static void YellowColor()
        {
            if (RunTimeEnvironment.program_name_ == "shell")
            {
                switch (CludeCoreOS.Kernel.ColorCH)
                {
                    case "yellow":
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                }
            }
            else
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
}

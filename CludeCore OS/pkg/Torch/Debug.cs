using System;
using System.IO;
using System.Diagnostics;

using CludeCoreOS;

namespace Torch
{
    public class Debug : Core
    {
        public static void debug(int max_lenght)
        {
            Console.WriteLine();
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
                string space = "";
                foreach (var var in VariableEngine.Variable_Memory)
                {
                    for (int i = 0; i < 18 - (var.Value.Type.ToString().Length + var.Value.IsSet.ToString().Length + 4); i++)
                    {
                        space += " ";
                    }
                    Console.WriteLine("variable=[" + var.Value.Type.ToString().ToLower() + "][" + var.Value.IsSet + "]" + space + var.Value.Name + "=" + var.Value.Value);
                    space = "";
                }
            }
            Console.ResetColor();
            Console.WriteLine();
        }




















    }
}

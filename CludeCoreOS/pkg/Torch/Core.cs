using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Torch
{
    public class Core
    {
        public const string Torch_Version = "0.9.10";

        public static Stack<string> MethodRunTime_Stack = new Stack<string>();
        public static string Line = "0";
        public static bool OffSystem = false;
        public const string Extention = ".tch";

        public static string[] Special_Char_List = new string[] { "!", "`", "~", "@", "#", "$", "%", "^", "&", "*", "(", ")", "-", "=", "+", "/", @"\", "|", "]", "[", "}", "{", "'", "\"", ";", ":", "?", ".", ",", ">", "<" };
        public static string[] Color_List = new string[] { "darkblue", "darkcyan", "darkgray", "darkgreen", "darkmagenta", "darkred", "darkyellow", "blue", "cyan", "gray", "green", "magenta", "red", "white", "yellow", "random" };

        public static string color_fg_value = "not";
        public static string color_bg_value = "not";
        public static bool color_fg_is_random = false;
        public static bool color_bg_is_random = false;

        public static Func<string> GetCurrentAddress;
        public static Action<string> ShellCommandNotFound;
        public static Func<string[]> GetShellRules;
        public static Action<string> ExecuteShell;

        public static void Run_File(string address)
        {
            address = address.Trim();
            if (File.Exists(address))
            {
                if (address.Trim().EndsWith(Core.Extention))
                {
                    List<string> code = new List<string>();
                    code.AddRange(File.ReadAllLines(address));
                    Core.Torch_init();
                    RunTimeEnvironment.Run(code.Count, code, false, Path.GetFileName(address), address, 0);
                }
                else
                {
                    Error.Show(Error.Message.FormatNotSupported);
                }
            }
            else
            {
                Error.Show(Error.Message.FileNotFound);
            }
        }       
        public static void DisplayInfo()
        {
            Console.WriteLine("Torch Programming Language v{0} For CludeCore Release In 2026/6/1. For See Torch Language Specification Enter 'torch spec'.", Torch_Version);
        }
        public static string Torch_Specification(string address)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            Stream stream = assembly.GetManifestResourceStream(address.Trim());
            StreamReader reader = new StreamReader(stream);
            string text = reader.ReadToEnd();
            reader.Close();
            stream.Close();
            return text;
        }
        public static void MemoryReset()
        {
            VariableEngine.Variable_Memory = new Dictionary<string, Variable>();
            MethodEngine.Method_Memory = new Dictionary<string, Method>();          
        }
        public static void UserMethodMemoryReset()
        {
            foreach (var method in MethodEngine.Method_Memory)
            {
                if (RunTimeEnvironment.Methods.ContainsKey(method.Value.Name))
                {
                    RunTimeEnvironment.Methods.Remove(method.Value.Name);
                }
            }
        }
        public static void Exit_Protecol()
        {
            UserMethodMemoryReset();
            function_class.color_clear("");
            MemoryReset();
            OffSystem = false;
            Line = "0";
        }        
        public static void Torch_init()
        {
            OffSystem = false;
            Line = "0";
            MemoryReset();
            color_fg_value = "not";
            color_bg_value = "not";
            color_fg_is_random = false;
            color_bg_is_random = false;
        }

        public static string Replace_Variable_With_Value(string value)//RVWV
        {
            if (value.Contains(@"\n"))
            {
                value = value.Replace(@"\n", "\n");
            }
            if (value.Contains(@"$pwd"))
            {
                if (GetCurrentAddress == null)
                {
                    Error.Show(Error.Message.CallbackNotInitialized);
                }
                else
                {
                    value = value.Replace(@"$pwd", GetCurrentAddress());
                }
            }
            foreach (var variable in VariableEngine.Variable_Memory.OrderByDescending(p => p.Key.Length))
            {
                if (value.Contains("$" + variable.Key))
                {
                    Variable var = variable.Value;
                    if (!var.IsSet)
                    {
                        Error.Show(Error.Message.NotSetVariableIsUsed);
                        break;
                    }
                    else
                    {
                        value = value.Replace("$" + variable.Key, var.Value);
                    }
                }
            }          
            return value;
        }
        public static bool Is_Value_Empty(string value)
        {
            if (value.Trim() == "") { return true; } else { return false; }
        }

        public static Variable.Types GetVariableType(string name)
        {
            Variable var = VariableEngine.Variable_Memory[name];
            return var.Type;
        }       
        public static bool Scan_Name_For_Special_Char(string name)
        {
            int check = 0;

            if (!(name.Trim('_').Length > 0))
            {
                check++;
            }

            foreach (var item in Special_Char_List)
            {
                if (name.Contains(item))
                {
                    check++;
                }               
            }

            double num;
            bool flag = double.TryParse(name, out num);
            if (flag == true) { check++; }

            if (check == 0) { return false; } else { return true; }
        }

        public static string AddressGenerator(string name)
        {
            name = Replace_Variable_With_Value(name.Trim());
            if (Path.IsPathRooted(name))
            {
                return Path.GetFullPath(name).Trim();
            }
            else
            {
                if (GetCurrentAddress == null)
                {
                    Error.Show(Error.Message.CallbackNotInitialized);
                    return "?";
                }
                else
                {
                    return Path.GetFullPath(Path.Combine(GetCurrentAddress(), name)).Trim();
                }                
            }
        }
       


    }
}

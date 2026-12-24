using CludeCoreOS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Torch
{
    public class Core : Kernel
    {
        public static Stack<string> MethodRunTime_Stack = new Stack<string>();
        public static string Line = "0";
        public static bool OffSystem = false;
        private const string Extention = ".tch";

        public static string[] Special_Char_List = new string[] { "!", "`", "~", "@", "#", "$", "%", "^", "&", "*", "(", ")", "-", "=", "+", "/", @"\", "|", "]", "[", "}", "{", "'", "\"", ";", ":", "?", ".", ",", ">", "<" };

        public static string color_fg_value = "not";
        public static string color_bg_value = "not";
        public static bool color_fg_is_random = false;
        public static bool color_bg_is_random = false;

        public static void Start(string filename, bool startup)
        {
            try
            {
                string address = "";
                if (startup == true)
                {
                    address = Kernel.breakrc_Address;
                    filename = "breakrc.tch";
                }
                else
                {
                    address = Kernel.Address + filename.Trim();
                }
                string[] args = filename.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (args.Length == 1)
                {
                    if (filename.Trim().ToLower() == "new")
                    {
                        Torch_init();
                    }
                    else if(filename.Trim().ToLower() == "spec")
                    {
                        Torch_Specification();
                    }
                    else if (File.Exists(address))
                    {
                        if (filename.Trim().EndsWith(Extention))
                        {
                            if (Kernel.IsFileSizeValid(address, 2))
                            {
                                List<string> code = new List<string>();
                                code.AddRange(File.ReadAllLines(address));
                                if (high_security_switch == "on")
                                {
                                    string scan = Torch.Security.Torch_SecurityScan(filename, startup);
                                    string[] parts = scan.Split('|');
                                    int securityLevel = Convert.ToInt32(parts[0]);
                                    if (securityLevel == 0)
                                    {
                                        Torch_init();
                                        RunTimeEnvironment.Run(code.Count, code, false, filename.Trim(), address, 0);
                                    }
                                    else
                                    {
                                        string result_text = "";
                                        result_text = parts[1].Trim();
                                        int index = result_text.Trim().LastIndexOf(",");
                                        result_text = result_text.Remove(index);
                                        result_text += ".";
                                        CludeCoreOS.Error.ScriptHighSecurityError(result_text);
                                    }
                                }
                                else
                                {
                                    Torch_init();
                                    RunTimeEnvironment.Run(code.Count, code, false, filename.Trim(), address, 0);
                                }
                            }
                            else
                            {
                                CludeCoreOS.Error.FileIsSoBig();
                            }
                        }
                        else
                        {
                            CludeCoreOS.Error.FormatNotSupported();
                        }
                    }
                    else
                    {
                        CludeCoreOS.Error.FileNotFound(filename.Trim());
                    }
                }
                else if (args.Length == 2)
                {
                    if (args[0].Trim().ToLower() == "help")
                    {
                        switch (args[1].Trim().ToLower())
                        {
                            default:
                                Help.Show_Method(args[1].Trim().ToLower());
                                break;
                            case "byname":
                                Help.Show_All_Method_ByName();
                                break;
                            case "bygroup":
                                Help.Show_All_Method_ByGroup();
                                break;
                        }
                    }
                    else if (args[0].Trim().ToLower() == "startup")
                    {
                        if (args[1].Trim().ToLower() == "reset")
                        {
                            Kernel.RemoveReadOnly(breakrc_Address);
                            File.Delete(breakrc_Address);
                            File.WriteAllText(breakrc_Address, "");
                        }
                        else
                        {
                            if (File.Exists(Kernel.Address + args[1].Trim()))
                            {
                                if (args[1].Trim().EndsWith(Extention))
                                {
                                    Kernel.RemoveReadOnly(breakrc_Address);
                                    File.WriteAllText(breakrc_Address, "");
                                    List<string> text = new List<string>();
                                    text.AddRange(File.ReadAllLines(Kernel.Address + args[1].Trim()));
                                    int length = text.Count;
                                    for (int i = 0; i < length; i++)
                                    {
                                        File.AppendAllText(breakrc_Address, text[i] + "\n");
                                    }
                                }
                                else
                                {
                                    CludeCoreOS.Error.FormatNotSupported();
                                }
                            }
                            else
                            {
                                CludeCoreOS.Error.FileNotFound(args[1].Trim());
                            }
                        }
                    }
                    else
                    {
                        CludeCoreOS.Error.BadUsage("Torch");
                    }
                }
                else
                {
                    CludeCoreOS.Error.BadUsage("Torch");
                }
            }
            catch (OutOfMemoryException)
            {
                CludeCoreOS.Error.FileIsSoBig();
            }
            catch (OverflowException)
            {
                CludeCoreOS.Error.FileIsSoBig();
            }
        }

        public static void Startup_Load()
        {
            if (File.Exists(breakrc_Address))
            {
                Torch.Core.Start(Kernel.breakrc_Address,true);
                Kernel.Result = "";
            }
            else
            {
                CludeCoreOS.Error.FileNotFound(breakrc_Address);
            }
        }
        public static void DisplayInfo()
        {
            Console.WriteLine("Torch Programing Language v{0} For CludeCore Release In 2026/6/1. For See Torch Language Specification Enter 'torch spec'.", Kernel.Torch_Version);
        }
        public static void Torch_Specification()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            Stream stream = assembly.GetManifestResourceStream("CludeCoreOS.pkg.Torch.TorchLanguageSpecification.md");
            StreamReader reader = new StreamReader(stream);
            string specification = reader.ReadToEnd();
            reader.Close();
            stream.Close();
            CludeCoreOS.MarkdownRenderer.RenderText(specification);
        }
        public static void MemoryReset()
        {
            VariableEngine.Variable_Memory = new Dictionary<string, Variable>();
            MethodEngine.Method_Memory = new Dictionary<string, Method>();          
        }
        public static void Exit_Protecol()
        {
            foreach (var method in MethodEngine.Method_Memory)
            {
                if (RunTimeEnvironment.Methods.ContainsKey(method.Value.Name))
                {
                    RunTimeEnvironment.Methods.Remove(method.Value.Name);
                }
            }
            function_class.color_clear("");
            MemoryReset();
            OffSystem = false;
            Line = "0";
            Registry.Registry_Load();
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
                value = value.Replace(@"$pwd", Kernel.Address);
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
                return Path.GetFullPath(Path.Combine(Kernel.Address, name)).Trim();
            }
        }
       


    }
}

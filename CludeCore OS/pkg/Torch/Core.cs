using System;
using System.IO;
using System.Collections.Generic;

using CludeCoreOS;

namespace Torch
{
    public class Core : Kernel
    {
        public static List<string> List_Var = new List<string>();
        public static Stack<string> MethodRunTime_Stack = new Stack<string>();
        public static int i_methodline_end;
        public static string Line = "0";
        public static bool OffSystem = false;
        private const string Extention = ".tch";

        public static string[] Special_Char_List = new string[] { "!", "`", "~", "@", "#", "$", "%", "^", "&", "*", "(", ")", "_", "-", "=", "+", "/", @"\", "|", "]", "[", "}", "{", "'", "\"", ";", ":", "?", ".", ",", ">", "<" };

        public static string color_fg_value = "not";
        public static string color_bg_value = "not";
        public static bool color_fg_is_random = false;
        public static bool color_bg_is_random = false;

        public static void Start(string filename, bool startup)
        {
            OffSystem = false;
            Line = "0";
            MemoryReset();
            color_fg_value = "not";
            color_bg_value = "not";
            color_fg_is_random = false;
            color_bg_is_random = false;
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
            string[] args = filename.Trim().Split(' ');
            if (args.Length == 1)
            {
                if (File.Exists(address))
                {
                    if (filename.Trim().EndsWith(Extention))
                    {
                        List<string> code = new List<string>();
                        code.AddRange(File.ReadAllLines(address));
                        if (high_security_switch == "on")
                        {
                            string scan = Torch.Security.Torch_SecurityScan(filename,startup);
                            string[] parts = scan.Split('|');
                            int securityLevel = Convert.ToInt32(parts[0]);
                            if (securityLevel == 0)
                            {
                                RunTimeEnvironment.BeforRun(code.Count, code, false, filename.Trim(), false);
                            }
                            else
                            {
                                string result_text = "";
                                result_text = parts[1].Trim();
                                int index = result_text.Trim().LastIndexOf(",");
                                result_text = result_text.Remove(index);
                                result_text += ".";
                                switch (ColorCH)
                                {
                                    case "red":
                                        Console.ForegroundColor = ConsoleColor.DarkRed;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        break;
                                }
                                Console.Write(" CludeCore: Cant Load This Torch File When High Security Mode Is On Because This File Is Dangerous: Can " + result_text);
                                Console.WriteLine();
                                Console.WriteLine();
                                Console.ForegroundColor = ConsoleColor.White;
                            }
                        }
                        else
                        {
                            RunTimeEnvironment.BeforRun(code.Count, code, false, filename.Trim(), false);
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
                        File.Delete(breakrc_Address);
                        File.WriteAllText(breakrc_Address, "");
                    }
                    else
                    {
                        if (File.Exists(Kernel.Address + args[1].Trim()))
                        {
                            if (args[1].Trim().EndsWith(Extention))
                            {
                                File.WriteAllText(breakrc_Address, "");
                                List<string> text = new List<string>();
                                text.AddRange(File.ReadAllLines(Kernel.Address + args[1].Trim()));
                                int length = text.Count;
                                for (int i = 0; i < length; i++)
                                {
                                    File.AppendAllText(breakrc_Address, text[i] + Environment.NewLine);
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
        public static void Idle()
        {
            Console.WriteLine("Torch Programing Language v{0} For CludeCore Release In 2026/6/1.", Kernel.Torch_Version);
        }
        public static void Use(string address, bool scan)
        {
            if (Is_Value_Empty(address)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {               
                if (File.Exists(address))
                {
                    if (address.EndsWith(Extention))
                    {
                        List<string> code = new List<string>();
                        code.AddRange(File.ReadAllLines(address));
                        FileInfo info = new FileInfo(address);
                        if (scan == true)
                        {
                            RunTimeEnvironment.BeforRun(code.Count, code, false, info.Name.Trim(), true);
                        }
                        else
                        {
                            RunTimeEnvironment.Run(code.Count, code, false, info.Name.Trim());
                        }
                    }
                    else
                    {
                        CludeCoreOS.Error.FormatNotSupported();
                    }
                }
                else
                {
                    FileInfo info = new FileInfo(address);
                    CludeCoreOS.Error.FileNotFound(info.Name.Trim());
                }
            }
        }     
        public static void MemoryReset()
        {
            VariableEngine.Variable_Memory = new Dictionary<string, Variable>();
            MethodEngine.Method_Memory = new Dictionary<string, Method>();
            List_Var.Clear();
        }
        public static void Exit_Protecol()
        {
            function_class.color_clear();
            MemoryReset();
            OffSystem = false;
            Line = "0";
        }        
        
        public static bool IsNumber(string value)
        {
            try
            {
                double num = Convert.ToDouble(value);
                return true;
            }
            catch(FormatException)
            {
                return false;
            }
        }
        public static string Replace_Variable_With_Value(string value)//RVWV
        {
            for (int i = 0; i < List_Var.Count; i++)
            {
                if (value.Contains("$" + List_Var[i]))
                {
                    Variable var = VariableEngine.Variable_Memory[List_Var[i]];
                    if (var.IsSet == false)
                    {
                        Error.Show(Error.Message.NotSetVariableIsUsed);
                        break;
                    }
                    else
                    {
                        value = value.Replace("$" + List_Var[i], var.Value); 
                    }
                }          
            }
            if (value.Contains(@"\n"))
            {
                value = value.Replace(@"\n", Environment.NewLine);
            }
            return value;
        }
        public static bool Is_Value_Empty(string value)
        {
            if (value.Trim() == "") { return true; } else { return false; }
        }
        public static void Sort_List_Variable()
        {
           List_Var.Sort((x, y) => y.Length.CompareTo(x.Length));
        }
        public static string GetVariableType(string name)
        {
            Variable var = VariableEngine.Variable_Memory[name];
            return var.Type;
        }       
        public static bool Scan_Name_For_Special_Char(string name)
        {
            int check = 0;
            double num;
            foreach (var item in Special_Char_List)
            {
                if (name.Contains(item))
                {
                    check++;
                }               
            }
            bool flag = double.TryParse(name, out num);
            if (flag == true) { check++; }
            if (check == 0) { return false; } else { return true; }
        }
        public static void Debug()
        {
            Error.Show(Error.Message.FeatureNotAvailable);
        }

    }
}

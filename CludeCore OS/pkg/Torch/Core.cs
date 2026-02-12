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

        public static void Start(string filename)
        {
            OffSystem = false;
            Line = "0";
            MemoryReset();
            color_fg_value = "not";
            color_bg_value = "not";
            color_fg_is_random = false;
            color_bg_is_random = false;
            if (File.Exists(Kernel.Address + filename.Trim()))
            {
                if (filename.Trim().EndsWith(Extention))
                {
                    List<string> code = new List<string>();
                    code.AddRange(File.ReadAllLines(Kernel.Address + filename.Trim()));
                    RunTimeEnvironment.BeforRun(code.Count, code, false, filename.Trim(),false);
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
        public static void Use(string address, bool scan)
        {
            if (Is_Value_Empty(address)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                address = Replace_Variable_With_Value(address.Trim());
                if (File.Exists(address))
                {
                    if (address.EndsWith(Extention))
                    {
                        List<string> code = new List<string>();
                        code.AddRange(File.ReadAllLines(address));
                        FileInfo info = new FileInfo(address);
                        if (scan == true)
                        {
                            RunTimeEnvironment.BeforRun(code.Count, code, true, info.Name.Trim(), true);
                        }
                        else
                        {
                            RunTimeEnvironment.Run(code.Count, code, true, info.Name.Trim());
                        }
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

using System;
using System.Collections.Generic;

namespace Torch
{  
    public class Variable
    {
        public string Name;
        public string Type;
        public string Value;
        public bool IsSet;
    }
    public class VariableEngine : Core
    {
        public static Dictionary<string, Variable> Memory;        

        public static void MemoryReset()
        {
            Memory = new Dictionary<string, Variable>();
            List_Var.Clear();
            List_Method.Clear();
        }
        public static void MakeVariable(string name, string type)
        {
            string[] names = name.Trim().Split(' ');
            foreach (var var_name in names)
            {
                if (var_name.Trim() == "") { }
                else
                {
                    if (Memory.ContainsKey(var_name.Trim()))
                    {
                        Console.WriteLine("error var already exist");
                    }
                    else
                    {
                        if (Scan_Name_For_Special_Char(var_name.Trim()))
                        {
                            Console.WriteLine("error");
                        }
                        else
                        {
                            Variable var = new Variable
                            {
                                Name = var_name.Trim(),
                                Type = type,
                                Value = GetDefaultValue(type),
                                IsSet = false
                            };
                            Memory[var_name.Trim()] = var;
                            List_Var.Add(var_name.Trim());
                            Sort_List_Variable();
                        }
                    }
                }
            }
           
        }
        private static string GetDefaultValue(string type)
        {
            if (type == "string")
            {
                return "";
            }
            else if (type == "num")
            {
                return "0";
            }
            else
            {
                return "false";
            }
        }
      
    }
}


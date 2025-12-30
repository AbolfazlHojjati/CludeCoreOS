using System;
using System.IO;
using System.Data;
using System.Collections.Generic;

using CludeCoreOS;

namespace Torch
{
    public class Core : Kernel
    {
        public static List<string> List_Var = new List<string>();
        public static List<string> List_Method = new List<string>();

        public static string[] Special_Char_List = new string[] { "!", "`", "~", "@", "#", "$", "%", "^", "&", "*", "(", ")", "_", "-", "=", "+", "/", @"\", "|", "]", "[", "}", "{", "'", "\"", ";", ":", "?", ".", ",", ">", "<" };

        public static string address_method = Kernel.Memory_Address + @"method\";

        public static string color_fg_value = "not";
        public static string color_bg_value = "not";
        public static bool color_fg_is_random = false;
        public static bool color_bg_is_random = false;

        public static void Start(string filename)
        {
            Memory_Folder_Create();
            VariableEngine.MemoryReset();
            color_fg_value = "not";
            color_bg_value = "not";
            color_fg_is_random = false;
            color_bg_is_random = false;
            if (File.Exists(Kernel.Address + filename.Trim()))
            {
                if (filename.Trim().EndsWith(".tch"))
                {
                    List<string> code = new List<string>();
                    code.AddRange(File.ReadAllLines(Kernel.Address + filename.Trim()));//////////////////////////////
                    RunTimeEnvironment.Run(code.Count, code, false);
                }
                else
                {
                    Console.WriteLine("format not found");
                }
            }
            else
            {
                Console.WriteLine("file not found");
            }
        }
        public static void Memory_Folder_Create()////////////////////////
        {
            Directory.Delete(Kernel.Memory_Address, true);
            Directory.CreateDirectory(Kernel.Memory_Address);
            Directory.CreateDirectory(address_method);
        }
        public static void Exit_Protecol()
        {
            function_class.color_clear();
            Memory_Folder_Create();
            VariableEngine.MemoryReset();
        }        
        public static bool IsVariableTypeCorrect(string type, string value, string name)
        {
            switch (type.Trim().ToLower())
            {
                case "num":
                    try
                    {
                        DataTable table = new DataTable();
                        var result = table.Compute(value, string.Empty);
                        if (result != DBNull.Value && result.ToString() != "?" && result.ToString() != "\u221E" && result.ToString() != "NaN" && IsNumber(result.ToString()) == true)
                        {
                            Variable var1 = VariableEngine.Memory[name];
                            var1.Value = result.ToString();
                            return true;
                        }
                        else
                        {
                            Console.WriteLine("error enter number or valid operation");
                            return false;
                        }
                    }
                    catch (Exception)
                    {
                        return false;
                    }
                case "bool":
                    if (value.Trim() == "true" || value.Trim() == "false")
                    {
                        Variable var2 = VariableEngine.Memory[name];
                        var2.Value = value.Trim(); 
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                default:
                case "string":
                    Variable var3 = VariableEngine.Memory[name];
                    var3.Value = value;
                    return true;
            }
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
        public static string Replace_Variable_With_Value(string value)
        {
            for (int i = 0; i < List_Var.Count; i++)
            {
                if (value.Contains("$" + List_Var[i]))
                {
                    Variable var = VariableEngine.Memory[List_Var[i]];
                    if (var.IsSet == false)
                    {
                        Console.WriteLine("error!!@@");
                    }
                    else
                    {
                        value = value.Replace("$" + List_Var[i], var.Value); 
                    }
                }
                if (value.Contains(@"\n"))
                {
                    value = value.Replace(@"\n", Environment.NewLine);
                }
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
            Variable var = VariableEngine.Memory[name];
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
            Console.WriteLine();
        }

    }
}

using System;
using System.IO;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void tobool(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    value = value.Substring(1);
                    Sort_List_Variable();
                    if (List_Var.Contains(value.Trim()))
                    {
                        string type = GetVariableType(value.Trim());
                        if (type == "bool") { }
                        else if (type == "string")
                        {
                            Variable var = VariableEngine.Variable_Memory[value.Trim()];
                            string value_ = var.Value.Trim();
                            if (value_ == "true" || value_ == "false")
                            {
                                var.Type = "bool";
                            }
                            else
                            {
                                Console.WriteLine("error format");
                            }
                        }
                        else
                        {
                            Console.WriteLine("error cant convert num to bool");
                        }
                        Sort_List_Variable();
                    }
                    else
                    {
                        Console.WriteLine("error5");
                    }
                }
                else
                {
                    Console.WriteLine("error1");
                }
            }
        }
        public static void tonum(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    value = value.Substring(1);
                    Sort_List_Variable();
                    if (List_Var.Contains(value.Trim()))
                    {
                        string type = GetVariableType(value.Trim());
                        if (type == "num") { }
                        else if (type == "string")
                        {
                            try
                            {
                                Variable var = VariableEngine.Variable_Memory[value.Trim()];
                                double value_ = Convert.ToDouble(var.Value.Trim());
                                var.Type = "num";
                            }
                            catch (FormatException)
                            {
                                Console.WriteLine("error format");
                            }
                        }
                        else
                        {
                            Console.WriteLine("error cant convert bool to num");
                        }
                        Sort_List_Variable();
                    }
                    else
                    {
                        Console.WriteLine("error5");
                    }
                }
                else
                {
                    Console.WriteLine("error1");
                }
            }
        }
        public static void tostring(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    value = value.Substring(1);
                    Sort_List_Variable();
                    if (List_Var.Contains(value.Trim()))
                    {
                        string type = GetVariableType(value.Trim());
                        if (type == "string") { }
                        else
                        {
                            Variable var = VariableEngine.Variable_Memory[value.Trim()];
                            var.Type = "string";
                        }
                        Sort_List_Variable();
                    }
                    else
                    {
                        Console.WriteLine("error5");
                    }
                }
                else
                {
                    Console.WriteLine("error1");
                }
            }
        }

        public static string typeof_method(string value)
        {
            if (Is_Value_Empty(value)) { Console.WriteLine("error wls"); return "?"; }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    value = value.Substring(1);
                    if (List_Var.Contains(value.Trim()))
                    {
                        return GetVariableType(value.Trim());
                    }
                    else
                    {
                        Console.WriteLine("error5");
                        return "?";
                    }
                }
                else
                {
                    Console.WriteLine("error1");
                    return "?";
                }
            }
        }









    }
}

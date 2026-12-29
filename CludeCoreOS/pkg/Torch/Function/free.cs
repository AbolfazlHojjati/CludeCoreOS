using System;
using System.Linq;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void free(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    string name = value.Substring(1).Trim();
                    if (VariableEngine.Global_Variable_Memory.ContainsKey(name))
                    {
                        VariableEngine.Global_Variable_Memory.Remove(name);
                    }
                    else if (RunTimeEnvironment.InMethodStatus && VariableEngine.Local_Variable_Memory.Any(v => v.Name == name))
                    {
                        Error.Show(Error.Message.CantFreeLocalVariable);
                    }
                }
                else
                {
                    Error.Show(Error.Message.EnterVariableForMethod);
                }
            }
        }
    }
}

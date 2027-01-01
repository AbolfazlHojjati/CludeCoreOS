using System;
using System.Linq;

namespace Torch
{
    public partial class StandardLibrary : RunTimeEnvironment
    {
        public static void free(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                if (value.Trim().StartsWith("$"))
                {
                    string name = value.Trim().Substring(1).Trim();
                    if (RunTimeEnvironment.InMethodStatus && VariableEngine.CurrentLocals().Any(v => v.Name == name))
                    {
                        Error.Show(Error.Message.CantFreeLocalVariable);
                    }
                    else if (VariableEngine.Global_Variable_Memory.ContainsKey(name))
                    {
                        VariableEngine.Global_Variable_Memory.Remove(name);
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

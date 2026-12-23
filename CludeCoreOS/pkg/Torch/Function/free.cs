using System;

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
                    value = value.Substring(1);
                    if (VariableEngine.Variable_Memory.ContainsKey(value.Trim()))
                    {
                        VariableEngine.Variable_Memory.Remove(value.Trim());
                    }
                    else
                    {
                        Error.Show(Error.Message.VariableNotFound);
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

using System;

namespace Torch
{
    public partial class StandardLibrary : RunTimeEnvironment
    {
        public static string equal_type(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                string[] arg = value.Trim().Split(',');
                if (arg.Length == 2)
                {
                    if (arg[0].Trim().StartsWith("$") && arg[1].Trim().StartsWith("$"))
                    {
                        arg[0] = arg[0].Substring(1); arg[1] = arg[1].Substring(1);
                        if (VariableEngine.GetVariable(arg[0].Trim()) != null && VariableEngine.GetVariable(arg[1].Trim()) != null)
                        {
                            if (VariableEngine.GetVariableType(arg[0].Trim()).Equals(VariableEngine.GetVariableType(arg[1].Trim())))
                            {
                                return "true";
                            }
                            else
                            {
                                return "false";
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.VariableNotFound);
                            return "?";
                        }
                    }
                    else
                    {
                         Error.Show(Error.Message.EnterVariableForMethod);
                        return "?";
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "?";
                }
            }
        }
        public static string equal_ignorecase(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                string[] arg = value.Trim().Split(',');
                if (arg.Length == 2)
                {
                    arg[0] = Replace_Variable_With_Value(arg[0]);
                    arg[1] = Replace_Variable_With_Value(arg[1]);
                    if (arg[0].Trim() == "" || arg[1].Trim() == "")
                    {
                        Error.Show(Error.Message.ValueIsEmpty);
                        return "?";
                    }
                    else
                    {
                        if (arg[0].Trim().ToLower().Equals(arg[1].Trim().ToLower()))
                        {
                            return "true";
                        }
                        else
                        {
                            return "false";
                        }
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "?";
                }
            }
        }
        public static string equal(string value)
        {
            if (Is_Value_Empty(value)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                string[] arg = value.Trim().Split(',');
                if (arg.Length == 2)
                {
                    arg[0] = Replace_Variable_With_Value(arg[0]);
                    arg[1] = Replace_Variable_With_Value(arg[1]);
                    if (arg[0].Trim() == "" || arg[1].Trim() == "")
                    {
                        Error.Show(Error.Message.ValueIsEmpty);
                        return "?";
                    }
                    else
                    {
                        if (arg[0].Trim().Equals(arg[1].Trim()))
                        {
                            return "true";
                        }
                        else
                        {
                            return "false";
                        }
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "?";
                }
            }
        }

        public static string and(string arg)
        {
            if (Is_Value_Empty(arg)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                string[] bools = arg.Trim().Split(',');
                if (bools.Length >= 2)
                {
                    for (int i = 0; i < bools.Length; i++)
                    {
                        bools[i] = Replace_Variable_With_Value(bools[i]);
                    }
                    int check = 0;
                    foreach (var item in bools)
                    {
                        if (item.Trim() == "true" || item.Trim() == "false")
                        {
                            if (item.Trim() == "true")
                            {
                                check++;
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.VariableFormat);
                            return "?";
                        }
                    }
                    if (check == bools.Length)
                    {
                        return "true";
                    }
                    else
                    {
                        return "false";
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "?";
                }
            }
        }
        public static string or(string arg)
        {
            if (Is_Value_Empty(arg)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                string[] bools = arg.Trim().Split(',');
                if (bools.Length >= 2)
                {
                    for (int i = 0; i < bools.Length; i++)
                    {
                        bools[i] = Replace_Variable_With_Value(bools[i]);
                    }
                    int check = 0;
                    foreach (var item in bools)
                    {
                        if (item.Trim() == "true" || item.Trim() == "false")
                        {
                            if (item.Trim() == "true")
                            {
                                check++;
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.VariableFormat);
                            return "?";
                        }
                    }
                    if (check >= 1)
                    {
                        return "true";
                    }
                    else
                    {
                        return "false";
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "?";
                }
            }
        }


        public static string not(string arg)
        {
            if (Is_Value_Empty(arg)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                arg = Replace_Variable_With_Value(arg);
                if (arg.Trim() == "true")
                {
                    return "false";
                }
                else if (arg.Trim() == "false")
                {
                    return "true";
                }
                else
                {
                    Error.Show(Error.Message.VariableFormat);
                    return "?";
                }
            }
        }

        public static string xor(string arg)
        {
            if (Is_Value_Empty(arg)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                string[] bools = arg.Trim().Split(',');
                if (bools.Length >= 2)
                {
                    for (int i = 0; i < bools.Length; i++)
                    {
                        bools[i] = Replace_Variable_With_Value(bools[i]);
                    }
                    int check = 0;
                    foreach (var item in bools)
                    {
                        if (item.Trim() == "true" || item.Trim() == "false")
                        {
                            if (item.Trim() == "true")
                            {
                                check++;
                            }
                            else if (item.Trim() == "false")
                            {
                                check++; check++;
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.VariableFormat);
                            return "?";
                        }
                    }
                    if (check == bools.Length || check == bools.Length * 2)
                    {
                        return "false";
                    }
                    else
                    {
                        return "true";
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "?";
                }
            }
        }



        public static string nand(string arg)
        {
            if (Is_Value_Empty(arg)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                string[] bools = arg.Trim().Split(',');
                if (bools.Length >= 2)
                {
                    for (int i = 0; i < bools.Length; i++)
                    {
                        bools[i] = Replace_Variable_With_Value(bools[i]);
                    }
                    int check = 0;
                    foreach (var item in bools)
                    {
                        if (item.Trim() == "true" || item.Trim() == "false")
                        {
                            if (item.Trim() == "true")
                            {
                                check++;
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.VariableFormat);
                            return "?";
                        }
                    }
                    if (check == bools.Length)
                    {
                        return "false";
                    }
                    else
                    {
                        return "true";
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "?";
                }
            }
        }


        public static string nor(string arg)
        {
            if (Is_Value_Empty(arg)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                string[] bools = arg.Trim().Split(',');
                if (bools.Length >= 2)
                {
                    for (int i = 0; i < bools.Length; i++)
                    {
                        bools[i] = Replace_Variable_With_Value(bools[i]);
                    }
                    int check = 0;
                    foreach (var item in bools)
                    {
                        if (item.Trim() == "true" || item.Trim() == "false")
                        {
                            if (item.Trim() == "false")
                            {
                                check++;
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.VariableFormat);
                            return "?";
                        }
                    }
                    if (check == bools.Length)
                    {
                        return "true";
                    }
                    else
                    {
                        return "false";
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "?";
                }
            }
        }


        public static string xnor(string arg)
        {
            if (Is_Value_Empty(arg)) { Error.Show(Error.Message.WSLMethodNeedArg); return "?"; }
            else
            {
                string[] bools = arg.Trim().Split(',');
                if (bools.Length >= 2)
                {
                    for (int i = 0; i < bools.Length; i++)
                    {
                        bools[i] = Replace_Variable_With_Value(bools[i]);
                    }
                    int check = 0;
                    foreach (var item in bools)
                    {
                        if (item.Trim() == "true" || item.Trim() == "false")
                        {
                            if (item.Trim() == "true")
                            {
                                check++;
                            }
                            else if (item.Trim() == "false")
                            {
                                check++; check++;
                            }
                        }
                        else
                        {
                            Error.Show(Error.Message.VariableFormat);
                            return "?";
                        }
                    }
                    if (check == bools.Length || check == bools.Length * 2)
                    {
                        return "true";
                    }
                    else
                    {
                        return "false";
                    }
                }
                else
                {
                    Error.Show(Error.Message.NotEnoughArgEntered);
                    return "?";
                }
            }
        }






    }
}

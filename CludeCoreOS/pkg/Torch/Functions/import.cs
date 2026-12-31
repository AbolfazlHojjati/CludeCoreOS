using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static Stack<string> ImportedLib = new Stack<string>();

        public static void import(string address, int startNumberFotCoreLine)
        {
            address = Replace_Variable_With_Value(address.Trim()).Trim();
            if (Is_Value_Empty(address)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                if (File.Exists(address))
                {
                    if (address.EndsWith(Extention))
                    {
                        try
                        {
                            if (Core.IsFileSizeValid(address, 4))
                            {
                                if (Path.GetFileName(address) != program_name_)
                                {
                                    List<string> libText = new List<string>();
                                    libText.AddRange(File.ReadAllLines(address));
                                    if (!ImportedLib.Contains(Path.GetFileName(address)))
                                    {
                                        ImportLibrary(libText, Path.GetFileName(address), address, startNumberFotCoreLine);
                                    }
                                    else
                                    {
                                        Error.Show(Error.Message.LibraryAlreadyImported);
                                    }
                                }
                                else
                                {
                                    Error.Show(Error.Message.CantImportMainProjectAgain);
                                }
                            }
                            else
                            {
                                Error.Show(Error.Message.FileIsSoBig);
                            }
                        }
                        catch (OutOfMemoryException)
                        {
                            Error.Show(Error.Message.FileIsSoBig);
                        }
                        catch (OverflowException)
                        {
                            Error.Show(Error.Message.FileIsSoBig);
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
        private static void ImportLibrary(List<string> code, string program_name, string program_address, int startNumberFotCoreLine)
        {
            int libCount = ImportedLib.Count;
            bool success = true;
            var oldMethods = MethodEngine.Method_Memory.Keys.ToHashSet();
            ImportedLib.Push(program_name);
            try
            {
                for (int i = 0; i < code.Count; i++)
                {
                    if (!OffSystem)
                    {
                        program_name_ = program_name;
                        if (program_name_ == "shell")
                        {
                            Core.Line = program_name;
                        }
                        else
                        {
                            int line_result = (i - startNumberFotCoreLine) + 1;
                            if (line_result <= 0)
                            {
                                line_result = i - 1;
                            }
                            if (line_result <= 0)
                            {
                                line_result = i;
                            }
                            Core.Line = line_result.ToString() + "][" + program_name;
                        }
                        string input = code[i].Trim();
                        if (input.StartsWith("fn "))
                        {
                            MethodEngine.MakeMethod(input, code, i, code.Count);
                            i = line_cache;
                        }
                        else if (input.StartsWith("import "))
                        {
                            function_class.import(input.Substring(7), startNumberFotCoreLine);
                        }
                        else if (input.Trim() != "" && !input.StartsWith("#"))
                        {
                            Error.Show(Error.Message.LibraryMustHaveMethodOnly);
                        }
                    }
                    else
                    {
                        i = code.Count;
                        break;
                    }
                    success = !OffSystem;
                }
            }
            finally
            {
                if (success)
                {
                    foreach (var method in MethodEngine.Method_Memory)
                    {
                        Methods.TryAdd(method.Value.Name, arg => MethodEngine.UseMethod(method.Value.Name + "(" + arg + ")", program_address));
                    }
                }
                else
                {
                    var newMethods = MethodEngine.Method_Memory.Keys.Except(oldMethods).ToList();
                    foreach (var name in newMethods)
                    {
                        MethodEngine.Method_Memory.Remove(name);
                        Methods.Remove(name);
                    }
                    while (ImportedLib.Count > libCount)
                    {
                        ImportedLib.Pop();
                    }
                }
            }
        }
        //private static void ImportLibrary(List<string> code, string program_name, string program_address, int startNumberFotCoreLine)
        //{
        //    bool success = true;
        //    var oldMethods = MethodEngine.Method_Memory.Keys.ToHashSet();
        //    for (int i = 0; i < code.Count; i++)
        //    {
        //        if (!OffSystem)
        //        {
        //            program_name_ = program_name;
        //            if (program_name_ == "shell")
        //            {
        //                Core.Line = program_name;
        //            }
        //            else
        //            {
        //                int line_result = (i - startNumberFotCoreLine) + 1;
        //                if (line_result <= 0)
        //                {
        //                    line_result = i - 1;
        //                }
        //                if (line_result <= 0)
        //                {
        //                    line_result = i;
        //                }
        //                Core.Line = line_result.ToString() + "][" + program_name;
        //            }
        //            string input = code[i].Trim();
        //            if (input.StartsWith("fn "))
        //            {
        //                MethodEngine.MakeMethod(input, code, i, code.Count);
        //                i = line_cache;
        //            }
        //            else if (input.StartsWith("import "))
        //            {
        //                function_class.import(input.Substring(7),startNumberFotCoreLine);
        //            }
        //            else if (input.Trim() == "") { }
        //            else if (input.Trim().StartsWith("#")) { }
        //            else
        //            {
        //                Error.Show(Error.Message.LibraryMustHaveMethodOnly);
        //                ImportedLib.Pop();
        //                success = false;
        //                break;
        //            }
        //        }
        //        else
        //        {
        //            i = code.Count;
        //            break;
        //        }
        //    }
        //    if (success)
        //    {
        //        foreach (var method in MethodEngine.Method_Memory)
        //        {
        //            Methods.TryAdd(method.Value.Name, arg => MethodEngine.UseMethod(method.Value.Name + "(" + arg + ")", program_address));
        //        }
        //    }
        //    else
        //    {
        //        var newMethods = MethodEngine.Method_Memory.Keys.Except(oldMethods).ToList();
        //        foreach (var name in newMethods)
        //        {
        //            MethodEngine.Method_Memory.Remove(name);
        //        }
        //    }
        //}


    }
}

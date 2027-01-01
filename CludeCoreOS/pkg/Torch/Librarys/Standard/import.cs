using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Torch
{
    public partial class StandardLibrary : RunTimeEnvironment
    {
        public static Stack<string> ImportedLib = new Stack<string>();

        public static void import(string address, int startNumberFotCoreLine)
        {
            address = address.Trim();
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
                else if(address == "<utility>")
                {
					if (!ImportedLib.Contains("<utility>"))
					{
						ImportBuildInLibrary("<utility>");
					}
					else
					{
						Error.Show(Error.Message.LibraryAlreadyImported);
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
            var oldHandler = Methods.Keys.ToHashSet();
            var oldHelps = HelpRegistry.Entries.ToList();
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
                            StandardLibrary.import(input.Substring(7), startNumberFotCoreLine);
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
                }
				success = !OffSystem;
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
                    foreach (var name in Methods.Keys.Except(oldHandler).ToList())
                    {
                        Methods.Remove(name);
                    }
                    foreach (var name in MethodEngine.Method_Memory.Keys.Except(oldMethods).ToList())
                    {
                        MethodEngine.Method_Memory.Remove(name);
                    }
                    foreach (var help in HelpRegistry.Entries.Except(oldHelps).ToList())
                    {
                        HelpRegistry.Entries.Remove(help);
                    }
                    while (ImportedLib.Count > libCount)
                    {
                        ImportedLib.Pop();
                    }
                }
            }
        }

		private static void ImportBuildInLibrary(string libName)
		{
			if (libName == "<utility>")
			{
				var libMethods = typeof(UtilityLibrary).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
				foreach (var method in libMethods)
				{
					if (Methods.ContainsKey(method.Name) || MethodEngine.Method_Memory.ContainsKey(method.Name))
					{
						Error.Show(Error.Message.MethodAlreadyExist);
						return;
					}
				}
				ImportedLib.Push("<utility>");
				foreach (var method in libMethods)
				{
					Methods.Add(method.Name.ToLower(), arg =>
					{
                        if (method.GetParameters().Length != 0)
                            method.Invoke(null, new object[] { arg });
                        else if (!Is_Value_Empty(arg))
                            Error.Show(Error.Message.MethodDontNeedArgButEntered);
                        else
                            method.Invoke(null, null);
					});
				}
                utility_help.HelpUpdate();
			}
		}	
	}
}

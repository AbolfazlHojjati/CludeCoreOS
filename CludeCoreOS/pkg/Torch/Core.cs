using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;

namespace Torch
{
    public class Core
    {
        public const string Torch_Version = "0.10.1";

        public static Stack<string> MethodRunTime_Stack = new Stack<string>();
        public static string Line = "0";
        public static bool OffSystem = false;
        public const string Extention = ".tch";

        public static string[] Special_Char_List = new string[] { "!", "`", "~", "@", "#", "$", "%", "^", "&", "*", "(", ")", "-", "=", "+", "/", @"\", "|", "]", "[", "}", "{", "'", "\"", ";", ":", "?", ".", ",", ">", "<" };       

        public static string color_fg_value = "not";
        public static string color_bg_value = "not";
        public static bool color_fg_is_random = false;
        public static bool color_bg_is_random = false;

        public static bool TraceOn = false;

        public static Func<string>   Required_GetCurrentAddress;
        public static Action<string> Optional_ShellCommandNotFoundErrorHandler = input => Error.Show(Error.Message.Syntax);
        public static Func<string[]> Optional_GetShellRules = () => Array.Empty<string>();
        public static Action<string> Required_ExecuteShell;
        public static Func<string[]> Optional_ProtectedPath = () => Array.Empty<string>();
        public static Func<string[]> Optional_ReservedVariable = () => Array.Empty<string>();
        public static Func<string[]> Optional_ReservedMethod = () => Array.Empty<string>();

		public static string[] ReservedMethods = RunTimeEnvironment.Methods.Keys.ToArray();
        public static List<HelpEntry> StandardHelps = HelpRegistry.Entries.ToList();

		public static void Run_File(string address)
        {
            address = address.Trim();
            if (File.Exists(address))
            {
                if (address.Trim().EndsWith(Core.Extention))
                {
                    if (Core.IsFileSizeValid(address, 2))
                    {
                        List<string> code = new List<string>();
                        code.AddRange(File.ReadAllLines(address));
                        Core.Torch_init();
                        RunTimeEnvironment.Run(code.Count, code, false, Path.GetFileName(address), address, 0);
                    }
                    else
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
        public static void DisplayInfo()
        {
            Console.WriteLine("Torch Programming Language v{0} For CludeCore Release In 2026/6/1. For See Torch Language Specification Enter 'torch spec'.", Torch_Version);
        }
        public static string Torch_Specification(string address)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            Stream stream = assembly.GetManifestResourceStream(address.Trim());
            StreamReader reader = new StreamReader(stream);
            string text = reader.ReadToEnd();
            reader.Close();
            stream.Close();
            return text;
        }
        private static void MemoryReset()
        {
            LibrarysMethodMemoryReset();
            VariableEngine.Global_Variable_Memory = new Dictionary<string, Variable>();
            MethodEngine.Method_Memory = new Dictionary<string, Method>();
            VariableEngine.Local_Variable_Memory.Clear();
            VariableEngine.Local_Variable_Scope_Stack.Clear();
            Loop.UsedVariable.Clear();
        }
		private static void UserMethodMemoryReset()
		{
			foreach (var method in MethodEngine.Method_Memory.Values)
			{
				RunTimeEnvironment.Methods.Remove(method.Name);
			}
		}
		private static void LibrarysMethodMemoryReset()
        {
			var newMethods = RunTimeEnvironment.Methods.Keys.Except(ReservedMethods).ToList();
			foreach (var name in newMethods)
			{
				RunTimeEnvironment.Methods.Remove(name);
			}
		}
        public static void Exit_Protecol()
        {
            UserMethodMemoryReset();
            StandardLibrary.color_clear("");
            MemoryReset();
            OffSystem = false;
            Line = "0";
            TraceOn = false;
            StandardLibrary.ImportedLib.Clear();

			foreach (var help in HelpRegistry.Entries.Except(StandardHelps).ToList())
			{
				HelpRegistry.Entries.Remove(help);
			}
		}        
        public static void Torch_init()
        {
            OffSystem = false;
            Line = "0";
            MemoryReset();
            color_fg_value = "not";
            color_bg_value = "not";
            color_fg_is_random = false;
            color_bg_is_random = false;
            TraceOn = false;
            StandardLibrary.ImportedLib.Clear();

            foreach (var help in HelpRegistry.Entries.Except(StandardHelps).ToList())
            {
                HelpRegistry.Entries.Remove(help);
            }

        }

        public static string Replace_Variable_With_Value(string value)//RVWV
        {
            if (value.Contains(@"\n"))
            {
                value = value.Replace(@"\n", "\n");
            }
            if (value.Contains(@"$pwd"))
            {
                if (Required_GetCurrentAddress == null)
                {
                    Error.Show(Error.Message.CallbackNotInitialized);
                }
                else
                {
                    value = value.Replace(@"$pwd", Required_GetCurrentAddress());
                }
            }
            if (RunTimeEnvironment.InMethodStatus)
            {
                foreach (var variable in VariableEngine.CurrentLocals().Concat(VariableEngine.Global_Variable_Memory.Values).OrderByDescending(v => v.Name.Length))
                {
                    if (value.Contains("$" + variable.Name))
                    {
                        if (!variable.IsSet)
                        {
                            Error.Show(Error.Message.NotSetVariableIsUsed);
                            break;
                        }
                        else
                        {
                            value = value.Replace("$" + variable.Name, variable.Value);
                        }
                    }
                }
            }
            else
            {
                foreach (var variable in VariableEngine.Global_Variable_Memory.OrderByDescending(p => p.Key.Length))
                {
                    if (value.Contains("$" + variable.Key))
                    {
                        Variable var = variable.Value;
                        if (!var.IsSet)
                        {
                            Error.Show(Error.Message.NotSetVariableIsUsed);
                            break;
                        }
                        else
                        {
                            value = value.Replace("$" + variable.Key, var.Value);
                        }
                    }
                }
            }
            return value;
        }
        public static bool Is_Value_Empty(string value)
        {
            if (value.Trim() == "") { return true; } else { return false; }
        }

        public static bool Scan_Name_For_Special_Char(string name, bool isMethod = false)
        {
            int check = 0;

            name = name.Trim();

            if (!(name.Trim('_').Length > 0))
                check++;

            foreach (var item in Special_Char_List)
            {
                if (item == "." && isMethod)
                    continue;

                if (name.Contains(item))
                    check++;
            }

            if (isMethod)
            {
                if (name.StartsWith(".") || name.EndsWith(".") || name.Contains(".."))
                    check++;
            }
            else
            {
                if (name.Contains("."))
                    check++;
            }

            if (double.TryParse(name, out _))
                check++;

            if (check == 0) { return false; }
            else { return true; }
        }

        public static string AddressGenerator(string name)
        {
            name = Replace_Variable_With_Value(name.Trim());
            if (Path.IsPathRooted(name))
            {
                return Path.GetFullPath(name).Trim();
            }
            else
            {
                if (Required_GetCurrentAddress == null)
                {
                    Error.Show(Error.Message.CallbackNotInitialized);
                    throw new InvalidOperationException("Current Address Is Not Available.");
                }
                else
                {
                    return Path.GetFullPath(Path.Combine(Required_GetCurrentAddress(), name)).Trim();
                }                
            }
        }
        public static bool IsFileSizeValid(string address, double sizeMB)
        {
            FileInfo info = new FileInfo(address);
            long size = info.Length;
            if (size > sizeMB * 1024 * 1024)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public static void SafeDeleteDirectory(string path)
        {
            foreach (string file in Directory.GetFiles(path.Trim(), "*", SearchOption.AllDirectories))
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }
            Directory.Delete(path.Trim(), true);
        }
        public static int RandomNumberGeneratorSystem(int range1, int range2)
        {
            if (range1 == range2)
            {
                return range1;
            }
            else
            {
                int r1, r2;
                if (range1 > range2)
                {
                    r1 = range2;
                    r2 = range1;
                }
                else
                {
                    r1 = range1;
                    r2 = range2;
                }
                int num = 0;
                byte[] randombyte = new byte[4];
                RandomNumberGenerator.Create().GetBytes(randombyte);
                int randomvalue = BitConverter.ToInt32(randombyte, 0) & int.MaxValue;
                num = r1 + (randomvalue % (r2 + 1 - r1));
                return num;
            }
        }
        public static string color_random_system()
        {
            Random rnd = new Random();
            int num = RandomNumberGeneratorSystem(0, 13);
            switch (num)
            {
                case 0:
                    return "blue";
                case 1:
                    return "cyan";
                case 2:
                    return "darkblue";
                case 3:
                    return "darkcyan";
                case 4:
                    return "darkgray";
                case 5:
                    return "darkgreen";
                case 6:
                    return "darkmagenta";
                case 7:
                    return "darkred";
                case 8:
                    return "darkyellow";
                case 9:
                    return "gray";
                case 10:
                    return "green";
                case 11:
                    return "magenta";
                case 12:
                    return "red";
                case 13:
                    return "yellow";
                default:
                    return "not";
            }
        }

        public static bool IsProtectedPath(string input)
        {
            if (input.EndsWith(@"\"))
            {
                DirectoryInfo info = new DirectoryInfo(input.Trim());
                if (info.FullName.EndsWith(@"\"))
                {
                    input = info.FullName;
                }
                else
                {
                    input = info.FullName + @"\";
                }
            }
            else
            {
                FileInfo info = new FileInfo(input.Trim());
                input = info.FullName;
            }
            int check = 0;

            foreach (var path in Optional_ProtectedPath())
            {
                if (string.Equals(input, path, StringComparison.OrdinalIgnoreCase)) { check++; }
            }

            if (check == 0) { return false; }
            else { return true; }
        }

        public static void Torch_Add_Help(HelpEntry help)
        {
            if (!HelpRegistry.Entries.Any(x => x.Name == help.Name))
            {
                HelpRegistry.Entries.Add(new HelpEntry
                {
                    Name = help.Name,
                    Group = help.Group,
                    Info = help.Info,
                    Syntax = help.Syntax,
                    Value = help.Value,
                    Return = help.Return
                });
            }
        }
        public static void Torch_Add_SecurityRule(string name, string reason)
        {
            TorchSecurity.Rules.TryAdd(name, reason + ", ");
        }






    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Torch;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void Torch_Commands_Managar(string input, bool startup)
        {
            try
            {
                string address = "";
                if (startup == true)
                {
                    address = Kernel.breakrc_Address;
                    input = "breakrc.tch";
                }
                else
                {
                    address = Kernel.Address + input.Trim();
                }
                string[] args = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (args.Length == 1)
                {
                    if (input.Trim().ToLower() == "new")
                    {
                        Core.Torch_init();
                        Torch.Core.Required_GetCurrentAddress = () => Kernel.Address;
                    }
                    else if (input.Trim().ToLower() == "spec")
                    {
                        Kernel.RenderMakeDownText(Core.Torch_Specification("CludeCoreOS.pkg.Torch.TorchLanguageSpecification.md"));
                    }
                    else if (File.Exists(address))
                    {
                        TorchInCludeCore_RunFile(address,input, false);
                    }
                    else
                    {
                        CludeCoreOS.Error.FileNotFound(input.Trim());
                    }
                }
                else if (args.Length == 2)
                {
                    if (args[0].Trim().ToLower() == "help")
                    {
                        switch (args[1].Trim().ToLower())
                        {
                            default:
                                Torch.Help.Show_Method(args[1].Trim().ToLower());
                                break;
                            case "byname":
                                Torch.Help.Show_All_Method_ByName();
                                break;
                            case "bygroup":
                                Torch.Help.Show_All_Method_ByGroup();
                                break;
                        }
                    }
                    else if (args[0].Trim().ToLower() == "startup")
                    {
                        if (args[1].Trim().ToLower() == "reset")
                        {
                            Kernel.RemoveReadOnly(Kernel.breakrc_Address);
                            File.Delete(Kernel.breakrc_Address);
                            File.WriteAllText(Kernel.breakrc_Address, "");
                        }
                        else
                        {
                            if (File.Exists(Kernel.Address + args[1].Trim()))
                            {
                                if (args[1].Trim().EndsWith(Core.Extention))
                                {
                                    Kernel.RemoveReadOnly(Kernel.breakrc_Address);
                                    File.WriteAllText(Kernel.breakrc_Address, "");
                                    List<string> text = new List<string>();
                                    text.AddRange(File.ReadAllLines(Kernel.Address + args[1].Trim()));
                                    int length = text.Count;
                                    for (int i = 0; i < length; i++)
                                    {
                                        File.AppendAllText(Kernel.breakrc_Address, text[i] + "\n");
                                    }
                                }
                                else
                                {
                                    CludeCoreOS.Error.FormatNotSupported();
                                }
                            }
                            else
                            {
                                CludeCoreOS.Error.FileNotFound(args[1].Trim());
                            }
                        }
                    }
                    else if (args[0].Trim().ToLower() == "time")
                    {
                        if (File.Exists(Address + args[1].Trim()))
                        {
                            TorchInCludeCore_RunFile(Address + args[1].Trim(), args[1].Trim(), true);                       
                        }
                        else
                        {
                            CludeCoreOS.Error.FileNotFound(args[1].Trim());
                        }
                    }
                    else
                    {
                        CludeCoreOS.Error.BadUsage("Torch");
                    }
                }
                else
                {
                    CludeCoreOS.Error.BadUsage("Torch");
                }
            }
            catch (OutOfMemoryException)
            {
                CludeCoreOS.Error.FileIsSoBig();
            }
            catch (OverflowException)
            {
                CludeCoreOS.Error.FileIsSoBig();
            }
        }
        public static void TorchInCludeCore_RunFile(string address, string input, bool stopwatch)
        {
            if (File.Exists(address))
            {
                if (input.Trim().EndsWith(Core.Extention))
                {
                    if (Kernel.IsFileSizeValid(address, 2))
                    {
                        List<string> code = new List<string>();
                        code.AddRange(File.ReadAllLines(address));
                        if (Kernel.high_security_switch == "on")
                        {
                            TorchSecurity security = Torch.TorchSecurity.SecurityScan(address);
                            int securityLevel = security.securityLevel;
                            string securityResult = security.securityResult;
                            if (securityLevel == 0)
                            {
                                Core.Torch_init();
                                if (stopwatch)
                                {
                                    Stopwatch sw = Stopwatch.StartNew();
                                    RunTimeEnvironment.Run(code.Count, code, false, input.Trim(), address, 0);
                                    sw.Stop();
                                    Console.WriteLine();
                                    Console.ForegroundColor = ConsoleColor.White;
                                    Console.WriteLine("time: " + (sw.ElapsedMilliseconds / 1000.0) + "s");
                                }
                                else
                                {
                                    RunTimeEnvironment.Run(code.Count, code, false, input.Trim(), address, 0);
                                }
                                Registry.Registry_Load();
                            }
                            else
                            {
                                int index = securityResult.Trim().LastIndexOf(",");
                                securityResult = securityResult.Remove(index);
                                securityResult += ".";
                                CludeCoreOS.Error.ScriptHighSecurityError(securityResult);
                            }
                        }
                        else
                        {
                            Core.Torch_init();
                            if (stopwatch)
                            {
                                Stopwatch sw = Stopwatch.StartNew();
                                RunTimeEnvironment.Run(code.Count, code, false, input.Trim(), address, 0);
                                sw.Stop();
                                Console.WriteLine();
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.WriteLine("time: " + (sw.ElapsedMilliseconds / 1000.0) + "s");
                            }
                            else
                            {
                                RunTimeEnvironment.Run(code.Count, code, false, input.Trim(), address, 0);
                            }
                            Registry.Registry_Load();
                        }
                    }
                    else
                    {
                        CludeCoreOS.Error.FileIsSoBig();
                    }
                }
                else
                {
                    CludeCoreOS.Error.FormatNotSupported();
                }
            }
            else
            {
                CludeCoreOS.Error.FileNotFound(input.Trim());
            }
        }

       







    }
}

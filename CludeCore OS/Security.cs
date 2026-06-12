using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Linq;

namespace CludeCoreOS
{
    public class Security : Kernel
    {
        #region Security Menu
        public static void CS_Menu()
        {
            History.Add("cs");
            Console.WriteLine("Clude Security v" + Kernel.ver_cs);
            Console.WriteLine();
            if (high_security_switch == "on")
            {
                Console.WriteLine("[1]: Turn Off High Security Mode");
            }
            else
            {
                Console.WriteLine("[1]: Turn On High Security Mode");
            }
            Console.WriteLine("[2]: Show Last Error Log");
            Console.WriteLine("[3]: Show History Save");
            Console.WriteLine("[4]: Scan Security Of Script Files");
            Console.WriteLine("[5]: Save Restore Point");
            Console.WriteLine("[6]: Load Restore Point");
            Console.WriteLine("[7]: Backup Home Directory");
            Console.WriteLine("[8]: Restore Backup");
            Console.WriteLine("[9]: Exit");
            Console.WriteLine();
            Console.Write("Enter: ");
            string select = Console.ReadLine().Trim().ToLower();
            switch(select)
            {
                case "1":
                    if (high_security_switch == "on")
                    {
                        CS_Switch_HSM("off");
                    }
                    else
                    {
                        CS_Switch_HSM("on");
                    }
                    break;
                case "2":
                    CS_ShowError();
                    break;
                case "3":
                    CS_ShowHistory();
                    break;
                case "4":
                    CS_ShowScriptSecurity();
                    break;
                case "5":
                    CS_SaveRestorePoint();
                    break;
                case "6":
                    CS_LoadRestorePoint();
                    break;
                case "7":
                    CS_Backup();
                    break;
                case "8":
                    CS_RestoreBackup();
                    break;
                case "9":
                case "!":
                case "exit":
                    Console.WriteLine();
                    break;
                case "":
                default:
                    Error.PleaseSelectOption();
                    break;
            }
        }
        public static void CS_Shortcut(string num)
        {
            switch (num.Trim().ToLower())
            {
                case "1":
                    if (high_security_switch == "on")
                    {
                        CS_Switch_HSM("off");
                    }
                    else
                    {
                        CS_Switch_HSM("on");
                    }
                    break;
                case "2":
                    CS_ShowError();
                    break;
                case "3":
                    CS_ShowHistory();
                    break;
                case "4":
                    CS_ShowScriptSecurity();
                    break;
                case "5":
                    CS_SaveRestorePoint();
                    break;
                case "6":
                    CS_LoadRestorePoint();
                    break;
                case "7":
                    CS_Backup();
                    break;
                case "8":
                    CS_RestoreBackup();
                    break;
                case "":
                default:
                    Error.PleaseEnterOption();
                    break;
            }
        }
        #endregion
        #region Security Tools

        private static bool CS_RestorePointCompatibilityCheck(string address)
        {
            string ver = File.ReadAllText(address + "ver");
            if (ver.Trim() == "24") { return true; }
            else { return false; }
        }

        public static void CS_RestoreBackup()
        {
            string address = Default_Address + @"Backup\";
            if (File.Exists(address + "main.bak"))
            {
                File.Move(address + "main.bak", address + "main.zip");
                try
                {
                    string extract = (address + "main.zip").Replace(".zip", "");
                    ZipFile.ExtractToDirectory(address + "main.zip", extract);
                    Directory.Delete(Home_Address, true);
                    Directory.Move(extract, Home_Address);
                    File.Move(address + "main.zip", address + "main.bak");
                    Console.WriteLine("Backup Restored Successfully.");
                    Console.WriteLine();
                }
                catch (Exception)
                {
                    Error.SomethingWrong("cs");
                }
            }
            else
            {
                Error.BackupNotFound();
            }
        }
        public static void CS_Backup()
        {
            if (Directory.Exists(Default_Address + @"Backup\")) { }
            else { Directory.CreateDirectory(Default_Address + @"Backup\"); }
            if (File.Exists(Default_Address + @"Backup\main.bak"))
            {
                Console.Write("Backup Already Exist Replace Or Not: ");
                string backup = Console.ReadLine().Trim().ToLower();
                switch (backup)
                {
                    case "on":
                    case "1":
                    case "true":
                    case "t":
                    case "y":
                        File.Delete(Default_Address + @"Backup\main.bak");
                        ZipFile.CreateFromDirectory(Home_Address, Default_Address + @"Backup\main.bak");
                        Console.WriteLine(@"Backup Compeleted Successfully, Saved On {0}Backup\main.bak Address.", Default_Address);
                        Console.WriteLine();
                        break;
                    default:
                        break;
                }
            }
            else
            {
                ZipFile.CreateFromDirectory(Home_Address, Default_Address + @"Backup\main.bak");
                Console.WriteLine(@"Backup Compeleted Successfully, Saved On {0}Backup\main.bak Address.", Default_Address);
                Console.WriteLine();
            }
        }
        public static void CS_ShowScriptSecurity()
        {
            Console.WriteLine();
            Console.WriteLine("Path: " + CludeCoreOS.Kernel.Address);
            Console.WriteLine();
            string[] files = Directory.GetFiles(CludeCoreOS.Kernel.Address);
            if (files.Length == 0)
            {
                Console.WriteLine("No Script File Find In Address: " + Address);
            }
            else
            {
                string output = "";
                foreach (var file in files)
                {
                    if (file.EndsWith(".tch") == false && file.EndsWith(".brk") == false) { }
                    else
                    {
                        if (file.EndsWith(".tch"))
                        {
                            output = Torch.Security.Torch_SecurityScan(file,false);
                        }
                        if (file.EndsWith(".brk"))
                        {
                            output = Break_Language.Security.Break_SecurityScan(file);
                        }
                        string[] arg = output.Split('|');
                        int securityLevel = Convert.ToInt32(arg[0]);
                        string result_text = " This File Can Be Dangerous Because: Can " + arg[1];
                        if (securityLevel >= 1)
                        {
                            if (securityLevel == 1)
                            {
                                switch (ColorCH)
                                {
                                    case "yellow":
                                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                        break;
                                }
                            }
                            if (securityLevel == 2 || securityLevel == 3)
                            {
                                switch (ColorCH)
                                {
                                    case "red":
                                        Console.ForegroundColor = ConsoleColor.DarkRed;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        break;
                                }
                            }
                            if (securityLevel >= 4)
                            {
                                switch (ColorCH)
                                {
                                    case "darkred":
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        break;
                                    default:
                                        Console.ForegroundColor = ConsoleColor.DarkRed;
                                        break;
                                }
                            }
                            Console.Write(Path.GetFileName(file));
                            Console.ForegroundColor = ConsoleColor.White;
                            int index = result_text.Trim().LastIndexOf(",");
                            result_text = result_text.Remove(index + 1);
                            result_text += ".";
                            string space = "";
                            for (int i = 0; i < 10 - Path.GetFileName(file).Length; i++)
                            {
                                space += " ";
                            }
                            Console.Write("{0}|{1}", space, result_text);
                            Console.WriteLine();
                        }
                        else
                        {
                            switch (ColorCH)
                            {
                                case "green":
                                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                                    break;
                                default:
                                    Console.ForegroundColor = ConsoleColor.Green;
                                    break;
                            }
                            Console.Write(Path.GetFileName(file));
                            string space = "";
                            for (int i = 0; i < 10 - Path.GetFileName(file).Length; i++)
                            {
                                space += " ";
                            }
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("{0}| This File Is Safe.", space);
                            Console.WriteLine();
                        }
                    }
                }
            }
            Console.WriteLine();
        }
        private static void CS_Switch_HSM(string mode)
        {
            Registry_Create();
            switch (mode)
            {
                case "on":
                    Registry_Add("high_security", "on");
                    Console.WriteLine("High Security Mode Is Turned On.");
                    break;
                case "off":
                    Registry_Add("high_security", "off");
                    Console.WriteLine("High Security Mode Is Turned Off.");
                    break;
            }
            Console.WriteLine();
            Registry_Load();
        }             
        public static void CS_LoadRestorePoint()
        {
            Console.WriteLine();
            string[] files = Directory.GetFiles(Address);
            sbyte check = 0;
            foreach (var item in files)
            {
                if (item.Trim().EndsWith(".crp"))
                {
                    check++;
                }
            }
            if (check != 0)
            {
                Console.WriteLine("Files:");
                foreach (var item in files)
                {
                    if (item.Trim().EndsWith(".crp"))
                    {
                        Console.WriteLine("-" + Path.GetFileName(item));
                    }
                }
                Console.WriteLine();
                Console.Write("Enter Name: ");
                string name = Console.ReadLine().Trim();
                if (name != "")
                {
                    if (File.Exists(Address + name))
                    {
                        if (name.EndsWith(".crp"))
                        {
                            Random rnd = new Random();
                            int a = rnd.Next(1000, 999999);
                            string name_without_crp = name.Replace(".crp", "");
                            string work_address1 = Address + name_without_crp + a.ToString() + ".zip";
                            string work_address = Address + name_without_crp + a.ToString() + @"\";
                            File.Copy(Address + name, work_address1);
                            ZipFile.ExtractToDirectory(work_address1, work_address);
                            File.Delete(work_address1);
                            string[] files_in_work_address = Directory.GetFiles(work_address);
                            string[] files_name_in_work_address = files_in_work_address.Select(Path.GetFileName).ToArray();
                            sbyte count = 0;
                            try
                            {
                                foreach (var item in Restore_Points_Parts)
                                {
                                    if (item == files_name_in_work_address[count])
                                    {
                                        count++;
                                    }
                                }
                                if (count == Restore_Points_Parts.Length)
                                {
                                    if (CS_RestorePointCompatibilityCheck(work_address) == true)
                                    {
                                        try
                                        {
                                            List<string> reg_in_file = new List<string>();
                                            reg_in_file.AddRange(File.ReadAllLines(work_address + "reg"));
                                            if (reg_in_file.Count == Registry_List.Length)
                                            {
                                                Registry_Create();
                                                for (int i = 0; i < reg_in_file.Count; i++)
                                                {
                                                    Registry_Add(Registry_List[i], reg_in_file[i]);
                                                }
                                                File.Delete(breakrc_Address);
                                                File.Copy(work_address + "breakrc.tch", breakrc_Address);
                                                File.Delete(Core_Address + "error.txt");
                                                File.Copy(work_address + "error", Core_Address + "error.txt");
                                                File.Delete(Core_Address + "history.txt");
                                                File.Copy(work_address + "saved_history", Core_Address + "history.txt");
                                                History.Clear();
                                                List<string> history_in_file = new List<string>();
                                                history_in_file.AddRange(File.ReadAllLines(work_address + "history"));
                                                if (history_in_file.Count == 0) { }
                                                else
                                                {
                                                    for (int i = 0; i < history_in_file.Count; i++)
                                                    {
                                                        History.Add(history_in_file[i]);
                                                    }
                                                }

                                                if (Directory.Exists(Default_Address + @"Backup\")) { }
                                                else { Directory.CreateDirectory(Default_Address + @"Backup\"); }
                                                if (File.ReadAllText(work_address + "main.zip") == "no") { }
                                                else
                                                {
                                                    string extract = (work_address + "main.zip").Replace(".zip", "");
                                                    ZipFile.ExtractToDirectory(work_address + "main.zip", extract);
                                                    Directory.Move(work_address + @"main\", Default_Address + @"Backup\Home" + a + @"\");
                                                }

                                                Result = File.ReadAllText(work_address + "result");
                                                DateTime time = Convert.ToDateTime(File.ReadAllText(work_address + "time"));
                                                string ver = File.ReadAllText(work_address + "ver");
                                                if (ver.Length == 2)
                                                {
                                                    Console.WriteLine();
                                                    Console.WriteLine("Your Restore Point Is Loaded.");
                                                    Console.WriteLine("Restore Point Time: " + time);
                                                    Console.WriteLine("Restore Point Patch Version: " + ver);
                                                    Console.WriteLine();
                                                    if (File.ReadAllText(work_address + "main.zip") == "no") { }
                                                    else
                                                    {
                                                        ZipFile.CreateFromDirectory(work_address, Default_Address + @"Backup\Home" + a + @"\" + name);
                                                    }
                                                    if (File.ReadAllText(work_address + "main.zip") == "no") { }
                                                    else
                                                    {
                                                        Directory.Delete(Home_Address, true);
                                                        Directory.Move(Default_Address + @"Backup\Home" + a + @"\", Home_Address);
                                                    }
                                                    if (Directory.Exists(work_address))
                                                    {
                                                        Directory.Delete(work_address, true);
                                                    }

                                                    Registry_OneTime_Load();
                                                    Registry_Load();
                                                }
                                                else
                                                {
                                                    Error.RestorePointBroken();
                                                    Directory.Delete(work_address, true);
                                                }
                                            }
                                            else
                                            {
                                                Error.RestorePointBroken();
                                                Directory.Delete(work_address, true);
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            Error.RestorePointBroken();
                                            if (Directory.Exists(work_address))
                                            {
                                                Directory.Delete(work_address, true);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Error.RestorePointNotCompatible();
                                        Directory.Delete(work_address, true);
                                    }
                                }
                                else
                                {
                                    Error.RestorePointBroken();
                                    Directory.Delete(work_address, true);
                                }
                            }
                            catch (IndexOutOfRangeException)
                            {
                                Error.RestorePointBroken();
                                Directory.Delete(work_address, true);
                            }
                        }
                        else
                        {
                            Error.FormatNotSupported();
                        }
                    }
                    else
                    {
                        Error.FileNotFound(name);
                    }
                }
                else
                {
                    Error.PleaseEnterName();
                }
            }
            else
            {
                Console.WriteLine("No Restore Point File Find In Address: " + Address);
                Console.WriteLine();
            }
        }
        public static void CS_SaveRestorePoint()
        {
            Console.WriteLine();
            Random rnd = new Random();
            int a = rnd.Next(1000, 999999);
            string address = Default_Address + a.ToString() + @"\";
            Console.Write("Enter Restore Point Name: ");
            string name = Console.ReadLine().Trim();
            if (name != "")
            {
                if (name.EndsWith(".crp")) { name = name.Replace(".crp", ""); }
                if (File.Exists(Default_Address + name + ".crp"))
                {
                    Error.FileWithSameName();
                }
                else
                {                    
                    Directory.CreateDirectory(address);
                    File.WriteAllText(address + "reg", "");
                    foreach (var item in Registry_Default_Value_List)
                    {
                        File.AppendAllText(address + "reg", item + Environment.NewLine);
                    }
                    File.WriteAllText(address + "history", "");
                    foreach (var item in History)
                    {
                        File.AppendAllText(address + "history", item + Environment.NewLine);
                    }
                    File.WriteAllText(address + "result", Result);
                    File.Copy(Core_Address + "error.txt", address + "error");
                    File.Copy(Core_Address + "history.txt", address + "saved_history");
                    File.WriteAllText(address + "time", DateTime.Now.ToLongTimeString());
                    File.WriteAllText(address + "ver", Patch_Version);
                    File.Copy(breakrc_Address, address + "breakrc.tch");
                    Console.Write("Make Backup Of Home Address: ");
                    string backup = Console.ReadLine().Trim().ToLower();
                    switch (backup)
                    {
                        case "on":
                        case "1":
                        case "true":
                        case "t":
                        case "y":
                            ZipFile.CreateFromDirectory(Home_Address, address + "main.zip");
                            break;
                        default:
                            File.WriteAllText(address + "main.zip", "no");
                            break;
                    }

                    ZipFile.CreateFromDirectory(address, Address + name + ".crp");
                    Directory.Delete(address , true);
                    Console.WriteLine("Restore Point Create Successfully.");
                    Console.WriteLine();
                }
            }
            else
            {
                Error.PleaseEnterName();
            }
        }                                    
        public static void CS_ShowError()
        {
            if (File.Exists(Core_Address + "error.txt") == true)
            {
                Console.WriteLine();
                string text = File.ReadAllText(Core_Address + "error.txt");
                if (text != "")
                {
                    Console.WriteLine(text);
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("Error History Is Empty.");
                }
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Error History Not Found.");
            }
            Console.WriteLine();
        }
        public static void CS_ShowHistory()
        {
            if (File.Exists(Core_Address + "history.txt") == true)
            {
                Console.WriteLine();
                string text = File.ReadAllText(Core_Address + "history.txt");
                if (text != "")
                {
                    Console.WriteLine(text);
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("Saved History Is Empty.");
                }
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Saved History Not Found.");
            }
            Console.WriteLine();
        }
        public static void RealTime_Protection(string error_text)
        {
            Console.ResetColor();
            Console.WriteLine();
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            if (History.Max() == null)
            {
                Console.WriteLine("Error Not Found, Last Command(?), Time: {0}, Info: {1}", DateTime.Now.ToLongTimeString(), error_text);
                File.AppendAllText(Core_Address + "error.txt", "Error Not Found, Last Command(?), Time: " + DateTime.Now.ToLongTimeString() + ", Info: " + error_text + Environment.NewLine + Environment.NewLine);
            }
            else
            {
                Console.WriteLine("Error Not Found, Last Command({0}), Time: {1}, Info: {2}", History.Max(), DateTime.Now.ToLongTimeString(), error_text);
                File.AppendAllText(Core_Address + "error.txt", "Error Not Found, Last Command(" + History.Max() + "), Time: " + DateTime.Now.ToLongTimeString() + ", Info: " + error_text + Environment.NewLine + Environment.NewLine);
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
            Console.WriteLine("Press Any Key To Reboot.");
            Console.WriteLine("Press '1' To Reset Registry To Default Value And Reboot.");
            Console.WriteLine("Press '2' To Reset Startup File And Reboot.");
            Console.WriteLine("Press '3' To Reset Startup File And Registry To Default Value And Reboot.");
            string input = Console.ReadKey().Key.ToString().Trim();
            if (input == ConsoleKey.D1.ToString())
            {
                Kernel.Registry_All_Default_Tool();
            }
            if (input == ConsoleKey.D2.ToString())
            {
                File.Delete(breakrc_Address);
                File.WriteAllText(breakrc_Address, "");
            }
            if (input == ConsoleKey.D3.ToString())
            {
                Kernel.Registry_All_Default_Tool();
                File.Delete(breakrc_Address);
                File.WriteAllText(breakrc_Address, "");
            }
            Kernel.Reboot();
        }
        #endregion
        #region Security Scan And Repair
        public static void RealTime_Scan_Repair()
        {
            if (Directory.Exists(Default_Address) == false) { Security.Repair(Default_Address); }
            if (Directory.Exists(Home_Address) == false) { Security.Repair(Home_Address); }
            if (Directory.Exists(Core_Address) == false) { Security.Repair(Core_Address); }
            if (File.Exists(breakrc_Address) == false) { Security.Repair(breakrc_Address); }
            if (File.Exists(Core_Address + "error.txt") == false) { Security.Repair(Core_Address + "error.txt"); }
            if (File.Exists(Core_Address + "history.txt") == false) { Security.Repair(Core_Address + "history.txt"); }
            if (Directory.Exists(Registry_Address) == false) { Security.Repair(Registry_Address); }
            Registry_Create();
            Registry_Load();
        }
        public static bool CS_IsSpecialResources(string input)
        {
            input = input.Trim().ToLower();
            if (input.EndsWith(@"\") == true)
            {
                for (int i = 0; i < input.Length; i++)
                {
                    if (input.EndsWith(@"\") == true)
                    {
                        input = input.Remove(input.Length - 1);
                    }
                }
                input = input + @"\";
            }
            sbyte check = 0;
            if (string.Equals(input, Default_Address, StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Home_Address, StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Core_Address, StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, breakrc_Address, StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Core_Address + @"error.txt", StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Core_Address + @"history.txt", StringComparison.OrdinalIgnoreCase)) { check++; }
            if (string.Equals(input, Registry_Address, StringComparison.OrdinalIgnoreCase)) { check++; }

            if (check == 0) { return false; }
            else { return true; }
        }
        public static void Repair(string path)
        {           
            //if (path.EndsWith(@"/") == true)  //for android you need do this;; ANDROID
            if (path.EndsWith(@"\") == true)
            {
                Directory.CreateDirectory(path);
            }
            else
            {
                File.WriteAllText(path, "");
            }
        }

        // PROGRESS BAR CODE
        //string text = "";
        //Console.Write(" Repairing: ");
        //switch (ColorCH)
        //{
        //    case "green":
        //        Console.ForegroundColor = ConsoleColor.DarkGreen;
        //        break;
        //    default:
        //        Console.ForegroundColor = ConsoleColor.Green;
        //        break;
        //}
        //for (int i = 0; i < 10; i++)
        //{
        //    Thread.Sleep(110);
        //    text += "\u2551";
        //    Console.Write(text);
        //}
        //Console.WriteLine();

        #endregion
    }
    public class Error : Kernel
    {
        public static void Command_Not_Found(string input)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Break: '{0}' Not Found. Please Try 'Help'.", input.Trim());
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void Command_Not_Found_Did_You_Mean(string input)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Break: '{0}' Not Found.", input.Trim());
            Console.WriteLine(" Did You Mean: " + string.Join(", ", Shell.suggestions) + " ?");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }

        public static void ColorNotFound()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Color Not Found!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void PleaseSelectOption()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Please Select An Option!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void PleaseEnterOption()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Please Enter An Option!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void BadUsage(string command)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Break: '{0}' Command Bad Usage!", command.Trim());
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void DirectoryAccess()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Access This Directory!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void DirectoryNotFound(string dir)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Directory '{0}' Not Found!", dir.Trim());
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void FileNotFound(string file)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: File '{0}' Not Found!", file.Trim());
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void DriveNotFound(string drive)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Drive '{0}' Not Found!", drive.Trim());
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void FileWithSameName()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: There Is A File With The Same Name!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void FolderWithSameName()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: There Is A Folder With The Same Name!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        
        public static void CantRemoveDirectory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Remove A Directory!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantEditDirectory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Edit A Directory!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantRemoveFile()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Remove A File!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void DirectoryIsNotEmpty(string dirname)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Remove Directory '{0}' Because Is Not Empty!",dirname);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantCopyDirectory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Copy A Directory!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantCreateFolder()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Create Folder!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
            
        public static void EnterNumber()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Please Enter Number!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void EnterDate()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Please Enter Date!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void NumberNotLimited()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Number Not Limited!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void SomethingWrong(string command)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Something Wrong In '{0}'!", command);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantFindApp(string appname)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Find App '{0}' To Run!", appname);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void FormatNotSupported()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" Break: Format Not Supported!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }

        public static void BreakFileError()
        {
            Console.WriteLine(" Break: Somethings Wrong In This Script!");
        }
        public static void PingError(string sitename)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Ping '{0}' Site!", sitename);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void VersionNotFound(string command)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Version For Command '{0}' Not Found!", command);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void PipeCommandNotFound(string command)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Command '{0}' Not Defined In Pipe!", command);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void HelpNotFound(string command)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Command '{0}' Not Found.",command);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantPipeInPipe()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Pipe In Pipe!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void AddressNotFound()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Address Not Found!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CSCantRemoveThisFile()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: System Files Are Protected And Cannot Be Remove!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CSCantRemoveThisDirectory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: System Folders Are Protected And Cannot Be Remove!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CSCantRenameThisFile()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: System Files Are Protected And Cannot Be Rename!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CSCantRenameThisDirectory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: System Folders Are Protected And Cannot Be Rename!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CSCantMoveThisFile()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: System Files Are Protected And Cannot Be Move!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CSCantMoveThisDirectory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: System Folders Are Protected And Cannot Be Move!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }

        public static void ZipAlreadyExists()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Zip Already Exists!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void RegistryNotFound()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Registry Not Found!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }

        public static void FileIsEmpty(string filename)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: File '{0}' Is Empty!",filename);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void ResultIsEmpty()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Result Is Empty!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void ProcessNotFound(string pid)
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: No Process Found With PID {0}!",pid);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void FileIsSoBig()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: File Size Is So Big!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void PleaseEnterName()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Please Enter Name!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
       
      
        public static void RestorePointNotCompatible()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Restore Point Is Not Compatible With Patch {0}!",Patch_Version);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void RestorePointBroken()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Restore Point Is Broken!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void HighSecurityIsOn()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: This Feature In Not Available Because High Security Mode Is On!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void NotEnoughMemory()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Not Enough Memory To Do Process!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void ResourceDeleted()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Resource Is Deleted Cant Move!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void CantMoveFolderInSameFolder()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(" CludeCore: Cant Move Folder Into Same Folder!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
        public static void BackupNotFound()
        {
            switch (ColorCH)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            Console.WriteLine(@" CludeCore: Backup Not Found In {0}Backup\main.bak Address!",Default_Address);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
    }
}


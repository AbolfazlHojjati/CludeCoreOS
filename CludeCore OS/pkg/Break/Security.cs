using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace Break_Language
{
    class Security : Code
    {
        public static void Break_ShowScriptSecurity()
        {
            Console.WriteLine();
            Console.WriteLine("Path: " + CludeCoreOS.Kernel.Address);
            Console.WriteLine();
            string[] files = Directory.GetFiles(CludeCoreOS.Kernel.Address);
            if (files.Length == 0)
            {
                Console.WriteLine("No Break File Find In Address: " + Address);
            }
            else
            {
                foreach (var file in files)
                {
                    if (file.EndsWith(".brk"))
                    {
                        string checkup_text = "";
                        int check = 0;
                        string output = Break_SecurityScan(file);
                        string[] arg = output.Split('|');
                        if (arg.Length == 1)
                        {
                            check = 0;
                        }
                        else if (arg.Length == 2)
                        {
                            check = Convert.ToInt32(arg[0]);
                            checkup_text = arg[1];
                        }
                        if (check >= 1)
                        {
                            if (check == 1)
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
                            if (check == 2 || check == 3)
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
                            if (check >= 4)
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
                            checkup_text = checkup_text.Trim();
                            int index = checkup_text.Trim().LastIndexOf(",");
                            checkup_text = checkup_text.Remove(index);
                            checkup_text += ".";
                            string space = "";
                            for (int i = 0; i < 10 - Path.GetFileName(file).Length; i++)
                            {
                                space += " ";
                            }
                            Console.Write("{0}| This File Can Be Dangerous Because: Can {1}", space, checkup_text);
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
        public static string Break_SecurityScan(string file)
        {
            string checkup_text = "";
            int check = 0, off_remove = 0, off_removedir = 0, off_rename = 0, off_move_paste = 0, off_use = 0, off_renamedir = 0, off_wget = 0, off_kill = 0, off_web = 0, off_run = 0, off_dns = 0, off_devlist = 0, off_wssv = 0, off_nslockup = 0;
            List<string> text = new List<string>();
            text.AddRange(File.ReadAllLines(Address + Path.GetFileName(file)));
            int length = text.Count();
            for (int i = 0; i < length; i++)
            {
                if (off_remove == 0)
                {
                    if (text[i].StartsWith("command|command.remove|") || text[i].StartsWith("loop|command.remove|"))
                    {
                        check++;
                        checkup_text += "Remove A File, ";
                        off_remove = 1;
                    }
                }
                if (off_removedir == 0)
                {
                    if (text[i].StartsWith("command|command.removedir|") || text[i].StartsWith("command|command.removedir.all|") || text[i].StartsWith("loop|command.removedir|") || text[i].StartsWith("loop|command.removedir.all|"))
                    {
                        check++;
                        checkup_text += "Remove A Folder, ";
                        off_removedir = 1;
                    }
                }
                if (off_rename == 0)
                {
                    if (text[i].StartsWith("command|command.rename|") || text[i].StartsWith("loop|command.rename|"))
                    {
                        check++;
                        checkup_text += "Rename A File, ";
                        off_rename = 1;
                    }
                }
                if (off_renamedir == 0)
                {
                    if (text[i].StartsWith("command|command.renamedir|") || text[i].StartsWith("loop|command.renamedir|"))
                    {
                        check++;
                        checkup_text += "Rename A Folder, ";
                        off_renamedir = 1;
                    }
                }
                if (off_move_paste == 0)
                {
                    if (text[i].StartsWith("command|command.move|") || text[i].StartsWith("command|command.paste|") || text[i].StartsWith("loop|command.move|") || text[i].StartsWith("loop|command.paste|"))
                    {
                        check++;
                        checkup_text += "Move Or Paste A File, ";
                        off_move_paste = 1;
                    }
                }
                if (off_use == 0)
                {
                    if (text[i].StartsWith("command|command.break.load|") || text[i].StartsWith("loop|command.break.load|"))
                    {
                        check++;
                        checkup_text += "Use Other Break File, ";
                        off_use = 1;
                    }
                }
                if (off_wget == 0)
                {
                    if (text[i].StartsWith("command|command.wget|") || text[i].StartsWith("loop|command.wget|"))
                    {
                        check++;
                        checkup_text += "Download A File, ";
                        off_wget = 1;
                    }
                }
                if (off_kill == 0)
                {
                    if (text[i].StartsWith("command|command.kill|") || text[i].StartsWith("loop|command.kill|"))
                    {
                        check++;
                        checkup_text += "Kill A Task, ";
                        off_kill = 1;
                    }
                }
                if (off_web == 0)
                {
                    if (text[i].StartsWith("command|command.web|") || text[i].StartsWith("loop|command.web|"))
                    {
                        check++;
                        checkup_text += "Open Web Site, ";
                        off_web = 1;
                    }
                }
                if (off_run == 0)
                {
                    if (text[i].StartsWith("command|command.run|") || text[i].StartsWith("loop|command.run|"))
                    {
                        check++;
                        checkup_text += "Open App, ";
                        off_run = 1;
                    }
                }
                if (off_dns == 0)
                {
                    if (text[i].StartsWith("command|command.dns|") || text[i].StartsWith("loop|command.dns|"))
                    {
                        check++;
                        checkup_text += "Show DNS, ";
                        off_run = 1;
                    }
                }
                if (off_devlist == 0)
                {
                    if (text[i].StartsWith("command|command.devlist|") || text[i].StartsWith("loop|command.devlist|"))
                    {
                        check++;
                        checkup_text += "Show Devices Name, ";
                        off_run = 1;
                    }
                }
                if (off_wssv == 0)
                {
                    if (text[i].StartsWith("command|command.wssv|") || text[i].StartsWith("loop|command.wssv|"))
                    {
                        check++;
                        checkup_text += "Show WebSite Source, ";
                        off_run = 1;
                    }
                }
                if (off_nslockup == 0)
                {
                    if (text[i].StartsWith("command|command.nslockup|") || text[i].StartsWith("loop|command.nslockup|"))
                    {
                        check++;
                        checkup_text += "Get IP Or HostName Of WebSite, ";
                        off_run = 1;
                    }
                }
            }
            if (check >= 1)
            {
                return check.ToString() + "|" + checkup_text;
            }
            else { return "0"; }
            text.Clear();
        }
    }
}

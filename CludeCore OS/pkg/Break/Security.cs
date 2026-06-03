using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace Break_Language
{
    class Security : Code
    {
        
        public static string Break_SecurityScan(string filename)
        {
            Dictionary<string, string> rules = new Dictionary<string, string>()
            {
                {"command|command.remove|", "Remove A File, " },
                {"loop|command.remove|", "Remove A File, "},
                {"command|command.removedir|", "Remove A Folder, " },
                {"command|command.removedir.all|", "Remove A Folder, " },
                {"loop|command.removedir|","Remove A Folder, " },
                {"loop|command.removedir.all|","Remove A Folder, " },
                {"command|command.rename|","Rename A File, " },
                {"loop|command.rename|","Rename A File, " },
                {"command|command.renamedir|","Rename A Folder, " },
                {"loop|command.renamedir|","Rename A Folder, " },
                {"command|command.move|","Move Or Paste A File, " },
                {"command|command.paste|","Move Or Paste A File, " },
                {"loop|command.move|","Move Or Paste A File, " },
                {"loop|command.paste|","Move Or Paste A File, " },
                {"command|command.break.load|","Use Other Break File, " },
                {"loop|command.break.load|","Use Other Break File, " },
                {"command|command.wget|","Download A File, " },
                {"loop|command.wget|","Download A File, " },
                {"command|command.web|","Open Web Site, " },
                {"loop|command.web|","Open Web Site, " },
                {"command|command.run|","Open App, " },
                {"loop|command.run|","Open App, " },
                {"command|command.dns|","Show DNS, " },
                {"loop|command.dns|","Show DNS, " },
                {"command|command.devlist|","Show Devices Name, " },
                {"loop|command.devlist|","Show Devices Name, " },
                {"command|command.wssv|","Show Website Source, " },
                {"loop|command.wssv|","Show Website Source, " },
                {"command|command.nslockup|","Get IP Or HostName Of Website, " },
                {"loop|command.nslockup|","Get IP Or HostName Of Website, " }
            };
            int securityLevel = 0;
            string result_text = "";
            List<string> text = new List<string>();
            text.AddRange(File.ReadAllLines(Address + Path.GetFileName(filename)));
            foreach (var rule in rules)
            {
                if (text.Any(x => x.Trim().ToLower().StartsWith(rule.Key)))
                {
                    securityLevel++;
                    result_text += rule.Value;
                }
            }
            if (securityLevel >= 1)
            {
                return securityLevel.ToString() + "|" + result_text;
            }
            else
            {
                return "0|";
            }                                                                                
        }













    }
}

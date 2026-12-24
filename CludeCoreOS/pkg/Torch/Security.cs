using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Torch
{
    public class TorchSecurity : Core
    {
        public int securityLevel;
        public string securityResult;

        private static Dictionary<string, string> rules = new Dictionary<string, string>()
        {
             {">", "Use CludeCore Shell And Run Commands, "},
             {"open.app", "Open System App, " },
             {"open.link", "Open Website Link, " },
             {"file.addtext","Add Text To File, " },
             {"file.appendtext","Append Text To File, " },
             {"file.writetext","Write Text To File, " },
             {"file.cleartext","Clear Text From File, " },
             {"file.move","Move A File, " },
             {"file.remove","Remove A File, " },
             {"folder.move","Move A Folder, " },
             {"folder.remove","Remove A Folder, " }
        };        
        public static TorchSecurity SecurityScan(string filename, bool startup)
        {           
            int securityLevel = 0;
            string result_text = "";
            TorchSecurity security = new TorchSecurity();
            try
            {
                List<string> text = new List<string>();
                if (startup)
                {
                    text.AddRange(File.ReadAllLines(Core_Address + filename));
                }
                else
                {
                    text.AddRange(File.ReadAllLines(Address + filename));
                }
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
                    security.securityLevel = securityLevel;
                    security.securityResult = result_text;
                    return security;
                }
                else
                {
                    security.securityLevel = 0;
                    security.securityResult = "";
                    return security;
                }
            }
            catch (OutOfMemoryException)
            {
                CludeCoreOS.Error.FileIsSoBig();
                security.securityLevel = 0;
                security.securityResult = "";
                return security;
            }
            catch (OverflowException)
            {
                CludeCoreOS.Error.FileIsSoBig();
                security.securityLevel = 0;
                security.securityResult = "";
                return security;
            }

        }
    }
}

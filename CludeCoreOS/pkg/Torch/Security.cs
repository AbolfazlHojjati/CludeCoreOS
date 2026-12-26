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

        public static Dictionary<string, string> Rules = new Dictionary<string, string>()
        {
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
        public static TorchSecurity SecurityScan(string address)
        {           
            address = address.Trim();
            int securityLevel = 0;
            string result_text = "";
            TorchSecurity security = new TorchSecurity();
            try
            {
                List<string> text = new List<string>();
                text.AddRange(File.ReadLines(address));
                foreach (var rule in Rules)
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
                Error.Show(Error.Message.FileIsSoBig);
                security.securityLevel = 0;
                security.securityResult = "";
                return security;
            }
            catch (OverflowException)
            {
                Error.Show(Error.Message.FileIsSoBig);
                security.securityLevel = 0;
                security.securityResult = "";
                return security;
            }

        }
    }
}

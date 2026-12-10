using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;

namespace Torch
{
    public class Security : Core
    {
        private static Dictionary<string, string> rules = new Dictionary<string, string>()
        {
             {">", "Use CludeCore Shell And Run Commands, "},
             {"open.app", "Open System App, " },
             {"open.link", "Open Website Link, " },
             {"file.addtext","Add Text To File, " },
             {"file.writetext","Write Text To File, " },
             {"file.cleartext","Clear Text From File, " },
             {"file.move","Move A File, " },
             {"file.remove","Remove A File, " },
             {"folder.move","Move A Folder, " },
             {"folder.remove","Remove A Folder, " }
        };
        public static string Torch_SecurityScan(string filename, bool startup)
        {           
            int securityLevel = 0;
            string result_text = "";
            try
            {
                List<string> text = new List<string>();
                if (startup)
                {
                    text.AddRange(File.ReadAllLines(Core_Address + Path.GetFileName(filename)));
                }
                else
                {
                    text.AddRange(File.ReadAllLines(Address + Path.GetFileName(filename)));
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
                    return securityLevel.ToString() + "|" + result_text;
                }
                else
                {
                    return "0|";
                }
            }
            catch (OutOfMemoryException)
            {
                CludeCoreOS.Error.FileIsSoBig();
                return "0|";
            }
            catch (OverflowException)
            {
                CludeCoreOS.Error.FileIsSoBig();
                return "0|";
            }

        }
    }
}

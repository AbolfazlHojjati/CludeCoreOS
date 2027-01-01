using CludeCoreOS;
using System;

namespace Torch
{
    internal class utility_help
    {
        public static void HelpUpdate()
        {
            Torch.HelpEntry pwdHelp = new Torch.HelpEntry()
            {
                Name = "pwd",
                Group = "Utility Library",
                Info = "Show Current Address",
                Syntax = "pwd()",
                Value = "",
                Return = ""
            };
            Torch.HelpEntry lsHelp = new Torch.HelpEntry()
            {
                Name = "ls",
                Group = "Utility Library",
                Info = "Show Current Address Contents",
                Syntax = "ls()",
                Value = "",
                Return = ""
            };
            Torch.HelpEntry cdHelp = new Torch.HelpEntry()
            {
                Name = "cd",
                Group = "Utility Library",
                Info = "Change Current Address",
                Syntax = "cd(value)",
                Value = "string{address}",
                Return = ""
            };
            Torch.HelpEntry exitHelp = new Torch.HelpEntry()
            {
                Name = "exit",
                Group = "Utility Library",
                Info = "Exit Appication",
                Syntax = "exit()",
                Value = "",
                Return = ""
            };
            Torch.HelpEntry catHelp = new Torch.HelpEntry()
            {
                Name = "cat",
                Group = "Utility Library",
                Info = "Show File Contents",
                Syntax = "cat(value)",
                Value = "string{filename}",
                Return = ""
            };
            Torch.HelpEntry clearHelp = new Torch.HelpEntry()
            {
                Name = "clear",
                Group = "Utility Library",
                Info = "Clear Screen",
                Syntax = "clear()",
                Value = "",
                Return = ""
            };
            Torch.HelpEntry timeHelp = new Torch.HelpEntry()
            {
                Name = "time",
                Group = "Utility Library",
                Info = "Show Current Time",
                Syntax = "time()",
                Value = "",
                Return = ""
            };
            Torch.HelpEntry dateHelp = new Torch.HelpEntry()
            {
                Name = "date",
                Group = "Utility Library",
                Info = "Show Current Date",
                Syntax = "date()",
                Value = "",
                Return = ""
            };
            Torch.Core.Torch_Add_Help(pwdHelp);
            Torch.Core.Torch_Add_Help(lsHelp);
            Torch.Core.Torch_Add_Help(cdHelp);
            Torch.Core.Torch_Add_Help(exitHelp);
            Torch.Core.Torch_Add_Help(catHelp);
            Torch.Core.Torch_Add_Help(clearHelp);
            Torch.Core.Torch_Add_Help(timeHelp);
            Torch.Core.Torch_Add_Help(dateHelp);
        }
    }
}

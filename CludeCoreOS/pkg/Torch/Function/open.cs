using System;
using System.Diagnostics;

namespace Torch
{
    public partial class function_class : RunTimeEnvironment
    {
        public static void open_app(string appname)
        {
            if (Is_Value_Empty(appname)) { Error.Show(Error.Message.WSLMethodNeedArg); }
            else
            {
                appname = Replace_Variable_With_Value(appname);
                try
                {
                    Process.Start(appname.Trim());
                }
                catch (Exception)
                {
                    Error.Show(Error.Message.AppNotFound);
                }
            }
        }
        public static void open_link(string link)
        {
            link = Replace_Variable_With_Value(link);
            try
            {
                Process.Start("chrome.exe",link.Trim());
            }
            catch (Exception)
            {
                Error.Show(Error.Message.AppNotFound);
            }
        }

    }
}

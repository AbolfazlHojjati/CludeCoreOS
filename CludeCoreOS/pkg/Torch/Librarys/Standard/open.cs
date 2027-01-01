using System;
using System.ComponentModel;
using System.Diagnostics;

namespace Torch
{
    public partial class StandardLibrary : RunTimeEnvironment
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
                Uri uri;

                if (!Uri.TryCreate(link.Trim(), UriKind.Absolute, out uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                {
                    Error.Show(Error.Message.InvalidLink);
                    return;
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = uri.AbsoluteUri,
                    UseShellExecute = true
                });
            }
            catch (Win32Exception)
            {
                Error.Show(Error.Message.NoBrowserFound);
            }
        }

    }
}

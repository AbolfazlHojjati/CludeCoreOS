using System;
using System.ComponentModel;
using System.Diagnostics;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void web(string link)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("web");
                try
                {
                    Uri uri;

                    if (!Uri.TryCreate(link.Trim(), UriKind.Absolute, out uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                    {
                        Error.InvalidLink();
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
                   Error.NoBrowserFound();
                }
                catch (Exception ex)
                {
                    Error.SomethingWrong("web");
                }
            }
        }
    }
}

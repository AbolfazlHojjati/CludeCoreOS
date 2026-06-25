using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void chdrive(string drive)
        {
            History.Add("chdrive");
            drive = drive.Trim().ToUpper();
            if (drive.Trim().Length == 1 && drive.Trim().Contains(@"\") == false && drive.Trim().Contains(@":") == false)
            {
                drive = drive + @":\";
                if (Directory.Exists(drive))
                {
                    Address = drive;
                    Result = drive;
                }
                else
                {
                    drive = drive.Remove(1);
                    Error.DriveNotFound(drive.Trim());
                }
            }
            else
            {
                Error.DriveNotFound(drive.Trim());
            }
        }
    }
}

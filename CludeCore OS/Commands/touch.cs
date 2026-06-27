using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void touch(string input)
        {
            History.Add("touch");
            if (Directory.Exists(Address))
            {
                string[] arg = input.Trim().Split(' ');
                for (int i = 0; i < arg.Length; i++)
                {
                    if (arg[i].Trim() != "")
                    {
                        if (File.Exists(Address + arg[i].Trim()))
                        {
                            Error.FileWithSameName();
                        }
                        else
                        {
                            try
                            {
                                File.WriteAllText(Address + arg[i].Trim(), "");
                                Result = input.Trim();
                            }
                            catch (IOException)
                            {
                                Error.EnterFilenameNotDirectory();
                            }
                            catch(UnauthorizedAccessException)
                            {
                                Error.FolderWithSameName();
                            }
                            catch (NotSupportedException)
                            {
                                Error.NamingProblem();
                            }
                            catch (ArgumentException)
                            {
                                Error.NamingProblem();
                            }
                        }
                    }
                }
            }
            else
            {
                Error.AddressNotFound();
            }
        }
    }
}

using System;
using System.IO;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void filetext_add(string input)
        {
            History.Add("filetext");
            if (Directory.Exists(Address))
            {
                string[] arg = input.Trim().Split(new[] { ' ' },2);
                if (arg.Length == 2)
                {
                    try
                    {
                        if (File.Exists(Address + arg[0].Trim()))
                        {
                            File.AppendAllText(Address + arg[0].Trim(), arg[1] + "\n");
                        }
                        else
                        {

                            File.WriteAllText(Address + arg[0].Trim().Trim(), "");
                            File.AppendAllText(Address + arg[0].Trim(), arg[1] + "\n");
                        }
                    }
                    catch (IOException)
                    {
                        Error.EnterFilenameNotDirectory();
                    }
                    catch (UnauthorizedAccessException)
                    {
                        if (Directory.Exists(Address + arg[0].Trim() + @"\"))
                        {
                            Error.CantEditDirectory();
                        }
                        else
                        {
                            Error.FileIsReadOnly();
                        }
                    }
                    catch (NotSupportedException)
                    {
                        Error.NamingProblem();
                    }
                    catch (ArgumentException)
                    {
                        Error.NamingProblem();
                    }
                    catch(OutOfMemoryException)
                    {
                        Error.FileIsSoBig();   
                    }
                    catch (OverflowException)
                    {
                        Error.FileIsSoBig();
                    }
                }
                else
                {
                    Error.BadUsage("filetext");
                }
            }
            else
            {
                Error.AddressNotFound();
            }
        }
        public static void filetext_append(string input)
        {
            History.Add("filetext");
            if (Directory.Exists(Address))
            {
                string[] arg = input.Trim().Split(new[] { ' ' }, 2);
                if (arg.Length == 2)
                {
                    try
                    {
                        if (File.Exists(Address + arg[0].Trim()))
                        {
                            File.AppendAllText(Address + arg[0].Trim(), arg[1]);
                        }
                        else
                        {

                            File.WriteAllText(Address + arg[0].Trim().Trim(), "");
                            File.AppendAllText(Address + arg[0].Trim(), arg[1]);
                        }
                    }
                    catch (IOException)
                    {
                        Error.EnterFilenameNotDirectory();
                    }
                    catch (UnauthorizedAccessException)
                    {
                        if (Directory.Exists(Address + arg[0].Trim() + @"\"))
                        {
                            Error.CantEditDirectory();
                        }
                        else
                        {
                            Error.FileIsReadOnly();
                        }
                    }
                    catch (NotSupportedException)
                    {
                        Error.NamingProblem();
                    }
                    catch (ArgumentException)
                    {
                        Error.NamingProblem();
                    }
                    catch (OutOfMemoryException)
                    {
                        Error.FileIsSoBig();
                    }
                    catch (OverflowException)
                    {
                        Error.FileIsSoBig();
                    }
                }
                else
                {
                    Error.BadUsage("filetext");
                }
            }
            else
            {
                Error.AddressNotFound();
            }
        }
        public static void filetext_write(string input)
        {
            History.Add("filetext");
            if (Directory.Exists(Address))
            {
                string[] arg = input.Trim().Split(new[] { ' ' },2);
                if (arg.Length == 2)
                {
                    try
                    {
                        File.WriteAllText(Address + arg[0].Trim(), arg[1]);
                    }
                    catch (IOException)
                    {
                        Error.EnterFilenameNotDirectory();
                    }
                    catch (UnauthorizedAccessException)
                    {
                        if (Directory.Exists(Address + arg[0].Trim() + @"\"))
                        {
                            Error.CantEditDirectory();
                        }
                        else
                        {
                            Error.FileIsReadOnly();
                        }
                    }
                    catch (NotSupportedException)
                    {
                        Error.NamingProblem();
                    }
                    catch (ArgumentException)
                    {
                        Error.NamingProblem();
                    }
                    catch (OutOfMemoryException)
                    {
                        Error.FileIsSoBig();
                    }
                    catch (OverflowException)
                    {
                        Error.FileIsSoBig();
                    }
                }
                else
                {
                    Error.BadUsage("filetext");
                }
            }
            else
            {
                Error.AddressNotFound();
            }
        }
        public static void filetext_clear(string filename)
        {
            History.Add("filetext");
            if (Directory.Exists(Address))
            {
                if (File.Exists(Address + filename.Trim()))
                {
                    try
                    {
                        File.WriteAllText(Address + filename.Trim(), "");
                    }
                    catch (IOException)
                    {
                        Error.EnterFilenameNotDirectory();
                    }
                    catch (UnauthorizedAccessException)
                    {
                        if (Directory.Exists(Address +filename.Trim() + @"\"))
                        {
                            Error.CantEditDirectory();
                        }
                        else
                        {
                            Error.FileIsReadOnly();
                        }
                    }
                    catch (NotSupportedException)
                    {
                        Error.NamingProblem();
                    }
                    catch (ArgumentException)
                    {
                        Error.NamingProblem();
                    }
                    catch (OutOfMemoryException)
                    {
                        Error.FileIsSoBig();
                    }
                    catch (OverflowException)
                    {
                        Error.FileIsSoBig();
                    }
                }
                else
                {
                    Error.FileNotFound(filename.Trim());
                }
            }
            else
            {
                Error.AddressNotFound();
            }
        }
    }
}

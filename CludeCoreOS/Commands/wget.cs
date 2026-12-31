using System;
using System.IO;
using System.Net.Http;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {       
        public static void wget(string input)
        {
            if (high_security_switch == "on") { Error.HighSecurityIsOn(); }
            else
            {
                History.Add("wget");
                string[] arg = input.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (arg.Length == 2)
                {
                    string path = Path.Combine(Address, arg[1].Trim());
                    if (File.Exists(path) || Directory.Exists(path))
                    {
                        Error.FileWithSameName();
                    }
                    else
                    {
                        HttpResponseMessage response = null;
                        Stream stream = null;
                        FileStream file = null;
                        try
                        {
                            Console.CursorVisible = false;
                            isDownloading = true;
                            response = Kernel.client.GetAsync(arg[0].Trim(), HttpCompletionOption.ResponseHeadersRead).GetAwaiter().GetResult();
                            response.EnsureSuccessStatusCode();
                            long total = response.Content.Headers.ContentLength ?? 0;
                            long received = 0;
                            stream = response.Content.ReadAsStream();
                            file = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
                            byte[] buffer = new byte[81920];
                            int read;
                            while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                            {
                                file.Write(buffer, 0, read);
                                received += read;
                                if (total > 0)
                                {
                                    int percentage = (int)(received * 100 / total);
                                    Console.Write($"\r{percentage}% ({received}/{total}) Byte");
                                }
                                else
                                {
                                    Console.Write($"\r{received} Bytes downloaded");
                                }
                            }
                            Console.WriteLine();
                            Console.WriteLine();
                        }
                        catch (Exception)
                        {
                            Error.SomethingWrong("wget");
                        }
                        finally
                        {
                            file?.Dispose();
                            stream?.Dispose();
                            response?.Dispose();
                            isDownloading = false;
                            Console.CursorVisible = true;
                        }
                    }
                }
                else
                {
                    Error.BadUsage("wget");
                }
                Registry.Registry_Load();
            }
        }    
    }
}

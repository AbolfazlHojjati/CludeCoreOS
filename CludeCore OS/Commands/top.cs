using System;
using System.Diagnostics;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void top()
        {
            History.Add("top");
            Console.WriteLine();
            Console.WriteLine("PID\t\t\tName\t\t\t\t\t\t\t    Mem");
            string line = "";
            for (int i = 0; i < Console.WindowWidth; i++)
            {
                line += "-";
            }
            Console.WriteLine(line);
            Process[] processList = Process.GetProcesses();
            EmptyResultPipe();
            foreach (Process p in processList)
            {
                try
                {
                    double memory = p.WorkingSet64 / 1024 / 1024;
                    string pid = p.Id.ToString();
                    string name = p.ProcessName;
                    string mem = memory.ToString("F2");
                    string space = "";
                    for (int i = 0; i < 60 - name.Length; i++)
                    {
                        space += " ";
                    }
                    Console.WriteLine("{0}\t\t\t{1}{2}{3}", pid, name, space, mem);                
                    Result += pid + "\n";
                }
                catch { }
            }
            Console.WriteLine();
            Console.WriteLine("Total Tasks: " + processList.Length);
            Console.WriteLine();
        }
    }
}

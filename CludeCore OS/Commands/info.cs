using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void info()
        {
            History.Add("info");
            Console.WriteLine("CludeCore OS, A Open Source Operating System ");
            Console.WriteLine("Without Need To Boot On System & Can Be Install ");
            Console.WriteLine("On Other OS Like Windows, Finished On 26 Sep 2024 In C#.");
            Console.WriteLine();
            Console.WriteLine("Please Report Any Bug To Us.");
            Console.WriteLine("Email: cludeos.reports@gmail.com");
            Result = "CludeCore OS, A Open Source Operating System " + "\n" + "Without Need To Boot On System & Cant Be Install " + "\n" + "On Other OS Like Windows, Finished On 26 Sep 2024 In C#." + "\n" + " " + "\n" + "Please Report Any Bug To Us." + "\n" + "Email: cludeos.reports@gmail.com";
        }
    }
}

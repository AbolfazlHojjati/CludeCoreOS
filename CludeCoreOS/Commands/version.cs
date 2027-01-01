using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void version()
        {
            History.Add("version");
            Console.WriteLine("CludeCore: v{0} Patch {1}", CludeCore_Version, Patch_Version);
            Console.WriteLine("Torch: v{0}", Torch.Core.Torch_Version);
            Result = CludeCore_Version + " Patch " + Patch_Version + "\n" + Torch.Core.Torch_Version;
            Console.WriteLine();
            Console.WriteLine("Version Notes: ");
            Console.WriteLine();
            Console.WriteLine("-Rewrite Variable And Method In Torch For Add Support For Locals Variable In Method.");
            Console.WriteLine("-New Syntax For Create Methods With Args.");
            Console.WriteLine("-Add Import To Torch For Import User Or Build-In Torch Librarys.");
            Console.WriteLine("-Add 2 New Debug Menu Trace And Assert.");
            Console.WriteLine("-Change CludeCore .Net From 4.8.1 To 9.");
            Console.WriteLine("-Remove All Torch Dependency From CludeCore.");
            Console.WriteLine("-Fix So Much Torch Bugs, Better Coding For Use In Other Places Also Optimized.");
            Console.WriteLine("-Remove run new Command.");
            Console.WriteLine("-Rewrite wget,wssv With AI.");
            Console.WriteLine("-Better Help Output In Torch.");
            Console.WriteLine("-Remove time Command Run Torch Files, Now Use torch time <filename>.");
            Console.WriteLine("-Fix Brix Bug With .run Always Save File.");
            Console.WriteLine("-Add New Option For RealTime Protection For Restart.");            
            Console.WriteLine("-New Torch math.pi() Usecases.");
           
            //Console.WriteLine();
            //Console.WriteLine("Post-Release Changes: ");
            //Console.WriteLine();
            //Console.WriteLine("+.");

            Console.WriteLine();
        }




        public static void ver()
        {
            History.Add("version");
            Console.WriteLine("CludeCore: v{0} Patch {1}", CludeCore_Version, Patch_Version);
            Console.WriteLine("Torch: v{0}", Torch.Core.Torch_Version);
            Result = CludeCore_Version + " Patch " + Patch_Version + "\n" + Torch.Core.Torch_Version;
        }
        public static void version_changelog()
        {
            History.Add("version");
            Console.WriteLine(ReadResource("CludeCoreOS.changelog.txt"));
        }
    }
}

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
            Console.WriteLine("-Add Torch Language Specification.");
            Console.WriteLine("-Change Default Address For CludeCore From Drive D To E.");
            Console.WriteLine("-Fix Variable Replacing Bug In Torch.");
            Console.WriteLine("-Change sha1x Command Name To hash64.");
            Console.WriteLine("-Fix All Help Entries Bug In Torch.");
            Console.WriteLine("-Update info Command.");
            Console.WriteLine();
            Console.WriteLine("Post-Release Changes: ");
            Console.WriteLine();
            Console.WriteLine("+Update web and open.link method For Better Error Handling.");
            Console.WriteLine("+New Kernel Function For Render Markdown Resource.");
            Console.WriteLine("+Command info Updated And Added info.readme Option.");
            Console.WriteLine("+Better View For Torch Language Specification And Readme File.");
            Console.WriteLine("+Fix Policy Bug On Shell API In Torch.");
            Console.WriteLine("+Fix Torch Security Bugs Also Update Rules.");
            Console.WriteLine("+Fix Buffer Bug.");
            Console.WriteLine("+Fix Variable Bugs.");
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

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
            Console.WriteLine("-.");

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

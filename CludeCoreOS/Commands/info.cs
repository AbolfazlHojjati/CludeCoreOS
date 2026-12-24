using System;
using System.IO;
using System.Reflection;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void info()
        {
            History.Add("info");
            Console.WriteLine(@"CludeCore OS

Version: {0} Patch {1}

An open-source operating system that runs as a standalone application without requiring a system boot. It can be installed and executed on other operating systems, such as Windows.

Originally completed on September 26, 2024.
Developed in C#.

Documentation: 'info.readme'
GitHub: https://github.com/AbolfazlHojjati/CludeCoreOS

Please report any bugs or issues to us.
Email: cludeos.reports@gmail.com",CludeCore_Version,Patch_Version);
        }


        public static void info_readme()
        {
            History.Add("info");
            MarkdownRenderer.RenderText(ReadResource("CludeCoreOS.README.md"));
        }
    }
}

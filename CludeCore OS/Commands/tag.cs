using System;

namespace CludeCoreOS
{
    public partial class Command : Kernel
    {
        public static void tag(string text)
        {
            History.Add("tag");
            text = text.Trim();
            try
            {
                Registry.Registry_Create();
                Registry.Registry_Add("tag", text);
                Registry.Registry_Load();
                Result = text;
            }
            catch (Exception)
            {
                Error.SomethingWrong("tag");
            }
        }
        public static void tag_default()
        {
            History.Add("tag");
            Registry.Registry_Create();
            Registry.Registry_SetRegDefault("tag");
            Registry.Registry_Load();
        }
    }
}

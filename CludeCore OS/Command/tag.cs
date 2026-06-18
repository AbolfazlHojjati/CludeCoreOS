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
                Registry_Create();
                Registry_Add("tag", text);
                Registry_Load();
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
            Registry_Create();
            Registry_SetRegDefault("tag");
            Registry_Load();
        }
    }
}

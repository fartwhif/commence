using Decal.Adapter;

namespace Commence
{
    public partial class PluginCore : PluginBase
    {
        private const string validFileChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ _-[].01234567890";
        public static string MakeValidFileName(string name)
        {
            string t = "";
            foreach (char c in name)
            {
                if (validFileChars.Contains(c.ToString()))
                    t += c;
                else
                    t += "_";
            }
            t = t.TrimEnd('.');
            return t.Trim();
        }
    }
}

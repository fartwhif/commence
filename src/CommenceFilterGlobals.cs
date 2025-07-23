using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace Commence
{
    public class paket
    {
        public DateTime when { get; set; }
        public int Type { get; set; }
    }
    public sealed class CommenceFilterGlobals
    {
        private CommenceFilterGlobals() { }
        public static CommenceFilterGlobals Instance => Nested.instance;
        public static int CharacterSlots { get => Nested.instance.characterSlots; set => Nested.instance.characterSlots = value; }
        public static List<Character> Characters { get => Nested.instance.characters; set => Nested.instance.characters = value; }
        public static bool PluginCoreStarted { get => Nested.instance.pluginCoreStarted; set => Nested.instance.pluginCoreStarted = value; }

        public static DateTime MostRecent_0x02CD_Packet { get => Nested.instance._MostRecent_0x02CD_Packet; set => Nested.instance._MostRecent_0x02CD_Packet = value; }

        public static Queue<paket> messages
        {
            get
            {
                return Nested.instance._messages;
            }
        }
        private int characterSlots;
        private bool pluginCoreStarted = false;
        private DateTime _MostRecent_0x02CD_Packet = DateTime.MinValue;
        private List<Character> characters = new List<Character>();
        private Queue<paket> _messages = new Queue<paket>();

        private class Nested
        {
            // Explicit static constructor to tell C# compiler
            // not to mark type as beforefieldinit
            static Nested()
            {
            }
            internal static readonly CommenceFilterGlobals instance = new CommenceFilterGlobals();
        }
        private static string salty = "Njø†~Û…4\u000f‚‰KK";
        public static string GetCommenceDataFileName(string acctName)
        {
            using (MD5 mD5 = MD5.Create())
                return PluginCore.MakeValidFileName(Convert.ToBase64String(mD5.ComputeHash(Encoding.UTF8.GetBytes(acctName + salty))));
        }
        public static string GetCommenceDataFilePath(string acctName)
        {
            return Pathy.Combine(DataDir, $"{GetCommenceDataFileName(acctName)}.commence");
        }

        public static string DataDir
        {
            get
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                string dataDir = System.IO.Path.GetDirectoryName(assembly.CodeBase);
                return dataDir.StartsWith("file:\\") ? dataDir.Substring(6) : dataDir;
            }
        }
        public static bool GetIsLoginAllowed(string acctName)
        {
            return File.Exists(GetCommenceDataFilePath(acctName));
        }
        public static void SetIsLoginAllowed(string acctName, bool allow)
        {
            var fp = GetCommenceDataFilePath(acctName);
            var allowed = File.Exists(fp);
            if (allowed && allow)
            {
                return;
            }
            else if (allowed && !allow)
            {
                File.Delete(fp);
            }
            else if (!allowed && !allow)
            {
                return;
            }
            else if (!allowed && allow)
            {
                File.Create(fp).Close();
            }
        }
    }
}

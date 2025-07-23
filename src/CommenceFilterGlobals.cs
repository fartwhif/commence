using AcClient;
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
        public static bool GotCharList { get => Nested.instance._GotCharList; set => Nested.instance._GotCharList = value; }
        private bool _GotCharList { get; set; }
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
        private static string salty2 = "\u0001½\u001eT\u0015ô¼b\u0005õ\u001bòk'>;";
        public static string GetCommenceDataFileName(string acctName)
        {
            return md5(acctName + salty);
        }
        public static string GetCharNameDigest(string charName)
        {
            return md5(charName + salty2);
        }
        internal static string md5(string p)
        {
            using (MD5 mD5 = MD5.Create())
                return PluginCore.MakeValidFileName(Convert.ToBase64String(mD5.ComputeHash(Encoding.UTF8.GetBytes(p))));
        }
        public static string Get_AllowFile_FilePath(string acctName)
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
            if (!GotCharList)
                return false;
            var fp = Get_AllowFile_FilePath(acctName);
            if (!File.Exists(fp))
                return false;
            var logChar = File.ReadAllText(fp);
            foreach (var ch in Characters)
            {
                if (logChar == GetCharNameDigest(ch.Name))
                {
                    return true;
                }
            }
            return false;
        }
        public static bool GetIsLoginAllowed(string acctName, string charNameDigest)
        {
            if (!GotCharList)
                return false;
            var fp = Get_AllowFile_FilePath(acctName);
            if (!File.Exists(fp))
                return false;
            var logChar = File.ReadAllText(fp);
            return logChar == charNameDigest;
        }

        public static uint GetAutoLoginCharId(string acctName)
        {
            if (!GetIsLoginAllowed(acctName))
                return 0;
            var fp = Get_AllowFile_FilePath(acctName);
            var logChar = File.ReadAllText(fp);
            foreach (var ch in Characters)
            {
                if (logChar == GetCharNameDigest(ch.Name))
                {
                    return (uint)ch.Id;
                }
            }
            return 0;
        }
        public static void SetIsLoginAllowed(string acctName, string charName, bool allow)
        {
            if (allow)
            {
                CreateLoginAllowedFile(acctName, charName);
            }
            else
            {
                var fp = Get_AllowFile_FilePath(acctName);
                if (File.Exists(fp))
                    File.Delete(fp);
            }
        }
        private static void CreateLoginAllowedFile(string acctName, string charName)
        {
            var fp = Get_AllowFile_FilePath(acctName);
            var cnd = GetCharNameDigest(charName);
            File.WriteAllText(fp, cnd);
        }
    }
}

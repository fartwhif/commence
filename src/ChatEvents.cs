using System;
using System.Reflection;

namespace Commence
{
    public partial class PluginCore
    {
        private int MessageColor = 5;
        private void InitChatEvents()
        {
        }
     
        private void WriteToChat(string message)
        {
            try
            {
                Host.Actions.AddChatText(message, MessageColor);
            }
            catch (Exception ex)
            {
                //errorLogging.LogError(ErrorLogFile, ex);
            }
        }
        private void Log(string what)
        {
            WriteToChat("[Commence] " + what);
        }
        private string VersionString
        {
            get
            {
                Version ver = Assembly.GetAssembly(typeof(PluginCore)).GetName().Version;
                return $"v{ver.Major}.{ver.Minor}.{ver.Build}";
            }
        }
    }
}
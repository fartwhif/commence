using ACWatchDog.Interop;
using Decal.Adapter;
using System;
using System.Diagnostics;
using System.Linq;

namespace Commence
{
    [FriendlyName("Commence")]
    public partial class PluginCore : PluginBase
    {
        private System.Windows.Forms.Timer MainLoopTimer = null;
        private Stopwatch TimeSinceLoginStarted;
        private bool loggedIn = false;
        private bool FirstInner = true;
        private Stopwatch TimeSinceWatchDogBark = null;
        private bool WatchDogRegistered = false;

  
        protected override void Startup()
        {
            CommenceFilterGlobals.PluginCoreStarted = true;
            try
            {
                //if (!Debugger.IsAttached)
                //{
                //    Debugger.Launch();
                //}
                InitCharStats();
                //InitWorldFilter();
                //InitChatEvents();
                MainLoopTimer = new System.Windows.Forms.Timer
                {
                    Interval = 1000
                };
                MainLoopTimer.Tick += MainLoopTimer_Tick;
                MainLoopTimer.Enabled = true;
                MainLoopTimer.Start();

               

                //DBOpen();
            }
            catch (Exception ex)
            {
                //errorLogging.LogError(ErrorLogFile, ex);
            }
        }

        private void CbAllowAutoLogin_Change(object sender, CheckBoxChangeEventArgs e)
        {
            CommenceFilterGlobals.SetIsLoginAllowed(Core.CharacterFilter.AccountName, Core.CharacterFilter.Name, e.Checked);
        }

        protected override void Shutdown()
        {
            try
            {
                //DestroyChatEvents();
                DestroyCharStats();
                DestroyWorldFilter();

                //DBClose();
            }
            catch (Exception ex)
            {
                //errorLogging.LogError(ErrorLogFile, ex);
            }
        }
        private void MainLoopTimer_Tick(object sender, EventArgs e)
        {
            paket _ffg = null;
            do
            {
                _ffg = null;
                if (CommenceFilterGlobals.messages.Any())
                {
                    _ffg = CommenceFilterGlobals.messages.Dequeue();
                    if (_ffg != null)
                    {
                        if (_ffg.Type == 0x02CD)
                        {
                            CommenceFilterGlobals.MostRecent_0x02CD_Packet = DateTime.Now;
                        }
                        //Log($"message from server: {_ffg.Type:X4}");
                    }
                }
            }
            while (_ffg != null);

            if (loggedIn && TimeSinceLoginStarted != null && TimeSinceLoginStarted.Elapsed.TotalSeconds > 13)
            {
                if ((TimeSinceWatchDogBark?.Elapsed.TotalSeconds ?? int.MaxValue) > 5)
                {
                    // at char select, or server choke, then "LoginNotComplete"
                    if (Core.CharacterFilter.ClassTemplate != "LoginNotComplete")
                    {
                        if (CommenceFilterGlobals.MostRecent_0x02CD_Packet + TimeSpan.FromSeconds(15) > DateTime.Now)
                        {
                            TimeSinceWatchDogBark = Stopwatch.StartNew();
                            //Log($"Attempting send watchdog canary");
                            AppMessage resp = Client.Send(AppMessage.New($"Asheron's Call acct {Core.CharacterFilter.AccountName}", 90, true));
                            if (!WatchDogRegistered && resp != null)
                            {
                                WatchDogRegistered = true;
                                Log($"Registered with watchdog, pool occupancy: {resp.PoolSize + 1}");
                            }
                        }
                        else
                        {
                            Log($"Time since MostRecent_0x02CD_Packet: {(DateTime.Now - CommenceFilterGlobals.MostRecent_0x02CD_Packet)}");
                        }
                    }
                }
                if (FirstInner)
                {
                    Log($"CAUTION: Commence {VersionString} is running");
                    FirstInner = false;
                 
                }


            }
            else if (!loggedIn)
            {
                //DoLoginStuff();
                return;
            }
        }
    }
}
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
        private int prevPlayerCount;
        private Stopwatch TimeSinceScanFinished;
        private Stopwatch TimeSinceLoginStarted;
        private Stopwatch TimeSinceLogoff;
        private string WavFile => Path + "ding.wav";
        private bool loggedIn = false;
        private bool LoginAttempted = false;
        private int LoginPhase = 0;
        private int? CharToLogin = null;
        private Stopwatch TimeSinceLoginStuffAction;
        private bool FirstInner = true;
        private Stopwatch TimeSinceWatchDogBark = null;
        private bool WatchDogRegistered = false;

        private void DoLoginStuff()
        {
            if (LoginPhase == 0)
            {
                if (CharToLogin.HasValue && !LoginAttempted && TimeSinceLogoff != null && TimeSinceLogoff.ElapsedMilliseconds > 10000)
                {
                    LoginAttempted = true;
                    Core.Foreground();
                    EnumWindowsItem enumw = new EnumWindowsItem(Core.Decal.Hwnd);
                    int index = CharSelectCoordFinder.GetCharacterIndexById(CommenceFilterGlobals.Characters, CharToLogin.Value);
                    if (index < 0)
                    {
                        throw new Exception("failed to get character to login's index in the list");
                    }
                    Vector2D loc = CharSelectCoordFinder.GetCharacterListItemLocationByIndex(CommenceFilterGlobals.CharacterSlots, index);
                    Input.MouseMoveAbsolute(enumw.Location.X + loc.X, enumw.Location.Y + loc.Y);
                    TimeSinceLoginStuffAction = Stopwatch.StartNew();
                    LoginPhase = 1;
                }
            }
            else if (LoginPhase == 1)
            {
                if (TimeSinceLoginStuffAction.ElapsedMilliseconds > 1000)
                {
                    Core.Foreground();
                    Input.LeftClick();
                    TimeSinceLoginStuffAction = Stopwatch.StartNew();
                    LoginPhase = 2;
                }
            }
            else if (LoginPhase == 2)
            {
                if (TimeSinceLoginStuffAction.ElapsedMilliseconds > 1000)
                {
                    //806x632
                    //Host.Actions.SetCursorPosition(350, 400);//crash
                    Core.Foreground();
                    EnumWindowsItem enumw = new EnumWindowsItem(Core.Decal.Hwnd);
                    Input.MouseMoveAbsolute(enumw.Location.X + 350, enumw.Location.Y + 400);
                    TimeSinceLoginStuffAction = Stopwatch.StartNew();
                    LoginPhase = 3;
                }
            }
            else if (LoginPhase == 3)
            {
                if (TimeSinceLoginStuffAction.ElapsedMilliseconds > 1000)
                {
                    Core.Foreground();
                    Input.LeftClick();
                    TimeSinceLoginStuffAction = Stopwatch.StartNew();
                    LoginPhase = 0;
                }
            }
        }
        protected override void Startup()
        {
            CommenceFilterGlobals.PluginCoreStarted = true;
            try
            {
                //Debugger.Launch();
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

                cbAllowAutoLogin.Checked = CommenceFilterGlobals.GetIsLoginAllowed(Core.CharacterFilter.AccountName);

                cbAllowAutoLogin.Change += CbAllowAutoLogin_Change;

                //DBOpen();
            }
            catch (Exception ex)
            {
                //errorLogging.LogError(ErrorLogFile, ex);
            }
        }

        private void CbAllowAutoLogin_Change(object sender, CheckBoxChangeEventArgs e)
        {
            CommenceFilterGlobals.SetIsLoginAllowed(Core.CharacterFilter.AccountName, e.Checked);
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
                    // char logged in, then "Adventurer"
                    //if (Core.CharacterFilter.ClassTemplate == "Adventurer" || Core.CharacterFilter.ClassTemplate == "Soldier")
                    if (Core.CharacterFilter.ClassTemplate != "LoginNotComplete")
                    {
                        if (CommenceFilterGlobals.MostRecent_0x02CD_Packet + TimeSpan.FromSeconds(15) > DateTime.Now)
                        {
                            TimeSinceWatchDogBark = Stopwatch.StartNew();
                            //Log($"Attempting send watchdog canary");
                            AppMessage resp = Client.Send(AppMessage.New($"Commence for {Core.CharacterFilter.AccountName}", 90, true));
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

                else if (CharToLogin != null)
                {
                    CharToLogin = null;
                }

            }
            else if (!loggedIn)
            {
                DoLoginStuff();
                return;
            }
        }
    }
}
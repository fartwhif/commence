using Decal.Adapter;
using Decal.Adapter.Wrappers;
using System.Collections.Generic;
using System.Linq;

namespace Commence
{
    internal static class Extensions
    {
        public static WorldObject GetPlayerByIdOrName(this CoreManager cm, int id, string name)
        {
            WorldObjectCollection players = cm.WorldFilter.GetByObjectClass(ObjectClass.Player);
            if (id != 0)
            {
                WorldObject plr = players.FirstOrDefault(k => k.Id == id);
                if (plr != null)
                {
                    return plr;
                }
            }
            if (!string.IsNullOrEmpty(name))
            {
                WorldObject plr = players.FirstOrDefault(k => k.Name == name);
                if (plr != null)
                {
                    return plr;
                }
            }
            return null;
        }
       
        public static void Foreground(this CoreManager cm)
        {
            Input.SetForegroundWindow(cm.Decal.Hwnd);
            //IntPtr acWindow = Input.FindWindow("Turbine Device Class", null);
            //acWindow = Input.FindWindowByCaption(IntPtr.Zero, "Asheron's Call");
            //if (acWindow != IntPtr.Zero && acWindow != cm.Decal.Hwnd)
            //{
            //    Input.SetForegroundWindow(acWindow);
            //}
            //else
            //{
            //    Input.SetForegroundWindow(cm.Decal.Hwnd);
            //}
        }
    }
}

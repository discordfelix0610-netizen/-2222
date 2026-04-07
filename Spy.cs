using System;
using System.Collections.Generic;
using UnityEngine;

namespace SystemMetrics
{
    [Component]
    public class Spy : MonoBehaviour
    {
        public static List<Spy> Notifications = new List<Spy>();
        private long _expireTime;

        public Spy()
        {
            _expireTime = DateTimeOffset.Now.ToUnixTimeMilliseconds() + 2000L;
        }

        public static void AddNotification()
        {
            Notifications.Add(new Spy());
        }

        public static void DrawRect(Rect position, Color color, GUIContent content = null)
        {
            Color bg = GUI.backgroundColor;
            GUI.backgroundColor = color;
            GUI.Box(position, content ?? GUIContent.none, Visual.textumonoyle);
            GUI.backgroundColor = bg;
        }

        public static void DrawBorder(Rect rect, float thickness, Color color)
        {
            DrawRect(new Rect(rect.xMin - thickness / 2f, rect.yMin - thickness / 2f, rect.width + thickness, thickness), color, null);
            DrawRect(new Rect(rect.xMin - thickness / 2f, rect.yMax - thickness / 2f, rect.width + thickness, thickness), color, null);
            DrawRect(new Rect(rect.xMin - thickness / 2f, rect.yMin - thickness / 2f, thickness, rect.height + thickness), color, null);
            DrawRect(new Rect(rect.xMax - thickness / 2f, rect.yMin - thickness / 2f, thickness, rect.height + thickness), color, null);
        }

        private void OnGUI()
        {
            if (!SpyUtilities.BeingSpied)
            {
                foreach (Spy spy in Notifications)
                {
                    spy.Run();
                }
            }
        }

        public void Run()
        {
            GUI.skin = Asset.Skin;
            if (DateTimeOffset.Now.ToUnixTimeMilliseconds() <= _expireTime)
            {
                DrawBorder(Misc.SpyWin, 5f, Color.black);
                GUI.color = new Color(1f, 1f, 1f, 0f);
                Misc.SpyWin = GUILayout.Window(7, Misc.SpyWin, WindowFunction, "", Array.Empty<GUILayoutOption>());
                GUI.color = Color.white;
            }
            else
            {
                Notifications.Remove(this);
            }
        }

        private void WindowFunction(int windowId)
        {
            GUILayout.Space(0f);
            Texture2D tex = new Texture2D(345, 355, TextureFormat.RGB24, false);
            if (SpyUtilities.data != null)
                ImageConversion.LoadImage(tex, SpyUtilities.data, true);
            GUI.DrawTexture(new Rect(0f, 0f, Misc.SpyWin.width, Misc.SpyWin.height), tex);
            GUI.DragWindow();
        }
    }
}
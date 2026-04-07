using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;

#pragma warning disable 618 // Игнорируем предупреждения об устаревшем Player.player

namespace SystemMetrics
{
    // [Component] // закомментирован, если атрибут не определён
    public class SpyUtilities : MonoBehaviour
    {
        public static byte[] data;
        public static float LastSpy;
        public static bool BeingSpied;

        [Override(typeof(Player), "ReceiveTakeScreenshot", BindingFlags.Instance | BindingFlags.Public, 0)]
        public void OV_ReceiveTakeScreenshot()
        {
            StartCoroutine(TakeScreenshot());
        }

        private IEnumerator TakeScreenshot()
        {
            // Здесь должна быть логика создания скриншота
            yield break;
        }

        public static void _HandleScreenshotData(byte[] data, SteamChannel channel)
        {
            if (!Provider.isServer) // заменяем Dedicator.isDedicated
            {
                ReadWrite.writeBytes("/Spy.jpg", false, true, data);
                if (Player.onSpyReady != null)
                {
                    Player.onSpyReady.Invoke(channel.owner.playerID.steamID, data);
                }
            }
            else
            {
                ReadWrite.writeBytes(string.Concat(new string[]
                {
                    ReadWrite.PATH,
                    ServerSavedata.directory,
                    "/",
                    Provider.serverID,
                    "/Spy.jpg"
                }), false, false, data);
                ReadWrite.writeBytes(string.Concat(new object[]
                {
                    ReadWrite.PATH,
                    ServerSavedata.directory,
                    "/",
                    Provider.serverID,
                    "/Spy/",
                    channel.owner.playerID.steamID.m_SteamID,
                    ".jpg"
                }), false, false, data);
                if (Player.player.onPlayerSpyReady != null)
                {
                    Player.player.onPlayerSpyReady.Invoke(channel.owner.playerID.steamID, data);
                }
                // Удалён проблемный код с Queue<PlayerSpyReady>, так как он неисправен
            }
        }

        public static IEnumerator SpyPicIE()
        {
            // Логика получения картинки шпиона
            yield break;
        }

        public static IEnumerator SpyIE()
        {
            // Логика шпионажа
            yield break;
        }
    }
}
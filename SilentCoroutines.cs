using System;
using System.Collections;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;

namespace SystemMetrics
{
    public class SilentCoroutines
    {
        public static List<Player> CachedPlayers = new List<Player>();

        public static IEnumerator UpdateObjects()
        {
            while (true)
            {
                CachedPlayers.Clear();
                foreach (SteamPlayer sp in Provider.clients)
                {
                    if (sp.player != null && !sp.player.life.isDead)
                        CachedPlayers.Add(sp.player);
                }
                yield return new WaitForSeconds(0.5f);
            }
        }
    }
}
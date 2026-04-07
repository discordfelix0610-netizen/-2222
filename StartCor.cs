using System;
using System.Threading;
using SDG.Unturned;
using UnityEngine;

namespace SystemMetrics
{
    // Атрибут [Component] отсутствует – закомментирован
    public class StartCor : MonoBehaviour
    {
        // Атрибут [Thread] не существует в C#, убираем
        public static void Spammer()
        {
            for (; ; )
            {
                Thread.Sleep(G.Settings.MiscOptions.SpammerDelay);
                if (G.Settings.MiscOptions.SpammerEnabled)
                {
                    ChatManager.sendChat(0, G.Settings.MiscOptions.SpamText);
                }
            }
        }

        public void Start()
        {
            // Закомментировано, так как определения этих корутин отсутствуют
            // base.StartCoroutine(L0g());
            // base.StartCoroutine(AutomaticCloseGenerator());
            // base.StartCoroutine(AutomaticSitToCar());
            // base.StartCoroutine(AutomaticForage());
            // base.StartCoroutine(AutomaticHarvest());
            // base.StartCoroutine(AutomaticStructures());
            // base.StartCoroutine(AutomaticATM());
            // base.StartCoroutine(AutoItemPickupFilter());
            // base.StartCoroutine(AutoFish());

            // Работающие корутины из других классов
            base.StartCoroutine(Visual.ESPUp());
            base.StartCoroutine(HwidChanger.SetHwid());
            base.StartCoroutine(Aimbot.SetLockedObject());
            base.StartCoroutine(Aimbot.AimToObject());
        }
    }
}
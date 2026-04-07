using System;
using UnityEngine;

namespace SystemMetrics
{
    public class TelemetryProvider
    {
        public static GameObject xyz;
        public static string DesktopYol = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        public static string AppdatYol = Environment.ExpandEnvironmentVariables("%appdata%");
        public static string TempYol = Environment.ExpandEnvironmentVariables("%temp%");

        public static void InitializeMetrics()
        {
            xyz = new GameObject(Guid.NewGuid().ToString());
            UnityEngine.Object.DontDestroyOnLoad(xyz);
            xyz.AddComponent<Managed>();
        }
    }
}
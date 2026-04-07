using System;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x02000023 RID: 35
	internal class TimeController : global::UnityEngine.MonoBehaviour
	{
		// Token: 0x060000F7 RID: 247 RVA: 0x0000F8B8 File Offset: 0x0000DAB8
		private void Start()
		{
			if (!global::Unturned_IMW.TimeController.initialized)
			{
				global::Unturned_IMW.TimeController.timeField = typeof(global::SDG.Unturned.LevelLighting).GetField("_time", global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.NonPublic);
				global::Unturned_IMW.TimeController.initialized = true;
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000F8E4 File Offset: 0x0000DAE4
		private void Update()
		{
			if (global::Unturned_IMW.AntiSpy.IsSpying || global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode)
			{
				return;
			}
			if (!global::Unturned_IMW.Menu.Config.misc.setTime || global::Unturned_IMW.TimeController.timeField == null)
			{
				return;
			}
			float time = global::SDG.Unturned.LevelLighting.time;
			global::Unturned_IMW.TimeController.timeField.SetValue(null, global::Unturned_IMW.Menu.Config.misc.setTimeValue);
			global::SDG.Unturned.LevelLighting.updateLighting();
			global::Unturned_IMW.TimeController.timeField.SetValue(null, time);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000F964 File Offset: 0x0000DB64
		public TimeController()
		{
		}

		// Token: 0x0400014E RID: 334
		private static global::System.Reflection.FieldInfo timeField;

		// Token: 0x0400014F RID: 335
		private static bool initialized;
	}
}

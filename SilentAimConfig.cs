using System;
using SDG.Unturned;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x02000018 RID: 24
	[global::System.Serializable]
	public class SilentAimConfig
	{
		// Token: 0x0600009F RID: 159 RVA: 0x00007EC8 File Offset: 0x000060C8
		public SilentAimConfig()
		{
		}

		// Token: 0x040000B7 RID: 183
		[global::UnityEngine.Header("Основные настройки")]
		public bool enabled;

		// Token: 0x040000B8 RID: 184
		public float distance = 300f;

		// Token: 0x040000B9 RID: 185
		public float fov = 15f;

		// Token: 0x040000BA RID: 186
		[global::UnityEngine.Header("Визуальные настройки")]
		public bool showFOV;

		// Token: 0x040000BB RID: 187
		public bool showLine;

		// Token: 0x040000BC RID: 188
		public global::UnityEngine.Color fovColor = global::UnityEngine.Color.white;

		// Token: 0x040000BD RID: 189
		public global::UnityEngine.Color lineColor = global::UnityEngine.Color.red;

		// Token: 0x040000BE RID: 190
		[global::UnityEngine.Header("Цели")]
		public bool targetPlayers;

		// Token: 0x040000BF RID: 191
		public bool targetZombies;

		// Token: 0x040000C0 RID: 192
		public global::SDG.Unturned.ELimb targetLimb = 0xD;

		// Token: 0x040000C1 RID: 193
		public int targetMode = 1;

		// Token: 0x040000C2 RID: 194
		public bool throughWalls;

		// Token: 0x040000C3 RID: 195
		[global::UnityEngine.Header("Умные настройки")]
		public bool visibleOnly = true;

		// Token: 0x040000C4 RID: 196
		public bool prioritizeClosest = true;

		// Token: 0x040000C5 RID: 197
		[global::UnityEngine.Header("Распределение попаданий")]
		public bool useHitboxDistribution;

		// Token: 0x040000C6 RID: 198
		public float headshotChance = 70f;

		// Token: 0x040000C7 RID: 199
		public float chestChance = 20f;

		// Token: 0x040000C8 RID: 200
		public float armsChance = 5f;

		// Token: 0x040000C9 RID: 201
		public float legsChance = 5f;

		// Token: 0x040000CA RID: 202
		[global::UnityEngine.Header("Промахи")]
		public bool useMissChance;

		// Token: 0x040000CB RID: 203
		public float missChance = 10f;
	}
}

using System;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x0200001B RID: 27
	[global::System.Serializable]
	public class UIStyle
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x00008350 File Offset: 0x00006550
		public UIStyle()
		{
		}

		// Token: 0x040000E6 RID: 230
		[global::UnityEngine.Header("Цветовая схема")]
		public global::UnityEngine.Color accentColor = new global::UnityEngine.Color(1f, 0.169f, 0.169f, 1f);

		// Token: 0x040000E7 RID: 231
		public global::UnityEngine.Color backgroundColor = new global::UnityEngine.Color(0.039f, 0.039f, 0.039f, 0.98f);

		// Token: 0x040000E8 RID: 232
		public global::UnityEngine.Color surfaceColor = new global::UnityEngine.Color(0.102f, 0.102f, 0.102f, 1f);

		// Token: 0x040000E9 RID: 233
		public global::UnityEngine.Color textPrimary = global::UnityEngine.Color.white;

		// Token: 0x040000EA RID: 234
		public global::UnityEngine.Color textSecondary = new global::UnityEngine.Color(0.7f, 0.7f, 0.7f, 1f);

		// Token: 0x040000EB RID: 235
		[global::UnityEngine.Header("Типографика")]
		public int baseFontSize = 0xE;

		// Token: 0x040000EC RID: 236
		public global::UnityEngine.Font headerFont;

		// Token: 0x040000ED RID: 237
		public global::UnityEngine.Font bodyFont;

		// Token: 0x040000EE RID: 238
		[global::UnityEngine.Header("Отступы и layout")]
		public float padding = 12f;

		// Token: 0x040000EF RID: 239
		public float elementSpacing = 8f;

		// Token: 0x040000F0 RID: 240
		public float borderRadius = 8f;
	}
}

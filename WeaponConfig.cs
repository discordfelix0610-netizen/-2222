using System;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x02000016 RID: 22
	[global::System.Serializable]
	public class WeaponConfig
	{
		// Token: 0x0600009D RID: 157 RVA: 0x00007E68 File Offset: 0x00006068
		public WeaponConfig()
		{
		}

		// Token: 0x040000A4 RID: 164
		[global::UnityEngine.Header("Основные функции")]
		public bool noRecoil;

		// Token: 0x040000A5 RID: 165
		public bool noSpread;

		// Token: 0x040000A6 RID: 166
		public bool noSway;

		// Token: 0x040000A7 RID: 167
		public bool instantReload;

		// Token: 0x040000A8 RID: 168
		public bool unlimitedAmmo;

		// Token: 0x040000A9 RID: 169
		public bool rapidFire;

		// Token: 0x040000AA RID: 170
		[global::UnityEngine.Header("Настройки")]
		public float rapidFireDelay = 0.1f;

		// Token: 0x040000AB RID: 171
		[global::UnityEngine.Header("Прицел")]
		public bool showCrosshair;

		// Token: 0x040000AC RID: 172
		public global::UnityEngine.Color crosshairColor = global::UnityEngine.Color.white;

		// Token: 0x040000AD RID: 173
		public float crosshairSize = 10f;

		// Token: 0x040000AE RID: 174
		public float crosshairThickness = 2f;

		// Token: 0x040000AF RID: 175
		[global::UnityEngine.Header("FOV")]
		public bool customFOV;

		// Token: 0x040000B0 RID: 176
		public float fovValue = 90f;
	}
}

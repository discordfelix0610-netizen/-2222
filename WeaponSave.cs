using System;

namespace SystemMetrics
{
	// Token: 0x02000085 RID: 133
	public class WeaponSave
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x00021FBC File Offset: 0x000201BC
		public WeaponSave(ushort WeaponID, int SkinID)
		{
			this.WeaponID = WeaponID;
			this.SkinID = SkinID;
		}

		// Token: 0x0400036A RID: 874
		public ushort WeaponID;

		// Token: 0x0400036B RID: 875
		public int SkinID;
	}
}

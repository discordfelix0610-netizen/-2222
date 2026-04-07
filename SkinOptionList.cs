using System;
using System.Collections.Generic;

namespace SystemMetrics
{
	// Token: 0x02000087 RID: 135
	public class SkinOptionList
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x00022000 File Offset: 0x00020200
		public SkinOptionList(SkinsTab.SkinType Type)
		{
			this.Type = Type;
		}

		// Token: 0x04000374 RID: 884
		public SkinsTab.SkinType Type = SkinsTab.SkinType.Weapons;

		// Token: 0x04000375 RID: 885
		public HashSet<Skin> Skins = new HashSet<Skin>();
	}
}

using System;

namespace SystemMetrics
{
	// Token: 0x02000088 RID: 136
	public class SkinOptions
	{
		// Token: 0x04000376 RID: 886
		public SkinConfig SkinConfig = new SkinConfig();

		// Token: 0x04000377 RID: 887
		public SkinOptionList SkinWeapons = new SkinOptionList(SkinsTab.SkinType.Weapons);

		// Token: 0x04000378 RID: 888
		public SkinOptionList SkinClothesShirts = new SkinOptionList(SkinsTab.SkinType.Shirts);

		// Token: 0x04000379 RID: 889
		public SkinOptionList SkinClothesPants = new SkinOptionList(SkinsTab.SkinType.Pants);

		// Token: 0x0400037A RID: 890
		public SkinOptionList SkinClothesBackpack = new SkinOptionList(SkinsTab.SkinType.Bags);

		// Token: 0x0400037B RID: 891
		public SkinOptionList SkinClothesVest = new SkinOptionList(SkinsTab.SkinType.Vests);

		// Token: 0x0400037C RID: 892
		public SkinOptionList SkinClothesHats = new SkinOptionList(SkinsTab.SkinType.Hats);

		// Token: 0x0400037D RID: 893
		public SkinOptionList SkinClothesMask = new SkinOptionList(SkinsTab.SkinType.Masks);

		// Token: 0x0400037E RID: 894
		public SkinOptionList SkinClothesGlasses = new SkinOptionList(SkinsTab.SkinType.Glasses);
	}
}

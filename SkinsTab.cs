using System;
using System.Linq;
using SDG.Unturned;
using UnityEngine;

namespace SystemMetrics
{
	// Token: 0x02000080 RID: 128
	public class SkinsTab
	{
		// Token: 0x060002BB RID: 699 RVA: 0x0001F7D8 File Offset: 0x0001D9D8
		public static void Tab()
		{
			GUILayout.Space(0f);
			GUILayout.BeginArea(new Rect(315f, 1f, 880f, 60f));
			int num = (int)((SkinsTab.Select >= SkinsTab.SkinType.Hats) ? ((SkinsTab.SkinType)(-1)) : SkinsTab.Select);
			int num2 = GUI.Toolbar(new Rect(25f, 5f, 650f, 25f), num, Main.SkinButtons.Take(5).ToArray<GUIContent>(), "NavBox");
			int num3 = (SkinsTab.Select >= SkinsTab.SkinType.Hats) ? (SkinsTab.Select - SkinsTab.SkinType.Hats) : -1;
			int num4 = GUI.Toolbar(new Rect(25f, 35f, 650f, 30f), num3, Main.SkinButtons.Skip(5).ToArray<GUIContent>(), "NavBox");
			if (num2 != num && num2 != -1)
			{
				SkinsTab.Select = (SkinsTab.SkinType)num2;
			}
			else if (num4 != num3 && num4 != -1)
			{
				SkinsTab.Select = num4 + SkinsTab.SkinType.Hats;
			}
			GUILayout.EndArea();
			Rect rect = new Rect(340f, 70f, 650f, 550f);
			GUIStyle guistyle = "box";
			GUILayout.BeginArea(rect, string.Format("<size=15>{0}</size>", SkinsTab.Select), guistyle);
			switch (SkinsTab.Select)
			{
			case SkinsTab.SkinType.Weapons:
				if (!(Player.player != null) || Player.player.equipment.asset == null)
				{
					GUILayout.Label("Use For Join Any Server And Equip GUN", Array.Empty<GUILayoutOption>());
				}
				else
				{
					SkinsUtilities.DrawSkins2(G.Settings.SkinOptions.SkinWeapons);
				}
				break;
			case SkinsTab.SkinType.Shirts:
				SkinsUtilities.DrawSkins(G.Settings.SkinOptions.SkinClothesShirts);
				break;
			case SkinsTab.SkinType.Pants:
				SkinsUtilities.DrawSkins(G.Settings.SkinOptions.SkinClothesPants);
				break;
			case SkinsTab.SkinType.Bags:
				SkinsUtilities.DrawSkins(G.Settings.SkinOptions.SkinClothesBackpack);
				break;
			case SkinsTab.SkinType.Vests:
				SkinsUtilities.DrawSkins(G.Settings.SkinOptions.SkinClothesVest);
				break;
			case SkinsTab.SkinType.Hats:
				SkinsUtilities.DrawSkins(G.Settings.SkinOptions.SkinClothesHats);
				break;
			case SkinsTab.SkinType.Masks:
				SkinsUtilities.DrawSkins(G.Settings.SkinOptions.SkinClothesMask);
				break;
			case SkinsTab.SkinType.Glasses:
				SkinsUtilities.DrawSkins(G.Settings.SkinOptions.SkinClothesGlasses);
				break;
			}
			GUILayout.EndArea();
		}

		// Token: 0x04000355 RID: 853
		public static string SelectedColorIdentifier = "";

		// Token: 0x04000356 RID: 854
		public static SkinsTab.SkinType Select = SkinsTab.SkinType.Weapons;

		// Token: 0x02000081 RID: 129
		public enum SkinType
		{
			// Token: 0x04000358 RID: 856
			Weapons,
			// Token: 0x04000359 RID: 857
			Shirts,
			// Token: 0x0400035A RID: 858
			Pants,
			// Token: 0x0400035B RID: 859
			Bags,
			// Token: 0x0400035C RID: 860
			Vests,
			// Token: 0x0400035D RID: 861
			Hats,
			// Token: 0x0400035E RID: 862
			Masks,
			// Token: 0x0400035F RID: 863
			Glasses
		}
	}
}

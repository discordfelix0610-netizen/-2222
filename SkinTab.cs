using System;
using System.Collections.Generic;
using System.Linq;
using SDG.Unturned;
using UnityEngine;

// Token: 0x02000037 RID: 55
public class SkinTab : TabBase
{
	// Token: 0x06000141 RID: 321 RVA: 0x0000470A File Offset: 0x0000290A
	public override string GetName()
	{
		return "Skin changer";
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00017C24 File Offset: 0x00015E24
	public override void DoTab(TabCount tc)
	{
		bool flag = tc == TabCount.One;
		if (flag)
		{
			try
			{
				foreach (SkinType djtGPlwa6TMUzmOIYgW1e90d in SkinManager.D0tSXpfLyRj7Xk2Z5vF0z0tqc.Keys)
				{
					bool flag2 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW(djtGPlwa6TMUzmOIYgW1e90d.ToString(), -1, true);
					if (flag2)
					{
						this.DJtGPlwa6TMUzmOIYgW1e90d8 = djtGPlwa6TMUzmOIYgW1e90d;
					}
				}
				SkinManager.hookProtogenHeadToPlayers = GUILayout.Toggle(SkinManager.hookProtogenHeadToPlayers, "Hook protogen heads to players", Array.Empty<GUILayoutOption>());
			}
			catch
			{
			}
			try
			{
				foreach (SkinType key in SkinManager.D24L0lBxVz2wVRO1UUcN30BgN.Keys)
				{
					GUILayout.Label("Setted " + key.ToString().ToLower() + " skin: " + SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[key].D9Qd03TAcvDYikyxNZFMwxW0j, Array.Empty<GUILayoutOption>());
				}
			}
			catch
			{
			}
			bool flag3 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Clear skins", -1, true);
			if (flag3)
			{
				foreach (SkinType st in SkinManager.D24L0lBxVz2wVRO1UUcN30BgN.Keys)
				{
					SkinManager.D1rviDfUeA4EcvirRuwAHgSYd(st, Player.player, false);
				}
				Player.player.clothing.firstClothes.apply();
				Player.player.clothing.thirdClothes.apply();
				Player.player.clothing.characterClothes.apply();
			}
		}
		else
		{
			bool flag4 = SkinManager.D0tSXpfLyRj7Xk2Z5vF0z0tqc.ContainsKey(this.DJtGPlwa6TMUzmOIYgW1e90d8);
			if (flag4)
			{
				GUILayout.Label("Enter text to search a skin", Array.Empty<GUILayoutOption>());
				SkinTab.DaK40tgJOL3VyQyghZ28HLzEr = GUILayout.TextField(SkinTab.DaK40tgJOL3VyQyghZ28HLzEr, Array.Empty<GUILayoutOption>());
				bool flag5 = string.IsNullOrEmpty(SkinTab.DaK40tgJOL3VyQyghZ28HLzEr);
				if (flag5)
				{
					bool flag6 = !this.D9EEBweQdXzYCezCWtVBBNpRq.Keys.Contains(this.DJtGPlwa6TMUzmOIYgW1e90d8);
					if (flag6)
					{
						this.D9EEBweQdXzYCezCWtVBBNpRq.Add(this.DJtGPlwa6TMUzmOIYgW1e90d8, Vector2.zero);
					}
					GUILayout.BeginScrollView(this.D9EEBweQdXzYCezCWtVBBNpRq[this.DJtGPlwa6TMUzmOIYgW1e90d8], Array.Empty<GUILayoutOption>());
					for (int i = 0; i < SkinManager.D0tSXpfLyRj7Xk2Z5vF0z0tqc[this.DJtGPlwa6TMUzmOIYgW1e90d8].Length; i++)
					{
						bool flag7 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW(SkinManager.D0tSXpfLyRj7Xk2Z5vF0z0tqc[this.DJtGPlwa6TMUzmOIYgW1e90d8][i].D9Qd03TAcvDYikyxNZFMwxW0j, -1, true);
						if (flag7)
						{
							SkinManager.DrapQ7PgB0MHXa9FuAzoPbdMp(SkinManager.D0tSXpfLyRj7Xk2Z5vF0z0tqc[this.DJtGPlwa6TMUzmOIYgW1e90d8][i]);
						}
					}
					GUILayout.EndScrollView();
				}
				else
				{
					this.DKPzTWKVuZ39SprrfnEg78I3y = GUILayout.BeginScrollView(this.DKPzTWKVuZ39SprrfnEg78I3y, Array.Empty<GUILayoutOption>());
					foreach (SavedSkin savedSkin in SkinManager.D0tSXpfLyRj7Xk2Z5vF0z0tqc[this.DJtGPlwa6TMUzmOIYgW1e90d8])
					{
						bool flag8 = savedSkin.D9Qd03TAcvDYikyxNZFMwxW0j.ToLower().Contains(SkinTab.DaK40tgJOL3VyQyghZ28HLzEr.ToLower()) && DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW(savedSkin.D9Qd03TAcvDYikyxNZFMwxW0j, -1, true);
						if (flag8)
						{
							SkinManager.DrapQ7PgB0MHXa9FuAzoPbdMp(savedSkin);
						}
					}
					GUILayout.EndScrollView();
				}
			}
		}
	}

	// Token: 0x04000094 RID: 148
	public Dictionary<SkinType, Vector2> D9EEBweQdXzYCezCWtVBBNpRq = new Dictionary<SkinType, Vector2>();

	// Token: 0x04000095 RID: 149
	public Vector2 DKPzTWKVuZ39SprrfnEg78I3y = Vector2.zero;

	// Token: 0x04000096 RID: 150
	public SkinType DJtGPlwa6TMUzmOIYgW1e90d8 = SkinType.Unknown;

	// Token: 0x04000097 RID: 151
	public static string DaK40tgJOL3VyQyghZ28HLzEr = "";
}

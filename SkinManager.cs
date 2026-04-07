using System;
using System.Collections.Generic;
using System.Reflection;
using SDG.Provider;
using SDG.Unturned;
using Steamworks;

// Token: 0x020000CE RID: 206
public static class SkinManager
{
	// Token: 0x17000034 RID: 52
	// (get) Token: 0x06000423 RID: 1059 RVA: 0x0000601F File Offset: 0x0000421F
	// (set) Token: 0x06000424 RID: 1060 RVA: 0x00039F18 File Offset: 0x00038118
	[Save("Hook protogen heads to players")]
	public static bool hookProtogenHeadToPlayers
	{
		get
		{
			return SkinManager.DrNRnL6htBiuNJtib7nqeUKPC;
		}
		set
		{
			try
			{
				bool flag = Provider.isConnected && value != SkinManager.DrNRnL6htBiuNJtib7nqeUKPC;
				if (flag)
				{
					foreach (DiRb6WmcO81bWtEo4Djao1f5M diRb6WmcO81bWtEo4Djao1f5M in DiRb6WmcO81bWtEo4Djao1f5M.DS770PX3o0ASt0F35eQmidk2U.Values)
					{
						bool flag2 = diRb6WmcO81bWtEo4Djao1f5M != null;
						if (flag2)
						{
							diRb6WmcO81bWtEo4Djao1f5M.DkF3KV97au6mFFAkkh51HGw88(value);
						}
					}
				}
			}
			catch
			{
			}
			SkinManager.DrNRnL6htBiuNJtib7nqeUKPC = value;
		}
	}

	// Token: 0x06000425 RID: 1061 RVA: 0x00039FB4 File Offset: 0x000381B4
	[OnConnected]
	private static void DgW5cbEh5Mdc8MNhjs4rPNSmn()
	{
		bool de7ah0rRow6dcsB0lKT473UR = CheatMain.DE7ah0rRow6dcsB0lKT473UR0;
		if (de7ah0rRow6dcsB0lKT473UR)
		{
			SkinManager.DOBrhKJOSrclOnXJPIhJkLW27();
		}
	}

	// Token: 0x06000426 RID: 1062 RVA: 0x00039FD4 File Offset: 0x000381D4
	public static void DOBrhKJOSrclOnXJPIhJkLW27()
	{
		OVPlayer1.DXS4IhvDj79L0AbS5uoRe2OGS = (DDqxk7zBWZNwQD93vVcIa4NvS)Delegate.Combine(OVPlayer1.DXS4IhvDj79L0AbS5uoRe2OGS, new DDqxk7zBWZNwQD93vVcIa4NvS(SkinManager.DP0dTS8ZcsxuvR24p9sQgv0S5));
		OVPlayer1.D42oSg0QKAxmpbvZZWztRrd0d = (DDqxk7zBWZNwQD93vVcIa4NvS)Delegate.Combine(OVPlayer1.D42oSg0QKAxmpbvZZWztRrd0d, new DDqxk7zBWZNwQD93vVcIa4NvS(SkinManager.DELEhuva7PZ5Ue9DO1lYUqpQF));
		Provider.onClientConnected = (Provider.ClientConnected)Delegate.Combine(Provider.onClientConnected, new Provider.ClientConnected(SkinManager.DEDH8NgleDN070g8lomaQTyri));
		Provider.onServerConnected = (Provider.ServerConnected)Delegate.Combine(Provider.onServerConnected, new Provider.ServerConnected(delegate(CSteamID steamid)
		{
			SkinManager.DEDH8NgleDN070g8lomaQTyri();
		}));
		bool flag = CheatMain.DE7ah0rRow6dcsB0lKT473UR0 && Provider.isConnected;
		if (flag)
		{
			SkinManager.DEDH8NgleDN070g8lomaQTyri();
		}
		Dictionary<SkinType, List<SavedSkin>> dictionary = new Dictionary<SkinType, List<SavedSkin>>();
		foreach (UnturnedEconInfo unturnedEconInfo in SkinManager.Dk43t7kiSYjaf0f4Kqr5gui0q.Get().Values)
		{
			SkinType skinType;
			bool flag2 = SkinManager.DliBPNmehlloQhLurAV3igzto(unturnedEconInfo.display_type, out skinType);
			if (flag2)
			{
				List<SavedSkin> list;
				bool flag3 = dictionary.TryGetValue(skinType, out list);
				if (flag3)
				{
					list.Add(new SavedSkin(unturnedEconInfo, skinType));
				}
				else
				{
					dictionary.Add(skinType, new List<SavedSkin>
					{
						new SavedSkin(unturnedEconInfo, skinType)
					});
				}
			}
		}
		foreach (SkinType key in dictionary.Keys)
		{
			SkinManager.D0tSXpfLyRj7Xk2Z5vF0z0tqc.Add(key, dictionary[key].ToArray());
		}
	}

	// Token: 0x06000427 RID: 1063 RVA: 0x0003A190 File Offset: 0x00038390
	public static SavedSkin Du38Fsvw6aBNU0hW0mzA5ypXI(SkinType st, int skinID)
	{
		foreach (SavedSkin result in SkinManager.D0tSXpfLyRj7Xk2Z5vF0z0tqc[st])
		{
			bool flag = result.skinID == skinID;
			if (flag)
			{
				return result;
			}
		}
		throw new NotImplementedException();
	}

	// Token: 0x06000428 RID: 1064 RVA: 0x0003A1E0 File Offset: 0x000383E0
	public static bool DliBPNmehlloQhLurAV3igzto(string skinName, out SkinType sk)
	{
		SkinType skinType = SkinType.Unknown;
		bool flag = skinName.Contains("Shirt");
		if (flag)
		{
			skinType = SkinType.Shirt;
		}
		bool flag2 = skinName.Contains("Pants");
		if (flag2)
		{
			skinType = SkinType.Pants;
		}
		bool flag3 = skinName.Contains("Backpack");
		if (flag3)
		{
			skinType = SkinType.Backpack;
		}
		bool flag4 = skinName.Contains("Vest");
		if (flag4)
		{
			skinType = SkinType.Vest;
		}
		bool flag5 = skinName.Contains("Hat");
		if (flag5)
		{
			skinType = SkinType.Hat;
		}
		bool flag6 = skinName.Contains("Mask");
		if (flag6)
		{
			skinType = SkinType.Mask;
		}
		bool flag7 = skinName.Contains("Glass");
		if (flag7)
		{
			skinType = SkinType.Glass;
		}
		sk = skinType;
		bool flag8 = skinType == SkinType.Unknown;
		return !flag8;
	}

	// Token: 0x06000429 RID: 1065 RVA: 0x0003A288 File Offset: 0x00038488
	public static void DrapQ7PgB0MHXa9FuAzoPbdMp(SavedSkin ss)
	{
		bool flag = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN.ContainsKey(ss.DyaMHB20I7VQU1ekWZpvWzplx);
		if (flag)
		{
			SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[ss.DyaMHB20I7VQU1ekWZpvWzplx] = ss;
		}
		else
		{
			SkinManager.D24L0lBxVz2wVRO1UUcN30BgN.Add(ss.DyaMHB20I7VQU1ekWZpvWzplx, ss);
		}
		bool flag2 = Player.player != null;
		if (flag2)
		{
			SkinManager.DSQ0kv3eoOb8GNoaJXj4vWDMq(ss.DyaMHB20I7VQU1ekWZpvWzplx, Player.player, true);
		}
	}

	// Token: 0x0600042A RID: 1066 RVA: 0x0003A2F4 File Offset: 0x000384F4
	public static void D1rviDfUeA4EcvirRuwAHgSYd(SkinType st, Player p, bool applySkins = true)
	{
		switch (st)
		{
		case SkinType.Hat:
			p.clothing.firstClothes.visualHat = 0;
			p.clothing.thirdClothes.visualHat = 0;
			p.clothing.characterClothes.visualHat = 0;
			break;
		case SkinType.Mask:
			p.clothing.firstClothes.visualMask = 0;
			p.clothing.thirdClothes.visualMask = 0;
			p.clothing.characterClothes.visualMask = 0;
			break;
		case SkinType.Glass:
			p.clothing.firstClothes.visualGlasses = 0;
			p.clothing.thirdClothes.visualGlasses = 0;
			p.clothing.characterClothes.visualGlasses = 0;
			break;
		case SkinType.Vest:
			p.clothing.firstClothes.visualVest = 0;
			p.clothing.thirdClothes.visualVest = 0;
			p.clothing.characterClothes.visualVest = 0;
			break;
		case SkinType.Backpack:
			p.clothing.firstClothes.visualBackpack = 0;
			p.clothing.thirdClothes.visualBackpack = 0;
			p.clothing.characterClothes.visualBackpack = 0;
			break;
		case SkinType.Shirt:
			p.clothing.firstClothes.visualShirt = 0;
			p.clothing.thirdClothes.visualShirt = 0;
			p.clothing.characterClothes.visualShirt = 0;
			break;
		case SkinType.Pants:
			p.clothing.firstClothes.visualPants = 0;
			p.clothing.thirdClothes.visualPants = 0;
			p.clothing.characterClothes.visualPants = 0;
			break;
		}
		if (applySkins)
		{
			SkinManager.DQrnDzx9kitKdykLgceoEzg8d(p);
		}
	}

	// Token: 0x0600042B RID: 1067 RVA: 0x0003A4D0 File Offset: 0x000386D0
	public static void DSQ0kv3eoOb8GNoaJXj4vWDMq(SkinType st, Player p, bool applySkins = true)
	{
		switch (st)
		{
		case SkinType.Hat:
			p.clothing.firstClothes.visualHat = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.thirdClothes.visualHat = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.characterClothes.visualHat = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			break;
		case SkinType.Mask:
			p.clothing.firstClothes.visualMask = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.thirdClothes.visualMask = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.characterClothes.visualMask = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			break;
		case SkinType.Glass:
			p.clothing.firstClothes.visualGlasses = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.thirdClothes.visualGlasses = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.characterClothes.visualGlasses = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			break;
		case SkinType.Vest:
			p.clothing.firstClothes.visualVest = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.thirdClothes.visualVest = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.characterClothes.visualVest = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			break;
		case SkinType.Backpack:
			p.clothing.firstClothes.visualBackpack = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.thirdClothes.visualBackpack = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.characterClothes.visualBackpack = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			break;
		case SkinType.Shirt:
			p.clothing.firstClothes.visualShirt = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.thirdClothes.visualShirt = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.characterClothes.visualShirt = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			break;
		case SkinType.Pants:
			p.clothing.firstClothes.visualPants = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.thirdClothes.visualPants = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			p.clothing.characterClothes.visualPants = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN[st].skinID;
			break;
		}
		if (applySkins)
		{
			SkinManager.DQrnDzx9kitKdykLgceoEzg8d(p);
		}
	}

	// Token: 0x0600042C RID: 1068 RVA: 0x00006026 File Offset: 0x00004226
	public static void DQrnDzx9kitKdykLgceoEzg8d(Player p)
	{
		p.clothing.firstClothes.apply();
		p.clothing.thirdClothes.apply();
		p.clothing.characterClothes.apply();
	}

	// Token: 0x0600042D RID: 1069 RVA: 0x0003A828 File Offset: 0x00038A28
	public static void DP0dTS8ZcsxuvR24p9sQgv0S5()
	{
		bool flag = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN.Count > 0;
		if (flag)
		{
			foreach (SkinType st in SkinManager.D24L0lBxVz2wVRO1UUcN30BgN.Keys)
			{
				SkinManager.D1rviDfUeA4EcvirRuwAHgSYd(st, Player.player, false);
			}
			SkinManager.DQrnDzx9kitKdykLgceoEzg8d(Player.player);
		}
		bool hookProtogenHeadToPlayers = SkinManager.hookProtogenHeadToPlayers;
		if (hookProtogenHeadToPlayers)
		{
			foreach (DiRb6WmcO81bWtEo4Djao1f5M diRb6WmcO81bWtEo4Djao1f5M in DiRb6WmcO81bWtEo4Djao1f5M.DS770PX3o0ASt0F35eQmidk2U.Values)
			{
				bool flag2 = diRb6WmcO81bWtEo4Djao1f5M != null;
				if (flag2)
				{
					diRb6WmcO81bWtEo4Djao1f5M.DkF3KV97au6mFFAkkh51HGw88(false);
				}
			}
		}
	}

	// Token: 0x0600042E RID: 1070 RVA: 0x0003A910 File Offset: 0x00038B10
	public static void DELEhuva7PZ5Ue9DO1lYUqpQF()
	{
		bool flag = SkinManager.D24L0lBxVz2wVRO1UUcN30BgN.Count > 0;
		if (flag)
		{
			foreach (SkinType st in SkinManager.D24L0lBxVz2wVRO1UUcN30BgN.Keys)
			{
				SkinManager.DSQ0kv3eoOb8GNoaJXj4vWDMq(st, Player.player, false);
			}
			SkinManager.DQrnDzx9kitKdykLgceoEzg8d(Player.player);
		}
		bool hookProtogenHeadToPlayers = SkinManager.hookProtogenHeadToPlayers;
		if (hookProtogenHeadToPlayers)
		{
			foreach (DiRb6WmcO81bWtEo4Djao1f5M diRb6WmcO81bWtEo4Djao1f5M in DiRb6WmcO81bWtEo4Djao1f5M.DS770PX3o0ASt0F35eQmidk2U.Values)
			{
				bool flag2 = diRb6WmcO81bWtEo4Djao1f5M != null;
				if (flag2)
				{
					diRb6WmcO81bWtEo4Djao1f5M.DkF3KV97au6mFFAkkh51HGw88(true);
				}
			}
		}
	}

	// Token: 0x0600042F RID: 1071 RVA: 0x0003A9F8 File Offset: 0x00038BF8
	public static void DEDH8NgleDN070g8lomaQTyri()
	{
		foreach (SkinType st in SkinManager.D24L0lBxVz2wVRO1UUcN30BgN.Keys)
		{
			SkinManager.DSQ0kv3eoOb8GNoaJXj4vWDMq(st, Player.player, false);
		}
		SkinManager.DQrnDzx9kitKdykLgceoEzg8d(Player.player);
	}

	// Token: 0x0400041F RID: 1055
	public static Dictionary<SkinType, SavedSkin> D24L0lBxVz2wVRO1UUcN30BgN = new Dictionary<SkinType, SavedSkin>();

	// Token: 0x04000420 RID: 1056
	public static Dictionary<SkinType, SavedSkin[]> D0tSXpfLyRj7Xk2Z5vF0z0tqc = new Dictionary<SkinType, SavedSkin[]>();

	// Token: 0x04000421 RID: 1057
	public static bool DrNRnL6htBiuNJtib7nqeUKPC = false;

	// Token: 0x04000422 RID: 1058
	private static Dhgx3RMCtdPibOGHPZ00yWSce<Dictionary<int, UnturnedEconInfo>> Dk43t7kiSYjaf0f4Kqr5gui0q = new Dhgx3RMCtdPibOGHPZ00yWSce<Dictionary<int, UnturnedEconInfo>>(typeof(TempSteamworksEconomy), "econInfo", BindingFlags.Static | BindingFlags.NonPublic);
}

using System;
using SDG.Unturned;
using UnityEngine;

// Token: 0x02000025 RID: 37
public class WeaponInfoWindow : DRL5DFx0dfrpU7LkX7DRjmBnm
{
	// Token: 0x060000D5 RID: 213 RVA: 0x00011D58 File Offset: 0x0000FF58
	public override bool GetAviablity()
	{
		Player player = Player.player;
		return MiscOptions.showWeaponInfo && Provider.isConnected && player != null && player.equipment.asset != null && (player.equipment.asset is ItemGunAsset || player.equipment.asset is ItemMeleeAsset);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x0000439C File Offset: 0x0000259C
	public override bool UseStaticRect()
	{
		return MiscOptions.useStaticRectForWeaponInfo;
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x000043A3 File Offset: 0x000025A3
	public override Rect GetStaticRect()
	{
		return new Rect((float)(Screen.width - 175), (float)(Screen.height / 2 - 85), 175f, 170f);
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x000043CB File Offset: 0x000025CB
	public override Vector2 GetSize()
	{
		return new Vector2(175f, 170f);
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x00011DB8 File Offset: 0x0000FFB8
	public override void DrawWindow()
	{
		base.DD7HsDsCZki2oaarDqfCuquJB("Weapon info");
		Player player = Player.player;
		Player player2 = (Player)DqVcRkdyzhY42x0WSXukwQ4OF.DoR1covxhZ4djS8Iz7GzMMsZM.objective;
		if (player.equipment.asset is ItemGunAsset)
		{
			ItemGunAsset itemGunAsset = player.equipment.asset as ItemGunAsset;
			this.DNMV2gwVcUQRx87yO8Sm2GUfJ(string.Format("{0} - {1}", itemGunAsset.itemName, itemGunAsset.id));
			this.DNMV2gwVcUQRx87yO8Sm2GUfJ(string.Format("Range: {0}", DKS8lX5hD0Nf750aznLlgR91m.DpzTHKTgfciN3HVuFFaWWbxrG()));
			string arg = (player2 != null) ? string.Format(" * {0} = {1}", DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(13, player2), itemGunAsset.playerDamageMultiplier.damage * itemGunAsset.playerDamageMultiplier.skull * DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(13, player2)) : "";
			string arg2 = (player2 != null) ? string.Format(" * {0} = {1}", DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(12, player2), itemGunAsset.playerDamageMultiplier.damage * itemGunAsset.playerDamageMultiplier.spine * DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(12, player2)) : "";
			string arg3 = (player2 != null) ? string.Format(" * {0} = {1}", DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(5, player2), itemGunAsset.playerDamageMultiplier.damage * itemGunAsset.playerDamageMultiplier.arm * DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(5, player2)) : "";
			string arg4 = (player2 != null) ? string.Format(" * {0} = {1}", DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(1, player2), itemGunAsset.playerDamageMultiplier.damage * itemGunAsset.playerDamageMultiplier.leg * DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(1, player2)) : "";
			this.DNMV2gwVcUQRx87yO8Sm2GUfJ(string.Format("Skull: {0}{1}", itemGunAsset.playerDamageMultiplier.damage * itemGunAsset.playerDamageMultiplier.skull, arg));
			this.DNMV2gwVcUQRx87yO8Sm2GUfJ(string.Format("Body: {0}{1}", itemGunAsset.playerDamageMultiplier.damage * itemGunAsset.playerDamageMultiplier.spine, arg2));
			this.DNMV2gwVcUQRx87yO8Sm2GUfJ(string.Format("Arms: {0}{1}", itemGunAsset.playerDamageMultiplier.damage * itemGunAsset.playerDamageMultiplier.arm, arg3));
			this.DNMV2gwVcUQRx87yO8Sm2GUfJ(string.Format("Legs: {0}{1}", itemGunAsset.playerDamageMultiplier.damage * itemGunAsset.playerDamageMultiplier.leg, arg4));
			DfSnf1reQFNwsau1OeZRd0L7V.D0BVsZC5n6wHVwe0oLn1cpW73(this.GetPlayerItemIconSafe(player), 171, 60);
			return;
		}
		ItemMeleeAsset itemMeleeAsset = player.equipment.asset as ItemMeleeAsset;
		this.DNMV2gwVcUQRx87yO8Sm2GUfJ(string.Format("{0} - {1}", itemMeleeAsset.itemName, itemMeleeAsset.id));
		this.DNMV2gwVcUQRx87yO8Sm2GUfJ(string.Format("Range: {0}", DKS8lX5hD0Nf750aznLlgR91m.DpzTHKTgfciN3HVuFFaWWbxrG()));
		string arg5 = (player2 != null) ? string.Format(" * {0} = {1}", DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(13, player2), itemMeleeAsset.playerDamageMultiplier.damage * itemMeleeAsset.playerDamageMultiplier.skull * DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(13, player2)) : "";
		string arg6 = (player2 != null) ? string.Format(" * {0} = {1}", DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(12, player2), itemMeleeAsset.playerDamageMultiplier.damage * itemMeleeAsset.playerDamageMultiplier.spine * DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(12, player2)) : "";
		string arg7 = (player2 != null) ? string.Format(" * {0} = {1}", DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(5, player2), itemMeleeAsset.playerDamageMultiplier.damage * itemMeleeAsset.playerDamageMultiplier.arm * DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(5, player2)) : "";
		string arg8 = (player2 != null) ? string.Format(" * {0} = {1}", DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(1, player2), itemMeleeAsset.playerDamageMultiplier.damage * itemMeleeAsset.playerDamageMultiplier.leg * DZEq3zRTFSV5T4rsgXN6vv6JC.DDtB8aoJaDAihoKHMxAZQ0UpQ(1, player2)) : "";
		this.DNMV2gwVcUQRx87yO8Sm2GUfJ(string.Format("Skull: {0}{1}", itemMeleeAsset.playerDamageMultiplier.damage * itemMeleeAsset.playerDamageMultiplier.skull, arg5));
		this.DNMV2gwVcUQRx87yO8Sm2GUfJ(string.Format("Body: {0}{1}", itemMeleeAsset.playerDamageMultiplier.damage * itemMeleeAsset.playerDamageMultiplier.spine, arg6));
		this.DNMV2gwVcUQRx87yO8Sm2GUfJ(string.Format("Arms: {0}{1}", itemMeleeAsset.playerDamageMultiplier.damage * itemMeleeAsset.playerDamageMultiplier.arm, arg7));
		this.DNMV2gwVcUQRx87yO8Sm2GUfJ(string.Format("Legs: {0}{1}", itemMeleeAsset.playerDamageMultiplier.damage * itemMeleeAsset.playerDamageMultiplier.leg, arg8));
		DfSnf1reQFNwsau1OeZRd0L7V.D0BVsZC5n6wHVwe0oLn1cpW73(this.GetPlayerItemIconSafe(player), 171, 60);
	}

	// Token: 0x060000DA RID: 218 RVA: 0x000043DC File Offset: 0x000025DC
	public void DNMV2gwVcUQRx87yO8Sm2GUfJ(string text)
	{
		DfSnf1reQFNwsau1OeZRd0L7V.DjC7RrHVFnTLEKcRr4GJPYUqr(text);
		DfSnf1reQFNwsau1OeZRd0L7V.Db3u39XDVxtjTRVF1GWxyGxMh(-4);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x000122A8 File Offset: 0x000104A8
	private Texture2D GetPlayerItemIconSafe(Player player)
	{
		if (player == null || player.equipment.asset == null)
		{
			return null;
		}
		ushort itemID = player.equipment.itemID;
		if (itemID == 0)
		{
			return null;
		}
		if (!(Assets.find(1, itemID) is ItemAsset))
		{
			return null;
		}
		return this.GetItemIconSafe(itemID);
	}

	// Token: 0x060000DD RID: 221 RVA: 0x000122F8 File Offset: 0x000104F8
	private Texture2D GetItemIconSafe(ushort itemId)
	{
		if (itemId == 0)
		{
			return null;
		}
		ItemAsset itemAsset = Assets.find(1, itemId) as ItemAsset;
		if (itemAsset == null)
		{
			return null;
		}
		return IconManager.GetIcon(itemId, 100, new byte[0], itemAsset);
	}
}

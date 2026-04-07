using System;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;

// Token: 0x02000024 RID: 36
public class VanishPlayersWindow : DRL5DFx0dfrpU7LkX7DRjmBnm
{
	// Token: 0x060000CD RID: 205 RVA: 0x0000434D File Offset: 0x0000254D
	public override bool GetAviablity()
	{
		return MiscOptions.displayVanishPlayersWindow && Provider.isConnected && Player.player != null;
	}

	// Token: 0x060000CE RID: 206 RVA: 0x0000436B File Offset: 0x0000256B
	public override bool IsShowOnMenu()
	{
		return false;
	}

	// Token: 0x060000CF RID: 207 RVA: 0x0000436B File Offset: 0x0000256B
	public override bool UseStaticRect()
	{
		return false;
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x0000436E File Offset: 0x0000256E
	public override Vector2 GetSize()
	{
		return new Vector2(175f, (float)(22 + VanishPlayersWindow.DcaTYOAwOCAxOtYby78pgJQdK() * 30));
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00011B6C File Offset: 0x0000FD6C
	public static int DcaTYOAwOCAxOtYby78pgJQdK()
	{
		bool flag = Time.realtimeSinceStartup - VanishPlayersWindow.DE9ZeUAMzrE6oUm0y3i3VGno4 > 5f;
		if (flag)
		{
			VanishPlayersWindow.DE9ZeUAMzrE6oUm0y3i3VGno4 = Time.realtimeSinceStartup;
			VanishPlayersWindow.DSs2h2dzMe0XA7VzJUkOBw59s.Clear();
			foreach (SteamPlayer steamPlayer in Provider.clients)
			{
				bool flag2 = Vector3.Distance(steamPlayer.player.transform.position, Vector3.zero) < 10f || !UndergroundAllowlist.IsPositionWithinValidHeight(steamPlayer.player.transform.position, 0.1f);
				if (flag2)
				{
					VanishPlayersWindow.DSs2h2dzMe0XA7VzJUkOBw59s.Add(new ValueTuple<string, Texture2D>(steamPlayer.playerID.characterName, AssetManager.GetPlayerAvatar(steamPlayer.playerID.steamID)));
				}
			}
		}
		return VanishPlayersWindow.DSs2h2dzMe0XA7VzJUkOBw59s.Count;
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00011C70 File Offset: 0x0000FE70
	public override void DrawWindow()
	{
		base.DD7HsDsCZki2oaarDqfCuquJB("Vanish players");
		GUI.skin.label.alignment = 3;
		foreach (ValueTuple<string, Texture2D> valueTuple in VanishPlayersWindow.DSs2h2dzMe0XA7VzJUkOBw59s)
		{
			string item = valueTuple.Item1;
			Texture2D item2 = valueTuple.Item2;
			DfSnf1reQFNwsau1OeZRd0L7V.D0BVsZC5n6wHVwe0oLn1cpW73(item2, 30, 30);
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset -= 34;
			DfSnf1reQFNwsau1OeZRd0L7V.Da662xCyJHcFgFmNX5hMXpnBj(34);
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += 7;
			DfSnf1reQFNwsau1OeZRd0L7V.DjC7RrHVFnTLEKcRr4GJPYUqr(item);
			DfSnf1reQFNwsau1OeZRd0L7V.currentArea.offset += 13;
			DfSnf1reQFNwsau1OeZRd0L7V.Da662xCyJHcFgFmNX5hMXpnBj(-34);
		}
		GUI.skin.label.alignment = 0;
	}

	// Token: 0x0400005D RID: 93
	public static List<ValueTuple<string, Texture2D>> DSs2h2dzMe0XA7VzJUkOBw59s = new List<ValueTuple<string, Texture2D>>();

	// Token: 0x0400005E RID: 94
	public static float DE9ZeUAMzrE6oUm0y3i3VGno4 = 0f;
}

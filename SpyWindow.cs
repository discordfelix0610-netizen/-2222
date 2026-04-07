using System;
using UnityEngine;

// Token: 0x02000023 RID: 35
public class SpyWindow : DRL5DFx0dfrpU7LkX7DRjmBnm
{
	// Token: 0x060000C5 RID: 197 RVA: 0x00011A3C File Offset: 0x0000FC3C
	public bool DplaYcf0a4nzblWOw0oxrtPsA()
	{
		return Mathf.Approximately((float)Screen.width / (float)Screen.height, 1.3333334f);
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x0000432F File Offset: 0x0000252F
	public override bool GetAviablity()
	{
		return MiscOptions.notifyAboutSpy && Time.realtimeSinceStartup - OVPlayer1.DWmQVv3el9eDZ0St0bIXqFgal < 5f;
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00011A68 File Offset: 0x0000FC68
	public override bool IsShowOnMenu()
	{
		return false;
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00010A38 File Offset: 0x0000EC38
	public override bool UseStaticRect()
	{
		return true;
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00011A7C File Offset: 0x0000FC7C
	public override Vector2 GetSize()
	{
		return this.DplaYcf0a4nzblWOw0oxrtPsA() ? new Vector2((float)MiscOptions.spyWindowSize, (float)MiscOptions.spyWindowSize * 0.75f + 18f) : new Vector2((float)MiscOptions.spyWindowSize * 1.6f, (float)MiscOptions.spyWindowSize * 0.9f + 18f);
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00011AD8 File Offset: 0x0000FCD8
	public override Rect GetStaticRect()
	{
		Vector2 size = this.GetSize();
		return new Rect((float)(Screen.width - 20) - size.x, 20f, size.x, size.y);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00011B18 File Offset: 0x0000FD18
	public override void DrawWindow()
	{
		Vector2 size = this.GetSize();
		bool flag = OVPlayer1.DspNvdADuVTIArXSDsYjQROAp != null;
		if (flag)
		{
			DfSnf1reQFNwsau1OeZRd0L7V.D0BVsZC5n6wHVwe0oLn1cpW73(OVPlayer1.DspNvdADuVTIArXSDsYjQROAp, (int)(size.x - 4f), (int)(size.y - 22f));
		}
		DfSnf1reQFNwsau1OeZRd0L7V.DjC7RrHVFnTLEKcRr4GJPYUqr("You have been spyed!");
	}
}

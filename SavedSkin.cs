using System;
using SDG.Provider;

// Token: 0x0200006A RID: 106
public struct SavedSkin
{
	// Token: 0x1700001F RID: 31
	// (get) Token: 0x0600021B RID: 539 RVA: 0x00020518 File Offset: 0x0001E718
	// (set) Token: 0x0600021C RID: 540 RVA: 0x00004D7E File Offset: 0x00002F7E
	public int skinID
	{
		get
		{
			bool dr2MpvGGKvpnioxVVAn10cX4E = OVPlayer1.DR2MpvGGKvpnioxVVAn10cX4E;
			int result;
			if (dr2MpvGGKvpnioxVVAn10cX4E)
			{
				result = 0;
			}
			else
			{
				result = this.DOJLqGHQ3I1OYyETSH0ICQ3HA;
			}
			return result;
		}
		set
		{
			this.DOJLqGHQ3I1OYyETSH0ICQ3HA = value;
		}
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00004D88 File Offset: 0x00002F88
	public SavedSkin(UnturnedEconInfo info, SkinType st)
	{
		this.D9Qd03TAcvDYikyxNZFMwxW0j = info.name;
		this.DOJLqGHQ3I1OYyETSH0ICQ3HA = info.itemdefid;
		this.DyaMHB20I7VQU1ekWZpvWzplx = st;
	}

	// Token: 0x04000245 RID: 581
	public SkinType DyaMHB20I7VQU1ekWZpvWzplx;

	// Token: 0x04000246 RID: 582
	public string D9Qd03TAcvDYikyxNZFMwxW0j;

	// Token: 0x04000247 RID: 583
	public int DOJLqGHQ3I1OYyETSH0ICQ3HA;
}

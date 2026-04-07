using System;

// Token: 0x0200010D RID: 269
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class SaveAttribute : Attribute
{
	// Token: 0x06000506 RID: 1286 RVA: 0x0000678B File Offset: 0x0000498B
	public SaveAttribute(string saveableName)
	{
		this.saveableName = saveableName;
	}

	// Token: 0x06000507 RID: 1287 RVA: 0x000067A3 File Offset: 0x000049A3
	public SaveAttribute()
	{
		this.saveableName = null;
	}

	// Token: 0x04000512 RID: 1298
	public string saveableName = null;
}

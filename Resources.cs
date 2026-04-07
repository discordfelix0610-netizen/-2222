using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

// Token: 0x02000027 RID: 39
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
	// Token: 0x060000E5 RID: 229 RVA: 0x0000443A File Offset: 0x0000263A
	internal Resources()
	{
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x060000E6 RID: 230 RVA: 0x000125C0 File Offset: 0x000107C0
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			bool flag = Resources.resourceMan == null;
			if (flag)
			{
				ResourceManager resourceManager = new ResourceManager("DHack.Properties.Resources", typeof(Resources).Assembly);
				Resources.resourceMan = resourceManager;
			}
			return Resources.resourceMan;
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x060000E7 RID: 231 RVA: 0x00012608 File Offset: 0x00010808
	// (set) Token: 0x060000E8 RID: 232 RVA: 0x00004444 File Offset: 0x00002644
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return Resources.resourceCulture;
		}
		set
		{
			Resources.resourceCulture = value;
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x060000E9 RID: 233 RVA: 0x00012620 File Offset: 0x00010820
	internal static string BuildDate
	{
		get
		{
			return Resources.ResourceManager.GetString("BuildDate", Resources.resourceCulture);
		}
	}

	// Token: 0x0400005F RID: 95
	private static ResourceManager resourceMan;

	// Token: 0x04000060 RID: 96
	private static CultureInfo resourceCulture;
}

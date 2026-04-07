using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SystemMetrics
{
	// Token: 0x0200003D RID: 61
	public class WbhMessage
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00002410 File Offset: 0x00000610
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x0000E148 File Offset: 0x0000C348
		public bool tts { get; set; }

		// Token: 0x060000F8 RID: 248 RVA: 0x0000E15C File Offset: 0x0000C35C
		public WbhMessage WithEmbed(WbhEmbed embed)
		{
			this.embeds.Add(embed);
			return this;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000E17C File Offset: 0x0000C37C
		public WbhEmbed PassEmbed()
		{
			WbhEmbed wbhEmbed = new WbhEmbed(this);
			this.embeds.Add(wbhEmbed);
			return wbhEmbed;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000E1A4 File Offset: 0x0000C3A4
		public WbhMessage WithUsername(string un)
		{
			this.username = un;
			return this;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000E1C0 File Offset: 0x0000C3C0
		public WbhMessage WithAvatar(string avatar)
		{
			this.avatar_url = avatar;
			return this;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000E1DC File Offset: 0x0000C3DC
		public WbhMessage WithContent(string c)
		{
			this.content = c;
			return this;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000E1F8 File Offset: 0x0000C3F8
		public WbhMessage WithTTS()
		{
			this.tts = true;
			return this;
		}

		// Token: 0x04000174 RID: 372
		public string username;

		// Token: 0x04000175 RID: 373
		public string avatar_url;

		// Token: 0x04000176 RID: 374
		public string content = "";

		// Token: 0x04000177 RID: 375
		public List<WbhEmbed> embeds = new List<WbhEmbed>();

		// Token: 0x04000178 RID: 376
		[CompilerGenerated]
		private bool bool_0;
	}
}

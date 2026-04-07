using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace SystemMetrics
{
	// Token: 0x02000039 RID: 57
	public class WbhEmbed
	{
		// Token: 0x060000E6 RID: 230 RVA: 0x0000DF14 File Offset: 0x0000C114
		internal WbhEmbed(WbhMessage parent)
		{
			this.wbhMessage_0 = parent;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000DF3C File Offset: 0x0000C13C
		public WbhEmbed()
		{
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000DF5C File Offset: 0x0000C15C
		public new WbhMessage Finalize()
		{
			if (this.wbhMessage_0 == null)
			{
				this.wbhMessage_0 = new WbhMessage
				{
					embeds = new List<WbhEmbed>
					{
						this
					}
				};
			}
			return this.wbhMessage_0;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000DF9C File Offset: 0x0000C19C
		public WbhEmbed WithTitle(string title)
		{
			this.title = title;
			return this;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000DFB8 File Offset: 0x0000C1B8
		public WbhEmbed WithURL(string value)
		{
			this.url = value;
			return this;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000DFD4 File Offset: 0x0000C1D4
		public WbhEmbed WithDescription(string value)
		{
			this.description = value;
			return this;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000DFF0 File Offset: 0x0000C1F0
		public WbhEmbed WithTimestamp(DateTime value)
		{
			this.timestamp = DiscordHelpers.DateTimeToISO(value.ToLocalTime());
			return this;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000E014 File Offset: 0x0000C214
		public WbhEmbed WithField(string name, string value, bool inline = true)
		{
			this.fields.Add(new WbhField
			{
				value = value,
				inline = inline,
				name = name
			});
			return this;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000E04C File Offset: 0x0000C24C
		public WbhEmbed WithImage(string value)
		{
			this.image = new WbhImage
			{
				url = value
			};
			return this;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000E070 File Offset: 0x0000C270
		public WbhEmbed WithThumbnail(string value)
		{
			this.thumbnail = new WbhImage
			{
				url = value
			};
			return this;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000E094 File Offset: 0x0000C294
		public WbhEmbed WithAuthor(string name, string url = null, string icon = null)
		{
			this.author = new WbhAuthor
			{
				name = name,
				icon_url = icon,
				url = url
			};
			return this;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000E0C8 File Offset: 0x0000C2C8
		public WbhEmbed WithColor(EmbedColor color)
		{
			byte[] array = new byte[4];
			array[0] = color.B;
			array[1] = color.G;
			array[2] = color.R;
			this.color = BitConverter.ToInt32(array, 0);
			return this;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000E108 File Offset: 0x0000C308
		private byte method_0(float float_0)
		{
			return (byte)Math.Round((double)(float_0 * 255f), 0);
		}

		// Token: 0x04000163 RID: 355
		[JsonIgnore]
		private WbhMessage wbhMessage_0;

		// Token: 0x04000164 RID: 356
		public int color;

		// Token: 0x04000165 RID: 357
		public WbhAuthor author;

		// Token: 0x04000166 RID: 358
		public string title;

		// Token: 0x04000167 RID: 359
		public string url;

		// Token: 0x04000168 RID: 360
		public string description;

		// Token: 0x04000169 RID: 361
		public List<WbhField> fields = new List<WbhField>();

		// Token: 0x0400016A RID: 362
		public WbhImage image;

		// Token: 0x0400016B RID: 363
		public WbhImage thumbnail;

		// Token: 0x0400016C RID: 364
		public WbhFooter footer;

		// Token: 0x0400016D RID: 365
		public string timestamp;
	}
}

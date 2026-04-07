using System;

namespace SystemMetrics
{
	// Token: 0x0200002D RID: 45
	public class VisualOptions
	{
		// Token: 0x040000FB RID: 251
		public bool Enabled = false;

		// Token: 0x040000FC RID: 252
		public bool Box = false;

		// Token: 0x040000FD RID: 253
		public bool Distance = true;

		// Token: 0x040000FE RID: 254
		public bool Name = true;

		// Token: 0x040000FF RID: 255
		public int MaxDistance = 400;

		// Token: 0x04000100 RID: 256
		public int FontSize = 11;

		// Token: 0x04000101 RID: 257
		public Visual.BoxType BoxType = Visual.BoxType.None;

		// Token: 0x04000102 RID: 258
		public Visual.ShaderType ChamType = Visual.ShaderType.None;
	}
}

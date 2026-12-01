using System;

namespace EB.Sparx
{
	// Token: 0x020005F5 RID: 1525
	public struct EndPointOptions
	{
		// Token: 0x040019B5 RID: 6581
		public byte[] Key;

		// Token: 0x040019B6 RID: 6582
		public string Protocol;

		// Token: 0x040019B7 RID: 6583
		public bool KeepAlive;

		// Token: 0x040019B8 RID: 6584
		public string KeepAliveUrl;

		// Token: 0x040019B9 RID: 6585
		public int KeepAliveInterval;

		// Token: 0x040019BA RID: 6586
		public int ActivityTimeout;
	}
}

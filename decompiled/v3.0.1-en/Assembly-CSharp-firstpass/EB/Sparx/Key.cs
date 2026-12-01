using System;

namespace EB.Sparx
{
	// Token: 0x020005FB RID: 1531
	public class Key
	{
		// Token: 0x06002A8D RID: 10893 RVA: 0x000ABD74 File Offset: 0x000A9F74
		public Key(string secret)
		{
			this.Value = Crypto.CreateKey(secret);
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06002A8E RID: 10894 RVA: 0x000ABD88 File Offset: 0x000A9F88
		// (set) Token: 0x06002A8F RID: 10895 RVA: 0x000ABD90 File Offset: 0x000A9F90
		public byte[] Value { get; private set; }
	}
}

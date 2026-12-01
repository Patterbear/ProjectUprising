using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000025 RID: 37
	[Serializable]
	public class Asn1Exception : IOException
	{
		// Token: 0x0600000D RID: 13 RVA: 0x000021DC File Offset: 0x000003DC
		public Asn1Exception()
		{
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000021E4 File Offset: 0x000003E4
		public Asn1Exception(string message) : base(message)
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000021F0 File Offset: 0x000003F0
		public Asn1Exception(string message, Exception exception) : base(message, exception)
		{
		}
	}
}

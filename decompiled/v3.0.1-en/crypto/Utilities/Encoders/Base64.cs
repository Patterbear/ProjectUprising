using System;

namespace Org.BouncyCastle.Utilities.Encoders
{
	// Token: 0x02000219 RID: 537
	public sealed class Base64
	{
		// Token: 0x06000DF7 RID: 3575 RVA: 0x0004EC28 File Offset: 0x0004CE28
		public static byte[] Decode(string data)
		{
			return Convert.FromBase64String(data);
		}
	}
}

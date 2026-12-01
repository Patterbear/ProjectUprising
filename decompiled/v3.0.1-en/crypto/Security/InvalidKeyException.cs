using System;

namespace Org.BouncyCastle.Security
{
	// Token: 0x0200020C RID: 524
	[Serializable]
	public class InvalidKeyException : KeyException
	{
		// Token: 0x06000DB5 RID: 3509 RVA: 0x0004CA3C File Offset: 0x0004AC3C
		public InvalidKeyException()
		{
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x0004CA44 File Offset: 0x0004AC44
		public InvalidKeyException(string message) : base(message)
		{
		}
	}
}

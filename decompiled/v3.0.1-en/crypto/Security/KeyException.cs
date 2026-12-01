using System;

namespace Org.BouncyCastle.Security
{
	// Token: 0x0200020E RID: 526
	[Serializable]
	public class KeyException : GeneralSecurityException
	{
		// Token: 0x06000DB9 RID: 3513 RVA: 0x0004CA64 File Offset: 0x0004AC64
		public KeyException()
		{
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x0004CA6C File Offset: 0x0004AC6C
		public KeyException(string message) : base(message)
		{
		}
	}
}

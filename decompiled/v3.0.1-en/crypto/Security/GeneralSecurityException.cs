using System;

namespace Org.BouncyCastle.Security
{
	// Token: 0x0200020B RID: 523
	[Serializable]
	public class GeneralSecurityException : Exception
	{
		// Token: 0x06000DB2 RID: 3506 RVA: 0x0004CA1C File Offset: 0x0004AC1C
		public GeneralSecurityException()
		{
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x0004CA24 File Offset: 0x0004AC24
		public GeneralSecurityException(string message) : base(message)
		{
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x0004CA30 File Offset: 0x0004AC30
		public GeneralSecurityException(string message, Exception exception) : base(message, exception)
		{
		}
	}
}

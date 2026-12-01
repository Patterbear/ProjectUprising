using System;

namespace Org.BouncyCastle.Security
{
	// Token: 0x0200020D RID: 525
	[Serializable]
	public class InvalidParameterException : KeyException
	{
		// Token: 0x06000DB7 RID: 3511 RVA: 0x0004CA50 File Offset: 0x0004AC50
		public InvalidParameterException()
		{
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x0004CA58 File Offset: 0x0004AC58
		public InvalidParameterException(string message) : base(message)
		{
		}
	}
}

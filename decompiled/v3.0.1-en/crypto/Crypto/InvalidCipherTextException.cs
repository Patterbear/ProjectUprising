using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000121 RID: 289
	[Serializable]
	public class InvalidCipherTextException : CryptoException
	{
		// Token: 0x06000579 RID: 1401 RVA: 0x00022DB0 File Offset: 0x00020FB0
		public InvalidCipherTextException()
		{
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00022DB8 File Offset: 0x00020FB8
		public InvalidCipherTextException(string message) : base(message)
		{
		}
	}
}

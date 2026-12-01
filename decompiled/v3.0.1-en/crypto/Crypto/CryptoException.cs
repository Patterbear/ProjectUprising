using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020000E9 RID: 233
	[Serializable]
	public class CryptoException : Exception
	{
		// Token: 0x06000336 RID: 822 RVA: 0x0000FBC4 File Offset: 0x0000DDC4
		public CryptoException()
		{
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000FBCC File Offset: 0x0000DDCC
		public CryptoException(string message) : base(message)
		{
		}
	}
}

using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000128 RID: 296
	[Serializable]
	public class MaxBytesExceededException : CryptoException
	{
		// Token: 0x060005A1 RID: 1441 RVA: 0x00023D18 File Offset: 0x00021F18
		public MaxBytesExceededException()
		{
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00023D20 File Offset: 0x00021F20
		public MaxBytesExceededException(string message) : base(message)
		{
		}
	}
}

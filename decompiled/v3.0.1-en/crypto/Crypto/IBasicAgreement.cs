using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x0200011B RID: 283
	public interface IBasicAgreement
	{
		// Token: 0x06000563 RID: 1379
		void Init(ICipherParameters parameters);

		// Token: 0x06000564 RID: 1380
		int GetFieldSize();

		// Token: 0x06000565 RID: 1381
		BigInteger CalculateAgreement(ICipherParameters pubKey);
	}
}

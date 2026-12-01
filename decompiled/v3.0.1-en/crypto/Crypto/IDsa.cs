using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x0200011F RID: 287
	public interface IDsa
	{
		// Token: 0x06000571 RID: 1393
		void Init(bool forSigning, ICipherParameters parameters);

		// Token: 0x06000572 RID: 1394
		bool VerifySignature(byte[] message, BigInteger r, BigInteger s);
	}
}

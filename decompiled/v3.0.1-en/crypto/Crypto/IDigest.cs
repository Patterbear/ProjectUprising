using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x0200011E RID: 286
	public interface IDigest
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600056A RID: 1386
		string AlgorithmName { get; }

		// Token: 0x0600056B RID: 1387
		int GetDigestSize();

		// Token: 0x0600056C RID: 1388
		int GetByteLength();

		// Token: 0x0600056D RID: 1389
		void Update(byte input);

		// Token: 0x0600056E RID: 1390
		void BlockUpdate(byte[] input, int inOff, int length);

		// Token: 0x0600056F RID: 1391
		int DoFinal(byte[] output, int outOff);

		// Token: 0x06000570 RID: 1392
		void Reset();
	}
}

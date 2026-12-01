using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000119 RID: 281
	public interface IAsymmetricBlockCipher
	{
		// Token: 0x0600055D RID: 1373
		void Init(bool forEncryption, ICipherParameters parameters);

		// Token: 0x0600055E RID: 1374
		int GetInputBlockSize();

		// Token: 0x0600055F RID: 1375
		int GetOutputBlockSize();

		// Token: 0x06000560 RID: 1376
		byte[] ProcessBlock(byte[] inBuf, int inOff, int inLen);
	}
}

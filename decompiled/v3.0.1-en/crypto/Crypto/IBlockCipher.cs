using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x0200011C RID: 284
	public interface IBlockCipher
	{
		// Token: 0x06000566 RID: 1382
		void Init(bool forEncryption, ICipherParameters parameters);

		// Token: 0x06000567 RID: 1383
		int GetBlockSize();

		// Token: 0x06000568 RID: 1384
		int ProcessBlock(byte[] inBuf, int inOff, byte[] outBuf, int outOff);

		// Token: 0x06000569 RID: 1385
		void Reset();
	}
}

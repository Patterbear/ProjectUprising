using System;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x02000131 RID: 305
	public interface IAeadBlockCipher
	{
		// Token: 0x060005E0 RID: 1504
		void Init(bool forEncryption, ICipherParameters parameters);

		// Token: 0x060005E1 RID: 1505
		void ProcessAadBytes(byte[] inBytes, int inOff, int len);

		// Token: 0x060005E2 RID: 1506
		int ProcessBytes(byte[] inBytes, int inOff, int len, byte[] outBytes, int outOff);

		// Token: 0x060005E3 RID: 1507
		int DoFinal(byte[] outBytes, int outOff);

		// Token: 0x060005E4 RID: 1508
		int GetOutputSize(int len);

		// Token: 0x060005E5 RID: 1509
		void Reset();
	}
}

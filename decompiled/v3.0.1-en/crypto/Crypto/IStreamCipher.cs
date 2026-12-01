using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000123 RID: 291
	public interface IStreamCipher
	{
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000580 RID: 1408
		string AlgorithmName { get; }

		// Token: 0x06000581 RID: 1409
		void Init(bool forEncryption, ICipherParameters parameters);

		// Token: 0x06000582 RID: 1410
		void ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff);

		// Token: 0x06000583 RID: 1411
		void Reset();
	}
}

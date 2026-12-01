using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000120 RID: 288
	public interface IMac
	{
		// Token: 0x06000573 RID: 1395
		void Init(ICipherParameters parameters);

		// Token: 0x06000574 RID: 1396
		int GetMacSize();

		// Token: 0x06000575 RID: 1397
		void Update(byte input);

		// Token: 0x06000576 RID: 1398
		void BlockUpdate(byte[] input, int inOff, int len);

		// Token: 0x06000577 RID: 1399
		int DoFinal(byte[] output, int outOff);

		// Token: 0x06000578 RID: 1400
		void Reset();
	}
}

using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000122 RID: 290
	public interface ISigner
	{
		// Token: 0x0600057B RID: 1403
		void Init(bool forSigning, ICipherParameters parameters);

		// Token: 0x0600057C RID: 1404
		void Update(byte input);

		// Token: 0x0600057D RID: 1405
		void BlockUpdate(byte[] input, int inOff, int length);

		// Token: 0x0600057E RID: 1406
		bool VerifySignature(byte[] signature);

		// Token: 0x0600057F RID: 1407
		void Reset();
	}
}

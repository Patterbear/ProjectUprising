using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000183 RID: 387
	public interface TlsCipher
	{
		// Token: 0x060007D7 RID: 2007
		int GetPlaintextLimit(int ciphertextLimit);

		// Token: 0x060007D8 RID: 2008
		byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len);

		// Token: 0x060007D9 RID: 2009
		byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len);
	}
}

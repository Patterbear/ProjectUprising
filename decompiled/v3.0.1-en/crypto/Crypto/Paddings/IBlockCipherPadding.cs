using System;

namespace Org.BouncyCastle.Crypto.Paddings
{
	// Token: 0x02000133 RID: 307
	public interface IBlockCipherPadding
	{
		// Token: 0x060005EB RID: 1515
		int AddPadding(byte[] input, int inOff);
	}
}

using System;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x02000154 RID: 340
	public interface IRandomGenerator
	{
		// Token: 0x06000695 RID: 1685
		void AddSeedMaterial(byte[] seed);

		// Token: 0x06000696 RID: 1686
		void AddSeedMaterial(long seed);

		// Token: 0x06000697 RID: 1687
		void NextBytes(byte[] bytes);

		// Token: 0x06000698 RID: 1688
		void NextBytes(byte[] bytes, int start, int len);
	}
}

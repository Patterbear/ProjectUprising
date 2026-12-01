using System;

namespace Org.BouncyCastle.Math.EC.Abc
{
	// Token: 0x020001B0 RID: 432
	internal class ZTauElement
	{
		// Token: 0x060009C9 RID: 2505 RVA: 0x00036D5C File Offset: 0x00034F5C
		public ZTauElement(BigInteger u, BigInteger v)
		{
			this.u = u;
			this.v = v;
		}

		// Token: 0x040008A5 RID: 2213
		public readonly BigInteger u;

		// Token: 0x040008A6 RID: 2214
		public readonly BigInteger v;
	}
}

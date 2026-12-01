using System;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x02000159 RID: 345
	public class HMacDsaKCalculator : IDsaKCalculator
	{
		// Token: 0x060006B0 RID: 1712 RVA: 0x00027A98 File Offset: 0x00025C98
		public HMacDsaKCalculator(IDigest digest)
		{
			this.hMac = new HMac(digest);
			this.V = new byte[this.hMac.GetMacSize()];
			this.K = new byte[this.hMac.GetMacSize()];
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00027AD8 File Offset: 0x00025CD8
		public virtual bool IsDeterministic
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000625 RID: 1573
		private readonly HMac hMac;

		// Token: 0x04000626 RID: 1574
		private readonly byte[] K;

		// Token: 0x04000627 RID: 1575
		private readonly byte[] V;

		// Token: 0x04000628 RID: 1576
		private BigInteger n;
	}
}

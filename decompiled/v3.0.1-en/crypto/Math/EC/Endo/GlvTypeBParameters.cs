using System;

namespace Org.BouncyCastle.Math.EC.Endo
{
	// Token: 0x020001E8 RID: 488
	public class GlvTypeBParameters
	{
		// Token: 0x06000C87 RID: 3207 RVA: 0x00045718 File Offset: 0x00043918
		public GlvTypeBParameters(BigInteger beta, BigInteger lambda, BigInteger[] v1, BigInteger[] v2, BigInteger g1, BigInteger g2, int bits)
		{
			this.m_beta = beta;
			this.m_lambda = lambda;
			this.m_v1 = v1;
			this.m_v2 = v2;
			this.m_g1 = g1;
			this.m_g2 = g2;
			this.m_bits = bits;
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x00045758 File Offset: 0x00043958
		public virtual BigInteger Beta
		{
			get
			{
				return this.m_beta;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x00045760 File Offset: 0x00043960
		public virtual BigInteger[] V1
		{
			get
			{
				return this.m_v1;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x00045768 File Offset: 0x00043968
		public virtual BigInteger[] V2
		{
			get
			{
				return this.m_v2;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x00045770 File Offset: 0x00043970
		public virtual BigInteger G1
		{
			get
			{
				return this.m_g1;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x00045778 File Offset: 0x00043978
		public virtual BigInteger G2
		{
			get
			{
				return this.m_g2;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x00045780 File Offset: 0x00043980
		public virtual int Bits
		{
			get
			{
				return this.m_bits;
			}
		}

		// Token: 0x04000922 RID: 2338
		protected readonly BigInteger m_beta;

		// Token: 0x04000923 RID: 2339
		protected readonly BigInteger m_lambda;

		// Token: 0x04000924 RID: 2340
		protected readonly BigInteger[] m_v1;

		// Token: 0x04000925 RID: 2341
		protected readonly BigInteger[] m_v2;

		// Token: 0x04000926 RID: 2342
		protected readonly BigInteger m_g1;

		// Token: 0x04000927 RID: 2343
		protected readonly BigInteger m_g2;

		// Token: 0x04000928 RID: 2344
		protected readonly int m_bits;
	}
}

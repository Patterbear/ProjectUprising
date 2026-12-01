using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x020001F9 RID: 505
	public class WNafPreCompInfo : PreCompInfo
	{
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x0004AE70 File Offset: 0x00049070
		// (set) Token: 0x06000D4F RID: 3407 RVA: 0x0004AE78 File Offset: 0x00049078
		public virtual ECPoint[] PreComp
		{
			get
			{
				return this.m_preComp;
			}
			set
			{
				this.m_preComp = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x0004AE84 File Offset: 0x00049084
		// (set) Token: 0x06000D51 RID: 3409 RVA: 0x0004AE8C File Offset: 0x0004908C
		public virtual ECPoint[] PreCompNeg
		{
			get
			{
				return this.m_preCompNeg;
			}
			set
			{
				this.m_preCompNeg = value;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x0004AE98 File Offset: 0x00049098
		// (set) Token: 0x06000D53 RID: 3411 RVA: 0x0004AEA0 File Offset: 0x000490A0
		public virtual ECPoint Twice
		{
			get
			{
				return this.m_twice;
			}
			set
			{
				this.m_twice = value;
			}
		}

		// Token: 0x0400094C RID: 2380
		protected ECPoint[] m_preComp = null;

		// Token: 0x0400094D RID: 2381
		protected ECPoint[] m_preCompNeg = null;

		// Token: 0x0400094E RID: 2382
		protected ECPoint m_twice = null;
	}
}

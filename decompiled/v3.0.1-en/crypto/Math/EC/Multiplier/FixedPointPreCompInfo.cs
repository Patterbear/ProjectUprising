using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x020001F4 RID: 500
	public class FixedPointPreCompInfo : PreCompInfo
	{
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x0004AA68 File Offset: 0x00048C68
		// (set) Token: 0x06000D41 RID: 3393 RVA: 0x0004AA70 File Offset: 0x00048C70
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

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0004AA7C File Offset: 0x00048C7C
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x0004AA84 File Offset: 0x00048C84
		public virtual int Width
		{
			get
			{
				return this.m_width;
			}
			set
			{
				this.m_width = value;
			}
		}

		// Token: 0x04000947 RID: 2375
		protected ECPoint[] m_preComp = null;

		// Token: 0x04000948 RID: 2376
		protected int m_width = -1;
	}
}

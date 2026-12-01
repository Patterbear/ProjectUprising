using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001FE RID: 510
	public class ScaleXPointMap : ECPointMap
	{
		// Token: 0x06000D90 RID: 3472 RVA: 0x0004C178 File Offset: 0x0004A378
		public ScaleXPointMap(ECFieldElement scale)
		{
			this.scale = scale;
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0004C188 File Offset: 0x0004A388
		public virtual ECPoint Map(ECPoint p)
		{
			return p.ScaleX(this.scale);
		}

		// Token: 0x04000957 RID: 2391
		protected readonly ECFieldElement scale;
	}
}

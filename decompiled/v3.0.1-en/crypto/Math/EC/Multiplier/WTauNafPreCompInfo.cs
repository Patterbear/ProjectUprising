using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x020001FC RID: 508
	public class WTauNafPreCompInfo : PreCompInfo
	{
		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x0004B8C0 File Offset: 0x00049AC0
		// (set) Token: 0x06000D6A RID: 3434 RVA: 0x0004B8C8 File Offset: 0x00049AC8
		public virtual F2mPoint[] PreComp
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

		// Token: 0x04000955 RID: 2389
		protected F2mPoint[] m_preComp;
	}
}

using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004BA RID: 1210
	public class PrizeClaimUpdate : Dot.IDotListItem
	{
		// Token: 0x06001E6C RID: 7788 RVA: 0x0007FD6C File Offset: 0x0007DF6C
		public PrizeClaimUpdate(Hashtable data = null)
		{
			this.Id = string.Empty;
			this.ClaimTime = -1;
			if (data != null)
			{
				this.Id = Dot.String("id", data, string.Empty);
				this.ClaimTime = Dot.Integer("c", data, -1);
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06001E6D RID: 7789 RVA: 0x0007FDC0 File Offset: 0x0007DFC0
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Id);
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06001E6E RID: 7790 RVA: 0x0007FDD0 File Offset: 0x0007DFD0
		// (set) Token: 0x06001E6F RID: 7791 RVA: 0x0007FDD8 File Offset: 0x0007DFD8
		public string Id { get; private set; }

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001E70 RID: 7792 RVA: 0x0007FDE4 File Offset: 0x0007DFE4
		// (set) Token: 0x06001E71 RID: 7793 RVA: 0x0007FDEC File Offset: 0x0007DFEC
		public int ClaimTime { get; private set; }
	}
}

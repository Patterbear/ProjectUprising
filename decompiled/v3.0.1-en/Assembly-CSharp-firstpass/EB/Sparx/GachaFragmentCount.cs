using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000488 RID: 1160
	public class GachaFragmentCount : Dot.IDotListItem
	{
		// Token: 0x06001C6B RID: 7275 RVA: 0x000796C4 File Offset: 0x000778C4
		public GachaFragmentCount(Hashtable data = null)
		{
			this.Name = string.Empty;
			this.Count = 0;
			if (data != null)
			{
				this.Name = Dot.String("token", data, string.Empty);
				this.Count = Dot.Integer("count", data, 0);
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06001C6C RID: 7276 RVA: 0x00079718 File Offset: 0x00077918
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x00079728 File Offset: 0x00077928
		public override string ToString()
		{
			return string.Format("Name:{0} Count:{1}", this.Name, this.Count);
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06001C6E RID: 7278 RVA: 0x00079748 File Offset: 0x00077948
		// (set) Token: 0x06001C6F RID: 7279 RVA: 0x00079750 File Offset: 0x00077950
		public string Name { get; private set; }

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06001C70 RID: 7280 RVA: 0x0007975C File Offset: 0x0007795C
		// (set) Token: 0x06001C71 RID: 7281 RVA: 0x00079764 File Offset: 0x00077964
		public int Count { get; private set; }
	}
}

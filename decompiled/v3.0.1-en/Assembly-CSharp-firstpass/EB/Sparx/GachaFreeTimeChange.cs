using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000489 RID: 1161
	public class GachaFreeTimeChange : Dot.IDotListItem
	{
		// Token: 0x06001C72 RID: 7282 RVA: 0x00079770 File Offset: 0x00077970
		public GachaFreeTimeChange(Hashtable data = null)
		{
			this.Group = string.Empty;
			this.Box = string.Empty;
			this.FreeTime = -1;
			if (data != null)
			{
				this.Group = Dot.String("group", data, string.Empty);
				this.Box = Dot.String("box", data, string.Empty);
				this.FreeTime = Dot.Integer("free", data, 0);
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06001C73 RID: 7283 RVA: 0x000797E4 File Offset: 0x000779E4
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Group) && !string.IsNullOrEmpty(this.Box);
			}
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x00079814 File Offset: 0x00077A14
		public override string ToString()
		{
			return string.Format("Group:{0} Box:{1} FreeTime:{2}", this.Group, this.Box, this.FreeTime);
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06001C75 RID: 7285 RVA: 0x00079844 File Offset: 0x00077A44
		// (set) Token: 0x06001C76 RID: 7286 RVA: 0x0007984C File Offset: 0x00077A4C
		public string Group { get; private set; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06001C77 RID: 7287 RVA: 0x00079858 File Offset: 0x00077A58
		// (set) Token: 0x06001C78 RID: 7288 RVA: 0x00079860 File Offset: 0x00077A60
		public string Box { get; private set; }

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06001C79 RID: 7289 RVA: 0x0007986C File Offset: 0x00077A6C
		// (set) Token: 0x06001C7A RID: 7290 RVA: 0x00079874 File Offset: 0x00077A74
		public int FreeTime { get; private set; }
	}
}

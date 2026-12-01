using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200082C RID: 2092
	public class EndedFusionOpportunity : BaseFusionOpportunity
	{
		// Token: 0x06003C90 RID: 15504 RVA: 0x0014E11C File Offset: 0x0014C31C
		public EndedFusionOpportunity(Hashtable data) : base(data)
		{
			this.Day = Dot.Integer("day", data, 0);
			this.Status = Dot.Enum<eEndedOpportunityStatus>("status", data, eEndedOpportunityStatus.Current);
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06003C91 RID: 15505 RVA: 0x0014E154 File Offset: 0x0014C354
		// (set) Token: 0x06003C92 RID: 15506 RVA: 0x0014E15C File Offset: 0x0014C35C
		public int Day { get; private set; }

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06003C93 RID: 15507 RVA: 0x0014E168 File Offset: 0x0014C368
		// (set) Token: 0x06003C94 RID: 15508 RVA: 0x0014E170 File Offset: 0x0014C370
		public eEndedOpportunityStatus Status { get; private set; }
	}
}

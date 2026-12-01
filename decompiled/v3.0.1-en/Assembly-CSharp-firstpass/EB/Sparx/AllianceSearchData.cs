using System;

namespace EB.Sparx
{
	// Token: 0x020004FA RID: 1274
	public class AllianceSearchData
	{
		// Token: 0x0600210F RID: 8463 RVA: 0x00085E6C File Offset: 0x0008406C
		public AllianceSearchData()
		{
			this.name = string.Empty;
			this.tag = string.Empty;
			this.pubType = null;
			this.exactMatch = false;
			this.excludeFull = true;
			this.maxResults = 25;
		}

		// Token: 0x04001503 RID: 5379
		public string name;

		// Token: 0x04001504 RID: 5380
		public string tag;

		// Token: 0x04001505 RID: 5381
		public string pubType;

		// Token: 0x04001506 RID: 5382
		public bool exactMatch;

		// Token: 0x04001507 RID: 5383
		public bool excludeFull;

		// Token: 0x04001508 RID: 5384
		public int maxResults;
	}
}

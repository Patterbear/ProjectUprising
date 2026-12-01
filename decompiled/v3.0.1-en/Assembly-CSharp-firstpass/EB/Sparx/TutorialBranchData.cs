using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005C5 RID: 1477
	public class TutorialBranchData
	{
		// Token: 0x060028B7 RID: 10423 RVA: 0x000A60A4 File Offset: 0x000A42A4
		public TutorialBranchData(string bid, Hashtable data = null)
		{
			this.BranchID = bid;
			if (data != null)
			{
				this.State = Util.GetEnumValueFromString<TutorialState>(Dot.String(bid, data, TutorialState.not_started.ToString()));
			}
			else
			{
				this.State = TutorialState.not_started;
			}
		}

		// Token: 0x040018FC RID: 6396
		public string BranchID;

		// Token: 0x040018FD RID: 6397
		public TutorialState State;
	}
}

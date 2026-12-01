using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200053C RID: 1340
	public class InvitesConfig
	{
		// Token: 0x06002373 RID: 9075 RVA: 0x00091DF0 File Offset: 0x0008FFF0
		public InvitesConfig(Hashtable data = null)
		{
			if (data != null)
			{
				this.max = Dot.Integer("max", data, 50);
				this.max_accepts = Dot.Integer("max_accept", data, -1);
				this.max_rejects = Dot.Integer("max_rejects", data, -1);
				Hashtable data2 = Dot.Object("redeemers", data, null);
				this.redeemers = new InviteRedeemers(data2);
			}
			else
			{
				this.max = 50;
				this.max_accepts = -1;
				this.max_rejects = -1;
				this.redeemers = new InviteRedeemers(null);
			}
		}

		// Token: 0x04001634 RID: 5684
		public int max;

		// Token: 0x04001635 RID: 5685
		public int max_accepts;

		// Token: 0x04001636 RID: 5686
		public int max_rejects;

		// Token: 0x04001637 RID: 5687
		public InviteRedeemers redeemers;
	}
}

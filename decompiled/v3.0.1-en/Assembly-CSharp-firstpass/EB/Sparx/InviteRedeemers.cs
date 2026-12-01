using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200053B RID: 1339
	public class InviteRedeemers
	{
		// Token: 0x06002372 RID: 9074 RVA: 0x00091CA0 File Offset: 0x0008FEA0
		public InviteRedeemers(Hashtable data = null)
		{
			this.sendCost = new List<RedeemerItem>();
			this.sendReward = new List<RedeemerItem>();
			this.sendAcceptReward = new List<RedeemerItem>();
			this.acceptCost = new List<RedeemerItem>();
			this.acceptReward = new List<RedeemerItem>();
			if (data != null)
			{
				Hashtable obj = Dot.Object("send", data, null);
				if (this.sendReward != null)
				{
					Hashtable hashtable = Dot.Object("cost", obj, null);
					if (hashtable != null)
					{
						this.sendCost = Dot.List<RedeemerItem>("redeemers", hashtable, new List<RedeemerItem>(), false);
					}
					hashtable = Dot.Object("reward", obj, null);
					if (hashtable != null)
					{
						this.sendReward = Dot.List<RedeemerItem>("redeemers", hashtable, new List<RedeemerItem>(), false);
					}
					hashtable = Dot.Object("acceptReward", obj, null);
					if (hashtable != null)
					{
						this.sendAcceptReward = Dot.List<RedeemerItem>("redeemers", hashtable, new List<RedeemerItem>(), false);
					}
				}
				Hashtable hashtable2 = Dot.Object("accept", data, null);
				if (hashtable2 != null)
				{
					Hashtable hashtable = Dot.Object("cost", hashtable2, null);
					if (hashtable != null)
					{
						this.sendCost = Dot.List<RedeemerItem>("redeemers", hashtable, new List<RedeemerItem>(), false);
					}
					hashtable = Dot.Object("reward", hashtable2, null);
					if (hashtable != null)
					{
						this.sendReward = Dot.List<RedeemerItem>("redeemers", hashtable, new List<RedeemerItem>(), false);
					}
				}
			}
		}

		// Token: 0x0400162F RID: 5679
		public List<RedeemerItem> sendCost;

		// Token: 0x04001630 RID: 5680
		public List<RedeemerItem> sendReward;

		// Token: 0x04001631 RID: 5681
		public List<RedeemerItem> sendAcceptReward;

		// Token: 0x04001632 RID: 5682
		public List<RedeemerItem> acceptCost;

		// Token: 0x04001633 RID: 5683
		public List<RedeemerItem> acceptReward;
	}
}

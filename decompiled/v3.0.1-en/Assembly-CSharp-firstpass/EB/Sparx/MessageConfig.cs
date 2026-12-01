using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000565 RID: 1381
	public class MessageConfig
	{
		// Token: 0x06002512 RID: 9490 RVA: 0x0009823C File Offset: 0x0009643C
		public MessageConfig()
		{
			this.MessageTypeMapping.Add("mass_basic", typeof(BasicMessage));
			this.MessageTypeMapping.Add("event_start", typeof(EventStartMessage));
			this.MessageTypeMapping.Add("event_end", typeof(EventEndedMessage));
			this.MessageTypeMapping.Add("event_ranked", typeof(EventRankedMessage));
			this.MessageTypeMapping.Add("alliance_invite", typeof(BasicMessage));
			this.MessageTypeMapping.Add("alliance_invite-accept", typeof(BasicMessage));
			this.MessageTypeMapping.Add("alliance_kick", typeof(BasicMessage));
			this.MessageTypeMapping.Add("alliance_joinrewards", typeof(BasicMessage));
			this.MessageTypeMapping.Add("skilltrees_force_respec", typeof(BasicMessage));
			this.MessageTypeMapping.Add("redeemers_with_descriptions", typeof(RedeemersWithDescriptionsMessage));
			this.MessageTypeMapping.Add("gamestore_gift", typeof(GiftMessage));
		}

		// Token: 0x0400170B RID: 5899
		public ArrayList FakeMessages;

		// Token: 0x0400170C RID: 5900
		public Dictionary<string, Type> MessageTypeMapping = new Dictionary<string, Type>();
	}
}

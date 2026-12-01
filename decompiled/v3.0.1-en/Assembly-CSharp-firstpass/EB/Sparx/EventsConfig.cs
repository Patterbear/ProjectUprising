using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200051C RID: 1308
	public class EventsConfig
	{
		// Token: 0x06002233 RID: 8755 RVA: 0x0008BB90 File Offset: 0x00089D90
		public EventsConfig()
		{
			this.EventTypeMapping.Add("basic", typeof(EventsEvent));
			this.EventTypeMapping.Add("tag_multiplier", typeof(TagMultiplierEvent));
			this.EventTypeMapping.Add("alliance_collab", typeof(TagMultiplierEvent));
		}

		// Token: 0x040015A6 RID: 5542
		public Dictionary<string, Type> EventTypeMapping = new Dictionary<string, Type>();
	}
}

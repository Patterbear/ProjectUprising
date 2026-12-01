using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005EC RID: 1516
	public class EventEndedMessage : EventMessage
	{
		// Token: 0x06002A23 RID: 10787 RVA: 0x000AAD60 File Offset: 0x000A8F60
		public EventEndedMessage(int index, string cdn, Hashtable data = null) : base(index, cdn, data)
		{
		}
	}
}

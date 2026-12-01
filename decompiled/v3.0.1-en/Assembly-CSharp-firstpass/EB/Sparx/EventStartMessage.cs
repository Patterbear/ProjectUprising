using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005EF RID: 1519
	public class EventStartMessage : EventMessage
	{
		// Token: 0x06002A37 RID: 10807 RVA: 0x000AAFC4 File Offset: 0x000A91C4
		public EventStartMessage(int index, string cdn, Hashtable data = null) : base(index, cdn, data)
		{
		}
	}
}

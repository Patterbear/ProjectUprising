using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005ED RID: 1517
	public class EventMessage : BasicMessage
	{
		// Token: 0x06002A24 RID: 10788 RVA: 0x000AAD6C File Offset: 0x000A8F6C
		public EventMessage(int index, string cdn, Hashtable data = null) : base(index, cdn, data)
		{
			this.EventId = string.Empty;
			if (data != null)
			{
				this.EventId = Dot.String("eid", data, this.EventId);
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06002A25 RID: 10789 RVA: 0x000AADAC File Offset: 0x000A8FAC
		// (set) Token: 0x06002A26 RID: 10790 RVA: 0x000AADB4 File Offset: 0x000A8FB4
		public string EventId { get; private set; }

		// Token: 0x06002A27 RID: 10791 RVA: 0x000AADC0 File Offset: 0x000A8FC0
		public override string ToString()
		{
			return string.Format("{0} EventId:{1} ", base.ToString(), this.EventId);
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06002A28 RID: 10792 RVA: 0x000AADD8 File Offset: 0x000A8FD8
		public virtual bool ValidIfNoEvent
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06002A29 RID: 10793 RVA: 0x000AADDC File Offset: 0x000A8FDC
		public override bool IsValid
		{
			get
			{
				bool flag = base.IsValid && !string.IsNullOrEmpty(this.EventId);
				if (flag && !this.ValidIfNoEvent)
				{
					EventsEvent eventById = Hub.Instance.EventsManager.GetEventById<EventsEvent>(this.EventId);
					flag = (eventById != null);
				}
				return flag;
			}
		}
	}
}

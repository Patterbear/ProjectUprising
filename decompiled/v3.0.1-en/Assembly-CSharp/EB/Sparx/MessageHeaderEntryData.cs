using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000862 RID: 2146
	public class MessageHeaderEntryData
	{
		// Token: 0x06003EC2 RID: 16066 RVA: 0x00152060 File Offset: 0x00150260
		public MessageHeaderEntryData(Hashtable data)
		{
			this.MessageId = Dot.String("id", data, string.Empty);
			this.Subject = Dot.String("subject", data, string.Empty);
			this.IsRead = Dot.Bool("read", data, false);
			this.Date = DateTime.Parse(Dot.String("date", data, string.Empty));
			this.IsMassMessage = Dot.Bool("isMassMessage", data, false);
			this.HasPrize = Dot.Bool("hasPrize", data, false);
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06003EC3 RID: 16067 RVA: 0x001520F0 File Offset: 0x001502F0
		// (set) Token: 0x06003EC4 RID: 16068 RVA: 0x001520F8 File Offset: 0x001502F8
		public string MessageId { get; set; }

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06003EC5 RID: 16069 RVA: 0x00152104 File Offset: 0x00150304
		// (set) Token: 0x06003EC6 RID: 16070 RVA: 0x0015210C File Offset: 0x0015030C
		public string Subject { get; set; }

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06003EC7 RID: 16071 RVA: 0x00152118 File Offset: 0x00150318
		// (set) Token: 0x06003EC8 RID: 16072 RVA: 0x00152120 File Offset: 0x00150320
		public bool IsRead { get; set; }

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06003EC9 RID: 16073 RVA: 0x0015212C File Offset: 0x0015032C
		// (set) Token: 0x06003ECA RID: 16074 RVA: 0x00152134 File Offset: 0x00150334
		public DateTime Date { get; set; }

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06003ECB RID: 16075 RVA: 0x00152140 File Offset: 0x00150340
		// (set) Token: 0x06003ECC RID: 16076 RVA: 0x00152148 File Offset: 0x00150348
		public bool IsMassMessage { get; set; }

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06003ECD RID: 16077 RVA: 0x00152154 File Offset: 0x00150354
		// (set) Token: 0x06003ECE RID: 16078 RVA: 0x0015215C File Offset: 0x0015035C
		public bool HasPrize { get; set; }
	}
}

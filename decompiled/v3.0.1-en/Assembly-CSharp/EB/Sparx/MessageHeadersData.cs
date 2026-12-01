using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000863 RID: 2147
	public class MessageHeadersData
	{
		// Token: 0x06003ECF RID: 16079 RVA: 0x00152168 File Offset: 0x00150368
		public MessageHeadersData(Hashtable data)
		{
			this.Skip = Dot.Integer("skip", data, 0);
			this.Limit = Dot.Integer("limit", data, 0);
			this.TotalCount = Dot.Integer("totalCount", data, 0);
			this.UnreadCount = Dot.Integer("unreadCount", data, 0);
			ArrayList arrayList = Dot.Array("messages", data, null);
			this.Headers = new List<MessageHeaderEntryData>();
			if (arrayList == null || arrayList.Count < 1)
			{
				return;
			}
			foreach (object obj in arrayList)
			{
				Hashtable data2 = (Hashtable)obj;
				MessageHeaderEntryData item = new MessageHeaderEntryData(data2);
				this.Headers.Add(item);
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06003ED0 RID: 16080 RVA: 0x0015225C File Offset: 0x0015045C
		// (set) Token: 0x06003ED1 RID: 16081 RVA: 0x00152264 File Offset: 0x00150464
		public int Skip { get; set; }

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06003ED2 RID: 16082 RVA: 0x00152270 File Offset: 0x00150470
		// (set) Token: 0x06003ED3 RID: 16083 RVA: 0x00152278 File Offset: 0x00150478
		public int Limit { get; set; }

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06003ED4 RID: 16084 RVA: 0x00152284 File Offset: 0x00150484
		// (set) Token: 0x06003ED5 RID: 16085 RVA: 0x0015228C File Offset: 0x0015048C
		public int TotalCount { get; set; }

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06003ED6 RID: 16086 RVA: 0x00152298 File Offset: 0x00150498
		// (set) Token: 0x06003ED7 RID: 16087 RVA: 0x001522A0 File Offset: 0x001504A0
		public int UnreadCount { get; set; }

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06003ED8 RID: 16088 RVA: 0x001522AC File Offset: 0x001504AC
		// (set) Token: 0x06003ED9 RID: 16089 RVA: 0x001522B4 File Offset: 0x001504B4
		public List<MessageHeaderEntryData> Headers { get; set; }
	}
}

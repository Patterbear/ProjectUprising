using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000861 RID: 2145
	public class MessageData
	{
		// Token: 0x06003EB1 RID: 16049 RVA: 0x00151E80 File Offset: 0x00150080
		public MessageData(Hashtable data)
		{
			this.MessageId = Dot.String("_id", data, string.Empty);
			this.Subject = Dot.String("subject", data, string.Empty);
			this.IsRead = Dot.Bool("read", data, false);
			this.Date = DateTime.Parse(Dot.String("date", data, string.Empty));
			this.Template = Dot.String("template", data, string.Empty);
			this.TemplateData = Dot.Object("data", data, null);
			this.IsMassMessage = Dot.Bool("isMassMessage", data, false);
			ArrayList arrayList = Dot.Array("prizes", data, null);
			this.Prizes = new List<PrizeData>();
			if (arrayList == null || arrayList.Count < 1)
			{
				return;
			}
			foreach (object obj in arrayList)
			{
				Hashtable data2 = (Hashtable)obj;
				PrizeData item = new PrizeData(data2);
				this.Prizes.Add(item);
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06003EB2 RID: 16050 RVA: 0x00151FC0 File Offset: 0x001501C0
		// (set) Token: 0x06003EB3 RID: 16051 RVA: 0x00151FC8 File Offset: 0x001501C8
		public string MessageId { get; set; }

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06003EB4 RID: 16052 RVA: 0x00151FD4 File Offset: 0x001501D4
		// (set) Token: 0x06003EB5 RID: 16053 RVA: 0x00151FDC File Offset: 0x001501DC
		public string Subject { get; set; }

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06003EB6 RID: 16054 RVA: 0x00151FE8 File Offset: 0x001501E8
		// (set) Token: 0x06003EB7 RID: 16055 RVA: 0x00151FF0 File Offset: 0x001501F0
		public bool IsRead { get; set; }

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06003EB8 RID: 16056 RVA: 0x00151FFC File Offset: 0x001501FC
		// (set) Token: 0x06003EB9 RID: 16057 RVA: 0x00152004 File Offset: 0x00150204
		public DateTime Date { get; set; }

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06003EBA RID: 16058 RVA: 0x00152010 File Offset: 0x00150210
		// (set) Token: 0x06003EBB RID: 16059 RVA: 0x00152018 File Offset: 0x00150218
		public string Template { get; set; }

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06003EBC RID: 16060 RVA: 0x00152024 File Offset: 0x00150224
		// (set) Token: 0x06003EBD RID: 16061 RVA: 0x0015202C File Offset: 0x0015022C
		public Hashtable TemplateData { get; set; }

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06003EBE RID: 16062 RVA: 0x00152038 File Offset: 0x00150238
		// (set) Token: 0x06003EBF RID: 16063 RVA: 0x00152040 File Offset: 0x00150240
		public List<PrizeData> Prizes { get; set; }

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06003EC0 RID: 16064 RVA: 0x0015204C File Offset: 0x0015024C
		// (set) Token: 0x06003EC1 RID: 16065 RVA: 0x00152054 File Offset: 0x00150254
		public bool IsMassMessage { get; set; }
	}
}

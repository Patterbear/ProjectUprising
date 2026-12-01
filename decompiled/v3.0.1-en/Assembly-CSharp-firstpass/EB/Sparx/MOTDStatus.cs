using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000561 RID: 1377
	public class MOTDStatus
	{
		// Token: 0x060024EB RID: 9451 RVA: 0x00097E14 File Offset: 0x00096014
		public MOTDStatus(Hashtable data = null)
		{
			this.NumMOTDs = 0;
			this.Url = string.Empty;
			this.Templates = new List<MOTDTemplate>();
			if (data != null)
			{
				this.NumMOTDs = Dot.Integer("count", data, 0);
				this.Url = Dot.String("url", data, string.Empty);
				ArrayList arrayList = Dot.Array("templates", data, Dot.EmptyArray);
				foreach (object obj in arrayList)
				{
					Hashtable hashtable = (Hashtable)obj;
					if (hashtable != null)
					{
						this.Templates.Add(new MOTDTemplate(hashtable));
					}
				}
			}
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x00097EF0 File Offset: 0x000960F0
		public override string ToString()
		{
			return string.Format("Active:{0} Url:{1} Templates:{2}", this.Active, this.Url, this.Templates.Count);
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060024ED RID: 9453 RVA: 0x00097F28 File Offset: 0x00096128
		public bool Active
		{
			get
			{
				return !string.IsNullOrEmpty(this.Url);
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x060024EE RID: 9454 RVA: 0x00097F48 File Offset: 0x00096148
		// (set) Token: 0x060024EF RID: 9455 RVA: 0x00097F50 File Offset: 0x00096150
		public int NumMOTDs { get; private set; }

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060024F0 RID: 9456 RVA: 0x00097F5C File Offset: 0x0009615C
		// (set) Token: 0x060024F1 RID: 9457 RVA: 0x00097F64 File Offset: 0x00096164
		public string Url { get; private set; }

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x060024F2 RID: 9458 RVA: 0x00097F70 File Offset: 0x00096170
		// (set) Token: 0x060024F3 RID: 9459 RVA: 0x00097F78 File Offset: 0x00096178
		public List<MOTDTemplate> Templates { get; private set; }
	}
}

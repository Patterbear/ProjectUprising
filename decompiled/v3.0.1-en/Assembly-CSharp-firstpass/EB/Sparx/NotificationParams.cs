using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000568 RID: 1384
	public class NotificationParams
	{
		// Token: 0x06002531 RID: 9521 RVA: 0x00098C9C File Offset: 0x00096E9C
		public NotificationParams()
		{
		}

		// Token: 0x06002532 RID: 9522 RVA: 0x00098CB0 File Offset: 0x00096EB0
		public NotificationParams(Hashtable data)
		{
			if (data != null)
			{
				string value = Dot.String("nid", data, string.Empty);
				if (!string.IsNullOrEmpty(value))
				{
					this.Pairs.Add("nid", value);
				}
				string value2 = Dot.String("cat", data, string.Empty);
				if (!string.IsNullOrEmpty(value2))
				{
					this.Pairs.Add("cat", value2);
				}
				string value3 = Dot.String("cta", data, string.Empty);
				if (!string.IsNullOrEmpty(value3))
				{
					this.Pairs.Add("cta", value3);
				}
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06002533 RID: 9523 RVA: 0x00098D5C File Offset: 0x00096F5C
		public string Category
		{
			get
			{
				string empty = string.Empty;
				if (!this.Pairs.TryGetValue("cat", out empty))
				{
					empty = string.Empty;
				}
				return empty;
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06002534 RID: 9524 RVA: 0x00098D90 File Offset: 0x00096F90
		public string Id
		{
			get
			{
				string empty = string.Empty;
				if (!this.Pairs.TryGetValue("nid", out empty))
				{
					empty = string.Empty;
				}
				return empty;
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06002535 RID: 9525 RVA: 0x00098DC4 File Offset: 0x00096FC4
		public string CallToAction
		{
			get
			{
				string empty = string.Empty;
				if (!this.Pairs.TryGetValue("cta", out empty))
				{
					empty = string.Empty;
				}
				return empty;
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06002536 RID: 9526 RVA: 0x00098DF8 File Offset: 0x00096FF8
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Id) && !string.IsNullOrEmpty(this.Category);
			}
		}

		// Token: 0x06002537 RID: 9527 RVA: 0x00098E28 File Offset: 0x00097028
		public override string ToString()
		{
			return string.Format("ID:{0} Category:{1} CallToAction:{2}", this.Id, this.Category, this.CallToAction);
		}

		// Token: 0x04001717 RID: 5911
		private Dictionary<string, string> Pairs = new Dictionary<string, string>();
	}
}

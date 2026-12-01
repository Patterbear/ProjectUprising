using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200056A RID: 1386
	public class LocalNotificationNote : Dot.IDotListItem
	{
		// Token: 0x0600253A RID: 9530 RVA: 0x00098EDC File Offset: 0x000970DC
		public LocalNotificationNote(Hashtable data = null)
		{
			this.SetDefaults();
			if (data != null)
			{
				this.Id = Dot.String("id", data, this.Id);
				this.Category = Dot.String("c", data, this.Category);
				this.Name = Dot.String("n", data, this.Name);
				this.Message = Dot.String("t", data, this.Message);
				this.Badge = Dot.Integer("b", data, this.Badge);
				this.Action = Dot.String("a", data, this.Action);
				this.When = Dot.Integer("w", data, this.When);
				this.CallToAction = Dot.String("cta", data, this.CallToAction);
			}
		}

		// Token: 0x0600253B RID: 9531 RVA: 0x00098FB4 File Offset: 0x000971B4
		public LocalNotificationNote(string category, string name, string message, int badge, string action, int when, string calltoaction)
		{
			this.Id = Nonce.Generate();
			this.Category = category;
			this.Name = name;
			this.Message = message;
			this.Badge = badge;
			this.Action = action;
			this.When = when;
			this.CallToAction = calltoaction;
			this.FromClient = true;
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x0600253C RID: 9532 RVA: 0x00099010 File Offset: 0x00097210
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Id) && !string.IsNullOrEmpty(this.Category) && !string.IsNullOrEmpty(this.Message) && this.SecondsRemaining > 0;
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x0600253D RID: 9533 RVA: 0x0009905C File Offset: 0x0009725C
		// (set) Token: 0x0600253E RID: 9534 RVA: 0x00099088 File Offset: 0x00097288
		public int SecondsRemaining
		{
			get
			{
				int result = -1;
				if (this.When > 0)
				{
					result = this.When - Time.Now;
				}
				return result;
			}
			set
			{
				this.When = Time.Now + value;
			}
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x00099098 File Offset: 0x00097298
		public override string ToString()
		{
			return string.Format("Id:{6} Category:{5} Name:{7} Valid:{8} Message:{0} Badge:{1} Action:{2}, Seconds:{3} CallToAction:{4}", new object[]
			{
				this.Message,
				this.Badge,
				this.Action,
				this.SecondsRemaining,
				this.CallToAction,
				this.Category,
				this.Id,
				this.Name,
				this.IsValid
			});
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06002540 RID: 9536 RVA: 0x00099118 File Offset: 0x00097318
		// (set) Token: 0x06002541 RID: 9537 RVA: 0x00099120 File Offset: 0x00097320
		public string Id { get; private set; }

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06002542 RID: 9538 RVA: 0x0009912C File Offset: 0x0009732C
		// (set) Token: 0x06002543 RID: 9539 RVA: 0x00099134 File Offset: 0x00097334
		public string Category { get; private set; }

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06002544 RID: 9540 RVA: 0x00099140 File Offset: 0x00097340
		// (set) Token: 0x06002545 RID: 9541 RVA: 0x00099148 File Offset: 0x00097348
		public string Name { get; private set; }

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06002546 RID: 9542 RVA: 0x00099154 File Offset: 0x00097354
		public string UniqueName
		{
			get
			{
				return this.Category + "-" + this.Name;
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06002547 RID: 9543 RVA: 0x0009916C File Offset: 0x0009736C
		// (set) Token: 0x06002548 RID: 9544 RVA: 0x00099174 File Offset: 0x00097374
		public string Message { get; private set; }

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06002549 RID: 9545 RVA: 0x00099180 File Offset: 0x00097380
		// (set) Token: 0x0600254A RID: 9546 RVA: 0x00099188 File Offset: 0x00097388
		public string SummaryText { get; private set; }

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x0600254B RID: 9547 RVA: 0x00099194 File Offset: 0x00097394
		// (set) Token: 0x0600254C RID: 9548 RVA: 0x0009919C File Offset: 0x0009739C
		public int Badge { get; private set; }

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x0600254D RID: 9549 RVA: 0x000991A8 File Offset: 0x000973A8
		// (set) Token: 0x0600254E RID: 9550 RVA: 0x000991B0 File Offset: 0x000973B0
		public string Action { get; private set; }

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x0600254F RID: 9551 RVA: 0x000991BC File Offset: 0x000973BC
		// (set) Token: 0x06002550 RID: 9552 RVA: 0x000991C4 File Offset: 0x000973C4
		public int When { get; private set; }

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06002551 RID: 9553 RVA: 0x000991D0 File Offset: 0x000973D0
		// (set) Token: 0x06002552 RID: 9554 RVA: 0x000991D8 File Offset: 0x000973D8
		public string CallToAction { get; private set; }

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06002553 RID: 9555 RVA: 0x000991E4 File Offset: 0x000973E4
		// (set) Token: 0x06002554 RID: 9556 RVA: 0x000991EC File Offset: 0x000973EC
		public bool FromClient { get; private set; }

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06002555 RID: 9557 RVA: 0x000991F8 File Offset: 0x000973F8
		// (set) Token: 0x06002556 RID: 9558 RVA: 0x00099200 File Offset: 0x00097400
		public bool Launched { get; private set; }

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06002557 RID: 9559 RVA: 0x0009920C File Offset: 0x0009740C
		public Dictionary<string, object> MetaData
		{
			get
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>
				{
					{
						"nid",
						this.Id
					},
					{
						"name",
						this.Name
					},
					{
						"cat",
						this.Category
					},
					{
						"payload",
						this.Message
					}
				};
				if (!string.IsNullOrEmpty(this.CallToAction))
				{
					dictionary["cta"] = this.CallToAction.Replace(":", "_@!@_");
				}
				return dictionary;
			}
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x00099298 File Offset: 0x00097498
		private void SetDefaults()
		{
			this.Id = string.Empty;
			this.Category = string.Empty;
			this.Name = string.Empty;
			this.Message = string.Empty;
			this.Badge = 1;
			this.Action = string.Empty;
			this.When = -1;
			this.CallToAction = string.Empty;
			this.FromClient = false;
			this.Launched = false;
		}
	}
}

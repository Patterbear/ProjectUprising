using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000574 RID: 1396
	public class ObjectiveItem
	{
		// Token: 0x060025A5 RID: 9637 RVA: 0x0009A748 File Offset: 0x00098948
		public ObjectiveItem(Hashtable data = null)
		{
			if (data != null)
			{
				this.Id = Dot.String("_id", data, string.Empty);
				this.Category = Dot.String("category", data, string.Empty);
				this.Description = Dot.String("description", data, string.Empty);
				this.Name = Dot.String("name", data, string.Empty);
				this.Data = Dot.Array("data", data, Dot.EmptyArray);
				this.Current = Dot.Integer("current", data, 0);
				this.Target = Dot.Integer("target", data, 0);
				this.CompleteTime = Dot.Integer("complete", data, 0);
				this.NextTime = Dot.Integer("next", data, 0);
				this.ObjectiveType = Dot.String("type", data, "rw");
				this.Rewarded = Dot.Bool("rewarded", data, false);
				this.IsNew = Dot.Bool("isNew", data, false);
				ArrayList arrayList = Dot.Array("rewards", data, null);
				List<RedeemerItem> list = new List<RedeemerItem>();
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = (Hashtable)obj;
						if (hashtable != null)
						{
							RedeemerItem redeemerItem = new RedeemerItem(hashtable);
							if (redeemerItem.IsValid)
							{
								list.Add(redeemerItem);
							}
						}
					}
				}
				this.Rewards = list.ToArray();
				this.IsNew = Dot.Bool("first", data, false);
			}
			else
			{
				this.Id = string.Empty;
				this.Category = string.Empty;
				this.Description = string.Empty;
				this.Name = string.Empty;
				this.Data = new ArrayList();
				this.Current = 0;
				this.Target = 0;
				this.Rewards = new List<RedeemerItem>().ToArray();
				this.ObjectiveType = string.Empty;
				this.IsNew = false;
			}
		}

		// Token: 0x060025A6 RID: 9638 RVA: 0x0009A970 File Offset: 0x00098B70
		public override string ToString()
		{
			return string.Format("Category:{0} Description:{1} Name:{2}", this.Category, this.Description, this.Name);
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x060025A7 RID: 9639 RVA: 0x0009A99C File Offset: 0x00098B9C
		public int SecondsUntilNext
		{
			get
			{
				return this.NextTime - Time.Now;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x060025A8 RID: 9640 RVA: 0x0009A9AC File Offset: 0x00098BAC
		// (set) Token: 0x060025A9 RID: 9641 RVA: 0x0009A9B4 File Offset: 0x00098BB4
		public string Id { get; private set; }

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x060025AA RID: 9642 RVA: 0x0009A9C0 File Offset: 0x00098BC0
		// (set) Token: 0x060025AB RID: 9643 RVA: 0x0009A9C8 File Offset: 0x00098BC8
		public string Category { get; private set; }

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x060025AC RID: 9644 RVA: 0x0009A9D4 File Offset: 0x00098BD4
		// (set) Token: 0x060025AD RID: 9645 RVA: 0x0009A9DC File Offset: 0x00098BDC
		public string Description { get; private set; }

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x060025AE RID: 9646 RVA: 0x0009A9E8 File Offset: 0x00098BE8
		// (set) Token: 0x060025AF RID: 9647 RVA: 0x0009A9F0 File Offset: 0x00098BF0
		public string Name { get; private set; }

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x060025B0 RID: 9648 RVA: 0x0009A9FC File Offset: 0x00098BFC
		// (set) Token: 0x060025B1 RID: 9649 RVA: 0x0009AA04 File Offset: 0x00098C04
		public ArrayList Data { get; private set; }

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x060025B2 RID: 9650 RVA: 0x0009AA10 File Offset: 0x00098C10
		// (set) Token: 0x060025B3 RID: 9651 RVA: 0x0009AA18 File Offset: 0x00098C18
		public int Current { get; private set; }

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x060025B4 RID: 9652 RVA: 0x0009AA24 File Offset: 0x00098C24
		// (set) Token: 0x060025B5 RID: 9653 RVA: 0x0009AA2C File Offset: 0x00098C2C
		public int Target { get; private set; }

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x060025B6 RID: 9654 RVA: 0x0009AA38 File Offset: 0x00098C38
		// (set) Token: 0x060025B7 RID: 9655 RVA: 0x0009AA40 File Offset: 0x00098C40
		public RedeemerItem[] Rewards { get; private set; }

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x060025B8 RID: 9656 RVA: 0x0009AA4C File Offset: 0x00098C4C
		// (set) Token: 0x060025B9 RID: 9657 RVA: 0x0009AA54 File Offset: 0x00098C54
		public bool IsNew { get; set; }

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x0009AA60 File Offset: 0x00098C60
		// (set) Token: 0x060025BB RID: 9659 RVA: 0x0009AA68 File Offset: 0x00098C68
		public int CompleteTime { get; private set; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060025BC RID: 9660 RVA: 0x0009AA74 File Offset: 0x00098C74
		// (set) Token: 0x060025BD RID: 9661 RVA: 0x0009AA7C File Offset: 0x00098C7C
		public int NextTime { get; private set; }

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060025BE RID: 9662 RVA: 0x0009AA88 File Offset: 0x00098C88
		// (set) Token: 0x060025BF RID: 9663 RVA: 0x0009AA90 File Offset: 0x00098C90
		public string ObjectiveType { get; private set; }

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x060025C0 RID: 9664 RVA: 0x0009AA9C File Offset: 0x00098C9C
		// (set) Token: 0x060025C1 RID: 9665 RVA: 0x0009AAA4 File Offset: 0x00098CA4
		public bool Rewarded { get; private set; }

		// Token: 0x060025C2 RID: 9666 RVA: 0x0009AAB0 File Offset: 0x00098CB0
		public void IncrementProgress(int progress)
		{
			this.Current += progress;
			this.Current = Mathf.Min(this.Current, this.Target);
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x060025C3 RID: 9667 RVA: 0x0009AAE4 File Offset: 0x00098CE4
		public bool IsComplete
		{
			get
			{
				return this.Current >= this.Target;
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x060025C4 RID: 9668 RVA: 0x0009AAF8 File Offset: 0x00098CF8
		public bool IsValid
		{
			get
			{
				return this.Target > 0;
			}
		}
	}
}

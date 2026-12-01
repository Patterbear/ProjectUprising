using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000886 RID: 2182
	public class Condition
	{
		// Token: 0x0600405E RID: 16478 RVA: 0x001561A8 File Offset: 0x001543A8
		public Condition(Hashtable data)
		{
			string n = Dot.String("name", data, string.Empty);
			string text = Condition.CachedNames.Find((string x) => n == x);
			if (!string.IsNullOrEmpty(text))
			{
				this.Name = text;
			}
			else
			{
				this.Name = n;
				Condition.CachedNames.Add(n);
			}
			if (this.Name == "fte_quest_completed")
			{
				Condition.HasFTEPrereq = true;
			}
			this.Value = Dot.String("value", data, string.Empty);
			this.Value2 = Dot.String("value2", data, string.Empty);
			this.Or = Dot.Bool("or", data, false);
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06004060 RID: 16480 RVA: 0x00156290 File Offset: 0x00154490
		// (set) Token: 0x06004061 RID: 16481 RVA: 0x00156298 File Offset: 0x00154498
		public string Name { get; private set; }

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06004062 RID: 16482 RVA: 0x001562A4 File Offset: 0x001544A4
		// (set) Token: 0x06004063 RID: 16483 RVA: 0x001562AC File Offset: 0x001544AC
		public string Value { get; private set; }

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06004064 RID: 16484 RVA: 0x001562B8 File Offset: 0x001544B8
		// (set) Token: 0x06004065 RID: 16485 RVA: 0x001562C0 File Offset: 0x001544C0
		public string Value2 { get; private set; }

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06004066 RID: 16486 RVA: 0x001562CC File Offset: 0x001544CC
		// (set) Token: 0x06004067 RID: 16487 RVA: 0x001562D4 File Offset: 0x001544D4
		public bool Or { get; private set; }

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06004068 RID: 16488 RVA: 0x001562E0 File Offset: 0x001544E0
		public string CondString
		{
			get
			{
				return string.Format("n:{0},v:{1},v2:{2},o:{3}", new object[]
				{
					this.Name,
					this.Value,
					this.Value2,
					this.Or
				});
			}
		}

		// Token: 0x0400481A RID: 18458
		public static bool HasFTEPrereq = false;

		// Token: 0x0400481B RID: 18459
		private static List<string> CachedNames = new List<string>();
	}
}

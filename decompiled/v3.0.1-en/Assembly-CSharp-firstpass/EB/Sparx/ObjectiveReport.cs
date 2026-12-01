using System;

namespace EB.Sparx
{
	// Token: 0x02000573 RID: 1395
	public class ObjectiveReport
	{
		// Token: 0x0600259C RID: 9628 RVA: 0x0009A698 File Offset: 0x00098898
		public ObjectiveReport(string category, string id, int increment)
		{
			this.Category = category;
			this.Id = id;
			this.Increment = increment;
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x0600259D RID: 9629 RVA: 0x0009A6C0 File Offset: 0x000988C0
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Category) && !string.IsNullOrEmpty(this.Id) && this.Increment > 0;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x0600259E RID: 9630 RVA: 0x0009A6FC File Offset: 0x000988FC
		// (set) Token: 0x0600259F RID: 9631 RVA: 0x0009A704 File Offset: 0x00098904
		public string Category { get; private set; }

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x060025A0 RID: 9632 RVA: 0x0009A710 File Offset: 0x00098910
		// (set) Token: 0x060025A1 RID: 9633 RVA: 0x0009A718 File Offset: 0x00098918
		public string Id { get; private set; }

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x060025A2 RID: 9634 RVA: 0x0009A724 File Offset: 0x00098924
		// (set) Token: 0x060025A3 RID: 9635 RVA: 0x0009A72C File Offset: 0x0009892C
		public int Increment { get; private set; }

		// Token: 0x060025A4 RID: 9636 RVA: 0x0009A738 File Offset: 0x00098938
		public void IncrementCount()
		{
			this.Increment++;
		}
	}
}

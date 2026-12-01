using System;

namespace EB.Sparx
{
	// Token: 0x0200082F RID: 2095
	public class GuaranteedOpportuntiyEntry
	{
		// Token: 0x06003CB2 RID: 15538 RVA: 0x0014E5C4 File Offset: 0x0014C7C4
		public GuaranteedOpportuntiyEntry(int rarity, int count)
		{
			this.Rarity = rarity;
			this.Count = count;
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06003CB3 RID: 15539 RVA: 0x0014E5DC File Offset: 0x0014C7DC
		// (set) Token: 0x06003CB4 RID: 15540 RVA: 0x0014E5E4 File Offset: 0x0014C7E4
		public int Rarity { get; set; }

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06003CB5 RID: 15541 RVA: 0x0014E5F0 File Offset: 0x0014C7F0
		// (set) Token: 0x06003CB6 RID: 15542 RVA: 0x0014E5F8 File Offset: 0x0014C7F8
		public int Count { get; set; }
	}
}

using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005F2 RID: 1522
	public class RedeemersWithDescriptionsMessage : BasicMessage
	{
		// Token: 0x06002A42 RID: 10818 RVA: 0x000AB170 File Offset: 0x000A9370
		public RedeemersWithDescriptionsMessage(int index, string cdn, Hashtable data = null) : base(index, cdn, data)
		{
			this.Preamble = string.Empty;
			this.RedeemersWithDescriptions = null;
			if (data != null)
			{
				this.Preamble = Dot.String("preamble", data, string.Empty);
				this.RedeemersWithDescriptions = Dot.List<RedeemerWithDescription>("rdescs", data, null, false);
			}
			if (this.RedeemersWithDescriptions == null)
			{
				this.RedeemersWithDescriptions = new List<RedeemerWithDescription>();
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06002A43 RID: 10819 RVA: 0x000AB1E0 File Offset: 0x000A93E0
		// (set) Token: 0x06002A44 RID: 10820 RVA: 0x000AB1E8 File Offset: 0x000A93E8
		public string Preamble { get; private set; }

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06002A45 RID: 10821 RVA: 0x000AB1F4 File Offset: 0x000A93F4
		// (set) Token: 0x06002A46 RID: 10822 RVA: 0x000AB1FC File Offset: 0x000A93FC
		public List<RedeemerWithDescription> RedeemersWithDescriptions { get; private set; }

		// Token: 0x06002A47 RID: 10823 RVA: 0x000AB208 File Offset: 0x000A9408
		public override string ToString()
		{
			return string.Format("{0} Image:{1} Preamble:{2} Redeemers:{3} Body:{4} ", new object[]
			{
				base.ToString(),
				base.Image,
				this.Preamble,
				this.RedeemersWithDescriptions.Count,
				base.Body
			});
		}
	}
}

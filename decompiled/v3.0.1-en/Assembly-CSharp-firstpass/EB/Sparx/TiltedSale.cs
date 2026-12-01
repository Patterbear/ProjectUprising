using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005E8 RID: 1512
	public class TiltedSale : MOTDTemplateA
	{
		// Token: 0x060029FC RID: 10748 RVA: 0x000AA908 File Offset: 0x000A8B08
		public TiltedSale(string cdn, Hashtable data = null) : base(cdn, data)
		{
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x060029FD RID: 10749 RVA: 0x000AA914 File Offset: 0x000A8B14
		public override bool IsValid
		{
			get
			{
				return true;
			}
		}
	}
}

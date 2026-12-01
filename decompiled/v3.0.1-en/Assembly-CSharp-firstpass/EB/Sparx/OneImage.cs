using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005E7 RID: 1511
	public class OneImage : MOTDTemplateA
	{
		// Token: 0x060029FA RID: 10746 RVA: 0x000AA8F8 File Offset: 0x000A8AF8
		public OneImage(string cdn, Hashtable data = null) : base(cdn, data)
		{
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x060029FB RID: 10747 RVA: 0x000AA904 File Offset: 0x000A8B04
		public override bool IsValid
		{
			get
			{
				return true;
			}
		}
	}
}

using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004F9 RID: 1273
	public class AllianceCreateData
	{
		// Token: 0x0600210E RID: 8462 RVA: 0x00085E2C File Offset: 0x0008402C
		public AllianceCreateData()
		{
			this.name = string.Empty;
			this.tag = string.Empty;
			this.msg = string.Empty;
			this.pubType = string.Empty;
			this.data = new Hashtable();
		}

		// Token: 0x040014FE RID: 5374
		public string name;

		// Token: 0x040014FF RID: 5375
		public string tag;

		// Token: 0x04001500 RID: 5376
		public string msg;

		// Token: 0x04001501 RID: 5377
		public string pubType;

		// Token: 0x04001502 RID: 5378
		public Hashtable data;
	}
}

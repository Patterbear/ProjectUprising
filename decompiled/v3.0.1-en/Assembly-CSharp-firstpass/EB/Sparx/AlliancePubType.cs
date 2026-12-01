using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004F3 RID: 1267
	public class AlliancePubType
	{
		// Token: 0x06002076 RID: 8310 RVA: 0x00084354 File Offset: 0x00082554
		public AlliancePubType(Hashtable data)
		{
			if (data != null)
			{
				this.displayText = Dot.Loc("text", data, string.Empty);
				this.isPublic = Dot.Bool("pub", data, true);
				this.allowRequests = Dot.Bool("allowRequests", data, true);
			}
			else
			{
				this.displayText = string.Empty;
				this.isPublic = true;
				this.allowRequests = true;
			}
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x000843C8 File Offset: 0x000825C8
		public void setLocalizedDisplayText(string locText)
		{
			this.displayText = locText;
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06002078 RID: 8312 RVA: 0x000843D4 File Offset: 0x000825D4
		// (set) Token: 0x06002079 RID: 8313 RVA: 0x000843DC File Offset: 0x000825DC
		public string displayText { get; private set; }

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x0600207A RID: 8314 RVA: 0x000843E8 File Offset: 0x000825E8
		// (set) Token: 0x0600207B RID: 8315 RVA: 0x000843F0 File Offset: 0x000825F0
		public bool isPublic { get; private set; }

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x0600207C RID: 8316 RVA: 0x000843FC File Offset: 0x000825FC
		// (set) Token: 0x0600207D RID: 8317 RVA: 0x00084404 File Offset: 0x00082604
		public bool allowRequests { get; private set; }
	}
}

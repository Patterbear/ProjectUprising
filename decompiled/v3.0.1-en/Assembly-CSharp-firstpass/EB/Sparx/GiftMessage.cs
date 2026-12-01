using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005F0 RID: 1520
	public class GiftMessage : BasicMessage
	{
		// Token: 0x06002A38 RID: 10808 RVA: 0x000AAFD0 File Offset: 0x000A91D0
		public GiftMessage(int index, string cdn, Hashtable data = null) : base(index, cdn, data)
		{
			this.toast = string.Empty;
			if (data != null)
			{
				this.toast = Dot.String("toast", data, this.toast);
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06002A39 RID: 10809 RVA: 0x000AB010 File Offset: 0x000A9210
		// (set) Token: 0x06002A3A RID: 10810 RVA: 0x000AB018 File Offset: 0x000A9218
		public string toast { get; private set; }
	}
}

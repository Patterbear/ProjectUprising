using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020004AA RID: 1194
	public abstract class MOTDTemplateA
	{
		// Token: 0x06001DDD RID: 7645 RVA: 0x0007E268 File Offset: 0x0007C468
		public MOTDTemplateA(string cdn, Hashtable data = null)
		{
			this.CDN = cdn;
			if (data != null)
			{
				this.CDN = Dot.String("cdn", data, string.Empty);
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001DDE RID: 7646
		public abstract bool IsValid { get; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001DDF RID: 7647 RVA: 0x0007E2A0 File Offset: 0x0007C4A0
		// (set) Token: 0x06001DE0 RID: 7648 RVA: 0x0007E2A8 File Offset: 0x0007C4A8
		public string CDN { get; private set; }

		// Token: 0x06001DE1 RID: 7649 RVA: 0x0007E2B4 File Offset: 0x0007C4B4
		public override string ToString()
		{
			return string.Format("Type:{0} CDN:{1}", base.GetType(), this.CDN);
		}
	}
}

using System;

namespace EB.Sparx
{
	// Token: 0x0200056E RID: 1390
	public class OTAConfig
	{
		// Token: 0x0400173B RID: 5947
		public bool Enabled;

		// Token: 0x0400173C RID: 5948
		public OTAListener Listener = new DefaultOTAListener();
	}
}

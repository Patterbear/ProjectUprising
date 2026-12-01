using System;

namespace EB.Sparx
{
	// Token: 0x020005D3 RID: 1491
	public class WalletConfig
	{
		// Token: 0x04001939 RID: 6457
		public bool Enabled;

		// Token: 0x0400193A RID: 6458
		public WalletListener Listener = new DefaultWalletListener();
	}
}

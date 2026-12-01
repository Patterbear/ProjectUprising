using System;

namespace EB.Sparx
{
	// Token: 0x02000578 RID: 1400
	public class PaymentsConfig
	{
		// Token: 0x04001777 RID: 6007
		public PaymentsListener Listener = new DefaultPaymentsListener();

		// Token: 0x04001778 RID: 6008
		public string IAPPublicKey = string.Empty;

		// Token: 0x04001779 RID: 6009
		public bool FetchPayoutsOnError = true;

		// Token: 0x0400177A RID: 6010
		public Action<PaymentsTab> JumpToStore;
	}
}

using System;

namespace EB.Sparx
{
	// Token: 0x020004E6 RID: 1254
	public class DefaultWalletListener : WalletListener
	{
		// Token: 0x0600201F RID: 8223 RVA: 0x00084060 File Offset: 0x00082260
		public void OnBalanceUpdated(int balance)
		{
			Util.BroadcastMessage("OnBalanceUpdated", balance);
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x00084074 File Offset: 0x00082274
		public void OnCreditSuceeded(int id)
		{
			Util.BroadcastMessage("OnCreditSuceeded", id);
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x00084088 File Offset: 0x00082288
		public void OnDebitFailed(int id)
		{
			Util.BroadcastMessage("OnDebitFailed", id);
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x0008409C File Offset: 0x0008229C
		public void OnDebitSuceeded(int id)
		{
			Util.BroadcastMessage("OnDebitSuceeded", id);
		}
	}
}

using System;

namespace EB.Sparx
{
	// Token: 0x020004F1 RID: 1265
	public interface WalletListener
	{
		// Token: 0x06002066 RID: 8294
		void OnBalanceUpdated(int balance);

		// Token: 0x06002067 RID: 8295
		void OnCreditSuceeded(int id);

		// Token: 0x06002068 RID: 8296
		void OnDebitFailed(int id);

		// Token: 0x06002069 RID: 8297
		void OnDebitSuceeded(int id);
	}
}

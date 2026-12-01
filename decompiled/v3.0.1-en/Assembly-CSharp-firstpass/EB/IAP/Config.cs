using System;

namespace EB.IAP
{
	// Token: 0x020003F2 RID: 1010
	public class Config
	{
		// Token: 0x0400102A RID: 4138
		public string PublicKey = string.Empty;

		// Token: 0x0400102B RID: 4139
		public Action<Transaction> Verify;

		// Token: 0x0400102C RID: 4140
		public Action OnEnumerate;

		// Token: 0x0400102D RID: 4141
		public Action<string> OnPurchaseFailed;

		// Token: 0x0400102E RID: 4142
		public Action OnPurchaseCanceled;

		// Token: 0x0400102F RID: 4143
		public ReceiptPersistance ReceiptPersistance = new DefaultReceiptPersistance();

		// Token: 0x04001030 RID: 4144
		public Action<Transaction> OnCompleted;

		// Token: 0x04001031 RID: 4145
		public Action<bool> OnInitComplete;
	}
}

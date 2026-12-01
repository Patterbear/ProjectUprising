using System;
using System.Collections.Generic;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000035 RID: 53
	public sealed class PurchaseResponseDelegator : IDelegator
	{
		// Token: 0x060001E9 RID: 489 RVA: 0x00007E1C File Offset: 0x0000601C
		public PurchaseResponseDelegator(PurchaseResponseDelegate responseDelegate)
		{
			this.responseDelegate = responseDelegate;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00007E2C File Offset: 0x0000602C
		public void ExecuteSuccess()
		{
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00007E30 File Offset: 0x00006030
		public void ExecuteSuccess(Dictionary<string, object> objectDictionary)
		{
			this.responseDelegate(PurchaseResponse.CreateFromDictionary(objectDictionary));
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00007E44 File Offset: 0x00006044
		public void ExecuteError(AmazonException e)
		{
		}

		// Token: 0x040000A9 RID: 169
		public readonly PurchaseResponseDelegate responseDelegate;
	}
}

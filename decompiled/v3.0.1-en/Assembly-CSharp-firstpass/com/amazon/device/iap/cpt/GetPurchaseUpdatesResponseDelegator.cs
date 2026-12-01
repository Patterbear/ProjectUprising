using System;
using System.Collections.Generic;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x0200002C RID: 44
	public sealed class GetPurchaseUpdatesResponseDelegator : IDelegator
	{
		// Token: 0x06000183 RID: 387 RVA: 0x00006B64 File Offset: 0x00004D64
		public GetPurchaseUpdatesResponseDelegator(GetPurchaseUpdatesResponseDelegate responseDelegate)
		{
			this.responseDelegate = responseDelegate;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006B74 File Offset: 0x00004D74
		public void ExecuteSuccess()
		{
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00006B78 File Offset: 0x00004D78
		public void ExecuteSuccess(Dictionary<string, object> objectDictionary)
		{
			this.responseDelegate(GetPurchaseUpdatesResponse.CreateFromDictionary(objectDictionary));
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006B8C File Offset: 0x00004D8C
		public void ExecuteError(AmazonException e)
		{
		}

		// Token: 0x04000092 RID: 146
		public readonly GetPurchaseUpdatesResponseDelegate responseDelegate;
	}
}

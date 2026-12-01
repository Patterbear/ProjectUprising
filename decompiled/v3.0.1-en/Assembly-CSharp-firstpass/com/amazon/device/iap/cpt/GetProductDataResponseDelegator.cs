using System;
using System.Collections.Generic;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x0200002A RID: 42
	public sealed class GetProductDataResponseDelegator : IDelegator
	{
		// Token: 0x0600016E RID: 366 RVA: 0x00006728 File Offset: 0x00004928
		public GetProductDataResponseDelegator(GetProductDataResponseDelegate responseDelegate)
		{
			this.responseDelegate = responseDelegate;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00006738 File Offset: 0x00004938
		public void ExecuteSuccess()
		{
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000673C File Offset: 0x0000493C
		public void ExecuteSuccess(Dictionary<string, object> objectDictionary)
		{
			this.responseDelegate(GetProductDataResponse.CreateFromDictionary(objectDictionary));
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00006750 File Offset: 0x00004950
		public void ExecuteError(AmazonException e)
		{
		}

		// Token: 0x0400008C RID: 140
		public readonly GetProductDataResponseDelegate responseDelegate;
	}
}

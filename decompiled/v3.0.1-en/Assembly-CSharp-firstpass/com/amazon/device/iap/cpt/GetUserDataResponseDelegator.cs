using System;
using System.Collections.Generic;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x0200002E RID: 46
	public sealed class GetUserDataResponseDelegator : IDelegator
	{
		// Token: 0x06000194 RID: 404 RVA: 0x00006EEC File Offset: 0x000050EC
		public GetUserDataResponseDelegator(GetUserDataResponseDelegate responseDelegate)
		{
			this.responseDelegate = responseDelegate;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00006EFC File Offset: 0x000050FC
		public void ExecuteSuccess()
		{
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00006F00 File Offset: 0x00005100
		public void ExecuteSuccess(Dictionary<string, object> objectDictionary)
		{
			this.responseDelegate(GetUserDataResponse.CreateFromDictionary(objectDictionary));
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00006F14 File Offset: 0x00005114
		public void ExecuteError(AmazonException e)
		{
		}

		// Token: 0x04000096 RID: 150
		public readonly GetUserDataResponseDelegate responseDelegate;
	}
}

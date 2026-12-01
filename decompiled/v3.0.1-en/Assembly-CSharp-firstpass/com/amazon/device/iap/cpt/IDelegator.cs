using System;
using System.Collections.Generic;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000030 RID: 48
	public interface IDelegator
	{
		// Token: 0x060001A6 RID: 422
		void ExecuteSuccess();

		// Token: 0x060001A7 RID: 423
		void ExecuteSuccess(Dictionary<string, object> objDict);

		// Token: 0x060001A8 RID: 424
		void ExecuteError(AmazonException e);
	}
}

using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200058E RID: 1422
	public class PushManagerConfig
	{
		// Token: 0x04001804 RID: 6148
		public string Protocol = "io.sparx.push";

		// Token: 0x04001805 RID: 6149
		public Dictionary<int, string> ManagersIdMap = new Dictionary<int, string>();

		// Token: 0x04001806 RID: 6150
		public int AckMemory = 100;

		// Token: 0x04001807 RID: 6151
		public int AckFlush = 1000;
	}
}

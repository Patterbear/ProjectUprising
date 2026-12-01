using System;

namespace EB.Net
{
	// Token: 0x02000413 RID: 1043
	public enum WebSocketOpCode
	{
		// Token: 0x04001119 RID: 4377
		Continuation,
		// Token: 0x0400111A RID: 4378
		Text,
		// Token: 0x0400111B RID: 4379
		Binary,
		// Token: 0x0400111C RID: 4380
		Close = 8,
		// Token: 0x0400111D RID: 4381
		Ping,
		// Token: 0x0400111E RID: 4382
		Pong,
		// Token: 0x0400111F RID: 4383
		Control = 8
	}
}

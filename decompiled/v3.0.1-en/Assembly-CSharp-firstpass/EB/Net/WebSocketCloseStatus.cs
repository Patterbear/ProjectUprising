using System;

namespace EB.Net
{
	// Token: 0x02000411 RID: 1041
	public enum WebSocketCloseStatus
	{
		// Token: 0x04001108 RID: 4360
		NormalClosure = 1000,
		// Token: 0x04001109 RID: 4361
		EndpointUnavailable,
		// Token: 0x0400110A RID: 4362
		ProtocolError,
		// Token: 0x0400110B RID: 4363
		InvalidMessageType,
		// Token: 0x0400110C RID: 4364
		Empty = 0,
		// Token: 0x0400110D RID: 4365
		InvalidPayloadData = 1007,
		// Token: 0x0400110E RID: 4366
		PolicyViolation,
		// Token: 0x0400110F RID: 4367
		MessageTooBig = 1004,
		// Token: 0x04001110 RID: 4368
		MandatoryExtension = 1010,
		// Token: 0x04001111 RID: 4369
		InternalServerError
	}
}

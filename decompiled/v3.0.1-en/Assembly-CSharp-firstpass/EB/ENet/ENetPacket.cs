using System;

namespace EB.ENet
{
	// Token: 0x020003DB RID: 987
	internal struct ENetPacket
	{
		// Token: 0x04000FB4 RID: 4020
		public IntPtr referenceCount;

		// Token: 0x04000FB5 RID: 4021
		public uint flags;

		// Token: 0x04000FB6 RID: 4022
		public IntPtr data;

		// Token: 0x04000FB7 RID: 4023
		public IntPtr dataLength;

		// Token: 0x04000FB8 RID: 4024
		public IntPtr freeCallback;
	}
}

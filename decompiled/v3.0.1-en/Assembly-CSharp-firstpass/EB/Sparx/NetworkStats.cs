using System;

namespace EB.Sparx
{
	// Token: 0x020005DE RID: 1502
	public struct NetworkStats
	{
		// Token: 0x04001974 RID: 6516
		public int bandwidthOut;

		// Token: 0x04001975 RID: 6517
		public int bandwidthIn;

		// Token: 0x04001976 RID: 6518
		public int totalDataOut;

		// Token: 0x04001977 RID: 6519
		public int totalDataIn;

		// Token: 0x04001978 RID: 6520
		public uint packetLoss;

		// Token: 0x04001979 RID: 6521
		public uint roundTripTimeVariance;
	}
}

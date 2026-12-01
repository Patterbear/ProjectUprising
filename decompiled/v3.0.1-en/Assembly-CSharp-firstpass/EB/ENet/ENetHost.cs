using System;

namespace EB.ENet
{
	// Token: 0x020003DF RID: 991
	internal struct ENetHost
	{
		// Token: 0x04000FE8 RID: 4072
		public int socket;

		// Token: 0x04000FE9 RID: 4073
		public ENetAddress address;

		// Token: 0x04000FEA RID: 4074
		public uint incomingBandwidth;

		// Token: 0x04000FEB RID: 4075
		public uint outgoingBandwidth;

		// Token: 0x04000FEC RID: 4076
		public uint bandwidthThrottleEpoch;

		// Token: 0x04000FED RID: 4077
		public uint mtu;

		// Token: 0x04000FEE RID: 4078
		public uint randomSeed;
	}
}

using System;

namespace EB.ENet
{
	// Token: 0x020003DE RID: 990
	internal struct ENetPeer
	{
		// Token: 0x04000FBC RID: 4028
		public ENetListNode dispatchList;

		// Token: 0x04000FBD RID: 4029
		public IntPtr host;

		// Token: 0x04000FBE RID: 4030
		public ushort outgoingPeerID;

		// Token: 0x04000FBF RID: 4031
		public ushort incomingPeerID;

		// Token: 0x04000FC0 RID: 4032
		public uint connectID;

		// Token: 0x04000FC1 RID: 4033
		public byte outgoingSessionID;

		// Token: 0x04000FC2 RID: 4034
		public byte incomingSessionID;

		// Token: 0x04000FC3 RID: 4035
		public ENetAddress address;

		// Token: 0x04000FC4 RID: 4036
		public IntPtr data;

		// Token: 0x04000FC5 RID: 4037
		public int state;

		// Token: 0x04000FC6 RID: 4038
		public IntPtr channels;

		// Token: 0x04000FC7 RID: 4039
		public IntPtr channelCount;

		// Token: 0x04000FC8 RID: 4040
		public uint incomingBandwidth;

		// Token: 0x04000FC9 RID: 4041
		public uint outgoingBandwidth;

		// Token: 0x04000FCA RID: 4042
		public uint incomingBandwidthThrottleEpoch;

		// Token: 0x04000FCB RID: 4043
		public uint outgoingBandwidthThrottleEpoch;

		// Token: 0x04000FCC RID: 4044
		public uint incomingDataTotal;

		// Token: 0x04000FCD RID: 4045
		public uint outgoingDataTotal;

		// Token: 0x04000FCE RID: 4046
		public uint lastSendTime;

		// Token: 0x04000FCF RID: 4047
		public uint lastReceiveTime;

		// Token: 0x04000FD0 RID: 4048
		public uint nextTimeout;

		// Token: 0x04000FD1 RID: 4049
		public uint earliestTimeout;

		// Token: 0x04000FD2 RID: 4050
		public uint packetLossEpoch;

		// Token: 0x04000FD3 RID: 4051
		public uint packetsSent;

		// Token: 0x04000FD4 RID: 4052
		public uint packetsLost;

		// Token: 0x04000FD5 RID: 4053
		public uint packetLoss;

		// Token: 0x04000FD6 RID: 4054
		public uint packetLossVariance;

		// Token: 0x04000FD7 RID: 4055
		public uint packetThrottle;

		// Token: 0x04000FD8 RID: 4056
		public uint packetThrottleLimit;

		// Token: 0x04000FD9 RID: 4057
		public uint packetThrottleCounter;

		// Token: 0x04000FDA RID: 4058
		public uint packetThrottleEpoch;

		// Token: 0x04000FDB RID: 4059
		public uint packetThrottleAcceleration;

		// Token: 0x04000FDC RID: 4060
		public uint packetThrottleDeceleration;

		// Token: 0x04000FDD RID: 4061
		public uint packetThrottleInterval;

		// Token: 0x04000FDE RID: 4062
		public uint pingInterval;

		// Token: 0x04000FDF RID: 4063
		public uint timeoutLimit;

		// Token: 0x04000FE0 RID: 4064
		public uint timeoutMinimum;

		// Token: 0x04000FE1 RID: 4065
		public uint timeoutMaximum;

		// Token: 0x04000FE2 RID: 4066
		public uint lastRoundTripTime;

		// Token: 0x04000FE3 RID: 4067
		public uint lowestRoundTripTime;

		// Token: 0x04000FE4 RID: 4068
		public uint lastRoundTripTimeVariance;

		// Token: 0x04000FE5 RID: 4069
		public uint highestRoundTripTimeVariance;

		// Token: 0x04000FE6 RID: 4070
		public uint roundTripTime;

		// Token: 0x04000FE7 RID: 4071
		public uint roundTripTimeVariance;
	}
}

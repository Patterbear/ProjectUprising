using System;

namespace EB.ENet
{
	// Token: 0x020003D7 RID: 983
	public enum PacketFlag
	{
		// Token: 0x04000FA4 RID: 4004
		PACKET_FLAG_NONE,
		// Token: 0x04000FA5 RID: 4005
		PACKET_FLAG_RELIABLE,
		// Token: 0x04000FA6 RID: 4006
		PACKET_FLAG_UNSEQUENCED,
		// Token: 0x04000FA7 RID: 4007
		PACKET_FLAG_NO_ALLOCATE = 4,
		// Token: 0x04000FA8 RID: 4008
		PACKET_FLAG_UNRELIABLE_FRAGMENT = 8
	}
}

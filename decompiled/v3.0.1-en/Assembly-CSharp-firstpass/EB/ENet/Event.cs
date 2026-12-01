using System;

namespace EB.ENet
{
	// Token: 0x020003E1 RID: 993
	public struct Event
	{
		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06001809 RID: 6153 RVA: 0x00066194 File Offset: 0x00064394
		public Packet Packet
		{
			get
			{
				if (this.packet != IntPtr.Zero)
				{
					return new Packet(this.packet);
				}
				return null;
			}
		}

		// Token: 0x04000FF1 RID: 4081
		public EventType type;

		// Token: 0x04000FF2 RID: 4082
		public IntPtr peer;

		// Token: 0x04000FF3 RID: 4083
		public byte channelID;

		// Token: 0x04000FF4 RID: 4084
		public uint data;

		// Token: 0x04000FF5 RID: 4085
		public IntPtr packet;
	}
}

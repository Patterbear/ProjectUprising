using System;

namespace EB.Sparx
{
	// Token: 0x020005E0 RID: 1504
	public class Packet
	{
		// Token: 0x060029B5 RID: 10677 RVA: 0x000A9F48 File Offset: 0x000A8148
		public Packet(Channel channel, Buffer buffer)
		{
			this.Channel = channel;
			this.Data = buffer;
		}

		// Token: 0x060029B6 RID: 10678 RVA: 0x000A9F60 File Offset: 0x000A8160
		public Packet(Channel channel, byte[] data) : this(channel, new Buffer(data, true))
		{
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x000A9F70 File Offset: 0x000A8170
		public Packet(Channel channel, string message) : this(channel, Encoding.GetBytes(message))
		{
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x060029B8 RID: 10680 RVA: 0x000A9F80 File Offset: 0x000A8180
		// (set) Token: 0x060029B9 RID: 10681 RVA: 0x000A9F88 File Offset: 0x000A8188
		public Channel Channel { get; set; }

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x060029BA RID: 10682 RVA: 0x000A9F94 File Offset: 0x000A8194
		// (set) Token: 0x060029BB RID: 10683 RVA: 0x000A9F9C File Offset: 0x000A819C
		public Buffer Data { get; set; }

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x060029BC RID: 10684 RVA: 0x000A9FA8 File Offset: 0x000A81A8
		public string Utf8Data
		{
			get
			{
				return Encoding.GetString(this.Data);
			}
		}
	}
}

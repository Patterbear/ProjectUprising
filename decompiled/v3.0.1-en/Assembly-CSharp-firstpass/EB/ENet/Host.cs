using System;
using System.Runtime.InteropServices;

namespace EB.ENet
{
	// Token: 0x020003E2 RID: 994
	public class Host : IDisposable
	{
		// Token: 0x0600180A RID: 6154 RVA: 0x000661C4 File Offset: 0x000643C4
		public Host(IntPtr handle)
		{
			this.Handle = handle;
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600180B RID: 6155 RVA: 0x000661D4 File Offset: 0x000643D4
		// (set) Token: 0x0600180C RID: 6156 RVA: 0x000661DC File Offset: 0x000643DC
		public IntPtr Handle { get; private set; }

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600180D RID: 6157 RVA: 0x000661E8 File Offset: 0x000643E8
		public int Socket
		{
			get
			{
				return ((ENetHost)Marshal.PtrToStructure(this.Handle, typeof(ENetHost))).socket;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x0600180E RID: 6158 RVA: 0x00066218 File Offset: 0x00064418
		public uint BindIp
		{
			get
			{
				return ((ENetHost)Marshal.PtrToStructure(this.Handle, typeof(ENetHost))).address.host;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x0600180F RID: 6159 RVA: 0x0006624C File Offset: 0x0006444C
		public ushort BindPort
		{
			get
			{
				return ((ENetHost)Marshal.PtrToStructure(this.Handle, typeof(ENetHost))).address.port;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06001810 RID: 6160 RVA: 0x00066280 File Offset: 0x00064480
		public uint IncomingBandwidth
		{
			get
			{
				return ((ENetHost)Marshal.PtrToStructure(this.Handle, typeof(ENetHost))).incomingBandwidth;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06001811 RID: 6161 RVA: 0x000662B0 File Offset: 0x000644B0
		public uint OutgoingBandwidth
		{
			get
			{
				return ((ENetHost)Marshal.PtrToStructure(this.Handle, typeof(ENetHost))).outgoingBandwidth;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06001812 RID: 6162 RVA: 0x000662E0 File Offset: 0x000644E0
		public uint BandwidthThrottleEpoch
		{
			get
			{
				return ((ENetHost)Marshal.PtrToStructure(this.Handle, typeof(ENetHost))).bandwidthThrottleEpoch;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06001813 RID: 6163 RVA: 0x00066310 File Offset: 0x00064510
		public uint Mtu
		{
			get
			{
				return ((ENetHost)Marshal.PtrToStructure(this.Handle, typeof(ENetHost))).mtu;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06001814 RID: 6164 RVA: 0x00066340 File Offset: 0x00064540
		public uint RandomSeed
		{
			get
			{
				return ((ENetHost)Marshal.PtrToStructure(this.Handle, typeof(ENetHost))).randomSeed;
			}
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x00066370 File Offset: 0x00064570
		public void Clear()
		{
			this.Handle = IntPtr.Zero;
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x00066380 File Offset: 0x00064580
		public void Dispose()
		{
			if (this.Handle != IntPtr.Zero)
			{
				Plugin.HostDestroy(this);
				this.Handle = IntPtr.Zero;
			}
		}
	}
}

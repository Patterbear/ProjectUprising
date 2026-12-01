using System;
using System.Net;
using System.Runtime.InteropServices;

namespace EB.ENet
{
	// Token: 0x020003E3 RID: 995
	public class Peer : IDisposable
	{
		// Token: 0x06001817 RID: 6167 RVA: 0x000663B4 File Offset: 0x000645B4
		public Peer(IntPtr handle)
		{
			this.Handle = handle;
			Debug.Log("New Peer: " + handle.ToInt32(), new object[0]);
			Debug.Log("PeerIp: " + new IPAddress((long)((ulong)this.PeerIp)), new object[0]);
			Debug.Log("PeerPort: " + this.PeerPort, new object[0]);
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06001818 RID: 6168 RVA: 0x00066430 File Offset: 0x00064630
		// (set) Token: 0x06001819 RID: 6169 RVA: 0x00066438 File Offset: 0x00064638
		public IntPtr Handle { get; private set; }

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x0600181A RID: 6170 RVA: 0x00066444 File Offset: 0x00064644
		public uint PeerIp
		{
			get
			{
				if (this.Handle == IntPtr.Zero)
				{
					return 0U;
				}
				return ((ENetPeer)Marshal.PtrToStructure(this.Handle, typeof(ENetPeer))).address.host;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x0600181B RID: 6171 RVA: 0x00066490 File Offset: 0x00064690
		public ushort PeerPort
		{
			get
			{
				if (this.Handle == IntPtr.Zero)
				{
					return 0;
				}
				return ((ENetPeer)Marshal.PtrToStructure(this.Handle, typeof(ENetPeer))).address.port;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x0600181C RID: 6172 RVA: 0x000664DC File Offset: 0x000646DC
		public uint PeerPacketLoss
		{
			get
			{
				if (this.Handle == IntPtr.Zero)
				{
					return 0U;
				}
				return ((ENetPeer)Marshal.PtrToStructure(this.Handle, typeof(ENetPeer))).packetLoss;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x0600181D RID: 6173 RVA: 0x00066524 File Offset: 0x00064724
		public uint PeerRoundTripTimeVariance
		{
			get
			{
				if (this.Handle == IntPtr.Zero)
				{
					return 0U;
				}
				return ((ENetPeer)Marshal.PtrToStructure(this.Handle, typeof(ENetPeer))).roundTripTimeVariance;
			}
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x0006656C File Offset: 0x0006476C
		public void Clear()
		{
			this.Handle = IntPtr.Zero;
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x0006657C File Offset: 0x0006477C
		public void Dispose()
		{
			if (this.Handle != IntPtr.Zero)
			{
				Plugin.PeerDisconnectNow(this, 0U);
				this.Handle = IntPtr.Zero;
			}
		}
	}
}

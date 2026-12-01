using System;
using System.Net;
using System.Runtime.InteropServices;

namespace EB.ENet
{
	// Token: 0x020003E5 RID: 997
	public static class Plugin
	{
		// Token: 0x06001829 RID: 6185
		[DllImport("enetlib")]
		private static extern int enet_initialize();

		// Token: 0x0600182A RID: 6186
		[DllImport("enetlib")]
		private static extern void enet_deinitialize();

		// Token: 0x0600182B RID: 6187
		[DllImport("enetlib")]
		private static extern uint enet_time_get();

		// Token: 0x0600182C RID: 6188
		[DllImport("enetlib")]
		private static extern IntPtr enet_host_create(ref Address address, uint peerCount, uint channelLimit, uint incomingBandwidth, uint outgoingBandwidth);

		// Token: 0x0600182D RID: 6189
		[DllImport("enetlib")]
		private static extern int enet_host_service(IntPtr host, IntPtr netevent, uint timeout);

		// Token: 0x0600182E RID: 6190
		[DllImport("enetlib")]
		private static extern int enet_address_set_host(IntPtr address, [MarshalAs(UnmanagedType.LPStr)] string hostname);

		// Token: 0x0600182F RID: 6191
		[DllImport("enetlib")]
		private static extern IntPtr enet_host_connect(IntPtr host, ref Address address, uint channelCount, uint data);

		// Token: 0x06001830 RID: 6192
		[DllImport("enetlib")]
		private static extern int enet_host_compress_with_range_coder(IntPtr host);

		// Token: 0x06001831 RID: 6193
		[DllImport("enetlib")]
		private static extern IntPtr enet_packet_create(byte[] data, int dataLength, uint flags);

		// Token: 0x06001832 RID: 6194
		[DllImport("enetlib")]
		private static extern void enet_packet_destroy(IntPtr packet);

		// Token: 0x06001833 RID: 6195
		[DllImport("enetlib")]
		private static extern void enet_peer_disconnect_now(IntPtr peer, uint data);

		// Token: 0x06001834 RID: 6196
		[DllImport("enetlib")]
		private static extern void enet_peer_disconnect(IntPtr peer, uint data);

		// Token: 0x06001835 RID: 6197
		[DllImport("enetlib")]
		private static extern int enet_peer_send(IntPtr peer, byte channel, IntPtr packet);

		// Token: 0x06001836 RID: 6198
		[DllImport("enetlib")]
		private static extern void enet_host_destroy(IntPtr host);

		// Token: 0x06001837 RID: 6199 RVA: 0x000666D4 File Offset: 0x000648D4
		public static int Initialize()
		{
			return Plugin.enet_initialize();
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x000666DC File Offset: 0x000648DC
		public static void Shutdown()
		{
			Plugin.enet_deinitialize();
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x000666E4 File Offset: 0x000648E4
		public static uint GetTime()
		{
			return Plugin.enet_time_get();
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x000666EC File Offset: 0x000648EC
		private static IntPtr ToPtr<T>(T obj)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(T)));
			Marshal.StructureToPtr(obj, intPtr, false);
			return intPtr;
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x0006671C File Offset: 0x0006491C
		private static void Free(IntPtr ptr)
		{
			if (ptr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(ptr);
			}
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x00066734 File Offset: 0x00064934
		public static int Lookup(string hostname, out Address addr)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(Address)));
			int result = Plugin.enet_address_set_host(intPtr, hostname);
			addr = (Address)Marshal.PtrToStructure(intPtr, typeof(Address));
			Marshal.FreeHGlobal(intPtr);
			Debug.Log("Lookup: " + hostname + " = " + new IPAddress((long)((ulong)addr.host)).ToString(), new object[0]);
			return result;
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x000667AC File Offset: 0x000649AC
		public static Host CreateHost(Address addr, uint peerCount, uint channelLimit, uint incomingBandwidth, uint outgoingBandwidth)
		{
			IntPtr intPtr = Plugin.enet_host_create(ref addr, peerCount, channelLimit, incomingBandwidth, outgoingBandwidth);
			if (intPtr != IntPtr.Zero)
			{
				return new Host(intPtr);
			}
			return null;
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x000667E0 File Offset: 0x000649E0
		public static int Compress(Host host)
		{
			return Plugin.enet_host_compress_with_range_coder(host.Handle);
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x000667F0 File Offset: 0x000649F0
		public static Peer Connect(Host host, Address addr, uint channelCount, uint data)
		{
			IntPtr intPtr = Plugin.enet_host_connect(host.Handle, ref addr, channelCount, data);
			if (intPtr != IntPtr.Zero)
			{
				return new Peer(intPtr);
			}
			return null;
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x00066828 File Offset: 0x00064A28
		public static int SerivceHost(Host host, out Event netEvent, uint timeout)
		{
			netEvent = default(Event);
			if (host.Handle == IntPtr.Zero)
			{
				return 0;
			}
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(Event)));
			int result = Plugin.enet_host_service(host.Handle, intPtr, timeout);
			Event @event = (Event)Marshal.PtrToStructure(intPtr, typeof(Event));
			Marshal.FreeHGlobal(intPtr);
			netEvent = @event;
			return result;
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x000668A4 File Offset: 0x00064AA4
		public static Packet CreatePacket(byte[] data, int length, PacketFlag flags)
		{
			IntPtr intPtr = Plugin.enet_packet_create(data, length, (uint)flags);
			if (intPtr != IntPtr.Zero)
			{
				return new Packet(intPtr);
			}
			return null;
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x000668D4 File Offset: 0x00064AD4
		public static void DestroyPacket(Packet packet)
		{
			if (packet != null)
			{
				IntPtr handle = packet.Handle;
				packet.Reset();
				if (handle != IntPtr.Zero)
				{
					Plugin.enet_packet_destroy(handle);
				}
			}
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x0006690C File Offset: 0x00064B0C
		public static int Send(Peer peer, int channel, Packet packet)
		{
			if (peer == null || peer.Handle == IntPtr.Zero)
			{
				return -1;
			}
			packet.MarkSent();
			return Plugin.enet_peer_send(peer.Handle, (byte)channel, packet.Handle);
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x00066950 File Offset: 0x00064B50
		public static void PeerDisconnectNow(Peer peer, uint data)
		{
			if (peer == null || peer.Handle == IntPtr.Zero)
			{
				return;
			}
			Plugin.enet_peer_disconnect_now(peer.Handle, data);
			peer.Clear();
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x0006698C File Offset: 0x00064B8C
		public static void PeerDisconnect(Peer peer, uint data)
		{
			if (peer == null || peer.Handle == IntPtr.Zero)
			{
				return;
			}
			Plugin.enet_peer_disconnect(peer.Handle, data);
			peer.Clear();
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x000669C8 File Offset: 0x00064BC8
		public static void HostDestroy(Host host)
		{
			if (host == null || host.Handle == IntPtr.Zero)
			{
				return;
			}
			Plugin.enet_host_destroy(host.Handle);
			host.Clear();
		}

		// Token: 0x04000FFA RID: 4090
		private const string DLL_NAME = "enetlib";
	}
}

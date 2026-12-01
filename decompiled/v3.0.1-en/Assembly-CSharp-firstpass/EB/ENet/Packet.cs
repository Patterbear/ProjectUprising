using System;
using System.Runtime.InteropServices;

namespace EB.ENet
{
	// Token: 0x020003E4 RID: 996
	public class Packet : IDisposable
	{
		// Token: 0x06001820 RID: 6176 RVA: 0x000665A8 File Offset: 0x000647A8
		public Packet(IntPtr handle)
		{
			this.Handle = handle;
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06001821 RID: 6177 RVA: 0x000665B8 File Offset: 0x000647B8
		// (set) Token: 0x06001822 RID: 6178 RVA: 0x000665C0 File Offset: 0x000647C0
		public IntPtr Handle { get; private set; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06001823 RID: 6179 RVA: 0x000665CC File Offset: 0x000647CC
		public int RefCount
		{
			get
			{
				return (int)((ENetPacket)Marshal.PtrToStructure(this.Handle, typeof(ENetPacket))).referenceCount;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06001824 RID: 6180 RVA: 0x00066600 File Offset: 0x00064800
		public uint Flags
		{
			get
			{
				return ((ENetPacket)Marshal.PtrToStructure(this.Handle, typeof(ENetPacket))).flags;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06001825 RID: 6181 RVA: 0x00066630 File Offset: 0x00064830
		public byte[] Data
		{
			get
			{
				ENetPacket enetPacket = (ENetPacket)Marshal.PtrToStructure(this.Handle, typeof(ENetPacket));
				IntPtr data = enetPacket.data;
				int num = (int)enetPacket.dataLength;
				byte[] array = new byte[num];
				Marshal.Copy(data, array, 0, num);
				return array;
			}
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x00066680 File Offset: 0x00064880
		public void Dispose()
		{
			if (!this.isSent && this.Handle != IntPtr.Zero)
			{
				Plugin.DestroyPacket(this);
			}
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x000666B4 File Offset: 0x000648B4
		public void Reset()
		{
			this.Handle = IntPtr.Zero;
			this.isSent = false;
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x000666C8 File Offset: 0x000648C8
		public void MarkSent()
		{
			this.isSent = true;
		}

		// Token: 0x04000FF8 RID: 4088
		private bool isSent;
	}
}

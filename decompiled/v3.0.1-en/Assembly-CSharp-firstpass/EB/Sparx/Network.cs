using System;

namespace EB.Sparx
{
	// Token: 0x020005E1 RID: 1505
	public abstract class Network : IDisposable
	{
		// Token: 0x1400003D RID: 61
		// (add) Token: 0x060029BE RID: 10686 RVA: 0x000A9FC0 File Offset: 0x000A81C0
		// (remove) Token: 0x060029BF RID: 10687 RVA: 0x000A9FDC File Offset: 0x000A81DC
		public event Action OnConnect;

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x060029C0 RID: 10688 RVA: 0x000A9FF8 File Offset: 0x000A81F8
		// (remove) Token: 0x060029C1 RID: 10689 RVA: 0x000AA014 File Offset: 0x000A8214
		public event Action<string> OnDisconnect;

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x060029C2 RID: 10690 RVA: 0x000AA030 File Offset: 0x000A8230
		// (remove) Token: 0x060029C3 RID: 10691 RVA: 0x000AA04C File Offset: 0x000A824C
		public event Action<string> OnError;

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x060029C4 RID: 10692 RVA: 0x000AA068 File Offset: 0x000A8268
		// (remove) Token: 0x060029C5 RID: 10693 RVA: 0x000AA084 File Offset: 0x000A8284
		public event Action<uint, Packet> OnReceive;

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x060029C6 RID: 10694
		public abstract NetworkStats Stats { get; }

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x060029C7 RID: 10695
		public abstract bool IsLocal { get; }

		// Token: 0x060029C8 RID: 10696
		public abstract void Connect(string url, uint connId);

		// Token: 0x060029C9 RID: 10697
		public abstract void Disconnect(bool now);

		// Token: 0x060029CA RID: 10698
		public abstract void SendTo(uint playerId, Packet packet);

		// Token: 0x060029CB RID: 10699
		public abstract void Broadcast(Packet packet);

		// Token: 0x060029CC RID: 10700
		public abstract void Update();

		// Token: 0x060029CD RID: 10701 RVA: 0x000AA0A0 File Offset: 0x000A82A0
		public virtual void Dispose()
		{
			this.OnConnect = null;
			this.OnDisconnect = null;
			this.OnError = null;
			this.OnReceive = null;
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x000AA0C0 File Offset: 0x000A82C0
		protected void DispatchConnect()
		{
			if (this.OnConnect != null)
			{
				this.OnConnect();
			}
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x000AA0D8 File Offset: 0x000A82D8
		protected void DispatchDisconnect(string reason)
		{
			if (this.OnDisconnect != null)
			{
				this.OnDisconnect(reason);
			}
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x000AA0F4 File Offset: 0x000A82F4
		protected void DispatchError(string error)
		{
			if (this.OnError != null)
			{
				this.OnError(error);
			}
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x000AA110 File Offset: 0x000A8310
		protected void DispatchReceive(uint playerId, Packet packet)
		{
			if (this.OnReceive != null)
			{
				this.OnReceive(playerId, packet);
			}
		}

		// Token: 0x04001980 RID: 6528
		public const uint HostId = 0U;

		// Token: 0x04001981 RID: 6529
		public const uint BroadcastId = 4294967295U;

		// Token: 0x04001982 RID: 6530
		public const uint NpcId = 10U;

		// Token: 0x04001983 RID: 6531
		public const uint NpcIdLast = 20U;
	}
}

using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005E3 RID: 1507
	public class NetworkNull : Network
	{
		// Token: 0x060029D7 RID: 10711 RVA: 0x000AA1B0 File Offset: 0x000A83B0
		public override void Connect(string url, uint connId)
		{
			this._connId = connId;
			base.DispatchConnect();
		}

		// Token: 0x060029D8 RID: 10712 RVA: 0x000AA1C0 File Offset: 0x000A83C0
		public override void Disconnect(bool now)
		{
			base.DispatchDisconnect(string.Empty);
		}

		// Token: 0x060029D9 RID: 10713 RVA: 0x000AA1D0 File Offset: 0x000A83D0
		public override void SendTo(uint playerId, Packet packet)
		{
			if (playerId == 0U)
			{
				if (packet.Channel == Channel.Manager_Reliable)
				{
					string utf8Data = packet.Utf8Data;
					string message = utf8Data;
					int num = utf8Data.IndexOf(':');
					object payload = null;
					if (num >= 0)
					{
						message = utf8Data.Substring(0, num);
						try
						{
							payload = JSON.Parse(utf8Data.Substring(num + 1));
						}
						catch
						{
						}
					}
					this.HandleGameCommand(message, payload);
				}
			}
			else if (playerId == this._connId)
			{
				base.DispatchReceive(playerId, packet);
			}
		}

		// Token: 0x060029DA RID: 10714 RVA: 0x000AA26C File Offset: 0x000A846C
		public override void Broadcast(Packet packet)
		{
		}

		// Token: 0x060029DB RID: 10715 RVA: 0x000AA270 File Offset: 0x000A8470
		public override void Update()
		{
		}

		// Token: 0x060029DC RID: 10716 RVA: 0x000AA274 File Offset: 0x000A8474
		private Hashtable CreateLocalPlayer()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["uid"] = Hub.Instance.LoginManager.LocalUserId.ToString();
			hashtable["id"] = this._connId;
			return hashtable;
		}

		// Token: 0x060029DD RID: 10717 RVA: 0x000AA2C0 File Offset: 0x000A84C0
		private void HandleGameCommand(string message, object payload)
		{
			switch (message)
			{
			case "hello":
				this.ReturnGameCommand("roster", new ArrayList
				{
					this.CreateLocalPlayer()
				});
				break;
			case "start":
				this.ReturnGameCommand(message, payload);
				break;
			case "ai":
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(this.CreateLocalPlayer());
				IEnumerator enumerator = AOT.GetEnumerator(payload);
				while (enumerator.MoveNext())
				{
					object value = enumerator.Current;
					arrayList.Add(value);
				}
				this.ReturnGameCommand("roster", arrayList);
				break;
			}
			}
		}

		// Token: 0x060029DE RID: 10718 RVA: 0x000AA3C0 File Offset: 0x000A85C0
		private void ReturnGameCommand(string message, object payload)
		{
			string text = message;
			if (payload != null)
			{
				text = text + ":" + JSON.Stringify(payload);
			}
			base.DispatchReceive(0U, new Packet(Channel.Manager_Reliable, text));
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x060029DF RID: 10719 RVA: 0x000AA3F8 File Offset: 0x000A85F8
		public override NetworkStats Stats
		{
			get
			{
				return default(NetworkStats);
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x060029E0 RID: 10720 RVA: 0x000AA410 File Offset: 0x000A8610
		public override bool IsLocal
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04001989 RID: 6537
		private uint _connId;
	}
}

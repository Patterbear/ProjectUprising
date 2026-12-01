using System;

namespace EB.Sparx
{
	// Token: 0x020008BE RID: 2238
	public class PlayerStatusManager : Manager, Updatable
	{
		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x060042E1 RID: 17121 RVA: 0x0015F154 File Offset: 0x0015D354
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060042E2 RID: 17122 RVA: 0x0015F158 File Offset: 0x0015D358
		public override void Initialize(Config config)
		{
		}

		// Token: 0x060042E3 RID: 17123 RVA: 0x0015F15C File Offset: 0x0015D35C
		public override void Async(string message, object payload)
		{
			switch (message)
			{
			case "1":
				this.OnReceiveMessageHello(payload);
				break;
			case "2":
				this.OnReceiveMessageOnlineStatus(payload);
				break;
			case "3":
				this.OnReceiveMessagePortraitChange(payload);
				break;
			}
		}

		// Token: 0x060042E4 RID: 17124 RVA: 0x0015F1FC File Offset: 0x0015D3FC
		private void OnReceiveMessageHello(object payload)
		{
			if (this.OnHello != null)
			{
				this.OnHello();
			}
		}

		// Token: 0x060042E5 RID: 17125 RVA: 0x0015F214 File Offset: 0x0015D414
		private void OnReceiveMessageOnlineStatus(object payload)
		{
			if (this.OnPlayerOnlineStatusUpdate != null)
			{
				Id obj = new Id(Dot.Find("uid", payload));
				this.OnPlayerOnlineStatusUpdate(obj);
			}
		}

		// Token: 0x060042E6 RID: 17126 RVA: 0x0015F24C File Offset: 0x0015D44C
		private void OnReceiveMessagePortraitChange(object payload)
		{
			long uid = Dot.Long("u", payload, -1L);
			string portraitId = Dot.String("p", payload, null);
			Hub.Instance.GetManager<SocialManager>().SetPortrait(uid, portraitId, SocialManager.PortraitPriority.High);
		}

		// Token: 0x060042E7 RID: 17127 RVA: 0x0015F288 File Offset: 0x0015D488
		public void Update()
		{
			if (!GameStateManager.Instance.State.IsConsideredOnline() || DateTime.Now < this._nextHeartbeat)
			{
				return;
			}
			Hub.Instance.PushManager.SimpleRPC("updateOnlineStatus", null);
			this._nextHeartbeat = this._nextHeartbeat.AddSeconds(5.0);
		}

		// Token: 0x04004954 RID: 18772
		public const double kHeartbeatCooldown = 5.0;

		// Token: 0x04004955 RID: 18773
		protected const string kNotificationMessageHello = "1";

		// Token: 0x04004956 RID: 18774
		protected const string kNotificationMessageOnlineStatus = "2";

		// Token: 0x04004957 RID: 18775
		protected const string kNotificationMessagePortraitChange = "3";

		// Token: 0x04004958 RID: 18776
		public Action OnHello;

		// Token: 0x04004959 RID: 18777
		public Action<Id> OnPlayerOnlineStatusUpdate;

		// Token: 0x0400495A RID: 18778
		private DateTime _nextHeartbeat = DateTime.Now;
	}
}

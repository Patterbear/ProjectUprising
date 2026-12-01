using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004FD RID: 1277
	public class AnnouncementManager : AutoRefreshingManager
	{
		// Token: 0x06002132 RID: 8498 RVA: 0x000870C4 File Offset: 0x000852C4
		public AnnouncementManager() : base("announcement", 1)
		{
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06002133 RID: 8499 RVA: 0x000870E0 File Offset: 0x000852E0
		public override bool Optional
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06002134 RID: 8500 RVA: 0x000870E4 File Offset: 0x000852E4
		public List<AnnouncementManager.AnnouncementMsg> Messages
		{
			get
			{
				return this._messages;
			}
		}

		// Token: 0x06002135 RID: 8501 RVA: 0x000870EC File Offset: 0x000852EC
		public override void Initialize(Config config)
		{
			base.Initialize(config);
		}

		// Token: 0x06002136 RID: 8502 RVA: 0x000870F8 File Offset: 0x000852F8
		public override void OnData(Hashtable data, Action<bool> cb)
		{
			List<AnnouncementManager.AnnouncementMsg> messages = new List<AnnouncementManager.AnnouncementMsg>();
			Serialization.Deserialize<List<AnnouncementManager.AnnouncementMsg>>(Dot.Find("msgs", data), ref messages);
			this._messages = messages;
			cb(true);
		}

		// Token: 0x0400151E RID: 5406
		private const int APIVersion = 1;

		// Token: 0x0400151F RID: 5407
		private List<AnnouncementManager.AnnouncementMsg> _messages = new List<AnnouncementManager.AnnouncementMsg>();

		// Token: 0x020004FE RID: 1278
		[Serializable]
		public class AnnouncementMsg
		{
			// Token: 0x06002138 RID: 8504 RVA: 0x00087184 File Offset: 0x00085384
			public override string ToString()
			{
				return string.Format("Annoucement Msg: {0}, {1}, {2}, {3}, {4}, {5}", new object[]
				{
					this.id,
					this.name,
					this.msg,
					this.desc,
					this.url,
					this.header
				});
			}

			// Token: 0x04001520 RID: 5408
			[Serializable(Tag = "_id")]
			public string id = string.Empty;

			// Token: 0x04001521 RID: 5409
			[Serializable(Tag = "u")]
			public string url = string.Empty;

			// Token: 0x04001522 RID: 5410
			[Serializable(Tag = "n")]
			public string name = string.Empty;

			// Token: 0x04001523 RID: 5411
			[Serializable(Tag = "m")]
			public string msg = string.Empty;

			// Token: 0x04001524 RID: 5412
			[Serializable(Tag = "d")]
			public string desc = string.Empty;

			// Token: 0x04001525 RID: 5413
			[Serializable(Tag = "h")]
			public string header = string.Empty;

			// Token: 0x04001526 RID: 5414
			[Serializable(Tag = "t")]
			public int time;
		}
	}
}

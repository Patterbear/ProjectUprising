using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020005D2 RID: 1490
	public class UserTitleManager : SubSystem
	{
		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06002938 RID: 10552 RVA: 0x000A7B7C File Offset: 0x000A5D7C
		// (set) Token: 0x06002939 RID: 10553 RVA: 0x000A7B84 File Offset: 0x000A5D84
		public static UserTitleManager Instance { get; private set; }

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x0600293A RID: 10554 RVA: 0x000A7B8C File Offset: 0x000A5D8C
		// (set) Token: 0x0600293B RID: 10555 RVA: 0x000A7B94 File Offset: 0x000A5D94
		public List<UserTitle> Titles { get; private set; }

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x0600293C RID: 10556 RVA: 0x000A7BA0 File Offset: 0x000A5DA0
		// (set) Token: 0x0600293D RID: 10557 RVA: 0x000A7BA8 File Offset: 0x000A5DA8
		public UserTitle LocalTitle { get; private set; }

		// Token: 0x0600293E RID: 10558 RVA: 0x000A7BB4 File Offset: 0x000A5DB4
		public UserTitle GetTitle(string id)
		{
			for (int i = 0; i < this.Titles.Count; i++)
			{
				if (this.Titles[i].id == id)
				{
					return this.Titles[i];
				}
			}
			return null;
		}

		// Token: 0x0600293F RID: 10559 RVA: 0x000A7C08 File Offset: 0x000A5E08
		public string GetLocalizedTitle(string id)
		{
			for (int i = 0; i < this.Titles.Count; i++)
			{
				if (this.Titles[i].id == id)
				{
					return this.Titles[i].localized;
				}
			}
			return string.Empty;
		}

		// Token: 0x06002940 RID: 10560 RVA: 0x000A7C64 File Offset: 0x000A5E64
		public void SetLocalTitle(string id, Action<string, UserTitle> cb)
		{
			this._api.SetLocalTitle(id, delegate(string err, Hashtable data)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, null);
				}
				else
				{
					this.SetLocalTitle(id);
					cb(null, this.LocalTitle);
				}
			});
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x000A7CAC File Offset: 0x000A5EAC
		public override void Initialize(Config config)
		{
			UserTitleManager.Instance = this;
			this._api = new UserTitleAPI(base.Hub.ApiEndPoint);
			this.Titles = new List<UserTitle>();
		}

		// Token: 0x06002942 RID: 10562 RVA: 0x000A7CD8 File Offset: 0x000A5ED8
		public override void Connect()
		{
			if (this.Titles != null)
			{
				this.Titles.Clear();
			}
			this.LocalTitle = null;
			Hashtable hashtable = Dot.Object("usertitle", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				Hashtable hashtable2 = Dot.Object("titles", hashtable, new Hashtable());
				foreach (object obj in hashtable2)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					this.Titles.Add(new UserTitle(dictionaryEntry.Key.ToString(), dictionaryEntry.Value.ToString()));
				}
				string localTitle = Dot.String("localTitle", hashtable, string.Empty);
				this.SetLocalTitle(localTitle);
				UserTitle.inventoryPrefix = Dot.String("invPrefix", hashtable, string.Empty);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x000A7DEC File Offset: 0x000A5FEC
		private void SetLocalTitle(string id)
		{
			if (id != string.Empty)
			{
				this.LocalTitle = this.GetTitle(id);
				if (this.LocalTitle == null)
				{
					this.LocalTitle = new UserTitle(id, string.Empty);
				}
			}
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x000A7E34 File Offset: 0x000A6034
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x000A7E38 File Offset: 0x000A6038
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (UserTitleManager.<>f__switch$map2E == null)
				{
					UserTitleManager.<>f__switch$map2E = new Dictionary<string, int>(1)
					{
						{
							"sync",
							0
						}
					};
				}
				int num;
				if (UserTitleManager.<>f__switch$map2E.TryGetValue(text, out num))
				{
					if (num != 0)
					{
					}
				}
			}
		}

		// Token: 0x04001934 RID: 6452
		private UserTitleAPI _api;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200052A RID: 1322
	public class GameEntitlementsManager : SubSystem
	{
		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x060022E4 RID: 8932 RVA: 0x0008F10C File Offset: 0x0008D30C
		// (set) Token: 0x060022E5 RID: 8933 RVA: 0x0008F114 File Offset: 0x0008D314
		public Dictionary<string, bool> Entitlements { get; private set; }

		// Token: 0x060022E6 RID: 8934 RVA: 0x0008F120 File Offset: 0x0008D320
		public bool HasEntitlements(List<string> ents)
		{
			for (int i = 0; i < ents.Count; i++)
			{
				bool flag = false;
				this.Entitlements.TryGetValue(ents[i], out flag);
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060022E7 RID: 8935 RVA: 0x0008F164 File Offset: 0x0008D364
		private void OnUpdate(Hashtable data)
		{
			this.Entitlements.Clear();
			if (data != null)
			{
				foreach (object obj in data)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					this.Entitlements[dictionaryEntry.Key.ToString()] = (bool)dictionaryEntry.Value;
				}
			}
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x0008F1FC File Offset: 0x0008D3FC
		public void Refresh(Action<string> cb = null)
		{
			this._api.Refresh(delegate(string error, Hashtable ents)
			{
				if (ents != null)
				{
					this.OnUpdate(ents);
				}
				if (cb != null)
				{
					cb(error);
				}
			});
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x0008F234 File Offset: 0x0008D434
		public override void Initialize(Config config)
		{
			this._api = new GameEntitlementsAPI(Hub.Instance.ApiEndPoint);
			this.Entitlements = new Dictionary<string, bool>();
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x060022EA RID: 8938 RVA: 0x0008F264 File Offset: 0x0008D464
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060022EB RID: 8939 RVA: 0x0008F268 File Offset: 0x0008D468
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("ent", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnUpdate(hashtable);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x0008F2A8 File Offset: 0x0008D4A8
		public override void Disconnect(bool isLogout)
		{
			this.Entitlements.Clear();
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x0008F2B8 File Offset: 0x0008D4B8
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (GameEntitlementsManager.<>f__switch$map10 == null)
				{
					GameEntitlementsManager.<>f__switch$map10 = new Dictionary<string, int>(2)
					{
						{
							"update",
							0
						},
						{
							"sync",
							1
						}
					};
				}
				int num;
				if (GameEntitlementsManager.<>f__switch$map10.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							this.Refresh(null);
						}
					}
					else
					{
						Hashtable hashtable = payload as Hashtable;
						if (hashtable != null)
						{
							Hashtable data = Dot.Object("result", hashtable, null);
							this.OnUpdate(data);
						}
					}
				}
			}
		}

		// Token: 0x040015F0 RID: 5616
		private GameEntitlementsAPI _api;
	}
}

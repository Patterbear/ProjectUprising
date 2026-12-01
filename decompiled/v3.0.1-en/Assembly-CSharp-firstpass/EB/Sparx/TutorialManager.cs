using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005C9 RID: 1481
	public class TutorialManager : SubSystem
	{
		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x060028C4 RID: 10436 RVA: 0x000A6264 File Offset: 0x000A4464
		public TutorialUserDataDict UserData
		{
			get
			{
				return this._userData;
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060028C5 RID: 10437 RVA: 0x000A626C File Offset: 0x000A446C
		// (set) Token: 0x060028C6 RID: 10438 RVA: 0x000A6274 File Offset: 0x000A4474
		public static TutorialManager Instance { get; private set; }

		// Token: 0x060028C7 RID: 10439 RVA: 0x000A627C File Offset: 0x000A447C
		public override void Initialize(Config config)
		{
			TutorialManager.Instance = this;
			this._api = new TutorialAPI(Hub.Instance.ApiEndPoint);
			this._userData = new TutorialUserDataDict();
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x000A62B0 File Offset: 0x000A44B0
		public override void Connect()
		{
			this.ClearLocalData();
			Hashtable hashtable = Dot.Object("tut", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnTutorialData(hashtable, delegate(string err)
				{
					if (!string.IsNullOrEmpty(err))
					{
						base.FatalError(err);
					}
					base.State = SubSystemState.Connected;
					Debug.Log("TutorialManager.Connect: Data retrieved via login data", new object[0]);
				});
			}
			else
			{
				this.Fetch(delegate(bool updated)
				{
					base.State = SubSystemState.Connected;
					Debug.Log("TutorialManager.Fetch: We've fetched everything!...Success", new object[0]);
				});
			}
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x000A6310 File Offset: 0x000A4510
		public override void Disconnect(bool isLogout)
		{
			if (isLogout)
			{
				this.ClearLocalData();
			}
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x000A6320 File Offset: 0x000A4520
		public void Fetch(Action<bool> cb)
		{
			this._api.GetLoginData(delegate(string err1, Hashtable tutorialData)
			{
				if (!string.IsNullOrEmpty(err1))
				{
					Debug.LogWarning("TutorialManager.Fetch: Failed", new object[0]);
					this.FatalError(err1);
					cb(false);
					return;
				}
				this.OnTutorialData(tutorialData, delegate(string err2)
				{
					if (!string.IsNullOrEmpty(err2))
					{
						this.FatalError(err2);
					}
					cb(true);
				});
			});
		}

		// Token: 0x060028CB RID: 10443 RVA: 0x000A6358 File Offset: 0x000A4558
		private void OnTutorialData(Hashtable data, Action<string> cb)
		{
			foreach (object obj in data)
			{
				string text = ((DictionaryEntry)obj).Key.ToString();
				TutorialUserData tutorialUserData = new TutorialUserData(text, Dot.Object(text, data, null));
				this._userData[tutorialUserData.TutorialId] = tutorialUserData;
			}
			cb(string.Empty);
		}

		// Token: 0x060028CC RID: 10444 RVA: 0x000A63F8 File Offset: 0x000A45F8
		private void ClearLocalData()
		{
			this._userData.Clear();
		}

		// Token: 0x060028CD RID: 10445 RVA: 0x000A6408 File Offset: 0x000A4608
		public void StartTutorial(string tutorialId, Action<string, TutorialUserData> cb)
		{
			this._api.StartTutorial(tutorialId, delegate(string err, Hashtable result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, null);
					return;
				}
				this.UpdateTutorialData(result);
				cb(null, this._userData[tutorialId]);
			});
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x000A6450 File Offset: 0x000A4650
		public void EarlyStartBranch(string tutorialId, string branchId, Action<string, TutorialUserData> cb)
		{
			this._api.EarlyStartBranch(tutorialId, branchId, delegate(string err, Hashtable result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, null);
					return;
				}
				this.UpdateTutorialData(result);
				cb(null, this._userData[tutorialId]);
			});
		}

		// Token: 0x060028CF RID: 10447 RVA: 0x000A6498 File Offset: 0x000A4698
		public void StartBranch(string tutorialId, string branchId, Action<string, TutorialUserData> cb)
		{
			this._api.StartBranch(tutorialId, branchId, delegate(string err, Hashtable result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, null);
					return;
				}
				this.UpdateTutorialData(result);
				cb(null, this._userData[tutorialId]);
			});
		}

		// Token: 0x060028D0 RID: 10448 RVA: 0x000A64E0 File Offset: 0x000A46E0
		public void CompleteTutorial(string tutorialId, Action<string, TutorialUserData> cb)
		{
			this._api.CompleteTutorial(tutorialId, delegate(string err, Hashtable result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(err, null);
					return;
				}
				this.UpdateTutorialData(result);
				cb(null, this._userData[tutorialId]);
			});
		}

		// Token: 0x060028D1 RID: 10449 RVA: 0x000A6528 File Offset: 0x000A4728
		public void UpdateTutorialData(Hashtable data)
		{
			foreach (object obj in data)
			{
				string text = ((DictionaryEntry)obj).Key.ToString();
				TutorialUserData tutorialUserData = new TutorialUserData(text, Dot.Object(text, data, null));
				this._userData[tutorialUserData.TutorialId] = tutorialUserData;
			}
		}

		// Token: 0x04001902 RID: 6402
		private TutorialAPI _api;

		// Token: 0x04001903 RID: 6403
		private TutorialUserDataDict _userData;
	}
}

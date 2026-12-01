using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000557 RID: 1367
	public class LoginRewards2Manager : SubSystem, Updatable
	{
		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x0600247B RID: 9339 RVA: 0x00096804 File Offset: 0x00094A04
		// (set) Token: 0x0600247C RID: 9340 RVA: 0x0009683C File Offset: 0x00094A3C
		public int endOfDayTimestamp
		{
			get
			{
				if (this._endOfDayTimestamp < Time.Now)
				{
					this._endOfDayTimestamp += 86400;
				}
				return this._endOfDayTimestamp;
			}
			private set
			{
				this._endOfDayTimestamp = value;
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x0600247D RID: 9341 RVA: 0x00096848 File Offset: 0x00094A48
		// (set) Token: 0x0600247E RID: 9342 RVA: 0x00096850 File Offset: 0x00094A50
		public int currentMonth { get; private set; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x0600247F RID: 9343 RVA: 0x0009685C File Offset: 0x00094A5C
		public LoginRewards2BoardData WeeklyBoard
		{
			get
			{
				return this.GetBoard("consecutive") ?? this.GetBoard("newuserconsecutive");
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06002480 RID: 9344 RVA: 0x0009687C File Offset: 0x00094A7C
		public LoginRewards2BoardData MonthlyBoard
		{
			get
			{
				return this.GetBoard("stamp");
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06002481 RID: 9345 RVA: 0x0009688C File Offset: 0x00094A8C
		public bool IsNewUser
		{
			get
			{
				return this.GetBoard("newuserconsecutive") != null;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06002482 RID: 9346 RVA: 0x000968A0 File Offset: 0x00094AA0
		public List<LoginRewards2BoardData> Boards
		{
			get
			{
				return this._loginRewardBoards;
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06002483 RID: 9347 RVA: 0x000968A8 File Offset: 0x00094AA8
		// (set) Token: 0x06002484 RID: 9348 RVA: 0x000968B0 File Offset: 0x00094AB0
		public bool HasNewPrizes { get; private set; }

		// Token: 0x06002485 RID: 9349 RVA: 0x000968BC File Offset: 0x00094ABC
		private void fetchCallback(string error, Hashtable data)
		{
			if (error == null)
			{
				this.endOfDayTimestamp = Dot.Integer("endOfDayTimestamp", data, -1);
				this.currentMonth = Dot.Integer("currentMonth", data, -1);
				this._loginRewardBoards = this.GetLoginRewardBoards(data);
				if (base.State == SubSystemState.Connected && this.OnLoginRewardsUpdate != null)
				{
					this.OnLoginRewardsUpdate();
				}
			}
			else
			{
				Debug.LogError("Error Fetching Login Rewards: {0}", new object[]
				{
					error
				});
			}
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x0009693C File Offset: 0x00094B3C
		private List<LoginRewards2BoardData> GetLoginRewardBoards(Hashtable data = null)
		{
			List<LoginRewards2BoardData> list = new List<LoginRewards2BoardData>();
			if (data != null)
			{
				Hashtable obj = Dot.Object("loginRewardsUser", data, null);
				Hashtable hashtable = Dot.Object("sources", obj, null);
				Hashtable hashtable2 = Dot.Object("sources", data, null);
				Hashtable hashtable3 = Dot.Object("prizesAwarded", data, null);
				if (hashtable != null && hashtable2 != null)
				{
					foreach (object obj2 in hashtable)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
						if (hashtable2.ContainsKey(dictionaryEntry.Key))
						{
							Hashtable data2 = hashtable2[dictionaryEntry.Key] as Hashtable;
							List<RedeemerItem> list2 = new List<RedeemerItem>();
							if (hashtable3 != null && hashtable3.ContainsKey(dictionaryEntry.Key.ToString()))
							{
								foreach (object obj3 in Dot.Array(dictionaryEntry.Key.ToString(), hashtable3, new ArrayList()))
								{
									Hashtable source = (Hashtable)obj3;
									this.HasNewPrizes = true;
									list2.Add(new RedeemerItem(source));
								}
							}
							int progress = Dot.Integer("step", dictionaryEntry.Value, 0);
							LoginRewards2BoardData item = new LoginRewards2BoardData(progress, list2, data2);
							list.Add(item);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06002487 RID: 9351 RVA: 0x00096AF0 File Offset: 0x00094CF0
		public void UpdateBoardsProgress(Hashtable data)
		{
			ArrayList arrayList = Dot.Array("prizesAwarded", Dot.Object("result", data, null), null);
			List<RedeemerItem> list = new List<RedeemerItem>();
			foreach (object obj in arrayList)
			{
				Hashtable source = (Hashtable)obj;
				list.Add(new RedeemerItem(source));
			}
			Hashtable obj2 = Dot.Object("loginRewardsUser", Dot.Object("result", data, null), null);
			Hashtable obj3 = Dot.Object("sources", obj2, null);
			for (int i = 0; i < this._loginRewardBoards.Count; i++)
			{
				Hashtable hashtable = Dot.Object(this._loginRewardBoards[i].name, obj3, null);
				if (hashtable != null)
				{
					int num = Dot.Integer("step", hashtable, 0);
					if (num != this._loginRewardBoards[i].progress)
					{
						this._loginRewardBoards[i].progress = num;
						this._loginRewardBoards[i].prizesAwarded = list;
						if (list.Count > 0)
						{
							this._loginRewardBoards[i].HasPrizes = true;
							this.HasNewPrizes = true;
						}
					}
				}
			}
		}

		// Token: 0x06002488 RID: 9352 RVA: 0x00096C60 File Offset: 0x00094E60
		private LoginRewards2BoardData GetBoard(string type)
		{
			for (int i = 0; i < this.Boards.Count; i++)
			{
				if (this.Boards[i].type == type)
				{
					return this.Boards[i];
				}
			}
			return null;
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x00096CB4 File Offset: 0x00094EB4
		public override void Initialize(Config config)
		{
			this._api = new LoginRewards2API(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x0600248A RID: 9354 RVA: 0x00096CCC File Offset: 0x00094ECC
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600248B RID: 9355 RVA: 0x00096CD0 File Offset: 0x00094ED0
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("loginrewards2", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.fetchCallback(null, hashtable);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x00096D10 File Offset: 0x00094F10
		public void RequestLoginRewardsStatus()
		{
			this._api.FetchLoginRewardsStatuses(new Action<string, Hashtable>(this.fetchCallback));
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x00096D2C File Offset: 0x00094F2C
		public void Update()
		{
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x00096D30 File Offset: 0x00094F30
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x00096D34 File Offset: 0x00094F34
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (LoginRewards2Manager.<>f__switch$map17 == null)
				{
					LoginRewards2Manager.<>f__switch$map17 = new Dictionary<string, int>(1)
					{
						{
							"sync",
							0
						}
					};
				}
				int num;
				if (LoginRewards2Manager.<>f__switch$map17.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						this._api.FetchLoginRewardsStatuses(new Action<string, Hashtable>(this.fetchCallback));
					}
				}
			}
		}

		// Token: 0x040016D1 RID: 5841
		private const int kOneDayInSeconds = 86400;

		// Token: 0x040016D2 RID: 5842
		private LoginRewards2API _api;

		// Token: 0x040016D3 RID: 5843
		private List<LoginRewards2BoardData> _loginRewardBoards = new List<LoginRewards2BoardData>();

		// Token: 0x040016D4 RID: 5844
		private int _endOfDayTimestamp;

		// Token: 0x040016D5 RID: 5845
		public LoginRewards2Manager.LoginRewardsUpdate OnLoginRewardsUpdate;

		// Token: 0x0200092C RID: 2348
		// (Invoke) Token: 0x06003C81 RID: 15489
		public delegate void LoginRewardsUpdate();
	}
}

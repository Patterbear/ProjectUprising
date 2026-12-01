using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000819 RID: 2073
	public class SparxFusionLoginRewardsManager : SubSystem, Updatable
	{
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06003BF5 RID: 15349 RVA: 0x0014C5A8 File Offset: 0x0014A7A8
		// (set) Token: 0x06003BF6 RID: 15350 RVA: 0x0014C5E0 File Offset: 0x0014A7E0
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

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06003BF7 RID: 15351 RVA: 0x0014C5EC File Offset: 0x0014A7EC
		// (set) Token: 0x06003BF8 RID: 15352 RVA: 0x0014C5F4 File Offset: 0x0014A7F4
		public int currentMonth { get; private set; }

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06003BF9 RID: 15353 RVA: 0x0014C600 File Offset: 0x0014A800
		public SparxFusionLoginRewardBoardData WeeklyBoard
		{
			get
			{
				return this.GetBoard("consecutive") ?? this.GetBoard("newuserconsecutive");
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06003BFA RID: 15354 RVA: 0x0014C620 File Offset: 0x0014A820
		public SparxFusionLoginRewardBoardData MonthlyBoard
		{
			get
			{
				return this.GetBoard("stamp");
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06003BFB RID: 15355 RVA: 0x0014C630 File Offset: 0x0014A830
		public bool IsNewUser
		{
			get
			{
				return this.GetBoard("newuserconsecutive") != null;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06003BFC RID: 15356 RVA: 0x0014C644 File Offset: 0x0014A844
		public List<SparxFusionLoginRewardBoardData> Boards
		{
			get
			{
				return this._loginRewardBoards;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06003BFD RID: 15357 RVA: 0x0014C64C File Offset: 0x0014A84C
		// (set) Token: 0x06003BFE RID: 15358 RVA: 0x0014C654 File Offset: 0x0014A854
		public bool HasNewPrizes { get; private set; }

		// Token: 0x06003BFF RID: 15359 RVA: 0x0014C660 File Offset: 0x0014A860
		private void fetchCallback(eResponseCode code, Hashtable data)
		{
			if (code == eResponseCode.Success)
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
					code
				});
			}
		}

		// Token: 0x06003C00 RID: 15360 RVA: 0x0014C6E4 File Offset: 0x0014A8E4
		private List<SparxFusionLoginRewardBoardData> GetLoginRewardBoards(Hashtable data = null)
		{
			List<SparxFusionLoginRewardBoardData> list = new List<SparxFusionLoginRewardBoardData>();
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
							SparxFusionLoginRewardBoardData item = new SparxFusionLoginRewardBoardData(progress, list2, data2);
							list.Add(item);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06003C01 RID: 15361 RVA: 0x0014C898 File Offset: 0x0014AA98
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

		// Token: 0x06003C02 RID: 15362 RVA: 0x0014CA08 File Offset: 0x0014AC08
		private SparxFusionLoginRewardBoardData GetBoard(string type)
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

		// Token: 0x06003C03 RID: 15363 RVA: 0x0014CA5C File Offset: 0x0014AC5C
		public override void Initialize(Config config)
		{
			this._api = new SparxFusionLoginRewardsAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06003C04 RID: 15364 RVA: 0x0014CA74 File Offset: 0x0014AC74
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003C05 RID: 15365 RVA: 0x0014CA78 File Offset: 0x0014AC78
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("fusionloginrewards", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.fetchCallback(eResponseCode.Success, hashtable);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06003C06 RID: 15366 RVA: 0x0014CAB8 File Offset: 0x0014ACB8
		public void RequestLoginRewardsStatus()
		{
			this._api.FetchLoginRewardsStatuses(new Action<eResponseCode, Hashtable>(this.fetchCallback));
		}

		// Token: 0x06003C07 RID: 15367 RVA: 0x0014CAD4 File Offset: 0x0014ACD4
		public void Update()
		{
		}

		// Token: 0x06003C08 RID: 15368 RVA: 0x0014CAD8 File Offset: 0x0014ACD8
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06003C09 RID: 15369 RVA: 0x0014CADC File Offset: 0x0014ACDC
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (SparxFusionLoginRewardsManager.<>f__switch$map18 == null)
				{
					SparxFusionLoginRewardsManager.<>f__switch$map18 = new Dictionary<string, int>(1)
					{
						{
							"sync",
							0
						}
					};
				}
				int num;
				if (SparxFusionLoginRewardsManager.<>f__switch$map18.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						this._api.FetchLoginRewardsStatuses(new Action<eResponseCode, Hashtable>(this.fetchCallback));
					}
				}
			}
		}

		// Token: 0x04004554 RID: 17748
		private const int kOneDayInSeconds = 86400;

		// Token: 0x04004555 RID: 17749
		private SparxFusionLoginRewardsAPI _api;

		// Token: 0x04004556 RID: 17750
		private List<SparxFusionLoginRewardBoardData> _loginRewardBoards = new List<SparxFusionLoginRewardBoardData>();

		// Token: 0x04004557 RID: 17751
		private int _endOfDayTimestamp;

		// Token: 0x04004558 RID: 17752
		public SparxFusionLoginRewardsManager.LoginRewardsUpdate OnLoginRewardsUpdate;

		// Token: 0x02000BA2 RID: 2978
		// (Invoke) Token: 0x060059C4 RID: 22980
		public delegate void LoginRewardsUpdate();
	}
}

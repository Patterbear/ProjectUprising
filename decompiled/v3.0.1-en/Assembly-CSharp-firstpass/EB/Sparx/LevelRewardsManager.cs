using System;
using System.Collections;
using System.Collections.Generic;
using MATSDK;

namespace EB.Sparx
{
	// Token: 0x02000552 RID: 1362
	public class LevelRewardsManager : SubSystem, Updatable
	{
		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06002429 RID: 9257 RVA: 0x000950F4 File Offset: 0x000932F4
		public LevelRewardsStatus Status
		{
			get
			{
				return this._status;
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x0600242A RID: 9258 RVA: 0x000950FC File Offset: 0x000932FC
		public int Level
		{
			get
			{
				return this._level;
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x0600242B RID: 9259 RVA: 0x0009510C File Offset: 0x0009330C
		// (set) Token: 0x0600242C RID: 9260 RVA: 0x00095114 File Offset: 0x00093314
		public List<LevelUpNode> LevelUpQueue { get; private set; }

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x0600242D RID: 9261 RVA: 0x00095120 File Offset: 0x00093320
		public LevelMilestoneStatus MilestoneStatus
		{
			get
			{
				return this._milestones;
			}
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x00095128 File Offset: 0x00093328
		private void OnFetch(string err, Hashtable data)
		{
			if (string.IsNullOrEmpty(err))
			{
				Hashtable hashtable = Dot.Object("levelrewards", data, null);
				if (hashtable != null)
				{
					this.OnLevelData(hashtable);
				}
				this._levelAdEvents = Dot.Array("ad_events", data, this._levelAdEvents);
				int count = this._levelAdEvents.Count;
				for (int i = 0; i < count; i++)
				{
					try
					{
						this._levelAdEvents[i] = Convert.ToInt32(this._levelAdEvents[i]);
					}
					catch (Exception ex)
					{
						Debug.LogError(string.Concat(new object[]
						{
							"[LevelRewards] Can not parse Level Ad Events value [",
							i,
							"] = ",
							this._levelAdEvents[i],
							" e ",
							ex
						}), new object[0]);
						this._levelAdEvents[i] = -1;
					}
				}
				ArrayList data2 = Dot.Array("levelrewards_milestones", data, Dot.EmptyArray);
				this.OnLevelMilestoneData(data2);
			}
			else
			{
				Debug.LogError("Error Fetching Level Rewards: {0}", new object[]
				{
					err
				});
			}
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x00095268 File Offset: 0x00093468
		private void OnLevelData(Hashtable data)
		{
			this._status = new LevelRewardsStatus(data);
			this._level = this._status.Level;
			if (this.OnLevelChange != null)
			{
				this.OnLevelChange(this._status);
			}
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x000952B4 File Offset: 0x000934B4
		private void OnLevelMilestoneData(ArrayList data)
		{
			this._milestones = new LevelMilestoneStatus(data);
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x000952C4 File Offset: 0x000934C4
		private void OnLevelUp(Hashtable data)
		{
			this.QueueLevelUp(data);
			Hashtable hashtable = Dot.Object("levelrewards", data, null);
			if (hashtable != null)
			{
				this.OnLevelData(hashtable);
			}
			else if (this.OnLevelChange != null)
			{
				this.OnLevelChange(this._status);
			}
			try
			{
				int count = this._levelAdEvents.Count;
				for (int i = 0; i < count; i++)
				{
					if (this._level == (int)this._levelAdEvents[i])
					{
						MATBinding.SetUserId(base.Hub.LoginManager.LocalUserId.ToString());
						MATEvent matEvent = new MATEvent
						{
							name = "level_" + this._level + "_completion",
							level = new int?(this._level),
							attribute1 = this._level.ToString()
						};
						MATBinding.MeasureEvent(matEvent);
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[LevelRewards] issue on logging mat event: " + ex.ToString(), new object[0]);
			}
			try
			{
				MATBinding.SetUserId(base.Hub.LoginManager.LocalUserId.ToString());
				MATEvent matEvent2 = new MATEvent
				{
					name = "level_achieved",
					level = new int?(this._level),
					attribute1 = this._level.ToString()
				};
				MATBinding.MeasureEvent(matEvent2);
			}
			catch
			{
			}
			try
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary["fb_level"] = this._level;
				FB.AppEvents.LogEvent("fb_mobile_level_achieved", null, dictionary);
			}
			catch
			{
			}
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x000954F4 File Offset: 0x000936F4
		private void QueueLevelUp(Hashtable data)
		{
			LevelUpNode item = new LevelUpNode(data);
			this.LevelUpQueue.Add(item);
			LevelUpComparer comparer = new LevelUpComparer();
			this.LevelUpQueue.Sort(comparer);
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x00095528 File Offset: 0x00093728
		public LevelUpNode GetNextLevelUp(string typeName)
		{
			LevelUpNode result = null;
			foreach (LevelUpNode levelUpNode in this.LevelUpQueue)
			{
				if (levelUpNode.Category == typeName)
				{
					result = levelUpNode;
					this.LevelUpQueue.Remove(levelUpNode);
					break;
				}
			}
			return result;
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x000955B0 File Offset: 0x000937B0
		public int GetLevel(string typeName)
		{
			return this._status.GetLevel(typeName);
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x000955C0 File Offset: 0x000937C0
		public int GetMilestoneRedeemerLevel(string redeemerType, int quanity, string category = null)
		{
			if (category == null)
			{
				category = LevelRewardsStatus.DefaultCategory;
			}
			if (this._milestones.milestones != null)
			{
				for (int i = 0; i < this._milestones.milestones.Count; i++)
				{
					LevelMilestone levelMilestone = this._milestones.milestones[i];
					if (levelMilestone.redeemer != null && levelMilestone.category == category && levelMilestone.redeemer.Type == redeemerType && levelMilestone.redeemer.Quantity == quanity)
					{
						return levelMilestone.level;
					}
				}
			}
			return -1;
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x00095670 File Offset: 0x00093870
		public int GetMilestoneRedeemerLevel(string redeemerType, string dataType, int quanity, string category = null)
		{
			if (category == null)
			{
				category = LevelRewardsStatus.DefaultCategory;
			}
			if (this._milestones.milestones != null)
			{
				for (int i = 0; i < this._milestones.milestones.Count; i++)
				{
					LevelMilestone levelMilestone = this._milestones.milestones[i];
					if (levelMilestone.redeemer != null && levelMilestone.category == category && levelMilestone.redeemer.Type == redeemerType && levelMilestone.redeemer.Data == dataType && levelMilestone.redeemer.Quantity == quanity)
					{
						return levelMilestone.level;
					}
				}
			}
			return -1;
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x00095738 File Offset: 0x00093938
		public int GetMilestoneRedeemerLevel(string redeemerType, string dataType, string category = null)
		{
			if (category == null)
			{
				category = LevelRewardsStatus.DefaultCategory;
			}
			if (this._milestones.milestones != null)
			{
				for (int i = 0; i < this._milestones.milestones.Count; i++)
				{
					LevelMilestone levelMilestone = this._milestones.milestones[i];
					if (levelMilestone.redeemer != null && levelMilestone.category == category && levelMilestone.redeemer.Type == redeemerType && levelMilestone.redeemer.Data == dataType)
					{
						return levelMilestone.level;
					}
				}
			}
			return -1;
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x000957EC File Offset: 0x000939EC
		public static void PrintHashTable(string title, Hashtable data)
		{
			Debug.Log(string.Concat(new object[]
			{
				"******[LevelRewardsManager] ",
				title,
				" data.Count=",
				data.Count
			}), new object[0]);
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				Debug.Log("      Entry: " + dictionaryEntry.Key.ToString() + " : " + dictionaryEntry.Value.ToString(), new object[0]);
			}
		}

		// Token: 0x06002439 RID: 9273 RVA: 0x000958BC File Offset: 0x00093ABC
		public override void Initialize(Config config)
		{
			this._api = new LevelRewardsAPI(base.Hub.ApiEndPoint);
			this.LevelUpQueue = new List<LevelUpNode>();
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x0600243A RID: 9274 RVA: 0x000958E0 File Offset: 0x00093AE0
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x000958E4 File Offset: 0x00093AE4
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("levelrewards", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetch(null, base.Hub.LoginManager.LoginData);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x0600243C RID: 9276 RVA: 0x00095934 File Offset: 0x00093B34
		public void Update()
		{
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x00095938 File Offset: 0x00093B38
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x0009593C File Offset: 0x00093B3C
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (LevelRewardsManager.<>f__switch$map15 == null)
				{
					LevelRewardsManager.<>f__switch$map15 = new Dictionary<string, int>(2)
					{
						{
							"level-up",
							0
						},
						{
							"sync",
							1
						}
					};
				}
				int num;
				if (LevelRewardsManager.<>f__switch$map15.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							this._api.FetchStatus(new Action<string, Hashtable>(this.OnFetch));
						}
					}
					else
					{
						Hashtable hashtable = payload as Hashtable;
						if (hashtable == null)
						{
							hashtable = (JSON.Parse(payload as string) as Hashtable);
						}
						if (hashtable != null)
						{
							this.OnLevelUp(hashtable);
						}
					}
				}
			}
		}

		// Token: 0x040016B0 RID: 5808
		private LevelRewardsAPI _api;

		// Token: 0x040016B1 RID: 5809
		private LevelRewardsStatus _status = new LevelRewardsStatus(null);

		// Token: 0x040016B2 RID: 5810
		private LevelMilestoneStatus _milestones = new LevelMilestoneStatus(null);

		// Token: 0x040016B3 RID: 5811
		private ArrayList _levelAdEvents = new ArrayList
		{
			5
		};

		// Token: 0x040016B4 RID: 5812
		private SafeInt _level;

		// Token: 0x040016B5 RID: 5813
		private SafeLong _xpAmount;

		// Token: 0x040016B6 RID: 5814
		public LevelRewardsManager.LevelRewardsChangeDel OnLevelChange;

		// Token: 0x0200092B RID: 2347
		// (Invoke) Token: 0x06003C7D RID: 15485
		public delegate void LevelRewardsChangeDel(LevelRewardsStatus status);
	}
}

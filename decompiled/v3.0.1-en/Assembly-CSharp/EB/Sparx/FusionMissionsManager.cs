using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020008B3 RID: 2227
	public class FusionMissionsManager : SubSystem
	{
		// Token: 0x140000B2 RID: 178
		// (add) Token: 0x06004212 RID: 16914 RVA: 0x0015B7A8 File Offset: 0x001599A8
		// (remove) Token: 0x06004213 RID: 16915 RVA: 0x0015B7C4 File Offset: 0x001599C4
		public event Action<List<FusionMission>> OnMissionsChanged;

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06004214 RID: 16916 RVA: 0x0015B7E0 File Offset: 0x001599E0
		// (set) Token: 0x06004215 RID: 16917 RVA: 0x0015B7E8 File Offset: 0x001599E8
		public List<FusionMission> Missions { get; set; }

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06004216 RID: 16918 RVA: 0x0015B7F4 File Offset: 0x001599F4
		// (set) Token: 0x06004217 RID: 16919 RVA: 0x0015B7FC File Offset: 0x001599FC
		public int RerollCost { get; set; }

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06004218 RID: 16920 RVA: 0x0015B808 File Offset: 0x00159A08
		// (set) Token: 0x06004219 RID: 16921 RVA: 0x0015B810 File Offset: 0x00159A10
		public int OpportunityRunRefreshedAt { get; set; }

		// Token: 0x0600421A RID: 16922 RVA: 0x0015B81C File Offset: 0x00159A1C
		public void ProcessQueue(Hashtable data)
		{
			this.OpportunityRunRefreshedAt = Dot.Integer("opportunityRefreshedAt", data, 0);
			this.RerollCost = Dot.Integer("rerollCost", data, 5);
			this.ParseMissionData(data);
		}

		// Token: 0x0600421B RID: 16923 RVA: 0x0015B854 File Offset: 0x00159A54
		public void FetchQueue(int characterId, Action<eResponseCode, List<FusionMission>> callback)
		{
			this._api.FetchQueue(characterId, eMissionQueue.None, false, delegate(eResponseCode responseCode, Hashtable data)
			{
				if (responseCode == eResponseCode.Success && data != null)
				{
					this.ProcessQueue(data);
				}
				callback(responseCode, this.Missions);
			});
		}

		// Token: 0x0600421C RID: 16924 RVA: 0x0015B890 File Offset: 0x00159A90
		public void Reroll(int characterId, eMissionQueue queue, Action<eResponseCode, List<FusionMission>> callback)
		{
			this._api.Reroll(characterId, queue, delegate(eResponseCode responseCode, Hashtable data)
			{
				if (responseCode == eResponseCode.Success && data != null)
				{
					this.ParseMissionData(data);
				}
				callback(responseCode, this.Missions);
			});
		}

		// Token: 0x0600421D RID: 16925 RVA: 0x0015B8CC File Offset: 0x00159ACC
		public void ParseMissionData(Hashtable data)
		{
			Hashtable hashtable = Dot.Object("missions", data, null);
			Hashtable hashtable2 = Dot.Object("catalog", data, null);
			if (hashtable != null && hashtable2 != null)
			{
				this.Missions.Clear();
				foreach (object obj in hashtable)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string key = Dot.String("missionId", dictionaryEntry.Value, string.Empty);
					if (hashtable2.ContainsKey(key))
					{
						eMissionStatus status = Dot.Enum<eMissionStatus>("status", dictionaryEntry.Value, eMissionStatus.Unknown);
						int expiredAt = Dot.Integer("expiredAt", dictionaryEntry.Value, 0);
						int completedAt = Dot.Integer("completedAt", dictionaryEntry.Value, 0);
						string opportunityGuid = Dot.String("opportunityGuid", dictionaryEntry.Value, null);
						string opportunityId = Dot.String("opportunityId", dictionaryEntry.Value, null);
						ArrayList spirits = Dot.Array("spirits", dictionaryEntry.Value, new ArrayList());
						this.Missions.Add(new FusionMission(dictionaryEntry.Key.ToString(), opportunityGuid, opportunityId, status, expiredAt, completedAt, spirits, hashtable2[key] as Hashtable));
					}
				}
				if (this.OnMissionsChanged != null)
				{
					this.OnMissionsChanged(this.Missions);
				}
			}
		}

		// Token: 0x0600421E RID: 16926 RVA: 0x0015BA58 File Offset: 0x00159C58
		public void Start(int characterId, string userMissionId, int[] spiritUids, Action<eResponseCode, List<FusionMission>> callback)
		{
			this._api.Start(characterId, userMissionId, spiritUids, delegate(eResponseCode responseCode, Hashtable data)
			{
				if (responseCode == eResponseCode.Success && data != null)
				{
					this.ParseMissionData(data);
					Hashtable hashtable = Dot.Object("spirits", data, null);
					if (hashtable != null)
					{
						CharacterManager.Instance.CurrentCharacter.SpiritsRecord.Load(hashtable);
					}
				}
				callback(responseCode, this.Missions);
			});
		}

		// Token: 0x0600421F RID: 16927 RVA: 0x0015BA94 File Offset: 0x00159C94
		public void ClaimRewards(int characterId, string userMissionId, FusionMissionsManager.ClaimCallbackHandler callback)
		{
			this._api.ClaimRewards(characterId, userMissionId, delegate(eResponseCode responseCode, Hashtable data)
			{
				List<RedeemerItem> list = new List<RedeemerItem>();
				bool success = false;
				int xpRewarded = 0;
				List<SpiritInstance> list2 = new List<SpiritInstance>();
				List<SpiritStateUpdate> list3 = new List<SpiritStateUpdate>();
				float successChance = 0.1f;
				if (responseCode == eResponseCode.Success && data != null)
				{
					this.ParseMissionData(data);
					foreach (object obj in Dot.Array("deadSpirits", data, new ArrayList()))
					{
						Hashtable table = (Hashtable)obj;
						SpiritInstance pSpirit = SpiritInstance.FromHashtable(table, null);
						list3.Add(new SpiritStateUpdate(SpiritInventoryComponent.eSpiritState.Dead, pSpirit));
					}
					success = Dot.Bool("success", data, false);
					Hashtable hashtable = Dot.Object("spirits", data, null);
					if (hashtable != null)
					{
						CharacterManager.Instance.CurrentCharacter.SpiritsRecord.Load(hashtable);
					}
					Hashtable hashtable2 = Dot.Object("opportunities", data, null);
					if (hashtable2 != null)
					{
						Hub.Instance.GetManager<FusionOpportunityManager>().ProcessCharacterOpportunities(data);
					}
					xpRewarded = Dot.Integer("xpRewarded", data, 0);
					ArrayList arrayList = Dot.Array("prizes", data, new ArrayList());
					for (int i = 0; i < arrayList.Count; i++)
					{
						list.Add(new RedeemerItem(arrayList[i] as Hashtable));
					}
					ArrayList arrayList2 = Dot.Array("oldMissionSpirits", data, new ArrayList());
					for (int j = 0; j < arrayList2.Count; j++)
					{
						SpiritInstance item = SpiritInstance.FromHashtable(arrayList2[j] as Hashtable, null);
						list2.Add(item);
					}
					successChance = Dot.Single("successChance", data, 0.1f);
				}
				callback(responseCode, this.Missions, success, list, xpRewarded, list2, list3, successChance);
			});
		}

		// Token: 0x06004220 RID: 16928 RVA: 0x0015BAD0 File Offset: 0x00159CD0
		public FusionMission GetMissionForSpirit(SpiritInstance spirit)
		{
			if (this.Missions != null)
			{
				foreach (FusionMission fusionMission in this.Missions)
				{
					foreach (int num in fusionMission.SpiritUIDs)
					{
						if (num == spirit.UID)
						{
							return fusionMission;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06004221 RID: 16929 RVA: 0x0015BBA0 File Offset: 0x00159DA0
		public bool CanStartMissionForSet(eMissionSet missionSet)
		{
			int totalActiveBySet = this.GetTotalActiveBySet(missionSet);
			return totalActiveBySet < missionSet.GetMaxActive();
		}

		// Token: 0x06004222 RID: 16930 RVA: 0x0015BBC0 File Offset: 0x00159DC0
		public List<FusionMission> GetActiveBySet(eMissionSet missionSet)
		{
			return this.Missions.FindAll((FusionMission m) => m.Set == missionSet && m.IsActive);
		}

		// Token: 0x06004223 RID: 16931 RVA: 0x0015BBF4 File Offset: 0x00159DF4
		public List<FusionMission> GetClaimableBySet(eMissionSet missionSet)
		{
			return this.Missions.FindAll((FusionMission m) => m.Set == missionSet && m.IsCompleted);
		}

		// Token: 0x06004224 RID: 16932 RVA: 0x0015BC28 File Offset: 0x00159E28
		public int GetTotalCompleteBySet(eMissionSet missionSet)
		{
			int num = 0;
			foreach (FusionMission fusionMission in this.Missions)
			{
				if (fusionMission.IsCompleted && fusionMission.Set == missionSet)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06004225 RID: 16933 RVA: 0x0015BCA8 File Offset: 0x00159EA8
		public int GetTotalActiveBySet(eMissionSet missionSet)
		{
			int num = 0;
			foreach (FusionMission fusionMission in this.Missions)
			{
				if (fusionMission.IsActive && fusionMission.Set == missionSet)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06004226 RID: 16934 RVA: 0x0015BD28 File Offset: 0x00159F28
		public int TotalMissionsByQueue(eMissionQueue queue)
		{
			int num = 0;
			foreach (FusionMission fusionMission in this.Missions)
			{
				if (fusionMission.Queue == queue)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06004227 RID: 16935 RVA: 0x0015BD9C File Offset: 0x00159F9C
		public int GetCompletedMissionCountByQueue(eMissionQueue queue)
		{
			int num = 0;
			foreach (FusionMission fusionMission in this.Missions)
			{
				if (fusionMission.IsCompleted && fusionMission.Queue == queue)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06004228 RID: 16936 RVA: 0x0015BE1C File Offset: 0x0015A01C
		public int GetCompletedMissionsCount()
		{
			int num = 0;
			foreach (FusionMission fusionMission in this.Missions)
			{
				if (fusionMission.IsCompleted)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06004229 RID: 16937 RVA: 0x0015BE90 File Offset: 0x0015A090
		public override void Initialize(Config config)
		{
			this._api = new FusionMissionsAPI(base.Hub.ApiEndPoint);
			this.Missions = new List<FusionMission>();
			this.RerollCost = 5;
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x0600422A RID: 16938 RVA: 0x0015BEC8 File Offset: 0x0015A0C8
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600422B RID: 16939 RVA: 0x0015BECC File Offset: 0x0015A0CC
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x0600422C RID: 16940 RVA: 0x0015BED8 File Offset: 0x0015A0D8
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x040048F6 RID: 18678
		private FusionMissionsAPI _api;

		// Token: 0x02000BA3 RID: 2979
		// (Invoke) Token: 0x060059C8 RID: 22984
		public delegate void ClaimCallbackHandler(eResponseCode responseCode, List<FusionMission> missions, bool success, List<RedeemerItem> redeemerItems, int xpRewarded, List<SpiritInstance> spiritInstances, List<SpiritStateUpdate> stateSpirits, float successChance);
	}
}

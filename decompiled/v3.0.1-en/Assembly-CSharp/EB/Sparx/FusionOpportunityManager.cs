using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020008B5 RID: 2229
	public class FusionOpportunityManager : SubSystem
	{
		// Token: 0x140000B3 RID: 179
		// (add) Token: 0x0600422F RID: 16943 RVA: 0x0015BF04 File Offset: 0x0015A104
		// (remove) Token: 0x06004230 RID: 16944 RVA: 0x0015BF20 File Offset: 0x0015A120
		public event Action<List<ActiveFusionOpportunity>> OnOpportunitiesRefreshed;

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06004231 RID: 16945 RVA: 0x0015BF3C File Offset: 0x0015A13C
		// (set) Token: 0x06004232 RID: 16946 RVA: 0x0015BF44 File Offset: 0x0015A144
		public List<ActiveFusionOpportunity> ActiveOpportunities { get; private set; }

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06004233 RID: 16947 RVA: 0x0015BF50 File Offset: 0x0015A150
		// (set) Token: 0x06004234 RID: 16948 RVA: 0x0015BF58 File Offset: 0x0015A158
		public Dictionary<int, ActiveFusionOpportunity> ActiveOpportunitiesByNPC { get; private set; }

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06004235 RID: 16949 RVA: 0x0015BF64 File Offset: 0x0015A164
		// (set) Token: 0x06004236 RID: 16950 RVA: 0x0015BF6C File Offset: 0x0015A16C
		public List<EndedFusionOpportunity> EndedOpportunities { get; private set; }

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06004237 RID: 16951 RVA: 0x0015BF78 File Offset: 0x0015A178
		// (set) Token: 0x06004238 RID: 16952 RVA: 0x0015BF80 File Offset: 0x0015A180
		public Dictionary<QuestLine, ActiveFusionOpportunity> ActiveOpportunitiesByQuestLine { get; private set; }

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06004239 RID: 16953 RVA: 0x0015BF8C File Offset: 0x0015A18C
		// (set) Token: 0x0600423A RID: 16954 RVA: 0x0015BF94 File Offset: 0x0015A194
		public GuaranteedOpportunityData GuaranteedOpportunities { get; private set; }

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x0600423B RID: 16955 RVA: 0x0015BFA0 File Offset: 0x0015A1A0
		// (set) Token: 0x0600423C RID: 16956 RVA: 0x0015BFA8 File Offset: 0x0015A1A8
		public int NextDay { get; private set; }

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x0600423D RID: 16957 RVA: 0x0015BFB4 File Offset: 0x0015A1B4
		public int StartOfDay
		{
			get
			{
				return this.NextDay - 86400;
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x0600423E RID: 16958 RVA: 0x0015BFC4 File Offset: 0x0015A1C4
		public int currentMonth
		{
			get
			{
				return DateTime.UtcNow.AddHours(-8.0).Month;
			}
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x0600423F RID: 16959 RVA: 0x0015BFF0 File Offset: 0x0015A1F0
		public int daysInMonth
		{
			get
			{
				return DateTime.DaysInMonth(DateTime.UtcNow.AddHours(-8.0).Year, this.currentMonth);
			}
		}

		// Token: 0x06004240 RID: 16960 RVA: 0x0015C028 File Offset: 0x0015A228
		public int CartelOpportunityExpiresAt()
		{
			foreach (ActiveFusionOpportunity activeFusionOpportunity in this.ActiveOpportunities)
			{
				if (activeFusionOpportunity.Opportunity.Category == eOpportunityCategory.Cartel)
				{
					return activeFusionOpportunity.ExpiresAt;
				}
			}
			return 0;
		}

		// Token: 0x06004241 RID: 16961 RVA: 0x0015C0A8 File Offset: 0x0015A2A8
		public bool HasCatelOpportunityBeenAccepted()
		{
			foreach (ActiveFusionOpportunity activeFusionOpportunity in this.ActiveOpportunities)
			{
				if (activeFusionOpportunity.Opportunity.Category == eOpportunityCategory.Cartel)
				{
					return activeFusionOpportunity.HasAccepted;
				}
			}
			return false;
		}

		// Token: 0x06004242 RID: 16962 RVA: 0x0015C128 File Offset: 0x0015A328
		public bool IsCartelOpportunityComplete()
		{
			return this._hasCartelOppportunityCompleted;
		}

		// Token: 0x06004243 RID: 16963 RVA: 0x0015C130 File Offset: 0x0015A330
		public void ProcessCharacterOpportunities(Hashtable data)
		{
			OpportunityController.Create();
			this.ActiveOpportunities = new List<ActiveFusionOpportunity>();
			this.EndedOpportunities = new List<EndedFusionOpportunity>();
			this.ActiveOpportunitiesByNPC = new Dictionary<int, ActiveFusionOpportunity>();
			this.ActiveOpportunitiesByQuestLine = new Dictionary<QuestLine, ActiveFusionOpportunity>();
			Hashtable obj = Dot.Object("opportunities", data, new Hashtable());
			Hashtable hashtable = Dot.Object("active", obj, new Hashtable());
			Hashtable hashtable2 = Dot.Object("ended", obj, new Hashtable());
			this.NextDay = Dot.Integer("refreshAt", obj, int.MaxValue);
			this.GuaranteedOpportunities = new GuaranteedOpportunityData(Dot.Object("opportunityBaseMonthlyRarities", obj, new Hashtable()));
			bool flag = false;
			foreach (object obj2 in hashtable)
			{
				ActiveFusionOpportunity activeFusionOpportunity = new ActiveFusionOpportunity(((DictionaryEntry)obj2).Value as Hashtable);
				if (activeFusionOpportunity.Opportunity != null && activeFusionOpportunity.Opportunity.Category == eOpportunityCategory.Cartel)
				{
					this._hasCartelOppportunityCompleted = activeFusionOpportunity.HasCompleted;
				}
				if (!activeFusionOpportunity.HasCleanedUp)
				{
					if (activeFusionOpportunity.Opportunity != null && activeFusionOpportunity.Opportunity.NPC != null)
					{
						if (activeFusionOpportunity.Opportunity.Category == eOpportunityCategory.Imperial)
						{
							flag = true;
						}
						ActiveFusionOpportunity activeFusionOpportunity2 = null;
						if (!this.ActiveOpportunitiesByNPC.TryGetValue(activeFusionOpportunity.Opportunity.NPC.GetId(), out activeFusionOpportunity2) || (activeFusionOpportunity2.Opportunity != null && activeFusionOpportunity2.Opportunity.Category < activeFusionOpportunity.Opportunity.Category))
						{
							this.ActiveOpportunitiesByNPC[activeFusionOpportunity.Opportunity.NPC.GetId()] = activeFusionOpportunity;
						}
						this.ActiveOpportunities.Add(activeFusionOpportunity);
					}
					if (activeFusionOpportunity.HasAccepted)
					{
						this.AddQuestlineOpportunity(activeFusionOpportunity);
					}
				}
			}
			if (flag && !this._hadImperialOpportunityPreviously)
			{
				OpportunityController.Instance.HasNewImperialOpportunity = true;
			}
			this._hadImperialOpportunityPreviously = flag;
			foreach (object obj3 in hashtable2)
			{
				EndedFusionOpportunity item = new EndedFusionOpportunity(((DictionaryEntry)obj3).Value as Hashtable);
				this.EndedOpportunities.Add(item);
			}
			if (this.OnOpportunitiesRefreshed != null)
			{
				this.OnOpportunitiesRefreshed(this.ActiveOpportunities);
			}
		}

		// Token: 0x06004244 RID: 16964 RVA: 0x0015C400 File Offset: 0x0015A600
		public void AddQuestlineOpportunity(ActiveFusionOpportunity opp)
		{
			if (opp.Opportunity != null && opp.Opportunity.Type == eOpportunityType.QuestLine)
			{
				if (opp.Opportunity.Quest == null)
				{
					DebugSystem.LogError("Error setting Active QL. Questline for Opportunity '{0}' does not exist", new object[]
					{
						opp.Opportunity.Id
					});
					return;
				}
				ActiveFusionOpportunity activeFusionOpportunity = null;
				if (this.ActiveOpportunitiesByQuestLine.TryGetValue(opp.Opportunity.Quest, out activeFusionOpportunity))
				{
					if (activeFusionOpportunity != opp)
					{
						DebugSystem.LogWarning("Multiple opportunities using same questline: (new = {0}, old = {1})", new object[]
						{
							opp.Opportunity.Id,
							activeFusionOpportunity.Opportunity.Id
						});
					}
				}
				else
				{
					this.ActiveOpportunitiesByQuestLine[opp.Opportunity.Quest] = opp;
				}
			}
		}

		// Token: 0x06004245 RID: 16965 RVA: 0x0015C4CC File Offset: 0x0015A6CC
		public void RefreshOpportunities(int characterId, Action<eResponseCode, List<ActiveFusionOpportunity>> callback)
		{
			this._api.RefreshOpportunities(characterId, delegate(eResponseCode responseCode, Hashtable data)
			{
				if (responseCode == eResponseCode.Success && data != null)
				{
					this.ProcessCharacterOpportunities(data);
				}
				callback(responseCode, this.ActiveOpportunities);
			});
		}

		// Token: 0x06004246 RID: 16966 RVA: 0x0015C508 File Offset: 0x0015A708
		public void Accept(int characterId, string opportunityId, Action<eResponseCode, Hashtable> callback)
		{
			this._api.Accept(characterId, opportunityId, delegate(eResponseCode response, Hashtable data)
			{
				if (response == eResponseCode.Success)
				{
					if (data.ContainsKey("missions"))
					{
						Hub.Instance.GetManager<FusionMissionsManager>().ParseMissionData(Dot.Object("missions", data, new Hashtable()));
					}
					if (data.ContainsKey("quests"))
					{
						CharacterManager.Instance.CurrentCharacter.SparxCharacterData.FillQuests(Dot.Object("quests", data, new Hashtable()));
						StoryLog.Instance.UpdateClientCopy();
					}
					this.ProcessCharacterOpportunities(data);
				}
				callback(response, data);
			});
		}

		// Token: 0x06004247 RID: 16967 RVA: 0x0015C544 File Offset: 0x0015A744
		public IEnumerator WaitForRefresh()
		{
			if (CharacterManager.Instance.CurrentCharacter == null)
			{
				yield break;
			}
			bool hasRefreshed = false;
			this.RefreshOpportunities(CharacterManager.Instance.CurrentCharacter.Id, delegate(eResponseCode responseCode, List<ActiveFusionOpportunity> newOpps)
			{
				hasRefreshed = true;
			});
			while (!hasRefreshed)
			{
				yield return null;
			}
			yield break;
		}

		// Token: 0x06004248 RID: 16968 RVA: 0x0015C560 File Offset: 0x0015A760
		public ActiveFusionOpportunity GetOpportunityByGUID(string guid)
		{
			foreach (ActiveFusionOpportunity activeFusionOpportunity in this.ActiveOpportunities)
			{
				if (activeFusionOpportunity.OpportunityGuid == guid)
				{
					return activeFusionOpportunity;
				}
			}
			return null;
		}

		// Token: 0x06004249 RID: 16969 RVA: 0x0015C5DC File Offset: 0x0015A7DC
		public override void Initialize(Config config)
		{
			this._api = new FusionOpportunityAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x0600424A RID: 16970 RVA: 0x0015C5F4 File Offset: 0x0015A7F4
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600424B RID: 16971 RVA: 0x0015C5F8 File Offset: 0x0015A7F8
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x0600424C RID: 16972 RVA: 0x0015C604 File Offset: 0x0015A804
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x040048FD RID: 18685
		private const int kOneDayInSeconds = 86400;

		// Token: 0x040048FE RID: 18686
		private FusionOpportunityAPI _api;

		// Token: 0x040048FF RID: 18687
		private bool _hasCartelOppportunityCompleted;

		// Token: 0x04004900 RID: 18688
		private bool _hadImperialOpportunityPreviously = true;
	}
}

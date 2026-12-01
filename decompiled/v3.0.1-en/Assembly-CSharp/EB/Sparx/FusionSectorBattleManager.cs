using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020008B6 RID: 2230
	public class FusionSectorBattleManager : AutoRefreshingManager
	{
		// Token: 0x0600424D RID: 16973 RVA: 0x0015C608 File Offset: 0x0015A808
		public FusionSectorBattleManager() : base(FusionSectorBattleManager.AUTOREFRESH_NAME, FusionSectorBattleAPI.VERSION)
		{
			this.SectorRoot = new FusionSectorRoot();
			this.Participant = new FusionSectorBattleParticipant();
			this.Guild = new FusionSectorBattleGuild();
			this.CartelInfluence = new Dictionary<string, FusionSectorBattleCartelRankReward>();
		}

		// Token: 0x140000B4 RID: 180
		// (add) Token: 0x0600424F RID: 16975 RVA: 0x0015C660 File Offset: 0x0015A860
		// (remove) Token: 0x06004250 RID: 16976 RVA: 0x0015C67C File Offset: 0x0015A87C
		public event Action OnSectorBattleDataUpdated;

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06004251 RID: 16977 RVA: 0x0015C698 File Offset: 0x0015A898
		// (set) Token: 0x06004252 RID: 16978 RVA: 0x0015C6A0 File Offset: 0x0015A8A0
		public FusionSectorRoot SectorRoot { get; private set; }

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06004253 RID: 16979 RVA: 0x0015C6AC File Offset: 0x0015A8AC
		// (set) Token: 0x06004254 RID: 16980 RVA: 0x0015C6B4 File Offset: 0x0015A8B4
		public FusionSectorBattleParticipant Participant { get; private set; }

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06004255 RID: 16981 RVA: 0x0015C6C0 File Offset: 0x0015A8C0
		// (set) Token: 0x06004256 RID: 16982 RVA: 0x0015C6C8 File Offset: 0x0015A8C8
		public FusionSectorBattleGuild Guild { get; private set; }

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06004257 RID: 16983 RVA: 0x0015C6D4 File Offset: 0x0015A8D4
		// (set) Token: 0x06004258 RID: 16984 RVA: 0x0015C6DC File Offset: 0x0015A8DC
		public Dictionary<string, FusionSectorBattleCartelRankReward> CartelInfluence { get; private set; }

		// Token: 0x06004259 RID: 16985 RVA: 0x0015C6E8 File Offset: 0x0015A8E8
		public override void OnData(Hashtable data, Action<bool> callback)
		{
			this.SectorRoot.RepopulateData(data);
			this.Participant.RepopulateData(data);
			this.Guild.RepopulateData(data);
			Hashtable hashtable = Dot.Object("cartelInfluences", data, new Hashtable());
			this.CartelInfluence.Clear();
			foreach (object obj in hashtable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				Hashtable obj2 = dictionaryEntry.Value as Hashtable;
				Hashtable hashtable2 = Dot.Object("influence", obj2, new Hashtable());
				FusionSectorBattleCartelRankReward fusionSectorBattleCartelRankReward = new FusionSectorBattleCartelRankReward(hashtable2);
				FusionSectorBattleRankRewardBase fusionSectorBattleRankRewardBase = fusionSectorBattleCartelRankReward;
				uint num = Dot.UInteger("rank", obj2, 0U);
				fusionSectorBattleCartelRankReward.RankMax = num;
				fusionSectorBattleRankRewardBase.RankMin = num;
				fusionSectorBattleCartelRankReward.InfluenceLevel = (eFusionSectorBattleCartelInfluenceLevel)Dot.Integer("influenceLevel", hashtable2, 0);
				this.CartelInfluence[dictionaryEntry.Key.ToString()] = fusionSectorBattleCartelRankReward;
			}
			if (this.OnSectorBattleDataUpdated != null)
			{
				this.OnSectorBattleDataUpdated();
			}
			callback(true);
		}

		// Token: 0x0600425A RID: 16986 RVA: 0x0015C820 File Offset: 0x0015AA20
		public void FetchBattleInstance(string battleId, Action<eResponseCode, FusionSectorBattleInstance> callback)
		{
			this._api.FetchBattleInstance(battleId, delegate(eResponseCode responseCode, Hashtable Data)
			{
				if (responseCode != eResponseCode.Success)
				{
					callback(responseCode, null);
					return;
				}
				callback(responseCode, this.SectorRoot.ParseSectorBattleInstance(Data));
			});
		}

		// Token: 0x0600425B RID: 16987 RVA: 0x0015C85C File Offset: 0x0015AA5C
		public void RefreshCurrentParticipantLeaderboardRank(FusionStarSystem system, Action<eResponseCode> callback)
		{
			FusionLeaderboardManager manager = Hub.Instance.GetManager<FusionLeaderboardManager>();
			if (CharacterManager.Instance.CurrentCharacter != null)
			{
				manager.GetCharacterRank(CharacterManager.Instance.CurrentCharacter.Id, system.CurrentBattleParticipantLeaderboardName, delegate(eResponseCode response, int rank)
				{
					this.Participant.CurrentRank = rank;
					callback(response);
				});
			}
			else
			{
				callback(eResponseCode.Unknown);
			}
		}

		// Token: 0x0600425C RID: 16988 RVA: 0x0015C8D0 File Offset: 0x0015AAD0
		public void RefreshCurrentGuildLeaderboardRank(FusionStarSystem system, Action<eResponseCode> callback)
		{
			GuildManager manager = Hub.Instance.GetManager<GuildManager>();
			if (manager.CurrentGuild != null)
			{
				FusionLeaderboardManager manager2 = Hub.Instance.GetManager<FusionLeaderboardManager>();
				manager2.GetGuildRank(manager.CurrentGuild.Id, system.CurrentBattleGuildLeaderboardName, delegate(eResponseCode response, int rank)
				{
					this.Guild.CurrentRank = rank;
					callback(response);
				});
			}
			else
			{
				this.Guild.CurrentRank = -1;
				callback(eResponseCode.Success);
			}
		}

		// Token: 0x0600425D RID: 16989 RVA: 0x0015C954 File Offset: 0x0015AB54
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			switch (text)
			{
			case "refresh":
			{
				bool immediate = false;
				Hashtable hashtable = payload as Hashtable;
				if (hashtable != null)
				{
					immediate = Dot.Bool("immediate", hashtable, false);
				}
				base.RefreshNow(immediate);
				break;
			}
			case "1":
				this.OnReceiveMessageBattlePlanChanged(payload);
				break;
			case "2":
				this.onReceivedMessageVictoryPointChanged(payload);
				break;
			case "3":
				this.onReceivedMessageReadinessChanged(payload);
				break;
			}
		}

		// Token: 0x0600425E RID: 16990 RVA: 0x0015CA34 File Offset: 0x0015AC34
		private void OnReceiveMessageBattlePlanChanged(object payload)
		{
			int characterId = Dot.Integer("c", payload, -1);
			int originalBattlePlan = Dot.Integer("o", payload, -1);
			int num = Dot.Integer("n", payload, -1);
			if (this.Participant != null)
			{
				this.Participant.BattlePlans = num;
			}
			if (this.OnBattlePlanChanged != null)
			{
				FusionBattlePlanChangedData obj = new FusionBattlePlanChangedData(characterId, originalBattlePlan, num);
				this.OnBattlePlanChanged(obj);
			}
		}

		// Token: 0x0600425F RID: 16991 RVA: 0x0015CAA0 File Offset: 0x0015ACA0
		private void onReceivedMessageVictoryPointChanged(object payload)
		{
			int characterId = Dot.Integer("c", payload, -1);
			int originalVictoryPoint = Dot.Integer("o", payload, -1);
			int num = Dot.Integer("n", payload, -1);
			if (this.Participant != null)
			{
				this.Participant.VictoryPoints = num;
			}
			if (this.OnVictoryPointChanged != null)
			{
				FusionVictoryPointChangedData obj = new FusionVictoryPointChangedData(characterId, originalVictoryPoint, num);
				this.OnVictoryPointChanged(obj);
			}
		}

		// Token: 0x06004260 RID: 16992 RVA: 0x0015CB0C File Offset: 0x0015AD0C
		private void onReceivedMessageReadinessChanged(object payload)
		{
			int characterId = Dot.Integer("c", payload, -1);
			int originalReadiness = Dot.Integer("o", payload, -1);
			int num = Dot.Integer("n", payload, -1);
			if (this.Participant != null)
			{
				this.Participant.ReadinessEarned = num;
			}
			if (this.OnReadinessChanged != null)
			{
				FusionReadinessChangedData obj = new FusionReadinessChangedData(characterId, originalReadiness, num);
				this.OnReadinessChanged(obj);
			}
		}

		// Token: 0x06004261 RID: 16993 RVA: 0x0015CB78 File Offset: 0x0015AD78
		private void OnJoinOrLeave()
		{
			base.RefreshNow(true);
		}

		// Token: 0x06004262 RID: 16994 RVA: 0x0015CB84 File Offset: 0x0015AD84
		public override void Initialize(Config config)
		{
			this._api = new FusionSectorBattleAPI(base.Hub.ApiEndPoint);
			GuildManager manager = Hub.Instance.GetManager<GuildManager>();
			if (manager != null)
			{
				GuildManager guildManager = manager;
				guildManager.OnJoin = (Action)Delegate.Combine(guildManager.OnJoin, new Action(this.OnJoinOrLeave));
				GuildManager guildManager2 = manager;
				guildManager2.OnLeft = (Action)Delegate.Combine(guildManager2.OnLeft, new Action(this.OnJoinOrLeave));
			}
			base.Initialize(config);
		}

		// Token: 0x04004908 RID: 18696
		private const string _kMessageBattlePlanChanged = "1";

		// Token: 0x04004909 RID: 18697
		private const string _kMessageVictoryPointChanged = "2";

		// Token: 0x0400490A RID: 18698
		private const string _kMessageReadinessChanged = "3";

		// Token: 0x0400490B RID: 18699
		public static readonly string AUTOREFRESH_NAME = "sectorbattle";

		// Token: 0x0400490C RID: 18700
		private FusionSectorBattleAPI _api;

		// Token: 0x0400490D RID: 18701
		public Action<FusionBattlePlanChangedData> OnBattlePlanChanged;

		// Token: 0x0400490E RID: 18702
		public Action<FusionVictoryPointChangedData> OnVictoryPointChanged;

		// Token: 0x0400490F RID: 18703
		public Action<FusionReadinessChangedData> OnReadinessChanged;
	}
}

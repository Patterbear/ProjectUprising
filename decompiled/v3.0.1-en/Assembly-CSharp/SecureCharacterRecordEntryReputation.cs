using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x02000601 RID: 1537
public class SecureCharacterRecordEntryReputation : SecureCharacterRecordEntry
{
	// Token: 0x0600312A RID: 12586 RVA: 0x00119B1C File Offset: 0x00117D1C
	public SecureCharacterRecordEntryReputation(CharacterRecord record) : base(record)
	{
	}

	// Token: 0x0600312C RID: 12588 RVA: 0x00119B3C File Offset: 0x00117D3C
	public IEnumerator ShowAllRankUpModals()
	{
		bool canContinue = false;
		if (!this._characterRecord.ProgressFlagsRecord.areMonthlyRanksProcessed)
		{
			UIModalModel.ShowDialog("ID_UI_FACTION_RANKNOTYETPROCESSED_TITLE", "ID_UI_FACTION_RANKNOTYETPROCESSED_BODY", delegate(eModalButtons button)
			{
				canContinue = true;
			}, false, true, true);
			while (!canContinue)
			{
				yield return null;
			}
		}
		else
		{
			CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.hasCheckedRank = true;
			foreach (eFaction faction in this._currentFactionReps.Keys)
			{
				if (this._lastMonthFactionReps.ContainsKey(faction))
				{
					FusionGlobalSettingsFactionReputationData.eRankType rank = faction.GetRank(eFactionDataTime.LastMonth);
					if (rank >= FusionGlobalSettingsFactionReputationData.eRankType.Tier1)
					{
						canContinue = false;
						faction.ShowRankUpModal(rank, delegate(eModalButtons button)
						{
							canContinue = true;
						});
						while (!canContinue)
						{
							yield return null;
						}
					}
				}
			}
		}
		yield break;
	}

	// Token: 0x0600312D RID: 12589 RVA: 0x00119B58 File Offset: 0x00117D58
	public int GetReputation(eFaction faction, eFactionDataTime time)
	{
		SecureCharacterRecordEntryReputation.FactionData factionData = null;
		Dictionary<eFaction, SecureCharacterRecordEntryReputation.FactionData> repDictionary = this.GetRepDictionary(time);
		repDictionary.TryGetValue(faction, out factionData);
		return (factionData != null) ? factionData.points : 0;
	}

	// Token: 0x0600312E RID: 12590 RVA: 0x00119B8C File Offset: 0x00117D8C
	public int GetRank(eFaction faction, eFactionDataTime time)
	{
		SecureCharacterRecordEntryReputation.FactionData factionData = null;
		Dictionary<eFaction, SecureCharacterRecordEntryReputation.FactionData> repDictionary = this.GetRepDictionary(time);
		repDictionary.TryGetValue(faction, out factionData);
		return (factionData != null) ? factionData.rank : 0;
	}

	// Token: 0x0600312F RID: 12591 RVA: 0x00119BC0 File Offset: 0x00117DC0
	public override void Initialize()
	{
		this._currentFactionReps = new Dictionary<eFaction, SecureCharacterRecordEntryReputation.FactionData>();
		this._lastMonthFactionReps = new Dictionary<eFaction, SecureCharacterRecordEntryReputation.FactionData>();
		this._startOfMonthFactionReps = new Dictionary<eFaction, SecureCharacterRecordEntryReputation.FactionData>();
	}

	// Token: 0x06003130 RID: 12592 RVA: 0x00119BE4 File Offset: 0x00117DE4
	public override void PrepareData()
	{
	}

	// Token: 0x06003131 RID: 12593 RVA: 0x00119BE8 File Offset: 0x00117DE8
	public override void Load(Hashtable record)
	{
		base.Load(record);
		CharacterRecord.ReadFromHashtable(this, record);
	}

	// Token: 0x06003132 RID: 12594 RVA: 0x00119BF8 File Offset: 0x00117DF8
	public override void SaveUniqueData(Hashtable record)
	{
		record["current"] = this.FactionRepDictionaryToHashtable(this._currentFactionReps);
		record["currentStart"] = this.FactionRepDictionaryToHashtable(this._startOfMonthFactionReps);
		record["lastMonth"] = this.FactionRepDictionaryToHashtable(this._lastMonthFactionReps);
	}

	// Token: 0x06003133 RID: 12595 RVA: 0x00119C4C File Offset: 0x00117E4C
	public override void LoadUniqueData(Hashtable record)
	{
		eFactionDataTime[] array = (eFactionDataTime[])Enum.GetValues(typeof(eFactionDataTime));
		for (int i = 0; i < array.Length; i++)
		{
			this.FactionDataHashtableToDictionary(record, array[i]);
		}
		string text = string.Empty;
		IEnumerator enumerator = Dot.Object("current.primaryPoints", record, new Hashtable()).Keys.GetEnumerator();
		if (enumerator.MoveNext())
		{
			text = enumerator.Current.ToString();
		}
		SWATSpecificFactionExtensions.TryParseFaction(text, out this.PrimaryFaction);
	}

	// Token: 0x06003134 RID: 12596 RVA: 0x00119CD4 File Offset: 0x00117ED4
	private Dictionary<eFaction, SecureCharacterRecordEntryReputation.FactionData> GetRepDictionary(eFactionDataTime time)
	{
		Dictionary<eFaction, SecureCharacterRecordEntryReputation.FactionData> result = null;
		switch (time)
		{
		case eFactionDataTime.Current:
			result = this._currentFactionReps;
			break;
		case eFactionDataTime.StartOfMonth:
			result = this._startOfMonthFactionReps;
			break;
		case eFactionDataTime.LastMonth:
			result = this._lastMonthFactionReps;
			break;
		}
		return result;
	}

	// Token: 0x06003135 RID: 12597 RVA: 0x00119D24 File Offset: 0x00117F24
	private void FactionDataHashtableToDictionary(Hashtable record, eFactionDataTime time)
	{
		Dictionary<eFaction, SecureCharacterRecordEntryReputation.FactionData> dictionary = null;
		string name = string.Empty;
		int num = 0;
		switch (time)
		{
		case eFactionDataTime.Current:
			dictionary = this._currentFactionReps;
			name = "current";
			num = this._characterRecord.ProgressFlagsRecord.lastDayFactionRankUpdateTimestamp;
			break;
		case eFactionDataTime.StartOfMonth:
			dictionary = this._startOfMonthFactionReps;
			name = "currentStart";
			num = int.MaxValue;
			break;
		case eFactionDataTime.LastMonth:
			dictionary = this._lastMonthFactionReps;
			name = "lastMonth";
			num = this._characterRecord.ProgressFlagsRecord.lastMonthFactionRankUpdateTimestamp;
			break;
		}
		Hashtable obj = Dot.Object(name, record, new Hashtable());
		dictionary.Clear();
		Hashtable obj2 = Dot.Object("points", obj, new Hashtable());
		Hashtable obj3 = Dot.Object("leaderboardRanks", obj, new Hashtable());
		int num2 = Dot.Integer("leaderboardRanksUpdateTime", obj, 0);
		bool flag = num <= num2;
		for (int i = 0; i < 5; i++)
		{
			string name2 = ((eFaction)i).ToServerString();
			int points = Dot.Integer(name2, obj2, 0);
			int rank = (num <= 0 || !flag) ? SecureCharacterRecordEntryReputation.RankCode_Unprocessed : Dot.Integer(name2, obj3, SecureCharacterRecordEntryReputation.RankCode_ProcessedAndUnranked);
			dictionary[(eFaction)i] = new SecureCharacterRecordEntryReputation.FactionData(points, rank);
		}
		if (num == 0 || flag)
		{
			switch (time)
			{
			case eFactionDataTime.Current:
				this._characterRecord.ProgressFlagsRecord.lastDayFactionRankUpdateTimestamp = num2;
				break;
			case eFactionDataTime.LastMonth:
				this._characterRecord.ProgressFlagsRecord.lastMonthFactionRankUpdateTimestamp = num2;
				break;
			}
		}
		if (time == eFactionDataTime.LastMonth && this._characterRecord.ProgressFlagsRecord.lastMonthFactionRankUpdateTimestamp == num2)
		{
			this._characterRecord.ProgressFlagsRecord.areMonthlyRanksProcessed = true;
		}
		if (time == eFactionDataTime.Current && this._characterRecord.ProgressFlagsRecord.lastDayFactionRankUpdateTimestamp == num2)
		{
			this._characterRecord.ProgressFlagsRecord.areDailyRanksProcessed = true;
		}
	}

	// Token: 0x06003136 RID: 12598 RVA: 0x00119F1C File Offset: 0x0011811C
	private Hashtable FactionRepDictionaryToHashtable(Dictionary<eFaction, SecureCharacterRecordEntryReputation.FactionData> dic)
	{
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		hashtable["points"] = hashtable2;
		Hashtable hashtable3 = new Hashtable();
		hashtable["leaderboardRanks"] = hashtable3;
		foreach (eFaction eFaction in dic.Keys)
		{
			hashtable2[eFaction.ToServerString()] = dic[eFaction].points;
			hashtable3[eFaction.ToServerString()] = dic[eFaction].rank;
		}
		return hashtable;
	}

	// Token: 0x04003982 RID: 14722
	private Dictionary<eFaction, SecureCharacterRecordEntryReputation.FactionData> _currentFactionReps;

	// Token: 0x04003983 RID: 14723
	private Dictionary<eFaction, SecureCharacterRecordEntryReputation.FactionData> _lastMonthFactionReps;

	// Token: 0x04003984 RID: 14724
	private Dictionary<eFaction, SecureCharacterRecordEntryReputation.FactionData> _startOfMonthFactionReps;

	// Token: 0x04003985 RID: 14725
	public static int RankCode_ProcessedAndUnranked = -1;

	// Token: 0x04003986 RID: 14726
	public static int RankCode_Unprocessed = -2;

	// Token: 0x04003987 RID: 14727
	public eFaction PrimaryFaction = eFaction.Neutral;

	// Token: 0x02000602 RID: 1538
	public class FactionData
	{
		// Token: 0x06003137 RID: 12599 RVA: 0x00119FE4 File Offset: 0x001181E4
		public FactionData(int points, int rank)
		{
			this.points = points;
			this.rank = rank;
		}

		// Token: 0x04003988 RID: 14728
		public int points;

		// Token: 0x04003989 RID: 14729
		public int rank;
	}
}

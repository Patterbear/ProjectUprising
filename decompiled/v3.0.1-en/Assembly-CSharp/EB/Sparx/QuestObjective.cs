using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200087F RID: 2175
	public class QuestObjective
	{
		// Token: 0x06004019 RID: 16409 RVA: 0x00155824 File Offset: 0x00153A24
		public QuestObjective(Hashtable data)
		{
			this.type = QuestObjective.ParseObjectiveType(Dot.String("type", data, string.Empty));
			Hashtable obj = Dot.Object("data", data, null);
			this._description = QuestCatalogData.TryGetLocalizedValue("description", data, null);
			QuestObjective.eType type = this.type;
			switch (type)
			{
			case QuestObjective.eType.CompleteDungeon:
				this.CompleteDungeonData = Dot.String("completeDungeonData", obj, string.Empty);
				break;
			case QuestObjective.eType.EnterDungeon:
				this.EnterDungeonData = Dot.String("enterDungeonData", obj, string.Empty);
				break;
			case QuestObjective.eType.TalkTo:
			{
				Hashtable hashtable = Dot.Object("questGiverData", obj, null);
				if (hashtable != null)
				{
					this.QuestGiver = QuestGiver.CreateOrFindQuestGiver(hashtable);
				}
				else
				{
					Debug.LogError("Missing QuestGiver for QuestObjective: " + this.Description, new object[0]);
				}
				break;
			}
			case QuestObjective.eType.AssociatedSideLines:
				this.TrackSideLinesData = Dot.Array("trackSideLines", obj, null);
				this._numSideLinesRequired = Dot.Integer("numSideLinesRequired", data, 0);
				break;
			default:
				if (type == QuestObjective.eType.ReachFreedomRating)
				{
					string[] array = Dot.String("reachFreedomRatingData", obj, string.Empty).Split(new char[]
					{
						'|'
					});
					if (array.Length >= 2)
					{
						this.ReachFreedomRatingSystemId = array[0];
						int reachFreedomRatingThreshold = 0;
						int.TryParse(array[1], out reachFreedomRatingThreshold);
						this.ReachFreedomRatingThreshold = reachFreedomRatingThreshold;
					}
				}
				break;
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x0600401A RID: 16410 RVA: 0x00155990 File Offset: 0x00153B90
		// (set) Token: 0x0600401B RID: 16411 RVA: 0x00155998 File Offset: 0x00153B98
		public QuestObjective.eType type { get; private set; }

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x0600401C RID: 16412 RVA: 0x001559A4 File Offset: 0x00153BA4
		public string Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x0600401D RID: 16413 RVA: 0x001559B4 File Offset: 0x00153BB4
		// (set) Token: 0x0600401E RID: 16414 RVA: 0x001559BC File Offset: 0x00153BBC
		public QuestGiver QuestGiver { get; private set; }

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x0600401F RID: 16415 RVA: 0x001559C8 File Offset: 0x00153BC8
		// (set) Token: 0x06004020 RID: 16416 RVA: 0x001559D0 File Offset: 0x00153BD0
		public string CompleteDungeonData { get; private set; }

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06004021 RID: 16417 RVA: 0x001559DC File Offset: 0x00153BDC
		// (set) Token: 0x06004022 RID: 16418 RVA: 0x001559E4 File Offset: 0x00153BE4
		public string EnterDungeonData { get; private set; }

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x06004023 RID: 16419 RVA: 0x001559F0 File Offset: 0x00153BF0
		// (set) Token: 0x06004024 RID: 16420 RVA: 0x001559F8 File Offset: 0x00153BF8
		public ArrayList TrackSideLinesData { get; private set; }

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06004025 RID: 16421 RVA: 0x00155A04 File Offset: 0x00153C04
		// (set) Token: 0x06004026 RID: 16422 RVA: 0x00155A0C File Offset: 0x00153C0C
		public string ReachFreedomRatingSystemId { get; private set; }

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06004027 RID: 16423 RVA: 0x00155A18 File Offset: 0x00153C18
		// (set) Token: 0x06004028 RID: 16424 RVA: 0x00155A20 File Offset: 0x00153C20
		public int ReachFreedomRatingThreshold { get; private set; }

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06004029 RID: 16425 RVA: 0x00155A2C File Offset: 0x00153C2C
		public int NumSideLinesRequired
		{
			get
			{
				if (this._numSideLinesRequired > 0)
				{
					return this._numSideLinesRequired;
				}
				if (this.TrackSideLinesData != null)
				{
					return this.TrackSideLinesData.Count;
				}
				return 0;
			}
		}

		// Token: 0x0600402A RID: 16426 RVA: 0x00155A64 File Offset: 0x00153C64
		public static QuestObjective.eType ParseObjectiveType(string typeString)
		{
			QuestObjective.eType result;
			try
			{
				result = (QuestObjective.eType)((int)Enum.Parse(typeof(QuestObjective.eType), typeString, true));
			}
			catch
			{
				Debug.LogError("Failed to parse objective type: " + typeString, new object[0]);
				result = QuestObjective.eType.Unknown;
			}
			return result;
		}

		// Token: 0x040047D3 RID: 18387
		private SM_LocalizedString _description;

		// Token: 0x040047D4 RID: 18388
		private int _numSideLinesRequired;

		// Token: 0x02000880 RID: 2176
		public enum eType
		{
			// Token: 0x040047DD RID: 18397
			Unknown,
			// Token: 0x040047DE RID: 18398
			CompleteDungeon,
			// Token: 0x040047DF RID: 18399
			EnterDungeon,
			// Token: 0x040047E0 RID: 18400
			TalkTo,
			// Token: 0x040047E1 RID: 18401
			AssociatedSideLines,
			// Token: 0x040047E2 RID: 18402
			NodeInteract,
			// Token: 0x040047E3 RID: 18403
			CompleteMainLine,
			// Token: 0x040047E4 RID: 18404
			CompleteSideLine,
			// Token: 0x040047E5 RID: 18405
			CompleteEventLine,
			// Token: 0x040047E6 RID: 18406
			CompleteDailyLine,
			// Token: 0x040047E7 RID: 18407
			CompleteRepeatableLine,
			// Token: 0x040047E8 RID: 18408
			CompleteFromGiver,
			// Token: 0x040047E9 RID: 18409
			CompleteMission,
			// Token: 0x040047EA RID: 18410
			EarnVictoryPoints,
			// Token: 0x040047EB RID: 18411
			CompleteOpportunity,
			// Token: 0x040047EC RID: 18412
			BuyAbility,
			// Token: 0x040047ED RID: 18413
			EquipAbility,
			// Token: 0x040047EE RID: 18414
			SpinGacha,
			// Token: 0x040047EF RID: 18415
			StartMission,
			// Token: 0x040047F0 RID: 18416
			ReachFreedomRating,
			// Token: 0x040047F1 RID: 18417
			CompleteAssaultMission,
			// Token: 0x040047F2 RID: 18418
			CompleteBasicRepeatable
		}
	}
}

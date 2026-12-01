using System;
using EB.Sparx;

// Token: 0x020007B5 RID: 1973
public class SectorMapContentDescriptor
{
	// Token: 0x170007A3 RID: 1955
	// (get) Token: 0x06003952 RID: 14674 RVA: 0x00143854 File Offset: 0x00141A54
	public bool HasForceMission
	{
		get
		{
			return this.forceMissionType != SectorMapContentForceIconType.NONE;
		}
	}

	// Token: 0x06003953 RID: 14675 RVA: 0x00143864 File Offset: 0x00141A64
	public SectorMapIcon GetAnyIcon()
	{
		SectorMapIcon nonBattleIcon = this.GetNonBattleIcon();
		if (nonBattleIcon.IsValid)
		{
			return nonBattleIcon;
		}
		SectorMapIcon battleIcon = this.GetBattleIcon();
		if (battleIcon.IsValid)
		{
			return battleIcon;
		}
		SectorMapIcon forceIcon_ = this.GetForceIcon_1();
		if (forceIcon_.IsValid)
		{
			return forceIcon_;
		}
		return SectorMapIcon.DEFAULT_ICON;
	}

	// Token: 0x06003954 RID: 14676 RVA: 0x001438B8 File Offset: 0x00141AB8
	public SectorMapIcon GetMostImportantIcon()
	{
		if (this.hasImperialOpportunity)
		{
			return SectorMapIcon.ImperialOpportunityIcon;
		}
		if (this.hasBattleOpportunity)
		{
			return SectorMapIcon.BattleOpportunityIcon;
		}
		if (this.hasOpportunity)
		{
			return SectorMapIcon.OpportunityIcon;
		}
		if (this.hasCartelOpportunity)
		{
			return SectorMapIcon.CartelOpportunityIcon;
		}
		if (this.hasStoryMission)
		{
			return SectorMapIcon.StoryMissionIcon;
		}
		if (this.HasForceMission)
		{
			switch (this.forceMissionType)
			{
			case SectorMapContentForceIconType.LIGHT:
			case SectorMapContentForceIconType.LIGHT_AND_DARK:
				return SectorMapIcon.LightSideMissionIcon;
			case SectorMapContentForceIconType.DARK:
				return SectorMapIcon.DarkSideMissionIcon;
			case SectorMapContentForceIconType.NEUTRAL:
				return SectorMapIcon.ForceNeutralMissionIcon;
			}
		}
		else if (this.hasLandoMission)
		{
			return SectorMapIcon.LandoMissionIcon;
		}
		return SectorMapIcon.DEFAULT_ICON;
	}

	// Token: 0x06003955 RID: 14677 RVA: 0x00143978 File Offset: 0x00141B78
	public SectorMapIcon GetNonBattleIcon()
	{
		if (this.hasImperialOpportunity)
		{
			return SectorMapIcon.ImperialOpportunityIcon;
		}
		if (this.hasOpportunity)
		{
			return SectorMapIcon.OpportunityIcon;
		}
		if (this.hasCartelOpportunity)
		{
			return SectorMapIcon.CartelOpportunityIcon;
		}
		if (this.hasStoryMission)
		{
			return SectorMapIcon.StoryMissionIcon;
		}
		if (this.hasLandoMission)
		{
			return SectorMapIcon.LandoMissionIcon;
		}
		if (this.hasSideMission)
		{
			return SectorMapIcon.SideMissionIcon;
		}
		return SectorMapIcon.DEFAULT_ICON;
	}

	// Token: 0x06003956 RID: 14678 RVA: 0x001439F0 File Offset: 0x00141BF0
	public SectorMapIcon GetBattleIcon()
	{
		if (this.hasBattleOpportunity)
		{
			return SectorMapIcon.BattleOpportunityIcon;
		}
		if (this.hasBattleMission)
		{
			return SectorMapIcon.BattleMissionIcon;
		}
		return SectorMapIcon.DEFAULT_ICON;
	}

	// Token: 0x06003957 RID: 14679 RVA: 0x00143A1C File Offset: 0x00141C1C
	public SectorMapIcon GetForceIcon_1()
	{
		switch (this.forceMissionType)
		{
		case SectorMapContentForceIconType.LIGHT:
			return SectorMapIcon.LightSideMissionIcon;
		case SectorMapContentForceIconType.DARK:
		case SectorMapContentForceIconType.LIGHT_AND_DARK:
			return SectorMapIcon.DarkSideMissionIcon;
		case SectorMapContentForceIconType.NEUTRAL:
			return SectorMapIcon.ForceNeutralMissionIcon;
		default:
			return SectorMapIcon.DEFAULT_ICON;
		}
	}

	// Token: 0x06003958 RID: 14680 RVA: 0x00143A64 File Offset: 0x00141C64
	public SectorMapIcon GetForceIcon_2()
	{
		SectorMapContentForceIconType sectorMapContentForceIconType = this.forceMissionType;
		if (sectorMapContentForceIconType != SectorMapContentForceIconType.LIGHT_AND_DARK)
		{
			return SectorMapIcon.DEFAULT_ICON;
		}
		return SectorMapIcon.LightSideMissionIcon;
	}

	// Token: 0x06003959 RID: 14681 RVA: 0x00143A90 File Offset: 0x00141C90
	public int GetSortOrder()
	{
		if (this.hasOpportunity || this.hasCartelOpportunity || this.hasBattleOpportunity || this.hasImperialOpportunity)
		{
			return 0;
		}
		if (this.hasStoryMission)
		{
			return 1;
		}
		if (this.HasForceMission)
		{
			return 2;
		}
		if (this.hasLandoMission || this.hasSideMission)
		{
			return 3;
		}
		return int.MaxValue;
	}

	// Token: 0x0600395A RID: 14682 RVA: 0x00143B04 File Offset: 0x00141D04
	public void FillFromQuestLine(QuestLine line)
	{
		QuestLine.eType eType = (!(line != null)) ? QuestLine.eType.Unknown : line.Type;
		QuestLine.eDisplayType eDisplayType = (!(line != null)) ? QuestLine.eDisplayType.Unknown : line.DisplayType;
		if (eType == QuestLine.eType.Opportunity)
		{
			FusionOpportunityManager manager = Hub.Instance.GetManager<FusionOpportunityManager>();
			ActiveFusionOpportunity activeFusionOpportunity = null;
			if (manager != null && manager.ActiveOpportunitiesByQuestLine.TryGetValue(line, out activeFusionOpportunity) && activeFusionOpportunity != null)
			{
				if (activeFusionOpportunity.Opportunity.Category == eOpportunityCategory.Imperial)
				{
					this.hasImperialOpportunity = true;
				}
				if (activeFusionOpportunity.Opportunity.Category == eOpportunityCategory.Cartel)
				{
					this.hasCartelOpportunity = true;
				}
				else if (activeFusionOpportunity.Opportunity.Category == eOpportunityCategory.Battle)
				{
					this.hasBattleOpportunity = true;
				}
				else
				{
					this.hasOpportunity = true;
				}
			}
		}
		else if (eType == QuestLine.eType.Main)
		{
			this.hasStoryMission = true;
		}
		else if (eType == QuestLine.eType.ForceLight)
		{
			if (this.forceMissionType == SectorMapContentForceIconType.DARK)
			{
				this.forceMissionType = SectorMapContentForceIconType.LIGHT_AND_DARK;
			}
			else if (this.forceMissionType == SectorMapContentForceIconType.NONE)
			{
				this.forceMissionType = SectorMapContentForceIconType.LIGHT;
			}
		}
		else if (eType == QuestLine.eType.ForceDark)
		{
			if (this.forceMissionType == SectorMapContentForceIconType.LIGHT)
			{
				this.forceMissionType = SectorMapContentForceIconType.LIGHT_AND_DARK;
			}
			else if (this.forceMissionType == SectorMapContentForceIconType.NONE)
			{
				this.forceMissionType = SectorMapContentForceIconType.DARK;
			}
		}
		else if (eType == QuestLine.eType.ForceNeutral)
		{
			this.forceMissionType = SectorMapContentForceIconType.NEUTRAL;
		}
		else if (eType == QuestLine.eType.Side || eType == QuestLine.eType.Daily)
		{
			if (eDisplayType == QuestLine.eDisplayType.Lando)
			{
				this.hasLandoMission = true;
			}
			else
			{
				this.hasSideMission = true;
			}
		}
		else if (eType == QuestLine.eType.Battle)
		{
			this.hasBattleMission = true;
		}
	}

	// Token: 0x0400427C RID: 17020
	public bool hasImperialOpportunity;

	// Token: 0x0400427D RID: 17021
	public bool hasOpportunity;

	// Token: 0x0400427E RID: 17022
	public bool hasStoryMission;

	// Token: 0x0400427F RID: 17023
	public bool hasCartelOpportunity;

	// Token: 0x04004280 RID: 17024
	public bool hasSideMission;

	// Token: 0x04004281 RID: 17025
	public bool hasLandoMission;

	// Token: 0x04004282 RID: 17026
	public bool hasBattleOpportunity;

	// Token: 0x04004283 RID: 17027
	public bool hasBattleMission;

	// Token: 0x04004284 RID: 17028
	public SectorMapContentForceIconType forceMissionType;
}

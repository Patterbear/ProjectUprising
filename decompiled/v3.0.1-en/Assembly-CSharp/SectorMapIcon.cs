using System;
using UnityEngine;

// Token: 0x020007B6 RID: 1974
public struct SectorMapIcon
{
	// Token: 0x170007A4 RID: 1956
	// (get) Token: 0x0600395B RID: 14683 RVA: 0x00143CA4 File Offset: 0x00141EA4
	public bool IsValid
	{
		get
		{
			return !string.IsNullOrEmpty(this.icon);
		}
	}

	// Token: 0x170007A5 RID: 1957
	// (get) Token: 0x0600395C RID: 14684 RVA: 0x00143CB4 File Offset: 0x00141EB4
	public static SectorMapIcon ImperialOpportunityIcon
	{
		get
		{
			return new SectorMapIcon
			{
				icon = "SWK_Icon_Imperial",
				color = GlobalUIData.Instance.imperialOpportunityColor,
				text = "ID_Opportunity_Imperial"
			};
		}
	}

	// Token: 0x170007A6 RID: 1958
	// (get) Token: 0x0600395D RID: 14685 RVA: 0x00143CF4 File Offset: 0x00141EF4
	public static SectorMapIcon OpportunityIcon
	{
		get
		{
			return new SectorMapIcon
			{
				icon = "SWK_Icon_Opportunity",
				color = GlobalUIData.Instance.yellowButtonColor,
				text = "ID_UI_QUESTTYPE_OPPORTUNITY"
			};
		}
	}

	// Token: 0x170007A7 RID: 1959
	// (get) Token: 0x0600395E RID: 14686 RVA: 0x00143D34 File Offset: 0x00141F34
	public static SectorMapIcon BattleOpportunityIcon
	{
		get
		{
			return new SectorMapIcon
			{
				icon = "SWK_Icon_Resistance",
				color = GlobalUIData.Instance.yellowButtonColor,
				text = "ID_UI_QUESTTYPE_BATTLEOPPORTUNITY"
			};
		}
	}

	// Token: 0x170007A8 RID: 1960
	// (get) Token: 0x0600395F RID: 14687 RVA: 0x00143D74 File Offset: 0x00141F74
	public static SectorMapIcon BattleMissionIcon
	{
		get
		{
			return new SectorMapIcon
			{
				icon = "SWK_Icon_Resistance",
				color = GlobalUIData.Instance.blueButtonColor,
				text = "ID_UI_QUESTTYPE_BATTLE"
			};
		}
	}

	// Token: 0x170007A9 RID: 1961
	// (get) Token: 0x06003960 RID: 14688 RVA: 0x00143DB4 File Offset: 0x00141FB4
	public static SectorMapIcon CartelOpportunityIcon
	{
		get
		{
			return new SectorMapIcon
			{
				icon = "SWK_Icon_CartelOpportunity",
				color = GlobalUIData.Instance.yellowButtonColor,
				text = "ID_UI_QUESTTYPE_CARTELOPPORTUNITY"
			};
		}
	}

	// Token: 0x170007AA RID: 1962
	// (get) Token: 0x06003961 RID: 14689 RVA: 0x00143DF4 File Offset: 0x00141FF4
	public static SectorMapIcon StoryMissionIcon
	{
		get
		{
			return new SectorMapIcon
			{
				icon = "SWK_Icon_Mission",
				color = GlobalUIData.Instance.yellowButtonColor,
				text = "ID_UI_QUESTTYPE_MAIN"
			};
		}
	}

	// Token: 0x170007AB RID: 1963
	// (get) Token: 0x06003962 RID: 14690 RVA: 0x00143E34 File Offset: 0x00142034
	public static SectorMapIcon LandoMissionIcon
	{
		get
		{
			return new SectorMapIcon
			{
				icon = "SWK_Icon_MissionLando",
				color = Color.magenta,
				text = "ID_UI_QUESTTYPE_LANDO"
			};
		}
	}

	// Token: 0x170007AC RID: 1964
	// (get) Token: 0x06003963 RID: 14691 RVA: 0x00143E70 File Offset: 0x00142070
	public static SectorMapIcon SideMissionIcon
	{
		get
		{
			return new SectorMapIcon
			{
				icon = "SWK_Icon_Mission",
				color = GlobalUIData.Instance.blueButtonColor,
				text = "ID_UI_QUESTTYPE_SIDE"
			};
		}
	}

	// Token: 0x170007AD RID: 1965
	// (get) Token: 0x06003964 RID: 14692 RVA: 0x00143EB0 File Offset: 0x001420B0
	public static SectorMapIcon LightSideMissionIcon
	{
		get
		{
			return new SectorMapIcon
			{
				icon = "SWK_Icon_ForceLight",
				color = GlobalUIData.Instance.yellowButtonColor,
				text = "ID_UI_QUESTTYPE_FORCELIGHT"
			};
		}
	}

	// Token: 0x170007AE RID: 1966
	// (get) Token: 0x06003965 RID: 14693 RVA: 0x00143EF0 File Offset: 0x001420F0
	public static SectorMapIcon DarkSideMissionIcon
	{
		get
		{
			return new SectorMapIcon
			{
				icon = "SWK_Icon_ForceDark",
				color = GlobalUIData.Instance.yellowButtonColor,
				text = "ID_UI_QUESTTYPE_FORCEDARK"
			};
		}
	}

	// Token: 0x170007AF RID: 1967
	// (get) Token: 0x06003966 RID: 14694 RVA: 0x00143F30 File Offset: 0x00142130
	public static SectorMapIcon ForceNeutralMissionIcon
	{
		get
		{
			return new SectorMapIcon
			{
				icon = "SWK_Icon_ForceSaber",
				color = GlobalUIData.Instance.yellowButtonColor,
				text = "ID_UI_QUESTTYPE_FORCENEUTRAL"
			};
		}
	}

	// Token: 0x170007B0 RID: 1968
	// (get) Token: 0x06003967 RID: 14695 RVA: 0x00143F70 File Offset: 0x00142170
	public static SectorMapIcon DEFAULT_ICON
	{
		get
		{
			return new SectorMapIcon
			{
				icon = string.Empty,
				color = Color.white
			};
		}
	}

	// Token: 0x04004285 RID: 17029
	public string icon;

	// Token: 0x04004286 RID: 17030
	public Color color;

	// Token: 0x04004287 RID: 17031
	public string text;
}

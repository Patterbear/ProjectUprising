using System;

// Token: 0x020008DF RID: 2271
public static class SpiritEnumExtensions
{
	// Token: 0x060043EB RID: 17387 RVA: 0x00163B18 File Offset: 0x00161D18
	public static string GetIcon(this SpiritModel.eBackground background)
	{
		switch (background)
		{
		case SpiritModel.eBackground.Imperial:
			return "SWK_Icon_CrewType_Imperial";
		case SpiritModel.eBackground.Diplomatic:
			return "SWK_Icon_CrewType_Diplomatic";
		case SpiritModel.eBackground.Criminal:
			return "SWK_Icon_CrewType_Criminal";
		case SpiritModel.eBackground.Technical:
			return "SWK_Icon_CrewType_Technical";
		case SpiritModel.eBackground.Warfare:
			return "SWK_Icon_CrewType_Warfare";
		default:
			return string.Empty;
		}
	}

	// Token: 0x060043EC RID: 17388 RVA: 0x00163B6C File Offset: 0x00161D6C
	public static string GetPortraitTexture(this SpiritModel.eBackground background)
	{
		switch (background)
		{
		case SpiritModel.eBackground.Imperial:
			return "Bundles/UI/UI_Crew_Portraits/Icon_CrewType_Imperial";
		case SpiritModel.eBackground.Diplomatic:
			return "Bundles/UI/UI_Crew_Portraits/Icon_CrewType_Diplomatic";
		case SpiritModel.eBackground.Criminal:
			return "Bundles/UI/UI_Crew_Portraits/Icon_CrewType_Criminal";
		case SpiritModel.eBackground.Technical:
			return "Bundles/UI/UI_Crew_Portraits/Icon_CrewType_Technical";
		case SpiritModel.eBackground.Warfare:
			return "Bundles/UI/UI_Crew_Portraits/Icon_CrewType_Warfare";
		default:
			return string.Empty;
		}
	}
}

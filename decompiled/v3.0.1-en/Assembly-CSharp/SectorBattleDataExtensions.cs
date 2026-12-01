using System;
using EB.Sparx;

// Token: 0x0200084A RID: 2122
public static class SectorBattleDataExtensions
{
	// Token: 0x06003DB5 RID: 15797 RVA: 0x001503A0 File Offset: 0x0014E5A0
	public static string GetIcon(this eFusionSectorBattleCartelInfluenceLevel influenceLevel)
	{
		switch (influenceLevel)
		{
		case eFusionSectorBattleCartelInfluenceLevel.MinorInfluence:
			return "Bundles/UI/UI_Rewards/Icon_CartelInfluence_1.png";
		case eFusionSectorBattleCartelInfluenceLevel.MajorInfluence:
			return "Bundles/UI/UI_Rewards/Icon_CartelInfluence_3.png";
		case eFusionSectorBattleCartelInfluenceLevel.DominantInfluence:
			return "Bundles/UI/UI_Rewards/Icon_CartelInfluence_2.png";
		case eFusionSectorBattleCartelInfluenceLevel.SystemControl:
			return "Bundles/UI/UI_Rewards/Icon_CartelInfluence_4.png";
		default:
			return string.Empty;
		}
	}
}

using System;

// Token: 0x02000915 RID: 2325
public static class TrophyTypeExtensions
{
	// Token: 0x06004626 RID: 17958 RVA: 0x001690B4 File Offset: 0x001672B4
	public static string GetShardString(this eTrophyType trophyType)
	{
		switch (trophyType)
		{
		case eTrophyType.Traveller1:
			return "Currency/HoloTrophies/Traveller/1";
		case eTrophyType.Explorer1:
			return "Currency/HoloTrophies/Explorer/1";
		case eTrophyType.Gunslinger1:
			return "Currency/HoloTrophies/Gunslinger/1";
		case eTrophyType.Duelist1:
			return "Currency/HoloTrophies/Duelist/1";
		case eTrophyType.Soldier1:
			return "Currency/HoloTrophies/Soldier/1";
		case eTrophyType.Beastslayer1:
			return "Currency/HoloTrophies/Beastslayer/1";
		default:
			return string.Empty;
		}
	}
}

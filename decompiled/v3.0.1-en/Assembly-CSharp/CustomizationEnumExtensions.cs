using System;

// Token: 0x02000614 RID: 1556
public static class CustomizationEnumExtensions
{
	// Token: 0x0600323C RID: 12860 RVA: 0x0011D7B4 File Offset: 0x0011B9B4
	public static string ToString(this eCustomizeType customizationType)
	{
		switch (customizationType)
		{
		case eCustomizeType.Face:
			return "Face";
		case eCustomizeType.Hair:
			return "Hair";
		case eCustomizeType.HairColor:
			return "HairColor";
		case eCustomizeType.SkinColor:
			return "SkinColor";
		case eCustomizeType.Tattoo:
			return "Tattoo";
		case eCustomizeType.TattooColor:
			return "TattooColor";
		case eCustomizeType.Head:
			return "Head";
		default:
		{
			int num = (int)customizationType;
			return num.ToString();
		}
		}
	}
}

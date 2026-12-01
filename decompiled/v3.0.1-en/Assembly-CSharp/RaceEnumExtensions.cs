using System;

// Token: 0x02000722 RID: 1826
public static class RaceEnumExtensions
{
	// Token: 0x060035AE RID: 13742 RVA: 0x0012EE44 File Offset: 0x0012D044
	public static RaceModel GetModel(this eCharacterRace characterRace)
	{
		return RaceCatalog.Instance.GetModel(characterRace.ToString());
	}
}

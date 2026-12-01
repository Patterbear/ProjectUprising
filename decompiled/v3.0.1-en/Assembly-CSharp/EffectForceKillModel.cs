using System;

// Token: 0x0200052C RID: 1324
[EffectModel(typeof(EffectForceKill), "Force Kill", "Immediatelly kills a character removing it from the world. It won't drop any loop or give XP", "4EF5D1")]
[Serializable]
public class EffectForceKillModel : EffectModel
{
	// Token: 0x06002AF7 RID: 10999 RVA: 0x000FCAB4 File Offset: 0x000FACB4
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"inheritDuration",
			"duration",
			"endEvents"
		};
	}

	// Token: 0x06002AF8 RID: 11000 RVA: 0x000FCAD4 File Offset: 0x000FACD4
	public override void SetRequiredParameterValues()
	{
		this.duration = 0f;
	}
}

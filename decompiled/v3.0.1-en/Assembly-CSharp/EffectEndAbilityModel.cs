using System;

// Token: 0x02000527 RID: 1319
[EffectModel(typeof(EffectEndAbility), "End Ability", "Stop this ability. Use this when the sequence of effects should determine when the ability is done casting.", "8F00FF")]
[Serializable]
public class EffectEndAbilityModel : EffectModel
{
	// Token: 0x06002AE9 RID: 10985 RVA: 0x000FC93C File Offset: 0x000FAB3C
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"owner",
			"inheritDuration",
			"duration",
			"endEvents",
			"targetType"
		};
	}

	// Token: 0x06002AEA RID: 10986 RVA: 0x000FC978 File Offset: 0x000FAB78
	public override void SetRequiredParameterValues()
	{
		this.owner = EffectModel.eOwner.Source;
		this.duration = 0f;
	}
}

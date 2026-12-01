using System;

// Token: 0x0200052B RID: 1323
[EffectModel(typeof(EffectFollow), typeof(CharacterComponent), "Follow Target", "Makes the owner follow the target for the given duration. Needs CanMoveWhileCasting to be true.", "34DDDD")]
[Serializable]
public class EffectFollowModel : EffectModel
{
	// Token: 0x06002AF4 RID: 10996 RVA: 0x000FCA8C File Offset: 0x000FAC8C
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"targetType"
		};
	}

	// Token: 0x06002AF5 RID: 10997 RVA: 0x000FCA9C File Offset: 0x000FAC9C
	public override void SetRequiredParameterValues()
	{
		this.targetType = new EffectTargetType(EffectTargetType.eTeamGroup.Ally | EffectTargetType.eTeamGroup.Enemy);
	}
}

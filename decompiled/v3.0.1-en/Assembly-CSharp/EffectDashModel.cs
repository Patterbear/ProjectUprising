using System;

// Token: 0x02000523 RID: 1315
[EffectModel(typeof(EffectDash), typeof(CharacterComponent), "Dash Effect", "Dashes the character to the target location, applying effects to enemies along the way.", "1E90FF")]
[Serializable]
public class EffectDashModel : EffectModel
{
	// Token: 0x06002AE0 RID: 10976 RVA: 0x000FC8A0 File Offset: 0x000FAAA0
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

	// Token: 0x06002AE1 RID: 10977 RVA: 0x000FC8DC File Offset: 0x000FAADC
	public override void SetRequiredParameterValues()
	{
		this.owner = EffectModel.eOwner.Source;
		this.duration = -1f;
	}

	// Token: 0x0400343C RID: 13372
	[Parameter("Dash Speed", "")]
	public float dashSpeed = 60f;

	// Token: 0x0400343D RID: 13373
	[Parameter("Collision Radius", "")]
	public float collisionRadius = 0.7f;

	// Token: 0x0400343E RID: 13374
	[Parameter("Max Victims", "")]
	public int maxVictims = 10;

	// Token: 0x0400343F RID: 13375
	[AutoEditIgnore]
	[Parameter("Source Effect", "")]
	public EffectModel sourceEffect;

	// Token: 0x04003440 RID: 13376
	[Parameter("Effect (applied on enemies on the way)", "")]
	[AutoEditIgnore]
	public EffectModel effect;

	// Token: 0x04003441 RID: 13377
	[AutoEditIgnore]
	[Parameter("Arrival Effect", "")]
	public EffectModel arrivalEffect;
}

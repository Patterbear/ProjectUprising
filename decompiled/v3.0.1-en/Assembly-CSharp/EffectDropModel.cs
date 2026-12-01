using System;
using UnityEngine;

// Token: 0x02000526 RID: 1318
[EffectModel(typeof(EffectDrop), "Effect Drop", "Drops an effect in the environment, at the owner's position, unless Drop At Target is true.", "5D3954")]
[Serializable]
public class EffectDropModel : EffectModel
{
	// Token: 0x06002AE6 RID: 10982 RVA: 0x000FC90C File Offset: 0x000FAB0C
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"inheritDuration",
			"duration"
		};
	}

	// Token: 0x06002AE7 RID: 10983 RVA: 0x000FC924 File Offset: 0x000FAB24
	public override void SetRequiredParameterValues()
	{
		this.duration = 0f;
	}

	// Token: 0x04003447 RID: 13383
	[AutoEditIgnore]
	[Parameter("Effect", "")]
	public EffectModel effect;

	// Token: 0x04003448 RID: 13384
	[Parameter("Drop At Target", "")]
	public bool dropAtTarget;

	// Token: 0x04003449 RID: 13385
	[Parameter("Relative Offset", "")]
	public Vector3 relativeOffset;
}

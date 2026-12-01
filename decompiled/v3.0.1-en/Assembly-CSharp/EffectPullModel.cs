using System;
using UnityEngine;

// Token: 0x0200053B RID: 1339
[EffectModel(typeof(EffectPull), typeof(CharacterComponent), "Pull", "Pulls the character toward the source of this effect.", "1E90FF")]
[Serializable]
public class EffectPullModel : EffectModel
{
	// Token: 0x06002B0F RID: 11023 RVA: 0x000FCD14 File Offset: 0x000FAF14
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"isPassive"
		};
	}

	// Token: 0x040034A7 RID: 13479
	[Parameter("Pull Speed", "")]
	public float pullSpeed = 3f;

	// Token: 0x040034A8 RID: 13480
	[Parameter("Use Time Interpolation", "")]
	public bool pullTimeOverride;

	// Token: 0x040034A9 RID: 13481
	[Parameter("Pull relative offset", "")]
	public Vector3 pullOffset;

	// Token: 0x040034AA RID: 13482
	[Parameter("Ignore Pull Immunity", "")]
	public bool ignorePullImmunity;

	// Token: 0x040034AB RID: 13483
	[Parameter("End Pull At Destination", "")]
	public bool endPullAtDestination;
}

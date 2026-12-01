using System;
using UnityEngine;

// Token: 0x0200052F RID: 1327
[EffectModel(typeof(EffectLeap), typeof(CharacterComponent), "Leap", "Leaps the character to the target location", "1E90FF")]
[Serializable]
public class EffectLeapModel : EffectModel
{
	// Token: 0x06002AFC RID: 11004 RVA: 0x000FCB2C File Offset: 0x000FAD2C
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"owner",
			"targetType"
		};
	}

	// Token: 0x06002AFD RID: 11005 RVA: 0x000FCB44 File Offset: 0x000FAD44
	public override void SetRequiredParameterValues()
	{
		this.owner = EffectModel.eOwner.Source;
	}

	// Token: 0x04003453 RID: 13395
	[Parameter("Wait", "")]
	public float waitTime;

	// Token: 0x04003454 RID: 13396
	[Parameter("Trample", "")]
	public bool trample;

	// Token: 0x04003455 RID: 13397
	[Parameter("Trample Distance", "")]
	public float trampleDistance;

	// Token: 0x04003456 RID: 13398
	[Parameter("Leap relative offset", "")]
	public Vector3 leapOffset;
}

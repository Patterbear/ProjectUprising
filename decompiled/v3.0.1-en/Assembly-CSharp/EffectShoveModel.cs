using System;
using UnityEngine;

// Token: 0x02000542 RID: 1346
[EffectModel(typeof(EffectShove), typeof(CharacterComponent), "Shove Effect", "Shoves a character away from the aggressor agent.", "FF9F05")]
[Serializable]
public class EffectShoveModel : EffectModel
{
	// Token: 0x170005FA RID: 1530
	// (get) Token: 0x06002B1C RID: 11036 RVA: 0x000FCDE0 File Offset: 0x000FAFE0
	public override bool UseDurationFormula
	{
		get
		{
			return true;
		}
	}

	// Token: 0x040034BE RID: 13502
	[Parameter("Shove Speed", "")]
	public float shoveSpeed = 7f;

	// Token: 0x040034BF RID: 13503
	[Parameter("Ignore Shove Immunity", "")]
	public bool ignoreShoveImmunity;

	// Token: 0x040034C0 RID: 13504
	[Parameter("Shove relative offset", "")]
	public Vector3 shoveOffset;

	// Token: 0x040034C1 RID: 13505
	[Parameter("End Shove At Destination", "")]
	public bool endShoveAtDestination;
}

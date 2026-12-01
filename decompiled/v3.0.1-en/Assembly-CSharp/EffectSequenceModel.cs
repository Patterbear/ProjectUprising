using System;
using System.Collections.Generic;

// Token: 0x02000540 RID: 1344
[EffectModel(typeof(EffectSequence), typeof(IEffectReceiverComponent), "Effect Sequence", "A collection of effects that are run in order.", "FF91EB")]
[Serializable]
public class EffectSequenceModel : EffectModel
{
	// Token: 0x06002B17 RID: 11031 RVA: 0x000FCD84 File Offset: 0x000FAF84
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"inheritDuration",
			"duration"
		};
	}

	// Token: 0x06002B18 RID: 11032 RVA: 0x000FCD9C File Offset: 0x000FAF9C
	public override void SetRequiredParameterValues()
	{
		this.duration = -1f;
	}

	// Token: 0x040034BC RID: 13500
	[Parameter("Effects", "")]
	[AutoEditIgnore]
	public List<EffectModel> effects = new List<EffectModel>();
}

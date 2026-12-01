using System;

// Token: 0x02000549 RID: 1353
[EffectModel(typeof(EffectWait), typeof(IEffectReceiverComponent), "Wait", "Wait for a set duration. Use this to time effects in an effect sequence. If Random Duration is set, then the effect will wait a random time between 0 and Duration", "F5C71A")]
[Serializable]
public class EffectWaitModel : EffectModel
{
	// Token: 0x06002B2D RID: 11053 RVA: 0x000FCF80 File Offset: 0x000FB180
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"targetType"
		};
	}

	// Token: 0x040034D1 RID: 13521
	[Parameter("Random Duration", "")]
	public bool isRandomDuration;
}

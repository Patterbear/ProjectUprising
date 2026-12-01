using System;

// Token: 0x02000529 RID: 1321
[EffectModel(typeof(EffectFaceTarget), typeof(CharacterComponent), "Face Target", "Modifies the owner to look towards the casting target position.", "9FC8A8")]
[Serializable]
public class EffectFaceTargetModel : EffectModel
{
	// Token: 0x06002AF0 RID: 10992 RVA: 0x000FCA58 File Offset: 0x000FAC58
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"targetType",
			"owner"
		};
	}

	// Token: 0x06002AF1 RID: 10993 RVA: 0x000FCA70 File Offset: 0x000FAC70
	public override void SetRequiredParameterValues()
	{
		this.owner = EffectModel.eOwner.Source;
	}
}

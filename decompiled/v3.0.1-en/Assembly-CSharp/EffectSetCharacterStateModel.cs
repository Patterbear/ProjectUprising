using System;

// Token: 0x02000541 RID: 1345
[EffectModel(typeof(EffectSetCharacterState), typeof(CharacterComponent), "Set Character State", "Switches the character to the given state", "F5C71A")]
[Serializable]
public class EffectSetCharacterStateModel : EffectModel
{
	// Token: 0x06002B1A RID: 11034 RVA: 0x000FCDB4 File Offset: 0x000FAFB4
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"targetType",
			"endEvents"
		};
	}

	// Token: 0x040034BD RID: 13501
	[Parameter("State", "")]
	public eCharacterState characterState;
}

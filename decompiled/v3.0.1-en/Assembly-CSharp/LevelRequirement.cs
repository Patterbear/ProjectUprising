using System;

// Token: 0x0200030F RID: 783
[SelectionRequirementType(SelectionRequirement.eSelectionRequirementType.Level)]
[Serializable]
public class LevelRequirement : SelectionRequirement
{
	// Token: 0x060019E4 RID: 6628 RVA: 0x000B1A98 File Offset: 0x000AFC98
	public override bool IsMet(CharacterRecord record)
	{
		return false;
	}

	// Token: 0x040014B2 RID: 5298
	public int levelRequired;
}

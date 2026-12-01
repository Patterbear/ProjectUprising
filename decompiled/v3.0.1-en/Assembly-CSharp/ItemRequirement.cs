using System;

// Token: 0x0200030E RID: 782
[SelectionRequirementType(SelectionRequirement.eSelectionRequirementType.Item)]
[Serializable]
public class ItemRequirement : SelectionRequirement
{
	// Token: 0x060019E2 RID: 6626 RVA: 0x000B1A8C File Offset: 0x000AFC8C
	public override bool IsMet(CharacterRecord record)
	{
		return false;
	}

	// Token: 0x040014B1 RID: 5297
	public ItemModel item;
}

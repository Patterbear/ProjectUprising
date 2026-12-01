using System;

// Token: 0x02000310 RID: 784
[SelectionRequirementType(SelectionRequirement.eSelectionRequirementType.Quest)]
[Serializable]
public class QuestRequirement : SelectionRequirement
{
	// Token: 0x060019E6 RID: 6630 RVA: 0x000B1AA4 File Offset: 0x000AFCA4
	public override bool IsMet(CharacterRecord record)
	{
		return false;
	}

	// Token: 0x040014B3 RID: 5299
	public QuestModel quest;
}

using System;

// Token: 0x02000311 RID: 785
[SelectionRequirementType(SelectionRequirement.eSelectionRequirementType.Ability)]
[Serializable]
public class SkillRequirement : SelectionRequirement
{
	// Token: 0x060019E8 RID: 6632 RVA: 0x000B1AB0 File Offset: 0x000AFCB0
	public override bool IsMet(CharacterRecord record)
	{
		return false;
	}

	// Token: 0x040014B4 RID: 5300
	public AbilityModel ability;
}

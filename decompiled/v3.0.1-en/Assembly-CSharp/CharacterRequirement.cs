using System;

// Token: 0x0200030D RID: 781
[SelectionRequirementType(SelectionRequirement.eSelectionRequirementType.Character)]
[Serializable]
public class CharacterRequirement : SelectionRequirement
{
	// Token: 0x060019E0 RID: 6624 RVA: 0x000B1A5C File Offset: 0x000AFC5C
	public override bool IsMet(CharacterRecord record)
	{
		return record.GeneralRecord.CharacterModel.GetId() == this.characterModelID;
	}

	// Token: 0x040014B0 RID: 5296
	public int characterModelID;
}

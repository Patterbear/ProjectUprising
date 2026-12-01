using System;

// Token: 0x0200030A RID: 778
public class SelectionRequirementTypeAttribute : Attribute
{
	// Token: 0x060019D6 RID: 6614 RVA: 0x000B18C8 File Offset: 0x000AFAC8
	public SelectionRequirementTypeAttribute(SelectionRequirement.eSelectionRequirementType type)
	{
		this.Type = type;
	}

	// Token: 0x17000382 RID: 898
	// (get) Token: 0x060019D7 RID: 6615 RVA: 0x000B18D8 File Offset: 0x000AFAD8
	// (set) Token: 0x060019D8 RID: 6616 RVA: 0x000B18E0 File Offset: 0x000AFAE0
	public SelectionRequirement.eSelectionRequirementType Type { get; private set; }
}

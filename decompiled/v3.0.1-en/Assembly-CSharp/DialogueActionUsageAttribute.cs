using System;

// Token: 0x020002E7 RID: 743
[AttributeUsage(AttributeTargets.Class)]
public class DialogueActionUsageAttribute : Attribute
{
	// Token: 0x06001896 RID: 6294 RVA: 0x000A9F74 File Offset: 0x000A8174
	public DialogueActionUsageAttribute(bool isExitAction)
	{
		this.canBeAnExitAction = isExitAction;
	}

	// Token: 0x040013E1 RID: 5089
	public bool canBeAnExitAction;
}

using System;

// Token: 0x02000635 RID: 1589
[AttributeUsage(AttributeTargets.Class)]
public class AbilitySelectionHandlerAttribute : Attribute
{
	// Token: 0x060032E5 RID: 13029 RVA: 0x001224B8 File Offset: 0x001206B8
	public AbilitySelectionHandlerAttribute(eAbilitySelectionHandlers handlerType)
	{
		this.handlerType = handlerType;
	}

	// Token: 0x04003AEE RID: 15086
	public eAbilitySelectionHandlers handlerType;
}

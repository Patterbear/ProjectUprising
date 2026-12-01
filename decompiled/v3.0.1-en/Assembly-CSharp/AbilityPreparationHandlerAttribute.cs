using System;

// Token: 0x02000638 RID: 1592
[AttributeUsage(AttributeTargets.Class)]
public class AbilityPreparationHandlerAttribute : Attribute
{
	// Token: 0x060032E8 RID: 13032 RVA: 0x001224E8 File Offset: 0x001206E8
	public AbilityPreparationHandlerAttribute(eAbilityPreparationHandlers handlerType)
	{
		this.handlerType = handlerType;
	}

	// Token: 0x04003AF1 RID: 15089
	public eAbilityPreparationHandlers handlerType;
}

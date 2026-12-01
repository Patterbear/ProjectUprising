using System;

// Token: 0x02000637 RID: 1591
[AttributeUsage(AttributeTargets.Class)]
public class AbilityAvailabilityHandlerAttribute : Attribute
{
	// Token: 0x060032E7 RID: 13031 RVA: 0x001224D8 File Offset: 0x001206D8
	public AbilityAvailabilityHandlerAttribute(eAbilityAvailabilityHandlers handlerType)
	{
		this.handlerType = handlerType;
	}

	// Token: 0x04003AF0 RID: 15088
	public eAbilityAvailabilityHandlers handlerType;
}

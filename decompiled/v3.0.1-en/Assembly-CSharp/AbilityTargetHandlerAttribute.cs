using System;

// Token: 0x02000636 RID: 1590
[AttributeUsage(AttributeTargets.Class)]
public class AbilityTargetHandlerAttribute : Attribute
{
	// Token: 0x060032E6 RID: 13030 RVA: 0x001224C8 File Offset: 0x001206C8
	public AbilityTargetHandlerAttribute(eAbilityTargetHandlers handlerType)
	{
		this.handlerType = handlerType;
	}

	// Token: 0x04003AEF RID: 15087
	public eAbilityTargetHandlers handlerType;
}

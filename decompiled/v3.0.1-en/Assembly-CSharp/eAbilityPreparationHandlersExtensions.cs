using System;
using System.Collections.Generic;

// Token: 0x0200063A RID: 1594
public static class eAbilityPreparationHandlersExtensions
{
	// Token: 0x060032EA RID: 13034 RVA: 0x001224FC File Offset: 0x001206FC
	public static Type GetAssociatedType(this eAbilityPreparationHandlers thisType)
	{
		if (eAbilityPreparationHandlersExtensions._preparationHandlers == null)
		{
			eAbilityPreparationHandlersExtensions._preparationHandlers = new Dictionary<eAbilityPreparationHandlers, Type>();
			Type[] types = typeof(eAbilityPreparationHandlers).Assembly.GetTypes();
			for (int i = 0; i < types.Length; i++)
			{
				object[] customAttributes = types[i].GetCustomAttributes(typeof(AbilityPreparationHandlerAttribute), false);
				if (customAttributes.Length > 0)
				{
					eAbilityPreparationHandlersExtensions._preparationHandlers[((AbilityPreparationHandlerAttribute)customAttributes[0]).handlerType] = types[i];
				}
			}
		}
		return eAbilityPreparationHandlersExtensions._preparationHandlers[thisType];
	}

	// Token: 0x04003AF4 RID: 15092
	private static Dictionary<eAbilityPreparationHandlers, Type> _preparationHandlers;
}

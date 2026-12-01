using System;
using System.Collections.Generic;

// Token: 0x02000631 RID: 1585
public static class eAbilityAvailabilityHandlersExtensions
{
	// Token: 0x060032DD RID: 13021 RVA: 0x001223E4 File Offset: 0x001205E4
	public static Type GetAssociatedType(this eAbilityAvailabilityHandlers thisType)
	{
		if (eAbilityAvailabilityHandlersExtensions._availabilityHandlers == null)
		{
			eAbilityAvailabilityHandlersExtensions._availabilityHandlers = new Dictionary<eAbilityAvailabilityHandlers, Type>();
			Type[] types = typeof(eAbilityAvailabilityHandlers).Assembly.GetTypes();
			for (int i = 0; i < types.Length; i++)
			{
				object[] customAttributes = types[i].GetCustomAttributes(typeof(AbilityAvailabilityHandlerAttribute), false);
				if (customAttributes.Length > 0)
				{
					eAbilityAvailabilityHandlersExtensions._availabilityHandlers[((AbilityAvailabilityHandlerAttribute)customAttributes[0]).handlerType] = types[i];
				}
			}
		}
		return eAbilityAvailabilityHandlersExtensions._availabilityHandlers[thisType];
	}

	// Token: 0x04003AE7 RID: 15079
	private static Dictionary<eAbilityAvailabilityHandlers, Type> _availabilityHandlers;
}

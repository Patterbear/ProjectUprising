using System;
using System.Collections.Generic;

// Token: 0x0200063D RID: 1597
public static class eAbilitySelectionHandlersExtensions
{
	// Token: 0x060032EE RID: 13038 RVA: 0x00122598 File Offset: 0x00120798
	public static Type GetAssociatedType(this eAbilitySelectionHandlers thisType)
	{
		if (eAbilitySelectionHandlersExtensions._selectionHandlers == null)
		{
			eAbilitySelectionHandlersExtensions._selectionHandlers = new Dictionary<eAbilitySelectionHandlers, Type>();
			Type[] types = typeof(eAbilitySelectionHandlers).Assembly.GetTypes();
			for (int i = 0; i < types.Length; i++)
			{
				object[] customAttributes = types[i].GetCustomAttributes(typeof(AbilitySelectionHandlerAttribute), false);
				if (customAttributes.Length > 0)
				{
					eAbilitySelectionHandlersExtensions._selectionHandlers[((AbilitySelectionHandlerAttribute)customAttributes[0]).handlerType] = types[i];
				}
			}
		}
		return eAbilitySelectionHandlersExtensions._selectionHandlers[thisType];
	}

	// Token: 0x04003AF9 RID: 15097
	private static Dictionary<eAbilitySelectionHandlers, Type> _selectionHandlers;
}

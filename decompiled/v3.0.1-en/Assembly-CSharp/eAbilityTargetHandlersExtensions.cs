using System;
using System.Collections.Generic;

// Token: 0x02000640 RID: 1600
public static class eAbilityTargetHandlersExtensions
{
	// Token: 0x060032F2 RID: 13042 RVA: 0x00122634 File Offset: 0x00120834
	public static Type GetAssociatedType(this eAbilityTargetHandlers thisType)
	{
		if (eAbilityTargetHandlersExtensions._targetHandlers == null)
		{
			eAbilityTargetHandlersExtensions._targetHandlers = new Dictionary<eAbilityTargetHandlers, Type>();
			Type[] types = typeof(eAbilityTargetHandlers).Assembly.GetTypes();
			for (int i = 0; i < types.Length; i++)
			{
				object[] customAttributes = types[i].GetCustomAttributes(typeof(AbilityTargetHandlerAttribute), false);
				if (customAttributes.Length > 0)
				{
					eAbilityTargetHandlersExtensions._targetHandlers[((AbilityTargetHandlerAttribute)customAttributes[0]).handlerType] = types[i];
				}
			}
		}
		return eAbilityTargetHandlersExtensions._targetHandlers[thisType];
	}

	// Token: 0x04003AFE RID: 15102
	private static Dictionary<eAbilityTargetHandlers, Type> _targetHandlers;
}

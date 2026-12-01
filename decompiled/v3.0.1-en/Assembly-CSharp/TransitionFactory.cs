using System;
using UnityEngine;

// Token: 0x020007D2 RID: 2002
public class TransitionFactory
{
	// Token: 0x060039ED RID: 14829 RVA: 0x001462C4 File Offset: 0x001444C4
	public static TransitionModel CreateWipeTransitionModel()
	{
		if (PerformanceManager.WipeTransitionEnabled)
		{
			return new WipeTransitionModel();
		}
		return new InstantTransitionModel();
	}

	// Token: 0x060039EE RID: 14830 RVA: 0x001462DC File Offset: 0x001444DC
	public static TransitionUIController CreateWipeTransition(WipeTransitionUIController.eDirection _direction, GameObject uiToLoad)
	{
		if (PerformanceManager.WipeTransitionEnabled)
		{
			return TransitionUIController.ShowTransition(new WipeTransitionModel(_direction, uiToLoad));
		}
		return TransitionUIController.ShowTransition(new InstantTransitionModel(uiToLoad));
	}

	// Token: 0x060039EF RID: 14831 RVA: 0x0014630C File Offset: 0x0014450C
	public static TransitionUIController CreateWipeTransition(WipeTransitionUIController.eDirection _direction, string uiToLoad)
	{
		if (PerformanceManager.WipeTransitionEnabled)
		{
			return TransitionUIController.ShowTransition(new WipeTransitionModel(_direction, uiToLoad));
		}
		return TransitionUIController.ShowTransition(new InstantTransitionModel(uiToLoad));
	}
}

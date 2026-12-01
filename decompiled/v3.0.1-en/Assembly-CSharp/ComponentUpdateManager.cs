using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200037C RID: 892
public static class ComponentUpdateManager
{
	// Token: 0x06001F8C RID: 8076 RVA: 0x000CAE84 File Offset: 0x000C9084
	public static Coroutine StartUpdate(MonoBehaviour component, Action update, int numPerSecond)
	{
		return ComponentUpdateManager.StartUpdate(component, update, 1f / (float)numPerSecond);
	}

	// Token: 0x06001F8D RID: 8077 RVA: 0x000CAE98 File Offset: 0x000C9098
	public static Coroutine StartUpdate(MonoBehaviour component, Action update, float delay)
	{
		return component.StartCoroutine(ComponentUpdateManager.InternalCoroutine(delay, update));
	}

	// Token: 0x06001F8E RID: 8078 RVA: 0x000CAEA8 File Offset: 0x000C90A8
	private static IEnumerator InternalCoroutine(float delay, Action update)
	{
		WaitForSeconds wait = new WaitForSeconds(delay);
		for (;;)
		{
			yield return wait;
			update();
		}
		yield break;
	}
}

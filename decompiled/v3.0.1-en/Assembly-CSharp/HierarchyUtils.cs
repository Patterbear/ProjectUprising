using System;
using System.Text;
using UnityEngine;

// Token: 0x020004D9 RID: 1241
public class HierarchyUtils
{
	// Token: 0x060028C3 RID: 10435 RVA: 0x000F09C4 File Offset: 0x000EEBC4
	public static T GetComponentInParent<T>(Transform go) where T : Component
	{
		if (go == null || go.parent == null)
		{
			return (T)((object)null);
		}
		T component = go.parent.GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		return HierarchyUtils.GetComponentInParent<T>(go.parent);
	}

	// Token: 0x060028C4 RID: 10436 RVA: 0x000F0A20 File Offset: 0x000EEC20
	public static string GetTransformPath(Transform t, char separator = '/')
	{
		StringBuilder stringBuilder = new StringBuilder(t.name);
		Transform transform = t;
		while (transform.parent != null)
		{
			stringBuilder.Insert(0, separator);
			stringBuilder.Insert(0, transform.parent.name);
			transform = transform.parent;
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060028C5 RID: 10437 RVA: 0x000F0A7C File Offset: 0x000EEC7C
	public static string GetGameObjectPath(GameObject go, char separator = '/')
	{
		if (go != null)
		{
			return HierarchyUtils.GetTransformPath(go.transform, '/');
		}
		return string.Empty;
	}

	// Token: 0x060028C6 RID: 10438 RVA: 0x000F0AA0 File Offset: 0x000EECA0
	public static int IndexOfChild(Transform parent, Transform child)
	{
		for (int i = 0; i < parent.childCount; i++)
		{
			if (parent.GetChild(i) == child)
			{
				return i;
			}
		}
		return -1;
	}
}

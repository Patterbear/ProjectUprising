using System;
using EB;
using UnityEngine;

// Token: 0x02000B28 RID: 2856
public static class NGUIExtensions
{
	// Token: 0x0600576C RID: 22380 RVA: 0x001C2594 File Offset: 0x001C0794
	public static void MakeAllDisplayLinesInvisible(this UIGrid grid)
	{
		for (int i = 0; i < grid.transform.childCount; i++)
		{
			NGUITools.SetActive(grid.transform.GetChild(i).gameObject, false);
		}
	}

	// Token: 0x0600576D RID: 22381 RVA: 0x001C25D4 File Offset: 0x001C07D4
	public static void RepositionToElement(this UIGrid grid, int index)
	{
		grid.Reposition();
		if (index <= 0)
		{
			return;
		}
		UIScrollView sv = grid.gameObject.GetComponentInParent<UIScrollView>();
		if (null == sv)
		{
			return;
		}
		sv.ResetPosition();
		if (sv.canMoveVertically)
		{
			Vector4 v = sv.transform.localPosition;
			v.y += (float)index * grid.cellHeight;
			sv.transform.localPosition = v;
		}
		if (sv.canMoveHorizontally)
		{
			Vector4 v2 = sv.transform.localPosition;
			v2.x += (float)index * grid.cellWidth;
			sv.transform.localPosition = v2;
		}
		Coroutines.NextFrame(delegate
		{
			if (sv == null)
			{
				return;
			}
			sv.RestrictWithinBounds();
		});
	}

	// Token: 0x0600576E RID: 22382 RVA: 0x001C26DC File Offset: 0x001C08DC
	public static T GetOrCreateDisplayLine<T>(this UIGrid grid, int lineNumber, GameObject loadedLinePrefab) where T : MonoBehaviour
	{
		T displayLine = grid.GetDisplayLine(lineNumber);
		if (null != displayLine)
		{
			return displayLine;
		}
		return grid.CreateDisplayLine(loadedLinePrefab);
	}

	// Token: 0x0600576F RID: 22383 RVA: 0x001C270C File Offset: 0x001C090C
	public static T GetDisplayLine<T>(this UIGrid grid, int lineNumber) where T : MonoBehaviour
	{
		if (lineNumber < grid.transform.childCount)
		{
			T component = grid.transform.GetChild(lineNumber).GetComponent<T>();
			if (null != component)
			{
				NGUITools.SetActive(component.gameObject, true);
			}
			return component;
		}
		return (T)((object)null);
	}

	// Token: 0x06005770 RID: 22384 RVA: 0x001C2768 File Offset: 0x001C0968
	public static T CreateDisplayLine<T>(this UIGrid grid, GameObject loadedLinePrefab) where T : MonoBehaviour
	{
		if (null != loadedLinePrefab)
		{
			T component = NGUITools.AddChild(grid.gameObject, loadedLinePrefab).GetComponent<T>();
			if (null != component)
			{
				NGUITools.SetActive(component.gameObject, true);
			}
			return component;
		}
		return (T)((object)null);
	}

	// Token: 0x06005771 RID: 22385 RVA: 0x001C27C0 File Offset: 0x001C09C0
	private static void RestrictWithinBounds(this UIScrollView sv)
	{
		sv.InvalidateBounds();
		sv.RestrictWithinBounds(true, sv.canMoveHorizontally, sv.canMoveVertically);
	}
}

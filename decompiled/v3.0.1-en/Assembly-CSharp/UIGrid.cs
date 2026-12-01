using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200010A RID: 266
[AddComponentMenu("NGUI/Interaction/Grid")]
public class UIGrid : UIWidgetContainer
{
	// Token: 0x170000DF RID: 223
	// (set) Token: 0x0600094A RID: 2378 RVA: 0x00053FA4 File Offset: 0x000521A4
	public bool repositionNow
	{
		set
		{
			if (value)
			{
				this.mReposition = true;
				base.enabled = true;
			}
		}
	}

	// Token: 0x0600094B RID: 2379 RVA: 0x00053FBC File Offset: 0x000521BC
	public List<Transform> GetChildList()
	{
		Transform transform = base.transform;
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (!this.hideInactive || (child && NGUITools.GetActive(child.gameObject)))
			{
				list.Add(child);
			}
		}
		if (this.sorting != UIGrid.Sorting.None)
		{
			if (this.sorting == UIGrid.Sorting.Alphabetic)
			{
				list.Sort(new Comparison<Transform>(UIGrid.SortByName));
			}
			else if (this.sorting == UIGrid.Sorting.Horizontal)
			{
				list.Sort(new Comparison<Transform>(UIGrid.SortHorizontal));
			}
			else if (this.sorting == UIGrid.Sorting.Vertical)
			{
				list.Sort(new Comparison<Transform>(UIGrid.SortVertical));
			}
			else if (this.onCustomSort != null)
			{
				list.Sort(this.onCustomSort);
			}
			else
			{
				this.Sort(list);
			}
		}
		return list;
	}

	// Token: 0x0600094C RID: 2380 RVA: 0x000540BC File Offset: 0x000522BC
	public Transform GetChild(int index)
	{
		List<Transform> childList = this.GetChildList();
		return (index >= childList.Count) ? null : childList[index];
	}

	// Token: 0x0600094D RID: 2381 RVA: 0x000540EC File Offset: 0x000522EC
	public int GetIndex(Transform trans)
	{
		return this.GetChildList().IndexOf(trans);
	}

	// Token: 0x0600094E RID: 2382 RVA: 0x000540FC File Offset: 0x000522FC
	public void AddChild(Transform trans)
	{
		this.AddChild(trans, true);
	}

	// Token: 0x0600094F RID: 2383 RVA: 0x00054108 File Offset: 0x00052308
	public void AddChild(Transform trans, bool sort)
	{
		if (trans != null)
		{
			trans.parent = base.transform;
			this.ResetPosition(this.GetChildList());
		}
	}

	// Token: 0x06000950 RID: 2384 RVA: 0x0005413C File Offset: 0x0005233C
	public bool RemoveChild(Transform t)
	{
		List<Transform> childList = this.GetChildList();
		if (childList.Remove(t))
		{
			this.ResetPosition(childList);
			return true;
		}
		return false;
	}

	// Token: 0x06000951 RID: 2385 RVA: 0x00054168 File Offset: 0x00052368
	protected virtual void Init()
	{
		this.mInitDone = true;
		this.mPanel = NGUITools.FindInParents<UIPanel>(base.gameObject);
	}

	// Token: 0x06000952 RID: 2386 RVA: 0x00054184 File Offset: 0x00052384
	protected virtual void Start()
	{
		if (!this.mInitDone)
		{
			this.Init();
		}
		bool flag = this.animateSmoothly;
		this.animateSmoothly = false;
		this.Reposition();
		this.animateSmoothly = flag;
		base.enabled = false;
	}

	// Token: 0x06000953 RID: 2387 RVA: 0x000541C4 File Offset: 0x000523C4
	protected virtual void Update()
	{
		if (this.mReposition)
		{
			this.Reposition();
		}
		base.enabled = false;
	}

	// Token: 0x06000954 RID: 2388 RVA: 0x000541E0 File Offset: 0x000523E0
	private void OnValidate()
	{
		if (!Application.isPlaying && NGUITools.GetActive(this))
		{
			this.Reposition();
		}
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x00054200 File Offset: 0x00052400
	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x00054214 File Offset: 0x00052414
	public static int SortHorizontal(Transform a, Transform b)
	{
		return a.localPosition.x.CompareTo(b.localPosition.x);
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x00054244 File Offset: 0x00052444
	public static int SortVertical(Transform a, Transform b)
	{
		return b.localPosition.y.CompareTo(a.localPosition.y);
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x00054274 File Offset: 0x00052474
	protected virtual void Sort(List<Transform> list)
	{
	}

	// Token: 0x06000959 RID: 2393 RVA: 0x00054278 File Offset: 0x00052478
	[ContextMenu("Execute")]
	public virtual void Reposition()
	{
		if (Application.isPlaying && !this.mInitDone && NGUITools.GetActive(this))
		{
			this.mReposition = true;
			return;
		}
		if (this.sorted)
		{
			this.sorted = false;
			if (this.sorting == UIGrid.Sorting.None)
			{
				this.sorting = UIGrid.Sorting.Alphabetic;
			}
			NGUITools.SetDirty(this);
		}
		if (!this.mInitDone)
		{
			this.Init();
		}
		List<Transform> childList = this.GetChildList();
		this.ResetPosition(childList);
		if (this.keepWithinPanel)
		{
			this.ConstrainWithinPanel();
		}
		if (this.onReposition != null)
		{
			this.onReposition();
		}
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x00054320 File Offset: 0x00052520
	public void ConstrainWithinPanel()
	{
		if (this.mPanel != null)
		{
			this.mPanel.ConstrainTargetToBounds(base.transform, true);
			UIScrollView component = this.mPanel.GetComponent<UIScrollView>();
			if (component != null)
			{
				component.UpdateScrollbars(true);
			}
		}
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x00054370 File Offset: 0x00052570
	protected void ResetPosition(List<Transform> list)
	{
		this.mReposition = false;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		Transform transform = base.transform;
		int i = 0;
		int count = list.Count;
		while (i < count)
		{
			Transform transform2 = list[i];
			float z = transform2.localPosition.z;
			Vector3 vector = (this.arrangement != UIGrid.Arrangement.Horizontal) ? new Vector3(this.cellWidth * (float)num2, -this.cellHeight * (float)num, z) : new Vector3(this.cellWidth * (float)num, -this.cellHeight * (float)num2, z);
			if (this.animateSmoothly && Application.isPlaying)
			{
				SpringPosition springPosition = SpringPosition.Begin(transform2.gameObject, vector, 15f);
				springPosition.updateScrollView = true;
				springPosition.ignoreTimeScale = true;
			}
			else
			{
				transform2.localPosition = vector;
			}
			num3 = Mathf.Max(num3, num);
			num4 = Mathf.Max(num4, num2);
			if (++num >= this.maxPerLine && this.maxPerLine > 0)
			{
				num = 0;
				num2++;
			}
			i++;
		}
		if (this.pivot != UIWidget.Pivot.TopLeft)
		{
			Vector2 pivotOffset = NGUIMath.GetPivotOffset(this.pivot);
			float num5;
			float num6;
			if (this.arrangement == UIGrid.Arrangement.Horizontal)
			{
				num5 = Mathf.Lerp(0f, (float)num3 * this.cellWidth, pivotOffset.x);
				num6 = Mathf.Lerp((float)(-(float)num4) * this.cellHeight, 0f, pivotOffset.y);
			}
			else
			{
				num5 = Mathf.Lerp(0f, (float)num4 * this.cellWidth, pivotOffset.x);
				num6 = Mathf.Lerp((float)(-(float)num3) * this.cellHeight, 0f, pivotOffset.y);
			}
			for (int j = 0; j < transform.childCount; j++)
			{
				Transform child = transform.GetChild(j);
				SpringPosition component = child.GetComponent<SpringPosition>();
				if (component != null)
				{
					SpringPosition springPosition2 = component;
					springPosition2.target.x = springPosition2.target.x - num5;
					SpringPosition springPosition3 = component;
					springPosition3.target.y = springPosition3.target.y - num6;
				}
				else
				{
					Vector3 localPosition = child.localPosition;
					localPosition.x -= num5;
					localPosition.y -= num6;
					child.localPosition = localPosition;
				}
			}
		}
	}

	// Token: 0x0400075B RID: 1883
	public UIGrid.Arrangement arrangement;

	// Token: 0x0400075C RID: 1884
	public UIGrid.Sorting sorting;

	// Token: 0x0400075D RID: 1885
	public UIWidget.Pivot pivot;

	// Token: 0x0400075E RID: 1886
	public int maxPerLine;

	// Token: 0x0400075F RID: 1887
	public float cellWidth = 200f;

	// Token: 0x04000760 RID: 1888
	public float cellHeight = 200f;

	// Token: 0x04000761 RID: 1889
	public bool animateSmoothly;

	// Token: 0x04000762 RID: 1890
	public bool hideInactive = true;

	// Token: 0x04000763 RID: 1891
	public bool keepWithinPanel;

	// Token: 0x04000764 RID: 1892
	public UIGrid.OnReposition onReposition;

	// Token: 0x04000765 RID: 1893
	public Comparison<Transform> onCustomSort;

	// Token: 0x04000766 RID: 1894
	[HideInInspector]
	[SerializeField]
	private bool sorted;

	// Token: 0x04000767 RID: 1895
	protected bool mReposition;

	// Token: 0x04000768 RID: 1896
	protected UIPanel mPanel;

	// Token: 0x04000769 RID: 1897
	protected bool mInitDone;

	// Token: 0x0200010B RID: 267
	public enum Arrangement
	{
		// Token: 0x0400076B RID: 1899
		Horizontal,
		// Token: 0x0400076C RID: 1900
		Vertical
	}

	// Token: 0x0200010C RID: 268
	public enum Sorting
	{
		// Token: 0x0400076E RID: 1902
		None,
		// Token: 0x0400076F RID: 1903
		Alphabetic,
		// Token: 0x04000770 RID: 1904
		Horizontal,
		// Token: 0x04000771 RID: 1905
		Vertical,
		// Token: 0x04000772 RID: 1906
		Custom
	}

	// Token: 0x02000B34 RID: 2868
	// (Invoke) Token: 0x0600580C RID: 22540
	public delegate void OnReposition();
}

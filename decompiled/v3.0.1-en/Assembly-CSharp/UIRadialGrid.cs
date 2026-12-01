using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B19 RID: 2841
[AddComponentMenu("NGUI/Interaction/RadialGrid")]
public class UIRadialGrid : UIWidgetContainer
{
	// Token: 0x17000DCC RID: 3532
	// (set) Token: 0x060056E5 RID: 22245 RVA: 0x001BFBFC File Offset: 0x001BDDFC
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

	// Token: 0x060056E6 RID: 22246 RVA: 0x001BFC14 File Offset: 0x001BDE14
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
		if (this.sorting != UIRadialGrid.Sorting.None)
		{
			if (this.sorting == UIRadialGrid.Sorting.Alphabetic)
			{
				list.Sort(new Comparison<Transform>(UIRadialGrid.SortByName));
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

	// Token: 0x060056E7 RID: 22247 RVA: 0x001BFCCC File Offset: 0x001BDECC
	public Transform GetChild(int index)
	{
		List<Transform> childList = this.GetChildList();
		return (index >= childList.Count) ? null : childList[index];
	}

	// Token: 0x060056E8 RID: 22248 RVA: 0x001BFCFC File Offset: 0x001BDEFC
	public int GetIndex(Transform trans)
	{
		return this.GetChildList().IndexOf(trans);
	}

	// Token: 0x060056E9 RID: 22249 RVA: 0x001BFD0C File Offset: 0x001BDF0C
	public void AddChild(Transform trans)
	{
		this.AddChild(trans, true);
	}

	// Token: 0x060056EA RID: 22250 RVA: 0x001BFD18 File Offset: 0x001BDF18
	public void AddChild(Transform trans, bool sort)
	{
		if (trans != null)
		{
			trans.parent = base.transform;
			this.ResetPosition(this.GetChildList());
		}
	}

	// Token: 0x060056EB RID: 22251 RVA: 0x001BFD4C File Offset: 0x001BDF4C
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

	// Token: 0x060056EC RID: 22252 RVA: 0x001BFD78 File Offset: 0x001BDF78
	protected virtual void Init()
	{
		this.mInitDone = true;
		this.mPanel = NGUITools.FindInParents<UIPanel>(base.gameObject);
	}

	// Token: 0x060056ED RID: 22253 RVA: 0x001BFD94 File Offset: 0x001BDF94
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

	// Token: 0x060056EE RID: 22254 RVA: 0x001BFDD4 File Offset: 0x001BDFD4
	protected virtual void Update()
	{
		if (this.mReposition)
		{
			this.Reposition();
		}
		base.enabled = false;
	}

	// Token: 0x060056EF RID: 22255 RVA: 0x001BFDF0 File Offset: 0x001BDFF0
	private void OnValidate()
	{
		if (!Application.isPlaying && NGUITools.GetActive(this))
		{
			this.Reposition();
		}
	}

	// Token: 0x060056F0 RID: 22256 RVA: 0x001BFE10 File Offset: 0x001BE010
	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	// Token: 0x060056F1 RID: 22257 RVA: 0x001BFE24 File Offset: 0x001BE024
	protected virtual void Sort(List<Transform> list)
	{
	}

	// Token: 0x060056F2 RID: 22258 RVA: 0x001BFE28 File Offset: 0x001BE028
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
			if (this.sorting == UIRadialGrid.Sorting.None)
			{
				this.sorting = UIRadialGrid.Sorting.Alphabetic;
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

	// Token: 0x060056F3 RID: 22259 RVA: 0x001BFED0 File Offset: 0x001BE0D0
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

	// Token: 0x060056F4 RID: 22260 RVA: 0x001BFF20 File Offset: 0x001BE120
	protected void ResetPosition(List<Transform> list)
	{
		this.mReposition = false;
		int count = list.Count;
		float num = (this.arrangement != UIRadialGrid.Arrangement.Clockwise) ? (-6.2831855f / (float)count) : (6.2831855f / (float)count);
		float num2 = 0f;
		switch (this.anchor)
		{
		case UIRadialGrid.FlatAnchor.Top:
			num2 = 0f;
			break;
		case UIRadialGrid.FlatAnchor.Left:
			num2 = -1.5707964f;
			break;
		case UIRadialGrid.FlatAnchor.Right:
			num2 = 1.5707964f;
			break;
		case UIRadialGrid.FlatAnchor.Bottom:
			num2 = 3.1415927f;
			break;
		}
		num2 -= num / 2f;
		for (int i = 0; i < count; i++)
		{
			Transform transform = list[i];
			float z = transform.localPosition.z;
			Vector3 vector;
			if (i == 0 && count == 1)
			{
				vector = new Vector3(0f, 0f, z);
			}
			else
			{
				float num3 = (this.offsetType != UIRadialGrid.OffsetType.Radius) ? ((count != 2) ? (this.offset * Mathf.Sin((3.1415927f - Mathf.Abs(num)) / 2f) / Mathf.Sin(Mathf.Abs(num))) : (this.offset / 2f)) : this.offset;
				float f = num2 + (float)i * num;
				vector = new Vector3(Mathf.Sin(f) * num3, Mathf.Cos(f) * num3, z);
			}
			if (this.animateSmoothly && Application.isPlaying)
			{
				SpringPosition springPosition = SpringPosition.Begin(transform.gameObject, vector, 15f);
				springPosition.updateScrollView = true;
				springPosition.ignoreTimeScale = true;
			}
			else
			{
				transform.localPosition = vector;
			}
		}
	}

	// Token: 0x04005B9C RID: 23452
	public UIRadialGrid.Arrangement arrangement;

	// Token: 0x04005B9D RID: 23453
	public UIRadialGrid.Sorting sorting;

	// Token: 0x04005B9E RID: 23454
	public UIRadialGrid.FlatAnchor anchor;

	// Token: 0x04005B9F RID: 23455
	public UIRadialGrid.OffsetType offsetType;

	// Token: 0x04005BA0 RID: 23456
	public float offset = 100f;

	// Token: 0x04005BA1 RID: 23457
	public bool animateSmoothly;

	// Token: 0x04005BA2 RID: 23458
	public bool hideInactive = true;

	// Token: 0x04005BA3 RID: 23459
	public bool keepWithinPanel;

	// Token: 0x04005BA4 RID: 23460
	public UIRadialGrid.OnReposition onReposition;

	// Token: 0x04005BA5 RID: 23461
	public Comparison<Transform> onCustomSort;

	// Token: 0x04005BA6 RID: 23462
	[HideInInspector]
	[SerializeField]
	private bool sorted;

	// Token: 0x04005BA7 RID: 23463
	protected bool mReposition;

	// Token: 0x04005BA8 RID: 23464
	protected UIPanel mPanel;

	// Token: 0x04005BA9 RID: 23465
	protected bool mInitDone;

	// Token: 0x02000B1A RID: 2842
	public enum Arrangement
	{
		// Token: 0x04005BAB RID: 23467
		Clockwise,
		// Token: 0x04005BAC RID: 23468
		CounterClockwise
	}

	// Token: 0x02000B1B RID: 2843
	public enum Sorting
	{
		// Token: 0x04005BAE RID: 23470
		None,
		// Token: 0x04005BAF RID: 23471
		Alphabetic,
		// Token: 0x04005BB0 RID: 23472
		Custom
	}

	// Token: 0x02000B1C RID: 2844
	public enum FlatAnchor
	{
		// Token: 0x04005BB2 RID: 23474
		Top,
		// Token: 0x04005BB3 RID: 23475
		Left,
		// Token: 0x04005BB4 RID: 23476
		Right,
		// Token: 0x04005BB5 RID: 23477
		Bottom
	}

	// Token: 0x02000B1D RID: 2845
	public enum OffsetType
	{
		// Token: 0x04005BB7 RID: 23479
		Radius,
		// Token: 0x04005BB8 RID: 23480
		SeparationAmount
	}

	// Token: 0x02000BB2 RID: 2994
	// (Invoke) Token: 0x06005A04 RID: 23044
	public delegate void OnReposition();
}

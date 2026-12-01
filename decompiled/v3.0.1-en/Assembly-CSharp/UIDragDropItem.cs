using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000100 RID: 256
[AddComponentMenu("NGUI/Interaction/Drag and Drop Item")]
public class UIDragDropItem : MonoBehaviour
{
	// Token: 0x06000907 RID: 2311 RVA: 0x000522E4 File Offset: 0x000504E4
	protected virtual void Start()
	{
		this.mTrans = base.transform;
		this.mCollider = base.GetComponent<Collider>();
		this.mCollider2D = base.GetComponent<Collider2D>();
		this.mButton = base.GetComponent<UIButton>();
		this.mDragScrollView = base.GetComponent<UIDragScrollView>();
	}

	// Token: 0x06000908 RID: 2312 RVA: 0x00052330 File Offset: 0x00050530
	private void OnPress(bool isPressed)
	{
		if (isPressed)
		{
			this.mPressTime = RealTime.time;
		}
	}

	// Token: 0x06000909 RID: 2313 RVA: 0x00052344 File Offset: 0x00050544
	protected virtual void OnDragStart()
	{
		if (!base.enabled || this.mTouchID != -2147483648)
		{
			return;
		}
		if (this.restriction != UIDragDropItem.Restriction.None)
		{
			if (this.restriction == UIDragDropItem.Restriction.Horizontal)
			{
				Vector2 totalDelta = UICamera.currentTouch.totalDelta;
				float num = Mathf.Abs(Vector2.Angle(Vector2.right, totalDelta));
				num = Mathf.Min(num, 180f - num);
				if (num > this.maxAngle)
				{
					return;
				}
			}
			else if (this.restriction == UIDragDropItem.Restriction.Vertical)
			{
				Vector2 totalDelta2 = UICamera.currentTouch.totalDelta;
				float num2 = Mathf.Abs(Vector2.Angle(Vector2.up, totalDelta2));
				num2 = Mathf.Min(num2, 180f - num2);
				if (num2 > this.maxAngle)
				{
					return;
				}
			}
			else if (this.restriction == UIDragDropItem.Restriction.PressAndHold && this.mPressTime + this.pressAndHoldDelay > RealTime.time)
			{
				return;
			}
		}
		if (this.cloneOnDrag)
		{
			GameObject gameObject = NGUITools.AddChild(base.transform.parent.gameObject, base.gameObject);
			gameObject.transform.localPosition = base.transform.localPosition;
			gameObject.transform.localRotation = base.transform.localRotation;
			gameObject.transform.localScale = base.transform.localScale;
			UIButtonColor component = gameObject.GetComponent<UIButtonColor>();
			if (component != null)
			{
				component.defaultColor = base.GetComponent<UIButtonColor>().defaultColor;
			}
			UICamera.currentTouch.dragged = gameObject;
			UIDragDropItem component2 = gameObject.GetComponent<UIDragDropItem>();
			component2.Start();
			component2.OnDragDropStart();
			if (this.mClone != null)
			{
				UnityEngine.Object.Destroy(this.mClone.gameObject);
			}
			this.mClone = gameObject;
		}
		else
		{
			this.OnDragDropStart();
		}
	}

	// Token: 0x0600090A RID: 2314 RVA: 0x00052518 File Offset: 0x00050718
	private void OnDrag(Vector2 delta)
	{
		if (!base.enabled || this.mTouchID != UICamera.currentTouchID)
		{
			return;
		}
		this.OnDragDropMove(delta * this.mRoot.pixelSizeAdjustment);
	}

	// Token: 0x0600090B RID: 2315 RVA: 0x00052560 File Offset: 0x00050760
	private void OnDragEnd()
	{
		if (!base.enabled || this.mTouchID != UICamera.currentTouchID)
		{
			return;
		}
		this.OnDragDropRelease(UICamera.hoveredObject);
	}

	// Token: 0x0600090C RID: 2316 RVA: 0x0005258C File Offset: 0x0005078C
	protected virtual void OnDragDropStart()
	{
		if (this.mDragScrollView != null)
		{
			this.mDragScrollView.enabled = false;
		}
		if (this.mButton != null)
		{
			this.mButton.isEnabled = false;
		}
		else if (this.mCollider != null)
		{
			this.mCollider.enabled = false;
		}
		else if (this.mCollider2D != null)
		{
			this.mCollider2D.enabled = false;
		}
		this.mTouchID = UICamera.currentTouchID;
		this.mParent = this.mTrans.parent;
		this.mRoot = NGUITools.FindInParents<UIRoot>(this.mParent);
		this.mGrid = NGUITools.FindInParents<UIGrid>(this.mParent);
		this.mTable = NGUITools.FindInParents<UITable>(this.mParent);
		if (UIDragDropRoot.root != null)
		{
			this.mTrans.parent = UIDragDropRoot.root;
		}
		Vector3 localPosition = this.mTrans.localPosition;
		localPosition.z = 0f;
		this.mTrans.localPosition = localPosition;
		TweenPosition component = base.GetComponent<TweenPosition>();
		if (component != null)
		{
			component.enabled = false;
		}
		SpringPosition component2 = base.GetComponent<SpringPosition>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		NGUITools.MarkParentAsChanged(base.gameObject);
		if (this.mTable != null)
		{
			this.mTable.repositionNow = true;
		}
		if (this.mGrid != null)
		{
			this.mGrid.repositionNow = true;
		}
	}

	// Token: 0x0600090D RID: 2317 RVA: 0x00052724 File Offset: 0x00050924
	protected virtual void OnDragDropMove(Vector3 delta)
	{
		this.mTrans.localPosition += delta;
	}

	// Token: 0x0600090E RID: 2318 RVA: 0x00052740 File Offset: 0x00050940
	protected virtual void OnDragDropRelease(GameObject surface)
	{
		if (!this.cloneOnDrag)
		{
			this.mTouchID = int.MinValue;
			if (this.mButton != null)
			{
				this.mButton.isEnabled = true;
			}
			else if (this.mCollider != null)
			{
				this.mCollider.enabled = true;
			}
			else if (this.mCollider2D != null)
			{
				this.mCollider2D.enabled = true;
			}
			UIDragDropContainer uidragDropContainer = (!surface) ? null : NGUITools.FindInParents<UIDragDropContainer>(surface);
			if (uidragDropContainer != null)
			{
				this.mTrans.parent = ((!(uidragDropContainer.reparentTarget != null)) ? uidragDropContainer.transform : uidragDropContainer.reparentTarget);
				Vector3 localPosition = this.mTrans.localPosition;
				localPosition.z = 0f;
				this.mTrans.localPosition = localPosition;
			}
			else
			{
				this.mTrans.parent = this.mParent;
			}
			this.mParent = this.mTrans.parent;
			this.mGrid = NGUITools.FindInParents<UIGrid>(this.mParent);
			this.mTable = NGUITools.FindInParents<UITable>(this.mParent);
			if (this.mDragScrollView != null)
			{
				base.StartCoroutine(this.EnableDragScrollView());
			}
			NGUITools.MarkParentAsChanged(base.gameObject);
			if (this.mTable != null)
			{
				this.mTable.repositionNow = true;
			}
			if (this.mGrid != null)
			{
				this.mGrid.repositionNow = true;
			}
		}
		else
		{
			NGUITools.Destroy(base.gameObject);
		}
	}

	// Token: 0x0600090F RID: 2319 RVA: 0x000528F8 File Offset: 0x00050AF8
	protected IEnumerator EnableDragScrollView()
	{
		yield return new WaitForEndOfFrame();
		if (this.mDragScrollView != null)
		{
			this.mDragScrollView.enabled = true;
		}
		yield break;
	}

	// Token: 0x040006F9 RID: 1785
	public UIDragDropItem.Restriction restriction;

	// Token: 0x040006FA RID: 1786
	public bool cloneOnDrag;

	// Token: 0x040006FB RID: 1787
	[HideInInspector]
	public float pressAndHoldDelay = 1f;

	// Token: 0x040006FC RID: 1788
	public float maxAngle = 90f;

	// Token: 0x040006FD RID: 1789
	protected Transform mTrans;

	// Token: 0x040006FE RID: 1790
	protected Transform mParent;

	// Token: 0x040006FF RID: 1791
	protected Collider mCollider;

	// Token: 0x04000700 RID: 1792
	protected Collider2D mCollider2D;

	// Token: 0x04000701 RID: 1793
	protected UIButton mButton;

	// Token: 0x04000702 RID: 1794
	protected UIRoot mRoot;

	// Token: 0x04000703 RID: 1795
	protected UIGrid mGrid;

	// Token: 0x04000704 RID: 1796
	protected UITable mTable;

	// Token: 0x04000705 RID: 1797
	protected int mTouchID = int.MinValue;

	// Token: 0x04000706 RID: 1798
	protected float mPressTime;

	// Token: 0x04000707 RID: 1799
	protected UIDragScrollView mDragScrollView;

	// Token: 0x04000708 RID: 1800
	protected GameObject mClone;

	// Token: 0x02000101 RID: 257
	public enum Restriction
	{
		// Token: 0x0400070A RID: 1802
		None,
		// Token: 0x0400070B RID: 1803
		Horizontal,
		// Token: 0x0400070C RID: 1804
		Vertical,
		// Token: 0x0400070D RID: 1805
		PressAndHold
	}
}

using System;
using UnityEngine;

// Token: 0x02000106 RID: 262
[AddComponentMenu("NGUI/Interaction/Drag Scroll View")]
public class UIDragScrollView : MonoBehaviour
{
	// Token: 0x06000927 RID: 2343 RVA: 0x0005338C File Offset: 0x0005158C
	private void OnEnable()
	{
		this.mTrans = base.transform;
		if (this.scrollView == null && this.draggablePanel != null)
		{
			this.scrollView = this.draggablePanel;
			this.draggablePanel = null;
		}
		if (this.mStarted && (this.mAutoFind || this.mScroll == null))
		{
			this.FindScrollView();
		}
	}

	// Token: 0x06000928 RID: 2344 RVA: 0x00053408 File Offset: 0x00051608
	private void Start()
	{
		this.mStarted = true;
		this.FindScrollView();
	}

	// Token: 0x06000929 RID: 2345 RVA: 0x00053418 File Offset: 0x00051618
	private void FindScrollView()
	{
		UIScrollView y = NGUITools.FindInParents<UIScrollView>(this.mTrans);
		if (this.scrollView == null)
		{
			this.scrollView = y;
			this.mAutoFind = true;
		}
		else if (this.scrollView == y)
		{
			this.mAutoFind = true;
		}
		this.mScroll = this.scrollView;
	}

	// Token: 0x0600092A RID: 2346 RVA: 0x0005347C File Offset: 0x0005167C
	private void OnPress(bool pressed)
	{
		if (this.mAutoFind && this.mScroll != this.scrollView)
		{
			this.mScroll = this.scrollView;
			this.mAutoFind = false;
		}
		if (this.scrollView && base.enabled && NGUITools.GetActive(base.gameObject) && UIDragScrollView.dragEnabled)
		{
			this.scrollView.Press(pressed);
			if (!pressed && this.mAutoFind)
			{
				this.scrollView = NGUITools.FindInParents<UIScrollView>(this.mTrans);
				this.mScroll = this.scrollView;
			}
		}
	}

	// Token: 0x0600092B RID: 2347 RVA: 0x0005352C File Offset: 0x0005172C
	private void OnDrag(Vector2 delta)
	{
		if (this.scrollView && NGUITools.GetActive(this) && UIDragScrollView.dragEnabled)
		{
			this.scrollView.Drag();
		}
	}

	// Token: 0x0600092C RID: 2348 RVA: 0x0005356C File Offset: 0x0005176C
	private void OnScroll(float delta)
	{
		if (this.scrollView && NGUITools.GetActive(this) && UIDragScrollView.dragEnabled)
		{
			this.scrollView.Scroll(delta);
		}
	}

	// Token: 0x04000731 RID: 1841
	public static bool dragEnabled = true;

	// Token: 0x04000732 RID: 1842
	public UIScrollView scrollView;

	// Token: 0x04000733 RID: 1843
	[SerializeField]
	[HideInInspector]
	private UIScrollView draggablePanel;

	// Token: 0x04000734 RID: 1844
	private Transform mTrans;

	// Token: 0x04000735 RID: 1845
	private UIScrollView mScroll;

	// Token: 0x04000736 RID: 1846
	private bool mAutoFind;

	// Token: 0x04000737 RID: 1847
	private bool mStarted;
}

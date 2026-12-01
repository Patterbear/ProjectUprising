using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AEF RID: 2799
public class UIFusionDragScrollView : MonoBehaviour
{
	// Token: 0x060055A2 RID: 21922 RVA: 0x001B9524 File Offset: 0x001B7724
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

	// Token: 0x060055A3 RID: 21923 RVA: 0x001B95A0 File Offset: 0x001B77A0
	private void Start()
	{
		this.mStarted = true;
		this.FindScrollView();
	}

	// Token: 0x060055A4 RID: 21924 RVA: 0x001B95B0 File Offset: 0x001B77B0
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

	// Token: 0x060055A5 RID: 21925 RVA: 0x001B9614 File Offset: 0x001B7814
	private void OnPress(bool pressed)
	{
		if (this.mAutoFind && this.mScroll != this.scrollView)
		{
			this.mScroll = this.scrollView;
			this.mAutoFind = false;
		}
		if (this.scrollView && base.enabled && NGUITools.GetActive(base.gameObject))
		{
			this.scrollView.Press(pressed);
			if (!pressed && this.mAutoFind)
			{
				this.scrollView = NGUITools.FindInParents<UIScrollView>(this.mTrans);
				this.mScroll = this.scrollView;
			}
		}
		if (pressed)
		{
			EventDelegate.Execute(this.onPress);
		}
		else
		{
			if (!this._wasDragged)
			{
				if (this.target != null)
				{
					this.target.SendMessage(this.messageOnRelease, SendMessageOptions.DontRequireReceiver);
				}
				EventDelegate.Execute(this.onReleaseNoDrag);
			}
			else
			{
				EventDelegate.Execute(this.onReleaseAfterDrag);
			}
			this._wasDragged = false;
		}
	}

	// Token: 0x060055A6 RID: 21926 RVA: 0x001B9720 File Offset: 0x001B7920
	private void OnDrag(Vector2 delta)
	{
		this._wasDragged = true;
		if (this.scrollView && NGUITools.GetActive(this))
		{
			this.scrollView.Drag();
		}
	}

	// Token: 0x060055A7 RID: 21927 RVA: 0x001B9750 File Offset: 0x001B7950
	private void OnScroll(float delta)
	{
		this._wasDragged = true;
		if (this.scrollView && NGUITools.GetActive(this))
		{
			this.scrollView.Scroll(delta);
		}
	}

	// Token: 0x04005A86 RID: 23174
	public GameObject target;

	// Token: 0x04005A87 RID: 23175
	public string messageOnRelease;

	// Token: 0x04005A88 RID: 23176
	[HideInInspector]
	[SerializeField]
	public List<EventDelegate> onPress;

	// Token: 0x04005A89 RID: 23177
	[SerializeField]
	[HideInInspector]
	public List<EventDelegate> onReleaseNoDrag;

	// Token: 0x04005A8A RID: 23178
	[HideInInspector]
	[SerializeField]
	public List<EventDelegate> onReleaseAfterDrag;

	// Token: 0x04005A8B RID: 23179
	private bool _wasDragged;

	// Token: 0x04005A8C RID: 23180
	public UIScrollView scrollView;

	// Token: 0x04005A8D RID: 23181
	[HideInInspector]
	[SerializeField]
	private UIScrollView draggablePanel;

	// Token: 0x04005A8E RID: 23182
	private Transform mTrans;

	// Token: 0x04005A8F RID: 23183
	private UIScrollView mScroll;

	// Token: 0x04005A90 RID: 23184
	private bool mAutoFind;

	// Token: 0x04005A91 RID: 23185
	private bool mStarted;
}

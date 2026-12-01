using System;
using UnityEngine;

// Token: 0x02000AE1 RID: 2785
public class TweenController : MonoBehaviour
{
	// Token: 0x06005547 RID: 21831 RVA: 0x001B7734 File Offset: 0x001B5934
	public void Toggle()
	{
		if (!this.hasPlayed || !this.shouldReverse)
		{
			this.ProcessAction(TweenController.eTweenAction.Forward);
		}
		else
		{
			this.ProcessAction(TweenController.eTweenAction.Reverse);
		}
	}

	// Token: 0x06005548 RID: 21832 RVA: 0x001B7760 File Offset: 0x001B5960
	public void Forward()
	{
		if (this.hasPlayed)
		{
			return;
		}
		this.tween.PlayForward();
		this.hasPlayed = true;
		this.UpdateState();
	}

	// Token: 0x06005549 RID: 21833 RVA: 0x001B7794 File Offset: 0x001B5994
	public void Reverse()
	{
		if (!this.hasPlayed)
		{
			return;
		}
		this.tween.PlayReverse();
		this.hasPlayed = false;
		this.UpdateState();
	}

	// Token: 0x0600554A RID: 21834 RVA: 0x001B77C8 File Offset: 0x001B59C8
	protected void Start()
	{
		if (this.triggerOnWindowOpen)
		{
			UIWindowingSystem.Instance.onWindowOpens += this.OnWindowEvent;
		}
		if (this.triggerOnWindowClose)
		{
			UIWindowingSystem.Instance.onWindowCloses += this.OnWindowEvent;
		}
	}

	// Token: 0x0600554B RID: 21835 RVA: 0x001B7818 File Offset: 0x001B5A18
	protected void OnDestroy()
	{
		if (this.triggerOnWindowOpen)
		{
			UIWindowingSystem.Instance.onWindowOpens -= this.OnWindowEvent;
		}
		if (this.triggerOnWindowClose)
		{
			UIWindowingSystem.Instance.onWindowCloses -= this.OnWindowEvent;
		}
	}

	// Token: 0x0600554C RID: 21836 RVA: 0x001B7868 File Offset: 0x001B5A68
	private void UpdateState()
	{
		if (this.optionalIconState != null)
		{
			this.optionalIconState.flip = ((!this.hasPlayed) ? UIBasicSprite.Flip.Horizontally : UIBasicSprite.Flip.Nothing);
		}
	}

	// Token: 0x0600554D RID: 21837 RVA: 0x001B78A4 File Offset: 0x001B5AA4
	private void OnWindowEvent(Window window)
	{
		this.ProcessAction(this.triggerAction);
	}

	// Token: 0x0600554E RID: 21838 RVA: 0x001B78B4 File Offset: 0x001B5AB4
	private void ProcessAction(TweenController.eTweenAction action)
	{
		switch (action)
		{
		case TweenController.eTweenAction.Reverse:
			this.Reverse();
			break;
		case TweenController.eTweenAction.Forward:
			this.Forward();
			break;
		case TweenController.eTweenAction.Toggle:
			this.Toggle();
			break;
		}
	}

	// Token: 0x04005A31 RID: 23089
	public UITweener tween;

	// Token: 0x04005A32 RID: 23090
	public bool shouldReverse = true;

	// Token: 0x04005A33 RID: 23091
	public bool triggerOnWindowOpen = true;

	// Token: 0x04005A34 RID: 23092
	public bool triggerOnWindowClose;

	// Token: 0x04005A35 RID: 23093
	public TweenController.eTweenAction triggerAction;

	// Token: 0x04005A36 RID: 23094
	public UISprite optionalIconState;

	// Token: 0x04005A37 RID: 23095
	private bool hasPlayed;

	// Token: 0x02000AE2 RID: 2786
	public enum eTweenAction
	{
		// Token: 0x04005A39 RID: 23097
		Reverse,
		// Token: 0x04005A3A RID: 23098
		Forward,
		// Token: 0x04005A3B RID: 23099
		Toggle
	}
}

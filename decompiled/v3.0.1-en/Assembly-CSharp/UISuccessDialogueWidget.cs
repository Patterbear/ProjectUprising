using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000AB2 RID: 2738
public abstract class UISuccessDialogueWidget : MonoBehaviour
{
	// Token: 0x06005417 RID: 21527 RVA: 0x001B21F0 File Offset: 0x001B03F0
	protected virtual void Awake()
	{
		this.beginTween = new UITweenActivator(base.gameObject, this.beginTweenGroup, true);
		this.optionalTween = new UITweenActivator(base.gameObject, this.tweenGroupPlayedIfNotFirst, true);
		this.endTween = new UITweenActivator(base.gameObject, this.endTweenGroup, true);
	}

	// Token: 0x17000D6F RID: 3439
	// (get) Token: 0x06005418 RID: 21528 RVA: 0x001B2248 File Offset: 0x001B0448
	// (set) Token: 0x06005419 RID: 21529 RVA: 0x001B2250 File Offset: 0x001B0450
	public bool IsDone { get; private set; }

	// Token: 0x0600541A RID: 21530 RVA: 0x001B225C File Offset: 0x001B045C
	public void Interrupt()
	{
		this._interrupt = true;
		this._alwaysInterrupt = true;
		if (this.beginTween.IsRunning)
		{
			this.beginTween.ForceToEnd();
			this.OnBeginTweenFinished();
		}
		else if (this.endTween.IsRunning)
		{
			this.endTween.ForceToEnd();
			this.OnEndTweenFinished();
		}
	}

	// Token: 0x0600541B RID: 21531 RVA: 0x001B22C0 File Offset: 0x001B04C0
	public virtual void Initialize(UIModalModel model)
	{
	}

	// Token: 0x0600541C RID: 21532 RVA: 0x001B22C4 File Offset: 0x001B04C4
	public virtual bool ShouldDisplay()
	{
		return true;
	}

	// Token: 0x0600541D RID: 21533 RVA: 0x001B22C8 File Offset: 0x001B04C8
	public void Animate(bool isFirst)
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_VictoryScreen_Slide, true);
		this.beginTween.onFinished += this.OnBeginTweenFinished;
		this.beginTween.PlayForward();
		if (!isFirst)
		{
			this.optionalTween.PlayForward();
		}
	}

	// Token: 0x0600541E RID: 21534 RVA: 0x001B2318 File Offset: 0x001B0518
	protected virtual void PlayEndTween()
	{
		this.endTween.onFinished += this.OnEndTweenFinished;
		this.endTween.PlayForward();
	}

	// Token: 0x0600541F RID: 21535 RVA: 0x001B2348 File Offset: 0x001B0548
	protected virtual void Update()
	{
		if ((Input.touchCount > 0 && Input.touches[0].phase == TouchPhase.Began) || Input.GetMouseButtonDown(0) || this._alwaysInterrupt)
		{
			this._interrupt = true;
		}
		else
		{
			this._interrupt = false;
		}
	}

	// Token: 0x06005420 RID: 21536 RVA: 0x001B23A0 File Offset: 0x001B05A0
	protected IEnumerator InterruptableWaitCoroutine(float seconds)
	{
		float secsPassed = 0f;
		while (!this._interrupt && secsPassed < seconds)
		{
			secsPassed += Time.deltaTime;
			yield return null;
		}
		yield break;
	}

	// Token: 0x06005421 RID: 21537 RVA: 0x001B23CC File Offset: 0x001B05CC
	protected virtual void OnBeginTweenFinished()
	{
	}

	// Token: 0x06005422 RID: 21538 RVA: 0x001B23D0 File Offset: 0x001B05D0
	private void OnEndTweenFinished()
	{
		this.IsDone = true;
	}

	// Token: 0x040058BD RID: 22717
	public int beginTweenGroup;

	// Token: 0x040058BE RID: 22718
	public int tweenGroupPlayedIfNotFirst;

	// Token: 0x040058BF RID: 22719
	public int endTweenGroup;

	// Token: 0x040058C0 RID: 22720
	public UIWidget thisWidget;

	// Token: 0x040058C1 RID: 22721
	protected bool _interrupt;

	// Token: 0x040058C2 RID: 22722
	private bool _alwaysInterrupt;

	// Token: 0x040058C3 RID: 22723
	private UITweenActivator beginTween;

	// Token: 0x040058C4 RID: 22724
	private UITweenActivator optionalTween;

	// Token: 0x040058C5 RID: 22725
	private UITweenActivator endTween;
}

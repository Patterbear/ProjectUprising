using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000ABC RID: 2748
public class ToastDialogueController : UIModalWindow
{
	// Token: 0x17000D70 RID: 3440
	// (get) Token: 0x06005459 RID: 21593 RVA: 0x001B3384 File Offset: 0x001B1584
	public override bool HasUIBlocker
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600545A RID: 21594 RVA: 0x001B3388 File Offset: 0x001B1588
	private void Awake()
	{
		base.GetComponent<UIPanel>().alpha = 1f;
	}

	// Token: 0x0600545B RID: 21595 RVA: 0x001B339C File Offset: 0x001B159C
	public void OnEnable()
	{
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
	}

	// Token: 0x0600545C RID: 21596 RVA: 0x001B33B8 File Offset: 0x001B15B8
	public void OnDisable()
	{
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
	}

	// Token: 0x0600545D RID: 21597 RVA: 0x001B33D0 File Offset: 0x001B15D0
	public void RemoveWindow(bool immediate = false)
	{
		this._immediateClose = immediate;
		base.Close();
	}

	// Token: 0x0600545E RID: 21598 RVA: 0x001B33E0 File Offset: 0x001B15E0
	public override IEnumerator OnOpened()
	{
		this.tweener.tweenFactor = 0f;
		this.tweener.PlayForward();
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_VictoryScreen_Slide, true);
		yield break;
	}

	// Token: 0x0600545F RID: 21599 RVA: 0x001B33FC File Offset: 0x001B15FC
	public override IEnumerator OnClosed()
	{
		base.answerClose();
		if (!this._immediateClose)
		{
			this.tweener.tweenFactor = 1f;
			this.tweener.PlayReverse();
			while (this.tweener.tweenFactor > 0f)
			{
				yield return null;
			}
		}
		UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x06005460 RID: 21600 RVA: 0x001B3418 File Offset: 0x001B1618
	public void OnSlideEnd()
	{
	}

	// Token: 0x06005461 RID: 21601 RVA: 0x001B341C File Offset: 0x001B161C
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		base.Close();
	}

	// Token: 0x040058F9 RID: 22777
	public TweenPosition tweener;

	// Token: 0x040058FA RID: 22778
	private bool _immediateClose;
}

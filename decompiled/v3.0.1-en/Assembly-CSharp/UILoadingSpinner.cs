using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000AFA RID: 2810
public class UILoadingSpinner : FusionScreenUI
{
	// Token: 0x17000DB2 RID: 3506
	// (get) Token: 0x060055F2 RID: 22002 RVA: 0x001BAE20 File Offset: 0x001B9020
	public override bool HasUIBlocker
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000DB3 RID: 3507
	// (get) Token: 0x060055F3 RID: 22003 RVA: 0x001BAE24 File Offset: 0x001B9024
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000DB4 RID: 3508
	// (get) Token: 0x060055F4 RID: 22004 RVA: 0x001BAE28 File Offset: 0x001B9028
	public override float BackgroundUIFadeTime
	{
		get
		{
			return 0.5f;
		}
	}

	// Token: 0x060055F5 RID: 22005 RVA: 0x001BAE30 File Offset: 0x001B9030
	private void RegisterCallbacksAndEvents()
	{
		UIWindowingSystem.Instance.onWindowOpens += this.OnWindowOpenedOrClosed;
		UIWindowingSystem.Instance.onWindowCloses += this.OnWindowOpenedOrClosed;
		EventManager.instance.AddListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnDialogueEvent), 0);
	}

	// Token: 0x060055F6 RID: 22006 RVA: 0x001BAE80 File Offset: 0x001B9080
	private void UnregisterCallbacksAndEvents()
	{
		if (UIWindowingSystem.Instance != null)
		{
			UIWindowingSystem.Instance.onWindowOpens -= this.OnWindowOpenedOrClosed;
			UIWindowingSystem.Instance.onWindowCloses -= this.OnWindowOpenedOrClosed;
		}
		if (EventManager.HasBeenCreated)
		{
			EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnDialogueEvent));
		}
	}

	// Token: 0x060055F7 RID: 22007 RVA: 0x001BAEEC File Offset: 0x001B90EC
	public override IEnumerator OnOpened()
	{
		this.CheckSpinner();
		this.RegisterCallbacksAndEvents();
		return base.OnOpened();
	}

	// Token: 0x060055F8 RID: 22008 RVA: 0x001BAF00 File Offset: 0x001B9100
	public override IEnumerator OnClosed()
	{
		this.UnregisterCallbacksAndEvents();
		if (!this._isHidden)
		{
			this._isHidden = true;
			while (this._timeOpened < 0.5f)
			{
				yield return null;
			}
			if (base.IsOpen())
			{
				yield break;
			}
			UITweenActivator tweener = new UITweenActivator(base.gameObject, 1, true);
			tweener.PlayReverse();
			while (tweener.IsRunning)
			{
				yield return null;
			}
		}
		yield return base.StartCoroutine(base.OnClosed());
		yield break;
	}

	// Token: 0x060055F9 RID: 22009 RVA: 0x001BAF1C File Offset: 0x001B911C
	private IEnumerator FadeInWithDelay()
	{
		this._isHidden = false;
		if (this._isFirstOpen)
		{
			yield return new WaitForSeconds(this.delayTime);
			if (this.Window.IsOpen() && !this._isHidden)
			{
				UITweenActivator tweener = new UITweenActivator(base.gameObject, 1, true);
				tweener.PlayForward();
			}
		}
		else
		{
			UITweenActivator tweener2 = new UITweenActivator(base.gameObject, 1, true);
			tweener2.ForceToEnd();
		}
		this._isFirstOpen = false;
		yield break;
	}

	// Token: 0x060055FA RID: 22010 RVA: 0x001BAF38 File Offset: 0x001B9138
	protected override void OnDestroy()
	{
		this.UnregisterCallbacksAndEvents();
		Debug.Log("Destroying loading spinner!");
		base.OnDestroy();
	}

	// Token: 0x060055FB RID: 22011 RVA: 0x001BAF50 File Offset: 0x001B9150
	public override bool TakeBackButtonAction()
	{
		return true;
	}

	// Token: 0x060055FC RID: 22012 RVA: 0x001BAF54 File Offset: 0x001B9154
	private void OnWindowOpenedOrClosed(Window window)
	{
		this.CheckSpinner();
		if (this != null)
		{
			base.StartCoroutine(this.MoveWindowToFrontNextFrame());
		}
	}

	// Token: 0x060055FD RID: 22013 RVA: 0x001BAF78 File Offset: 0x001B9178
	private void OnDialogueEvent(DialogueEvent evt)
	{
		this.CheckSpinner();
	}

	// Token: 0x060055FE RID: 22014 RVA: 0x001BAF80 File Offset: 0x001B9180
	public void Update()
	{
		this._timeOpened += Time.deltaTime;
	}

	// Token: 0x060055FF RID: 22015 RVA: 0x001BAF94 File Offset: 0x001B9194
	public void CheckSpinner()
	{
		if (this == null)
		{
			return;
		}
		if (this._isHidden)
		{
			if (this.CanDisplaySpinner())
			{
				base.StartCoroutine(this.FadeInWithDelay());
			}
		}
		else if (!this.CanDisplaySpinner())
		{
			this._isHidden = true;
			UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, 1, true);
			uitweenActivator.ResetToBeginning();
		}
	}

	// Token: 0x06005600 RID: 22016 RVA: 0x001BAFFC File Offset: 0x001B91FC
	private bool CanDisplaySpinner()
	{
		return !TitleSequence.isOpen && !Dialogue.IsNoneGameplayConversationActive() && !UIWindowingSystem.Instance.IsWindowOfTypeOpen(UILoadingSpinner.hideWithWindowTypes);
	}

	// Token: 0x06005601 RID: 22017 RVA: 0x001BB030 File Offset: 0x001B9230
	private IEnumerator MoveWindowToFrontNextFrame()
	{
		yield return null;
		if (base.IsOpen() && this.Window != null && !this._isHidden)
		{
			UIWindowingSystem.Instance.MoveWindowToFront(this.Window);
		}
		yield break;
	}

	// Token: 0x04005ACF RID: 23247
	public float delayTime = 0.25f;

	// Token: 0x04005AD0 RID: 23248
	private bool _isHidden = true;

	// Token: 0x04005AD1 RID: 23249
	private bool _isFirstOpen = true;

	// Token: 0x04005AD2 RID: 23250
	private float _timeOpened;

	// Token: 0x04005AD3 RID: 23251
	private static Type[] hideWithWindowTypes = new Type[]
	{
		typeof(LoadingLogic),
		typeof(TransitionUIController)
	};
}

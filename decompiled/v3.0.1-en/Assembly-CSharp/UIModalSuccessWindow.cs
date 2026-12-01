using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000A2E RID: 2606
public class UIModalSuccessWindow : UIModalWindow
{
	// Token: 0x17000CE5 RID: 3301
	// (get) Token: 0x06004F58 RID: 20312 RVA: 0x00198254 File Offset: 0x00196454
	public override bool IsFullscreen
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000CE6 RID: 3302
	// (get) Token: 0x06004F59 RID: 20313 RVA: 0x00198258 File Offset: 0x00196458
	// (set) Token: 0x06004F5A RID: 20314 RVA: 0x00198260 File Offset: 0x00196460
	private protected UIScene Scene { protected get; private set; }

	// Token: 0x06004F5B RID: 20315 RVA: 0x0019826C File Offset: 0x0019646C
	[ContextMenu("Restart Anim")]
	public void Restart()
	{
		base.StartCoroutine(this.DisplayResultsCoroutine());
	}

	// Token: 0x17000CE7 RID: 3303
	// (get) Token: 0x06004F5C RID: 20316 RVA: 0x0019827C File Offset: 0x0019647C
	protected bool AreDoorsOpen
	{
		get
		{
			return this._areDoorsOpen;
		}
	}

	// Token: 0x06004F5D RID: 20317 RVA: 0x00198284 File Offset: 0x00196484
	public override void SetModel(UIModalModel baseModel)
	{
		base.SetModel(baseModel);
		if (this.continueButton != null)
		{
			if (this.useContinueAsButton)
			{
				this.continueButton.GetComponent<UIButton>().enabled = false;
			}
			else
			{
				this.continueButton.SetActive(false);
			}
		}
		this.centerOnChild.gameObject.SetActive(false);
		base.StartCoroutine(this.WaitForAnimation());
		this.Scene = UnityEngine.Object.Instantiate<GameObject>(Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_CharacterSuccessScene")).GetComponent<UIScene>();
		this.Scene.additionalRTCameras = new Camera[]
		{
			GameObject.Find("OrthoCam").GetComponent<Camera>()
		};
		this.sceneDoors = UnityEngine.Object.Instantiate<GameObject>(Assets.Load<GameObject>("UIPrefabs/3DPrefabs/UI_Prop_Door_01"));
		this._doorAnimator = this.sceneDoors.GetComponent<Animator>();
		this._doorAnimator.speed = this.doorOpenSpeed;
		this.Scene.AddToEnvironment(this.sceneDoors);
		this.sceneDoors.transform.localPosition = Vector3.zero;
		this.sceneDoors.transform.localEulerAngles = Vector3.zero;
	}

	// Token: 0x06004F5E RID: 20318 RVA: 0x001983A4 File Offset: 0x001965A4
	public virtual IEnumerator WaitForAnimation()
	{
		yield return new WaitForSeconds(0.5f);
		this.BeginAnimation();
		yield break;
	}

	// Token: 0x06004F5F RID: 20319 RVA: 0x001983C0 File Offset: 0x001965C0
	protected virtual void BeginAnimation()
	{
		this.centerOnChild.gameObject.SetActive(true);
		this._playFadeOut = false;
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_VictoryScreen_Music, true);
		for (int i = 0; i < this.widgets.Length; i++)
		{
			this.widgets[i].Initialize(this._model);
			if (this.widgets[i].ShouldDisplay())
			{
				this.widgets[i].thisWidget.alpha = 0f;
				this.widgets[i].gameObject.SetActive(true);
			}
			else
			{
				this.widgets[i].gameObject.SetActive(false);
				UnityEngine.Object.Destroy(this.widgets[i].gameObject);
				this.widgets[i] = null;
			}
		}
		if (this.continueButton != null)
		{
			if (this.useContinueAsButton)
			{
				this.continueButton.GetComponent<UIButton>().enabled = false;
			}
			else
			{
				this.continueButton.SetActive(false);
			}
		}
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, 5, true);
		UITweenActivator titleTweener = new UITweenActivator(base.gameObject, 6, true);
		uitweenActivator.SetGameObjectsInvisible();
		titleTweener.SetGameObjectsInvisible();
		uitweenActivator.PlayForward();
		uitweenActivator.onFinished += delegate()
		{
			titleTweener.PlayForward();
		};
		UITable component = this.centerOnChild.GetComponent<UITable>();
		component.onReposition = delegate()
		{
			this.centerOnChild.onFinished = delegate()
			{
				this.centerOnChild.onFinished = null;
				this.StartCoroutine(this.DisplayResultsCoroutine());
			};
			this.centerOnChild.CenterOn(this.beginningCenterPosition.transform);
		};
		component.Reposition();
	}

	// Token: 0x06004F60 RID: 20320 RVA: 0x00198544 File Offset: 0x00196744
	public override void OnConfirm()
	{
		this.QuitScreen();
	}

	// Token: 0x06004F61 RID: 20321 RVA: 0x0019854C File Offset: 0x0019674C
	public override void OnRefuse()
	{
		this.QuitScreen();
	}

	// Token: 0x06004F62 RID: 20322 RVA: 0x00198554 File Offset: 0x00196754
	public override void OnCancel()
	{
		this.QuitScreen();
	}

	// Token: 0x06004F63 RID: 20323 RVA: 0x0019855C File Offset: 0x0019675C
	public override IEnumerator OnOpened()
	{
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
		UIWindowingSystem.Instance.onWindowOpens += this.OnWindowAction;
		UIWindowingSystem.Instance.onWindowCloses += this.OnWindowAction;
		return base.OnOpened();
	}

	// Token: 0x06004F64 RID: 20324 RVA: 0x001985B4 File Offset: 0x001967B4
	public override IEnumerator OnClosed()
	{
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		UIWindowingSystem.Instance.onWindowOpens -= this.OnWindowAction;
		UIWindowingSystem.Instance.onWindowCloses -= this.OnWindowAction;
		this.Scene.Hide();
		return base.OnClosed();
	}

	// Token: 0x06004F65 RID: 20325 RVA: 0x00198614 File Offset: 0x00196814
	private void OnWindowAction(Window window)
	{
		if (this == null)
		{
			return;
		}
		if (!this.AreDoorsOpen)
		{
			return;
		}
		if (this.Scene != null && UIWindowingSystem.Instance != null)
		{
			if (UIWindowingSystem.Instance.Topmost == this.Window && !this.Scene.IsShowing)
			{
				this.Scene.Show();
			}
			else if (UIWindowingSystem.Instance.Topmost != this.Window && this.Scene.IsShowing)
			{
				this.Scene.Hide();
			}
		}
	}

	// Token: 0x06004F66 RID: 20326 RVA: 0x001986C0 File Offset: 0x001968C0
	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (this.Scene != null)
		{
			this.Scene.Destroy();
			this.Scene = null;
		}
	}

	// Token: 0x06004F67 RID: 20327 RVA: 0x001986F8 File Offset: 0x001968F8
	protected virtual void QuitScreen()
	{
		if (this._hasBeenQuit)
		{
			return;
		}
		this._hasBeenQuit = true;
		for (int i = 0; i < this.widgets.Length; i++)
		{
			UISuccessDialogueCountdownWidget uisuccessDialogueCountdownWidget = this.widgets[i] as UISuccessDialogueCountdownWidget;
			if (uisuccessDialogueCountdownWidget != null)
			{
				uisuccessDialogueCountdownWidget.StopSounds();
			}
		}
		base.ExecuteAction(eModalButtons.Accept);
	}

	// Token: 0x06004F68 RID: 20328 RVA: 0x00198758 File Offset: 0x00196958
	private IEnumerator DisplayResultsCoroutine()
	{
		yield return new WaitForSeconds(1f);
		bool isFirst = true;
		for (int i = 0; i < this.widgets.Length; i++)
		{
			if (this.widgets[i] != null && this.widgets[i].gameObject.activeSelf)
			{
				this.centerOnChild.CenterOn(this.widgets[i].transform);
				this.widgets[i].Animate(isFirst);
				isFirst = false;
				while (!this.widgets[i].IsDone)
				{
					yield return null;
				}
			}
		}
		this.centerOnChild.enabled = false;
		for (int j = 0; j < this.widgets.Length; j++)
		{
			if (null != this.widgets[j])
			{
				BoxCollider collider = this.widgets[j].GetComponentInChildren<BoxCollider>();
				if (this.widgets[j] != null && collider != null)
				{
					collider.enabled = true;
				}
			}
		}
		if (this.continueButton != null)
		{
			if (this.useContinueAsButton)
			{
				this.continueButton.GetComponent<UIButton>().enabled = true;
			}
			else
			{
				this.continueButton.SetActive(true);
			}
		}
		yield break;
	}

	// Token: 0x06004F69 RID: 20329 RVA: 0x00198774 File Offset: 0x00196974
	public override void Show(bool isShowing, float uiFadeTime)
	{
		base.Show(isShowing, uiFadeTime);
		if (null != this.Scene)
		{
			this.Scene.gameObject.SetActive(isShowing);
		}
	}

	// Token: 0x06004F6A RID: 20330 RVA: 0x001987AC File Offset: 0x001969AC
	public override void Update()
	{
		base.Update();
		if ((Input.touchCount > 0 && Input.touches[0].phase == TouchPhase.Began) || Input.GetMouseButtonDown(0))
		{
			this._interrupt = true;
		}
		else
		{
			this._interrupt = false;
		}
		if (!this._areDoorsOpen && this._doorAnimator != null && this._doorAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
		{
			this._areDoorsOpen = true;
		}
	}

	// Token: 0x06004F6B RID: 20331 RVA: 0x00198840 File Offset: 0x00196A40
	protected IEnumerator InterruptableWaitCoroutine(float seconds)
	{
		float secsPassed = 0f;
		while (!this._interrupt && secsPassed < seconds)
		{
			secsPassed += UnityEngine.Time.deltaTime;
			yield return null;
		}
		yield break;
	}

	// Token: 0x06004F6C RID: 20332 RVA: 0x0019886C File Offset: 0x00196A6C
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		this.QuitScreen();
	}

	// Token: 0x0400540E RID: 21518
	public UISuccessDialogueWidget[] widgets;

	// Token: 0x0400540F RID: 21519
	public UICenterOnChild centerOnChild;

	// Token: 0x04005410 RID: 21520
	public GameObject beginningCenterPosition;

	// Token: 0x04005411 RID: 21521
	public GameObject continueButton;

	// Token: 0x04005412 RID: 21522
	public bool useContinueAsButton;

	// Token: 0x04005413 RID: 21523
	public float doorOpenSpeed = 0.33f;

	// Token: 0x04005414 RID: 21524
	protected bool _interrupt;

	// Token: 0x04005415 RID: 21525
	protected bool _hasBeenQuit;

	// Token: 0x04005416 RID: 21526
	public GameObject sceneDoors;

	// Token: 0x04005417 RID: 21527
	private Animator _doorAnimator;

	// Token: 0x04005418 RID: 21528
	private bool _areDoorsOpen;
}

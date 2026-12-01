using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000A25 RID: 2597
public class UIModalWindow : FusionScreenUI
{
	// Token: 0x140000D7 RID: 215
	// (add) Token: 0x06004F09 RID: 20233 RVA: 0x00196A0C File Offset: 0x00194C0C
	// (remove) Token: 0x06004F0A RID: 20234 RVA: 0x00196A28 File Offset: 0x00194C28
	public event Action onFadeOutComplete;

	// Token: 0x140000D8 RID: 216
	// (add) Token: 0x06004F0B RID: 20235 RVA: 0x00196A44 File Offset: 0x00194C44
	// (remove) Token: 0x06004F0C RID: 20236 RVA: 0x00196A60 File Offset: 0x00194C60
	public event Action<Action> onBeforeFadeOut;

	// Token: 0x17000CDE RID: 3294
	// (get) Token: 0x06004F0D RID: 20237 RVA: 0x00196A7C File Offset: 0x00194C7C
	public override bool AutoOpenWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000CDF RID: 3295
	// (get) Token: 0x06004F0E RID: 20238 RVA: 0x00196A80 File Offset: 0x00194C80
	public override bool AutoCloseWindow
	{
		get
		{
			return this._canAutoBackstack;
		}
	}

	// Token: 0x17000CE0 RID: 3296
	// (get) Token: 0x06004F0F RID: 20239 RVA: 0x00196A88 File Offset: 0x00194C88
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000CE1 RID: 3297
	// (get) Token: 0x06004F10 RID: 20240 RVA: 0x00196A8C File Offset: 0x00194C8C
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000CE2 RID: 3298
	// (get) Token: 0x06004F11 RID: 20241 RVA: 0x00196A90 File Offset: 0x00194C90
	public override bool Queued
	{
		get
		{
			return this._model.queued;
		}
	}

	// Token: 0x17000CE3 RID: 3299
	// (get) Token: 0x06004F12 RID: 20242 RVA: 0x00196AA0 File Offset: 0x00194CA0
	public override bool AlwaysOnTop
	{
		get
		{
			return this._model.forceOverLoadingScreen;
		}
	}

	// Token: 0x06004F13 RID: 20243 RVA: 0x00196AB0 File Offset: 0x00194CB0
	public virtual void SetModel(UIModalModel model)
	{
		this._model = model;
		if (this.title != null && model.textTitle != null)
		{
			if (model.hasTextTitleBeenPreLocalized)
			{
				this.title.LiteralText = model.textTitle;
			}
			else
			{
				this.title.text = model.textTitle;
			}
		}
		if (this.body != null && model.textBody != null)
		{
			if (model.hasTextBodyBeenPreLocalized)
			{
				this.body.LiteralText = model.textBody;
			}
			else
			{
				this.body.text = model.textBody;
			}
		}
		this.SetButtonData(this.acceptButton, model.buttons[eModalButtons.Accept]);
		this.SetButtonData(this.declineButton, model.buttons[eModalButtons.Decline]);
		this.SetButtonData(this.cancelButton, model.buttons[eModalButtons.Cancel]);
		if (this.icon != null)
		{
			if (string.IsNullOrEmpty(model.iconTexture))
			{
				this.icon.SetSprite(model.iconSprite, null);
			}
			else
			{
				this.icon.SetTexture(model.iconTexture, model.iconSprite);
			}
			this.icon.SetTint(model.iconTint);
		}
		this._canAutoBackstack = model.canAutoBackstack;
		this._timeRemaining = model.duration;
	}

	// Token: 0x06004F14 RID: 20244 RVA: 0x00196C20 File Offset: 0x00194E20
	public virtual void Update()
	{
		if (!Mathf.Approximately(this._timeRemaining, -1f))
		{
			if (this._timeRemaining > 0f)
			{
				this._timeRemaining -= Time.deltaTime;
			}
			else
			{
				base.Close();
				this._timeRemaining = -1f;
			}
		}
		if (UIWindowingSystem.Instance == null && Input.GetKeyDown(KeyCode.Escape))
		{
			this.TakeBackButtonAction();
		}
	}

	// Token: 0x06004F15 RID: 20245 RVA: 0x00196CA0 File Offset: 0x00194EA0
	public void SetButtonData(UIButton button, UIModalModel.ButtonData data)
	{
		if (button != null && data != null)
		{
			if (!string.IsNullOrEmpty(data.text))
			{
				UILabel componentInChildren = button.GetComponentInChildren<UILabel>();
				if (componentInChildren != null)
				{
					if (data.hasTextBeenPreLocalized)
					{
						componentInChildren.SetLiteralText(data.text);
					}
					else
					{
						componentInChildren.text = data.text;
					}
				}
			}
			if (this._model.dynamicButtonColor)
			{
				UIUtils.SetButtonColor(button, data.color);
			}
			NGUITools.SetActive(button.gameObject, data.isEnabled);
		}
	}

	// Token: 0x06004F16 RID: 20246 RVA: 0x00196D38 File Offset: 0x00194F38
	public void SetCancelButtonEnabled(bool show)
	{
		if (this.cancelButton != null)
		{
			this.cancelButton.gameObject.SetActive(show);
		}
	}

	// Token: 0x06004F17 RID: 20247 RVA: 0x00196D68 File Offset: 0x00194F68
	public void SetButtonsEnabled(eModalButtons buttons, bool enabled)
	{
		if ((buttons & eModalButtons.Accept) != (eModalButtons)0 && this.acceptButton != null)
		{
			this.acceptButton.isEnabled = enabled;
		}
		if ((buttons & eModalButtons.Cancel) != (eModalButtons)0 && this.cancelButton != null)
		{
			this.cancelButton.isEnabled = enabled;
		}
		if ((buttons & eModalButtons.Decline) != (eModalButtons)0 && this.declineButton != null)
		{
			this.declineButton.isEnabled = enabled;
		}
	}

	// Token: 0x06004F18 RID: 20248 RVA: 0x00196DE4 File Offset: 0x00194FE4
	private void Awake()
	{
		base.GetComponent<UIPanel>().alpha = 0f;
	}

	// Token: 0x06004F19 RID: 20249 RVA: 0x00196DF8 File Offset: 0x00194FF8
	private void Start()
	{
		if (this.Window == null)
		{
			this.Window = new Window(this);
		}
	}

	// Token: 0x06004F1A RID: 20250 RVA: 0x00196E14 File Offset: 0x00195014
	public virtual void OnConfirm()
	{
		if (this.acceptButton == null || !this.acceptButton.isEnabled || this._hasAnswered)
		{
			return;
		}
		this._hasAnswered = true;
		this.ExecuteAction(eModalButtons.Accept);
	}

	// Token: 0x06004F1B RID: 20251 RVA: 0x00196E54 File Offset: 0x00195054
	public virtual void OnRefuse()
	{
		if (this.declineButton == null || !this.declineButton.isEnabled || this._hasAnswered)
		{
			return;
		}
		this._hasAnswered = true;
		this.ExecuteAction(eModalButtons.Decline);
	}

	// Token: 0x06004F1C RID: 20252 RVA: 0x00196E94 File Offset: 0x00195094
	public virtual void OnCancel()
	{
		if (((this.cancelButton == null || !this.cancelButton.isEnabled) && !this._model.cancelNoButton) || this._hasAnswered)
		{
			return;
		}
		this._hasAnswered = true;
		this.ExecuteAction(eModalButtons.Cancel);
	}

	// Token: 0x06004F1D RID: 20253 RVA: 0x00196EEC File Offset: 0x001950EC
	public virtual void OnHelp()
	{
		GameUtils.OpenSalesforceInWebBrowser();
	}

	// Token: 0x06004F1E RID: 20254 RVA: 0x00196EF4 File Offset: 0x001950F4
	public virtual void OnMutePlayer()
	{
		if (this._model.action != null)
		{
			this._model.action(eModalButtons.MutePlayer);
		}
	}

	// Token: 0x06004F1F RID: 20255 RVA: 0x00196F18 File Offset: 0x00195118
	public override IEnumerator OnOpened()
	{
		if (this._playDialogueSFX)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_Dialogue_Open, true);
		}
		bool taDone = false;
		bool tsDone = false;
		if (this._ta == null)
		{
			this._ta = UITweener.Begin<TweenAlpha>(base.gameObject, UIModalWindow.TWEEN_TIME);
		}
		this._ta.from = 0f;
		this._ta.to = UIModalWindow.ALPHA_TWEEN_TIME;
		this._ta.AddOnFinished(delegate()
		{
			taDone = true;
		});
		if (this._ts == null)
		{
			this._ts = UITweener.Begin<TweenScale>(base.gameObject, UIModalWindow.TWEEN_TIME);
		}
		this._ts.from = UIModalWindow.SIZE_TWEEN_TIME * Vector3.one;
		this._ts.to = Vector3.one;
		this._ts.AddOnFinished(delegate()
		{
			tsDone = true;
		});
		yield return base.StartCoroutine(base.OnOpened());
		while (!taDone || !tsDone)
		{
			yield return null;
		}
		this.OnPopinAnimationEnds();
		base.GetComponent<UIPanel>().Invalidate(true);
		yield break;
	}

	// Token: 0x06004F20 RID: 20256 RVA: 0x00196F34 File Offset: 0x00195134
	public void answerClose()
	{
		if (!this._hasAnswered)
		{
			this.OnCancel();
		}
	}

	// Token: 0x06004F21 RID: 20257 RVA: 0x00196F48 File Offset: 0x00195148
	public override IEnumerator OnClosed()
	{
		if (this._playDialogueSFX)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_Dialogue_Close, true);
		}
		if (this.onBeforeFadeOut != null)
		{
			bool done = false;
			this.onBeforeFadeOut(delegate
			{
				done = true;
			});
			while (!done)
			{
				yield return null;
			}
		}
		if (this._playFadeOut)
		{
			this._ta.tweenFactor = 1f;
			this._ta.PlayReverse();
			this._ts.tweenFactor = 1f;
			this._ts.PlayReverse();
			while (this._ts.tweenFactor > 0f || this._ta.tweenFactor > 0f)
			{
				yield return null;
			}
		}
		if (this.onFadeOutComplete != null)
		{
			this.onFadeOutComplete();
		}
		yield return base.StartCoroutine(base.OnClosed());
		this.answerClose();
		yield break;
	}

	// Token: 0x06004F22 RID: 20258 RVA: 0x00196F64 File Offset: 0x00195164
	public void Reset()
	{
		this._hasAnswered = false;
	}

	// Token: 0x06004F23 RID: 20259 RVA: 0x00196F70 File Offset: 0x00195170
	protected virtual void OnPopinAnimationEnds()
	{
	}

	// Token: 0x06004F24 RID: 20260 RVA: 0x00196F74 File Offset: 0x00195174
	protected void ExecuteAction(eModalButtons result)
	{
		if (this._model == null)
		{
			return;
		}
		if (this._model.closeWindowOnAnswer)
		{
			base.Close();
		}
		if (this._model.action != null)
		{
			this._model.action(result);
		}
	}

	// Token: 0x06004F25 RID: 20261 RVA: 0x00196FC4 File Offset: 0x001951C4
	public override bool TakeBackButtonAction()
	{
		if (base.AllowBackButtonAndClose)
		{
			if (this.cancelButton != null)
			{
				this.OnCancel();
			}
			else if (this.declineButton != null)
			{
				this.OnRefuse();
			}
			else
			{
				base.Close();
			}
			return true;
		}
		return false;
	}

	// Token: 0x040053A5 RID: 21413
	public UILabel title;

	// Token: 0x040053A6 RID: 21414
	[Tutorial("Accept", null, null, true, 0, null)]
	public UIButton acceptButton;

	// Token: 0x040053A7 RID: 21415
	public UIButton declineButton;

	// Token: 0x040053A8 RID: 21416
	public UIButton cancelButton;

	// Token: 0x040053A9 RID: 21417
	public UILabel body;

	// Token: 0x040053AA RID: 21418
	public FusionIcon icon;

	// Token: 0x040053AB RID: 21419
	protected float _timeRemaining = -1f;

	// Token: 0x040053AC RID: 21420
	protected UIModalModel _model;

	// Token: 0x040053AD RID: 21421
	protected bool _hasAnswered;

	// Token: 0x040053AE RID: 21422
	protected bool _canAutoBackstack = true;

	// Token: 0x040053AF RID: 21423
	protected bool _playDialogueSFX = true;

	// Token: 0x040053B0 RID: 21424
	protected bool _playFadeOut = true;

	// Token: 0x040053B1 RID: 21425
	protected TweenAlpha _ta;

	// Token: 0x040053B2 RID: 21426
	protected TweenScale _ts;

	// Token: 0x040053B3 RID: 21427
	protected static readonly float TWEEN_TIME = 0.2f;

	// Token: 0x040053B4 RID: 21428
	protected static readonly float ALPHA_TWEEN_TIME = 1f;

	// Token: 0x040053B5 RID: 21429
	protected static readonly float SIZE_TWEEN_TIME = 0.5f;
}

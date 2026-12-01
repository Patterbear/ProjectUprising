using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200098E RID: 2446
public class FusionScreenUI : MonoBehaviour, IWindowable
{
	// Token: 0x140000C2 RID: 194
	// (add) Token: 0x060049DF RID: 18911 RVA: 0x0017E480 File Offset: 0x0017C680
	// (remove) Token: 0x060049E0 RID: 18912 RVA: 0x0017E49C File Offset: 0x0017C69C
	public event Action onDestroyed;

	// Token: 0x140000C3 RID: 195
	// (add) Token: 0x060049E1 RID: 18913 RVA: 0x0017E4B8 File Offset: 0x0017C6B8
	// (remove) Token: 0x060049E2 RID: 18914 RVA: 0x0017E4D4 File Offset: 0x0017C6D4
	public event Action onClosed;

	// Token: 0x17000C26 RID: 3110
	// (get) Token: 0x060049E3 RID: 18915 RVA: 0x0017E4F0 File Offset: 0x0017C6F0
	public virtual bool AlwaysOnTop
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000C27 RID: 3111
	// (get) Token: 0x060049E4 RID: 18916 RVA: 0x0017E4F4 File Offset: 0x0017C6F4
	public virtual bool Queued
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000C28 RID: 3112
	// (get) Token: 0x060049E5 RID: 18917 RVA: 0x0017E4F8 File Offset: 0x0017C6F8
	public virtual bool HasUIBlocker
	{
		get
		{
			return this.hasUIBlocker || this.hasUIBlockerDim;
		}
	}

	// Token: 0x17000C29 RID: 3113
	// (get) Token: 0x060049E6 RID: 18918 RVA: 0x0017E510 File Offset: 0x0017C710
	public virtual bool HasUIBlockerDim
	{
		get
		{
			return this.hasUIBlockerDim;
		}
	}

	// Token: 0x17000C2A RID: 3114
	// (get) Token: 0x060049E7 RID: 18919 RVA: 0x0017E518 File Offset: 0x0017C718
	public virtual bool IsFullscreen
	{
		get
		{
			return this.isFullscreen;
		}
	}

	// Token: 0x17000C2B RID: 3115
	// (get) Token: 0x060049E8 RID: 18920 RVA: 0x0017E520 File Offset: 0x0017C720
	public virtual bool IsFullscreenPopOver
	{
		get
		{
			return this.isFullscreenPopOver;
		}
	}

	// Token: 0x17000C2C RID: 3116
	// (get) Token: 0x060049E9 RID: 18921 RVA: 0x0017E528 File Offset: 0x0017C728
	public virtual bool RenderWorldWhileFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000C2D RID: 3117
	// (get) Token: 0x060049EA RID: 18922 RVA: 0x0017E52C File Offset: 0x0017C72C
	public virtual bool AutoOpenWindow
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000C2E RID: 3118
	// (get) Token: 0x060049EB RID: 18923 RVA: 0x0017E530 File Offset: 0x0017C730
	public virtual bool AutoCloseWindow
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000C2F RID: 3119
	// (get) Token: 0x060049EC RID: 18924 RVA: 0x0017E534 File Offset: 0x0017C734
	public virtual float BackgroundUIFadeTime
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000C30 RID: 3120
	// (get) Token: 0x060049ED RID: 18925 RVA: 0x0017E53C File Offset: 0x0017C73C
	// (set) Token: 0x060049EE RID: 18926 RVA: 0x0017E544 File Offset: 0x0017C744
	public Window Window { get; set; }

	// Token: 0x17000C31 RID: 3121
	// (get) Token: 0x060049EF RID: 18927 RVA: 0x0017E550 File Offset: 0x0017C750
	// (set) Token: 0x060049F0 RID: 18928 RVA: 0x0017E558 File Offset: 0x0017C758
	public bool KeepHidden
	{
		get
		{
			return this._keepHidden;
		}
		set
		{
			this._keepHidden = value;
			UIPanel component = base.GetComponent<UIPanel>();
			if (component != null)
			{
				if (this._keepHidden)
				{
					component.alpha = 0f;
				}
				else
				{
					component.alpha = ((!this._isVisible) ? 0f : 1f);
				}
			}
		}
	}

	// Token: 0x17000C32 RID: 3122
	// (get) Token: 0x060049F1 RID: 18929 RVA: 0x0017E5BC File Offset: 0x0017C7BC
	// (set) Token: 0x060049F2 RID: 18930 RVA: 0x0017E5C4 File Offset: 0x0017C7C4
	public bool DestroyOnClose
	{
		get
		{
			return this._destroyOnClose;
		}
		set
		{
			this._destroyOnClose = value;
		}
	}

	// Token: 0x17000C33 RID: 3123
	// (get) Token: 0x060049F3 RID: 18931 RVA: 0x0017E5D0 File Offset: 0x0017C7D0
	// (set) Token: 0x060049F4 RID: 18932 RVA: 0x0017E5D8 File Offset: 0x0017C7D8
	public virtual bool DisableOnClose { get; set; }

	// Token: 0x17000C34 RID: 3124
	// (get) Token: 0x060049F5 RID: 18933 RVA: 0x0017E5E4 File Offset: 0x0017C7E4
	public List<UIPanel> Panels
	{
		get
		{
			if (this._panels == null)
			{
				this.ForceRefreshPanelList();
			}
			return this._panels;
		}
	}

	// Token: 0x060049F6 RID: 18934 RVA: 0x0017E600 File Offset: 0x0017C800
	public void SetLayerRecursively(int layer)
	{
		Transform[] componentsInChildren = base.GetComponentsInChildren<Transform>(true);
		foreach (Transform transform in componentsInChildren)
		{
			transform.gameObject.layer = layer;
		}
	}

	// Token: 0x060049F7 RID: 18935 RVA: 0x0017E63C File Offset: 0x0017C83C
	public void ForceRefreshPanelList()
	{
		this._panels = new List<UIPanel>(base.GetComponentsInChildren<UIPanel>(true));
	}

	// Token: 0x17000C35 RID: 3125
	// (get) Token: 0x060049F8 RID: 18936 RVA: 0x0017E650 File Offset: 0x0017C850
	protected bool IsAudioPlaying
	{
		get
		{
			return FusionScreenUI._currentlyPlayingAudio != FusionAudio.eEvent.None;
		}
	}

	// Token: 0x17000C36 RID: 3126
	// (get) Token: 0x060049F9 RID: 18937 RVA: 0x0017E660 File Offset: 0x0017C860
	protected bool AllowBackButtonAndClose
	{
		get
		{
			return this._allowBackButtonAndClose;
		}
	}

	// Token: 0x060049FA RID: 18938 RVA: 0x0017E668 File Offset: 0x0017C868
	public void SetAllowBackAndClose(bool allow)
	{
		this._allowBackButtonAndClose = allow;
	}

	// Token: 0x060049FB RID: 18939 RVA: 0x0017E674 File Offset: 0x0017C874
	public bool IsOpen()
	{
		return this.Window != null && this.Window.IsOpen();
	}

	// Token: 0x060049FC RID: 18940 RVA: 0x0017E690 File Offset: 0x0017C890
	public virtual Coroutine OpenWithCoroutine()
	{
		return this.Window.Open();
	}

	// Token: 0x060049FD RID: 18941 RVA: 0x0017E6A0 File Offset: 0x0017C8A0
	public virtual Coroutine CloseWithCoroutine()
	{
		if (this._allowBackButtonAndClose)
		{
			return this.Window.Close();
		}
		return null;
	}

	// Token: 0x060049FE RID: 18942 RVA: 0x0017E6BC File Offset: 0x0017C8BC
	public void Open()
	{
		this.OpenWithCoroutine();
	}

	// Token: 0x060049FF RID: 18943 RVA: 0x0017E6C8 File Offset: 0x0017C8C8
	public void Close()
	{
		this.CloseWithCoroutine();
	}

	// Token: 0x06004A00 RID: 18944 RVA: 0x0017E6D4 File Offset: 0x0017C8D4
	public void CloseAllScreensWithoutForcing()
	{
		this.CloseAllScreensInternal(false);
	}

	// Token: 0x06004A01 RID: 18945 RVA: 0x0017E6E0 File Offset: 0x0017C8E0
	public void CloseAllScreens()
	{
		this.CloseAllScreensInternal(true);
	}

	// Token: 0x06004A02 RID: 18946 RVA: 0x0017E6EC File Offset: 0x0017C8EC
	private void CloseAllScreensInternal(bool force)
	{
		UIWindowingSystem.Instance.CloseWindowsExcept(new Type[]
		{
			typeof(LoadingLogic),
			typeof(ChatTabUI),
			typeof(LightspeedTransitionUIController),
			typeof(WipeTransitionUIController)
		}, force);
	}

	// Token: 0x06004A03 RID: 18947 RVA: 0x0017E740 File Offset: 0x0017C940
	public virtual void Show(bool isShowing, float uiFadeTime)
	{
		UIPanel component = base.GetComponent<UIPanel>();
		if (component)
		{
			if (this._keepHidden)
			{
				component.alpha = 0f;
			}
			else
			{
				component.alpha = ((!isShowing) ? 0f : 1f);
			}
		}
		if (this.audioEvent != FusionAudio.eEvent.None && isShowing)
		{
			this.PostAudioEvent(isShowing);
		}
		this._isVisible = isShowing;
	}

	// Token: 0x06004A04 RID: 18948 RVA: 0x0017E7B4 File Offset: 0x0017C9B4
	public virtual void WillShow()
	{
	}

	// Token: 0x06004A05 RID: 18949 RVA: 0x0017E7B8 File Offset: 0x0017C9B8
	public virtual IEnumerator OnOpened()
	{
		this._canRegisterBackButtonAction = true;
		if (this.audioEvent != FusionAudio.eEvent.None)
		{
			this.PostAudioEvent(true);
		}
		if (this.audioEvent != FusionAudio.eEvent.None || this.forceDuckSounds)
		{
			this.ApplyDuckingSettings();
		}
		EventManager.instance.Raise(new ScreenOpenedEvent(this.screenType));
		yield break;
	}

	// Token: 0x06004A06 RID: 18950 RVA: 0x0017E7D4 File Offset: 0x0017C9D4
	public void SetLaunchParameter(string launchParameter)
	{
		this._launchParameter = launchParameter;
	}

	// Token: 0x06004A07 RID: 18951 RVA: 0x0017E7E0 File Offset: 0x0017C9E0
	public Coroutine PlayOnOpened()
	{
		return base.StartCoroutine(this.OnOpened());
	}

	// Token: 0x06004A08 RID: 18952 RVA: 0x0017E7F0 File Offset: 0x0017C9F0
	public Coroutine PlayOnClosed()
	{
		if (!base.gameObject.activeSelf)
		{
			NGUITools.SetActive(base.gameObject, true);
		}
		return base.StartCoroutine(this.OnClosed());
	}

	// Token: 0x06004A09 RID: 18953 RVA: 0x0017E828 File Offset: 0x0017CA28
	public IEnumerator WaitUntilDestroyed()
	{
		while (this != null)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06004A0A RID: 18954 RVA: 0x0017E844 File Offset: 0x0017CA44
	public virtual IEnumerator OnClosed()
	{
		if (this.audioEvent != FusionAudio.eEvent.None)
		{
			this.PostAudioEvent(false);
		}
		if (this.audioEvent != FusionAudio.eEvent.None || this.forceDuckSounds)
		{
			this.RevertDuckingSettings();
		}
		if (this.DestroyOnClose)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else if (this.DisableOnClose)
		{
			base.gameObject.SetActive(false);
		}
		if (this.onClosed != null)
		{
			this.onClosed();
		}
		yield break;
	}

	// Token: 0x06004A0B RID: 18955 RVA: 0x0017E860 File Offset: 0x0017CA60
	protected void ApplyDuckingSettings()
	{
		if (this.duckingSettings != null)
		{
			for (int i = 0; i < this.duckingSettings.Count; i++)
			{
				this.duckingSettings[i].Apply();
			}
		}
	}

	// Token: 0x06004A0C RID: 18956 RVA: 0x0017E8A8 File Offset: 0x0017CAA8
	protected void RevertDuckingSettings()
	{
		if (this.duckingSettings != null)
		{
			for (int i = 0; i < this.duckingSettings.Count; i++)
			{
				this.duckingSettings[i].Revert();
			}
		}
	}

	// Token: 0x06004A0D RID: 18957 RVA: 0x0017E8F0 File Offset: 0x0017CAF0
	protected void PostAudioEvent(bool play = true)
	{
		if (play)
		{
			if (FusionScreenUI._currentlyPlayingAudio != this.audioEvent)
			{
				if (FusionScreenUI._currentlyPlayingAudio != FusionAudio.eEvent.None)
				{
					FusionAudio.PostEvent(FusionScreenUI._currentlyPlayingAudio, false);
				}
				FusionScreenUI._currentlyPlayingAudio = this.audioEvent;
				if (this.audioEvent != FusionAudio.eEvent.None)
				{
					FusionAudio.PostEvent(this.audioEvent, true);
				}
			}
		}
		else if (FusionScreenUI._currentlyPlayingAudio == this.audioEvent)
		{
			FusionAudio.PostEvent(this.audioEvent, false);
			FusionScreenUI._currentlyPlayingAudio = FusionAudio.eEvent.None;
		}
	}

	// Token: 0x06004A0E RID: 18958 RVA: 0x0017E974 File Offset: 0x0017CB74
	protected virtual void OnDestroy()
	{
		if (this.onDestroyed != null)
		{
			this.onDestroyed();
		}
	}

	// Token: 0x06004A0F RID: 18959 RVA: 0x0017E98C File Offset: 0x0017CB8C
	protected void PushStackAction(Action action)
	{
		if (!this._canRegisterBackButtonAction)
		{
			return;
		}
		if (this._backButtonNavStack == null)
		{
			this._backButtonNavStack = new Stack<Action>();
		}
		this._backButtonNavStack.Push(action);
	}

	// Token: 0x06004A10 RID: 18960 RVA: 0x0017E9C8 File Offset: 0x0017CBC8
	public virtual bool TakeBackButtonAction()
	{
		if (!this._allowBackButtonAndClose)
		{
			return true;
		}
		if (this._backButtonNavStack == null || this._backButtonNavStack.Count == 0)
		{
			return false;
		}
		this._canRegisterBackButtonAction = false;
		this._backButtonNavStack.Pop()();
		this._canRegisterBackButtonAction = true;
		return true;
	}

	// Token: 0x04004F2C RID: 20268
	private bool _keepHidden;

	// Token: 0x04004F2D RID: 20269
	[Tutorial("Help Button", null, null, true, -1, null)]
	public GameObject helpButton;

	// Token: 0x04004F2E RID: 20270
	[Tutorial("Close Button", null, null, true, -1, null)]
	public UIButton closeButton;

	// Token: 0x04004F2F RID: 20271
	protected bool _destroyOnClose = true;

	// Token: 0x04004F30 RID: 20272
	protected bool _isVisible = true;

	// Token: 0x04004F31 RID: 20273
	protected string _launchParameter;

	// Token: 0x04004F32 RID: 20274
	protected Stack<Action> _backButtonNavStack;

	// Token: 0x04004F33 RID: 20275
	private bool _canRegisterBackButtonAction;

	// Token: 0x04004F34 RID: 20276
	private List<UIPanel> _panels;

	// Token: 0x04004F35 RID: 20277
	public eScreens screenType;

	// Token: 0x04004F36 RID: 20278
	[SerializeField]
	[HideInInspector]
	public FusionAudio.eEvent audioEvent;

	// Token: 0x04004F37 RID: 20279
	[HideInInspector]
	[SerializeField]
	public bool forceDuckSounds;

	// Token: 0x04004F38 RID: 20280
	[SerializeField]
	[HideInInspector]
	public List<AudioManager.DuckingSetting> duckingSettings = new List<AudioManager.DuckingSetting>();

	// Token: 0x04004F39 RID: 20281
	private static FusionAudio.eEvent _currentlyPlayingAudio;

	// Token: 0x04004F3A RID: 20282
	[SerializeField]
	private bool isFullscreen = true;

	// Token: 0x04004F3B RID: 20283
	[SerializeField]
	private bool isFullscreenPopOver;

	// Token: 0x04004F3C RID: 20284
	[SerializeField]
	private bool hasUIBlocker;

	// Token: 0x04004F3D RID: 20285
	[SerializeField]
	private bool hasUIBlockerDim;

	// Token: 0x04004F3E RID: 20286
	private bool _allowBackButtonAndClose = true;
}

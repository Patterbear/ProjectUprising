using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200091A RID: 2330
public class FTETutorialManager : MonoBehaviour
{
	// Token: 0x17000BB4 RID: 2996
	// (get) Token: 0x06004630 RID: 17968 RVA: 0x001696B8 File Offset: 0x001678B8
	public static FTETutorialManager Instance
	{
		get
		{
			return FTETutorialManager._manager;
		}
	}

	// Token: 0x17000BB5 RID: 2997
	// (get) Token: 0x06004631 RID: 17969 RVA: 0x001696C0 File Offset: 0x001678C0
	// (set) Token: 0x06004632 RID: 17970 RVA: 0x001696C8 File Offset: 0x001678C8
	public bool IsTutorialOngoing { get; private set; }

	// Token: 0x06004633 RID: 17971 RVA: 0x001696D4 File Offset: 0x001678D4
	public void PlayTutorial(FTETutorialModel tutorial, Action onComplete = null, bool force = false)
	{
		if (tutorial == this._currentTutorial)
		{
			return;
		}
		foreach (FTETutorialManager.QueuedTutorialData queuedTutorialData in FTETutorialManager._manager._queuedTutorials)
		{
			if (queuedTutorialData.queuedTutorial == tutorial)
			{
				return;
			}
		}
		FTETutorialManager._manager._queuedTutorials.Enqueue(new FTETutorialManager.QueuedTutorialData
		{
			queuedTutorial = tutorial,
			queuedOnComplete = onComplete,
			queuedForce = force
		});
		FTETutorialManager._manager.RunTutorials();
	}

	// Token: 0x06004634 RID: 17972 RVA: 0x0016979C File Offset: 0x0016799C
	private void PlayTutorialInternal(FTETutorialManager.QueuedTutorialData data)
	{
		this._queuedTutorials.Enqueue(data);
		this.RunTutorials();
	}

	// Token: 0x06004635 RID: 17973 RVA: 0x001697B0 File Offset: 0x001679B0
	private void RunTutorials()
	{
		if (this._coroutine == null)
		{
			this._coroutine = this.RunTutorialsCoroutine();
			base.StartCoroutine(this._coroutine);
		}
	}

	// Token: 0x06004636 RID: 17974 RVA: 0x001697E4 File Offset: 0x001679E4
	private void Awake()
	{
		FTETutorialManager._manager = this;
		EventManager.instance.AddListener<TutorialEvent>(new EventManager.EventDelegate<TutorialEvent>(this.OnTutorialEvent), 0);
		EventManager.instance.AddListener<GameStateChangedEvent>(new EventManager.EventDelegate<GameStateChangedEvent>(this.OnGameStateChanged), 0);
		UIWindowingSystem.Instance.onWindowOpens += this.OnWindowOpened;
		UIWindowingSystem.Instance.onWindowCloses += this.OnWindowClosed;
	}

	// Token: 0x06004637 RID: 17975 RVA: 0x00169854 File Offset: 0x00167A54
	private void OnDestroy()
	{
		EventManager.instance.RemoveListener<TutorialEvent>(new EventManager.EventDelegate<TutorialEvent>(this.OnTutorialEvent));
		EventManager.instance.RemoveListener<GameStateChangedEvent>(new EventManager.EventDelegate<GameStateChangedEvent>(this.OnGameStateChanged));
		UIWindowingSystem.Instance.onWindowOpens -= this.OnWindowOpened;
		UIWindowingSystem.Instance.onWindowCloses -= this.OnWindowClosed;
		this.Cleanup(false);
	}

	// Token: 0x06004638 RID: 17976 RVA: 0x001698C0 File Offset: 0x00167AC0
	private void AddEvent(eTutorialEventType type)
	{
		if (this.IsTutorialOngoing)
		{
			this._latestTutorialEvents.Enqueue(type);
		}
	}

	// Token: 0x06004639 RID: 17977 RVA: 0x001698DC File Offset: 0x00167ADC
	private void OnGameStateChanged(GameStateChangedEvent evt)
	{
		base.StopAllCoroutines();
		this._queuedTutorials.Clear();
		this.Cleanup(false);
	}

	// Token: 0x0600463A RID: 17978 RVA: 0x001698F8 File Offset: 0x00167AF8
	private void OnTutorialEvent(TutorialEvent evt)
	{
		this.AddEvent(evt.TutorialEventType);
	}

	// Token: 0x0600463B RID: 17979 RVA: 0x00169908 File Offset: 0x00167B08
	private bool ShouldIgnoreWindowEventForWindowableType(Type type)
	{
		return type == typeof(UILoadingSpinner) || type.IsSubclassOf(typeof(UILoadingSpinner)) || type == typeof(TutorialControlSet) || type.IsSubclassOf(typeof(TutorialControlSet)) || type == typeof(ToastDialogueController) || type.IsSubclassOf(typeof(ToastDialogueController));
	}

	// Token: 0x0600463C RID: 17980 RVA: 0x00169984 File Offset: 0x00167B84
	private void OnWindowOpened(Window window)
	{
		if (window != null && window.windowable != null && !this.ShouldIgnoreWindowEventForWindowableType(window.windowable.GetType()))
		{
			this.AddEvent(eTutorialEventType.ScreenOpened);
		}
	}

	// Token: 0x0600463D RID: 17981 RVA: 0x001699B8 File Offset: 0x00167BB8
	private void OnWindowClosed(Window window)
	{
		if (window != null && window.windowable != null && !this.ShouldIgnoreWindowEventForWindowableType(window.windowable.GetType()))
		{
			this.AddEvent(eTutorialEventType.ScreenClosed);
		}
	}

	// Token: 0x0600463E RID: 17982 RVA: 0x001699EC File Offset: 0x00167BEC
	private FTETutorialModel GetNextAvailableTutorial()
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		List<FTETutorialModel> tutorials = FTETutorialCatalog.Instance.tutorials;
		for (int i = 0; i < tutorials.Count; i++)
		{
			if (tutorials[i] != null && !currentRecord.FlagsRecord.FlagCheck(tutorials[i].flagSetOnCompletion) && tutorials[i].showConditions.EvaluateConditions())
			{
				return tutorials[i];
			}
		}
		return null;
	}

	// Token: 0x0600463F RID: 17983 RVA: 0x00169A70 File Offset: 0x00167C70
	private IEnumerator RunTutorialsCoroutine()
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		if (GameStateManager.Instance.State == eGameState.Overworld)
		{
			while (!GameStateManager.Instance.GetGameState<GameStateOverworld>().DoneShowingStartingUI)
			{
				yield return null;
			}
		}
		while (this._queuedTutorials.Count > 0)
		{
			FTETutorialManager.QueuedTutorialData data = this._queuedTutorials.Dequeue();
			FTETutorialModel tutorial = data.queuedTutorial;
			this._currentTutorial = tutorial;
			bool force = data.queuedForce;
			Action onComplete = data.queuedOnComplete;
			if (!(tutorial == null))
			{
				if (!tutorial.CanShow && !force)
				{
					if (tutorial.CanBypass && FlagsCatalog.Instance.GetModel(tutorial.flagSetOnCompletion) != null)
					{
						currentRecord.FlagsRecord.FlagSet(tutorial.flagSetOnCompletion, true);
					}
					if (onComplete != null)
					{
						onComplete();
					}
				}
				else
				{
					this.IsTutorialOngoing = true;
					this.Lockup();
					while (UIUtils.IsLoadingScreenUp)
					{
						if (GameStateManager.Instance.State != eGameState.Overworld && GameStateManager.Instance.State != eGameState.GachaMachine)
						{
							this.Cleanup(true);
							yield break;
						}
						yield return null;
					}
					bool hasCheckedFlag = false;
					for (int stepIndex = 0; stepIndex < tutorial.steps.Count; stepIndex++)
					{
						this._latestTutorialEvents.Clear();
						this._currentStep = tutorial.steps[stepIndex];
						if (this._currentStep != null)
						{
							if (this._currentStep.items.Find((FTETutorialElement item) => item.type == FTETutorialElement.eHighlightType.HUD) != null)
							{
								UIHierarchyHelper.Instance.Reload(true, false, false);
								if (this._currentStep.closeWindowsIfAccessingHud)
								{
									UIWindowingSystem.Instance.CloseAllWindows(false);
								}
							}
							UIWindowingSystem.Instance.InterruptExitStack();
							if (UIWindowingSystem.Instance == null || UIHierarchyHelper.Instance == null || UIUtils.IsLoadingScreenUp)
							{
								if (this._currentStep != null)
								{
									this._currentStep.Stop();
								}
								if (onComplete != null)
								{
									onComplete();
								}
								this.Cleanup(true);
								yield break;
							}
							if (this._currentStep.initialDelay > 0f)
							{
								yield return new WaitForSeconds(this._currentStep.initialDelay);
							}
							if (this._currentStep.noBlocker && this._inputBlocker != null)
							{
								UnityEngine.Object.Destroy(this._inputBlocker.gameObject);
								this._inputBlocker = null;
							}
							else if (!this._currentStep.noBlocker && this._inputBlocker == null)
							{
								this._inputBlocker = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GlobalUI_Elements/UI_TutorialHighlighter", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
							}
							if (!this._currentStep.noBlocker && this._inputBlocker != null)
							{
								this._inputBlocker.GetComponent<UIPanel>().depth = 0;
								this._inputBlocker.transform.FindChild("Background").GetComponent<UIWidget>().alpha = this._currentStep.blockerAlpha;
							}
							string[] extraData;
							if (!this._currentStep.Start(this._inputBlocker, out extraData))
							{
								Debug.LogError(string.Concat(new object[]
								{
									"Failed to start step ",
									stepIndex,
									" of the ",
									tutorial.name,
									" tutorial."
								}));
							}
							else
							{
								yield return null;
								UIHierarchyHelper.Instance.EnableUIInteraction(true);
								UIWindowingSystem.Instance.IsLocked = false;
								if (this._currentStep.ShowText)
								{
									TutorialInstructionsUI.ShowInstructions(this._currentStep.GetInstructionsData(extraData));
								}
								else
								{
									TutorialInstructionsUI.HideInstructions(0.5f, false);
								}
								bool canContinue = false;
								while (!canContinue)
								{
									if (this._currentStep.dismissEvent == eTutorialEventType.Tap)
									{
										bool isTapping = Input.GetMouseButtonDown(0);
										if (!isTapping && Input.touchSupported && Input.touchCount > 0)
										{
											for (int i = 0; i < Input.touchCount; i++)
											{
												if (Input.touches[i].phase == TouchPhase.Began)
												{
													isTapping = true;
													break;
												}
											}
										}
										if (isTapping)
										{
											this._latestTutorialEvents.Enqueue(eTutorialEventType.Tap);
										}
									}
									while (this._latestTutorialEvents.Count > 0)
									{
										eTutorialEventType evt = this._latestTutorialEvents.Dequeue();
										bool endCurrentStep = false;
										if (evt == eTutorialEventType.GameStateAboutToChange)
										{
											if (this._currentStep != null)
											{
												this._currentStep.Stop();
											}
											if (onComplete != null)
											{
												onComplete();
											}
											this.Cleanup(true);
											yield break;
										}
										if (evt == this._currentStep.dismissEvent)
										{
											endCurrentStep = true;
										}
										else if (this._currentStep.noBlocker && this._currentStep.refreshEvents.Contains(evt))
										{
											stepIndex--;
											endCurrentStep = true;
										}
										if (endCurrentStep)
										{
											canContinue = true;
											break;
										}
									}
									if (!canContinue)
									{
										yield return null;
									}
								}
								if (this._currentStep.setFlagAfterThisStep && !hasCheckedFlag)
								{
									hasCheckedFlag = true;
									currentRecord.FlagsRecord.FlagSet(tutorial.flagSetOnCompletion, true);
								}
								if (this._currentStep.sendBIEvent)
								{
									FusionTelemetry.PostPrologueEvent(this._currentStep.biEvent);
								}
								this._currentStep.Stop();
								this.Lockup();
							}
						}
					}
					if (!hasCheckedFlag)
					{
						currentRecord.FlagsRecord.FlagSet(tutorial.flagSetOnCompletion, true);
					}
					if (onComplete != null)
					{
						onComplete();
					}
				}
			}
		}
		this.Cleanup(false);
		yield break;
	}

	// Token: 0x06004640 RID: 17984 RVA: 0x00169A8C File Offset: 0x00167C8C
	private void Lockup()
	{
		UIHierarchyHelper.Instance.EnableUIInteraction(false);
		UIWindowingSystem.Instance.ToastBlocked = true;
		UIDragScrollView.dragEnabled = false;
		UIWindowingSystem.Instance.IsLocked = true;
	}

	// Token: 0x06004641 RID: 17985 RVA: 0x00169AC0 File Offset: 0x00167CC0
	private void Cleanup(bool noFadeOut = false)
	{
		if (this._currentStep != null)
		{
			this._currentStep.Stop();
			this._currentStep = null;
		}
		this._currentTutorial = null;
		this._coroutine = null;
		this.IsTutorialOngoing = false;
		TutorialInstructionsUI.HideInstructions((!noFadeOut) ? 0.5f : 0f, true);
		if (UIHierarchyHelper.Instance != null)
		{
			UIHierarchyHelper.Instance.EnableUIInteraction(true);
		}
		if (UIWindowingSystem.Instance != null)
		{
			UIWindowingSystem.Instance.IsLocked = false;
			UIWindowingSystem.Instance.ToastBlocked = false;
		}
		if (this._inputBlocker != null)
		{
			UnityEngine.Object.Destroy(this._inputBlocker);
			this._inputBlocker = null;
		}
		UIDragScrollView.dragEnabled = true;
	}

	// Token: 0x04004BA9 RID: 19369
	private Queue<eTutorialEventType> _latestTutorialEvents = new Queue<eTutorialEventType>();

	// Token: 0x04004BAA RID: 19370
	private GameObject _inputBlocker;

	// Token: 0x04004BAB RID: 19371
	private Queue<FTETutorialManager.QueuedTutorialData> _queuedTutorials = new Queue<FTETutorialManager.QueuedTutorialData>();

	// Token: 0x04004BAC RID: 19372
	private IEnumerator _coroutine;

	// Token: 0x04004BAD RID: 19373
	private FTETutorialStep _currentStep;

	// Token: 0x04004BAE RID: 19374
	private FTETutorialModel _currentTutorial;

	// Token: 0x04004BAF RID: 19375
	private static FTETutorialManager _manager;

	// Token: 0x0200091B RID: 2331
	private struct QueuedTutorialData
	{
		// Token: 0x04004BB1 RID: 19377
		public FTETutorialModel queuedTutorial;

		// Token: 0x04004BB2 RID: 19378
		public Action queuedOnComplete;

		// Token: 0x04004BB3 RID: 19379
		public bool queuedForce;
	}
}

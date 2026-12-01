using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007B2 RID: 1970
public class SectorMapBaseUIController<T> : FusionScreenUI where T : MapElementBase
{
	// Token: 0x1700079C RID: 1948
	// (get) Token: 0x06003924 RID: 14628 RVA: 0x00142A54 File Offset: 0x00140C54
	public override bool IsFullscreenPopOver
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700079D RID: 1949
	// (get) Token: 0x06003925 RID: 14629 RVA: 0x00142A58 File Offset: 0x00140C58
	public FusionSectorRoot SectorRoot
	{
		get
		{
			return this._manager.SectorRoot;
		}
	}

	// Token: 0x1700079E RID: 1950
	// (get) Token: 0x06003926 RID: 14630 RVA: 0x00142A68 File Offset: 0x00140C68
	public FusionStarSystem BattleSystem
	{
		get
		{
			return this._battleSystem;
		}
	}

	// Token: 0x1700079F RID: 1951
	// (get) Token: 0x06003927 RID: 14631 RVA: 0x00142A70 File Offset: 0x00140C70
	public eBattleStatusType BattleStatus
	{
		get
		{
			return this._battleStatus;
		}
	}

	// Token: 0x170007A0 RID: 1952
	// (get) Token: 0x06003928 RID: 14632 RVA: 0x00142A78 File Offset: 0x00140C78
	// (set) Token: 0x06003929 RID: 14633 RVA: 0x00142A80 File Offset: 0x00140C80
	public FusionSectorBattleInstance CurrentBattle { get; protected set; }

	// Token: 0x170007A1 RID: 1953
	// (get) Token: 0x0600392A RID: 14634 RVA: 0x00142A8C File Offset: 0x00140C8C
	public T MapElement
	{
		get
		{
			return this._mapElement;
		}
	}

	// Token: 0x170007A2 RID: 1954
	// (get) Token: 0x0600392B RID: 14635 RVA: 0x00142A94 File Offset: 0x00140C94
	public virtual bool ShowTitleBanner
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600392C RID: 14636 RVA: 0x00142A98 File Offset: 0x00140C98
	public virtual void Awake()
	{
		this._manager = Hub.Instance.GetManager<FusionSectorBattleManager>();
		this._backButtons = base.GetComponentsInChildren<SectorMapBackButtonUIComponent>();
		if (this.ShowTitleBanner)
		{
			this._titleBanner = GameUtils.LoadChild(base.gameObject, "UIPrefabs/SectorMap/UI_SystemTitle_Container");
		}
	}

	// Token: 0x0600392D RID: 14637 RVA: 0x00142AE4 File Offset: 0x00140CE4
	public void GoToCurrentSocialSpace()
	{
		FusionWorld currentWorld = SectorMapHelper.GetCurrentWorld();
		SectorMapBaseUIController<FusionSector>.ShowSystemMap(currentWorld.Parent, false);
	}

	// Token: 0x0600392E RID: 14638 RVA: 0x00142B04 File Offset: 0x00140D04
	protected virtual void OnEnable()
	{
	}

	// Token: 0x0600392F RID: 14639 RVA: 0x00142B08 File Offset: 0x00140D08
	protected virtual void OnDisable()
	{
		TutorialComponent component = base.GetComponent<TutorialComponent>();
		if (component != null)
		{
			component.TurnOffTutorials();
		}
	}

	// Token: 0x06003930 RID: 14640 RVA: 0x00142B30 File Offset: 0x00140D30
	public static string GetVFXPath(string name)
	{
		return "Bundles/VFX/FX_SWAT_SectorMap/" + name;
	}

	// Token: 0x06003931 RID: 14641 RVA: 0x00142B40 File Offset: 0x00140D40
	public override IEnumerator OnOpened()
	{
		yield return base.StartCoroutine(base.OnOpened());
		this.ShowBackground(true);
		yield break;
	}

	// Token: 0x06003932 RID: 14642 RVA: 0x00142B5C File Offset: 0x00140D5C
	public override void Show(bool isShowing, float uiFadeTime)
	{
		base.Show(isShowing, uiFadeTime);
		this.ShowBackground(isShowing);
		if (isShowing && this._hasPlayedIntro && this.battleStatusDisplay != null)
		{
			this.battleStatusDisplay.ClearBarsForAnimation();
			base.StartCoroutine(this.battleStatusDisplay.AnimateBars());
		}
	}

	// Token: 0x06003933 RID: 14643 RVA: 0x00142BB8 File Offset: 0x00140DB8
	private void ShowBackground(bool isShowing)
	{
		if (this.backgroundHolder != null)
		{
			this.backgroundHolder.SetActive(isShowing);
		}
		if (this.vfxCamera != null)
		{
			this.vfxCamera.gameObject.SetActive(isShowing);
		}
	}

	// Token: 0x06003934 RID: 14644 RVA: 0x00142C04 File Offset: 0x00140E04
	public void SetMapElement(T mapElementBase)
	{
		this.CleanUp();
		this._mapElement = mapElementBase;
		if (this.nameLabel != null)
		{
			this.nameLabel.LiteralText = this._mapElement.DisplayName;
		}
		if (this.battleStatusDisplayTarget != null && this.battleStatusDisplay == null)
		{
			GameObject gameObject = GameUtils.LoadChild(this.battleStatusDisplayTarget.gameObject, "UIPrefabs/SectorMap/UI_SectorBattleStatus_Container");
			this.battleStatusDisplay = gameObject.GetComponent<SectorBattleStatusUIController>();
			if (this.battleStatusDisplay != null)
			{
				this.battleStatusDisplayTarget.UpdateAnchors();
				this.battleStatusDisplay.sizeWidget.width = this.battleStatusDisplayTarget.width;
				this.battleStatusDisplay.sizeWidget.height = this.battleStatusDisplayTarget.height;
			}
		}
		if (this.battleStatusDisplay != null)
		{
			if (GlobalUIData.Instance.sectorBattlesAvailable.EvaluateCondition())
			{
				FusionSector fusionSector = this.SectorRoot.Sectors[0];
				this._battleSystem = null;
				for (int i = 0; i < fusionSector.StarSystems.Count; i++)
				{
					FusionStarSystem fusionStarSystem = fusionSector.StarSystems[i];
					FusionSectorBattleInstance fusionSectorBattleInstance = fusionStarSystem.SectorBattleInstances.Find((FusionSectorBattleInstance match) => match.Type == eFusionSectorBattleInstanceType.Resistance);
					FusionSectorBattleInstance fusionSectorBattleInstance2 = fusionStarSystem.SectorBattleInstances.Find((FusionSectorBattleInstance match) => match.Type == eFusionSectorBattleInstanceType.Empire);
					this._battleStatus = eBattleStatusType.None;
					if (fusionSectorBattleInstance != null)
					{
						if (fusionSectorBattleInstance.Status == eFusionSectorBattleInstanceStatus.Live || fusionSectorBattleInstance.Status == eFusionSectorBattleInstanceStatus.Resolution)
						{
							this._battleStatus = eBattleStatusType.Live;
						}
						else if (fusionSectorBattleInstance.Status == eFusionSectorBattleInstanceStatus.Preparation)
						{
							this._battleStatus = eBattleStatusType.CountdownToStart;
						}
						else if (fusionStarSystem.CounterAttackInProgress && mapElementBase is FusionSector)
						{
							this._battleStatus = eBattleStatusType.Counterattack;
						}
					}
					if (this._battleStatus == eBattleStatusType.None && fusionSectorBattleInstance2 != null)
					{
						if (fusionSectorBattleInstance2.Status == eFusionSectorBattleInstanceStatus.Live || fusionSectorBattleInstance2.Status == eFusionSectorBattleInstanceStatus.Resolution)
						{
							this._battleStatus = eBattleStatusType.Live;
						}
						else if (fusionSectorBattleInstance2.Status == eFusionSectorBattleInstanceStatus.Preparation)
						{
							this._battleStatus = eBattleStatusType.CountdownToStart;
						}
						else if (fusionStarSystem.CounterAttackInProgress && mapElementBase is FusionSector)
						{
							this._battleStatus = eBattleStatusType.Counterattack;
						}
					}
					if (this._battleStatus != eBattleStatusType.None && this._battleStatus != eBattleStatusType.FillingReadiness)
					{
						this._battleSystem = fusionStarSystem;
						if (fusionSectorBattleInstance != null)
						{
							this.CurrentBattle = fusionSectorBattleInstance;
						}
						else
						{
							this.CurrentBattle = fusionSectorBattleInstance2;
						}
						break;
					}
				}
			}
			else
			{
				this._battleStatus = eBattleStatusType.Locked;
			}
			if (this._battleSystem == null && mapElementBase is FusionStarSystem)
			{
				this._battleSystem = (mapElementBase as FusionStarSystem);
				if (this._battleStatus != eBattleStatusType.Locked)
				{
					this._battleStatus = eBattleStatusType.FillingReadiness;
				}
			}
			this.battleStatusDisplay.SetBattleSystemAndStatus(this._mapElement, this._battleSystem, this._battleStatus);
		}
		if (this._backButtons != null)
		{
			foreach (SectorMapBackButtonUIComponent sectorMapBackButtonUIComponent in this._backButtons)
			{
				sectorMapBackButtonUIComponent.SetMapElement(this._mapElement);
			}
		}
		if (this.IsFullscreen)
		{
			FusionSectorBattleInstance ongoingBattle = SectorMapHelper.GetOngoingBattle();
			if (ongoingBattle != null && ongoingBattle.Status == eFusionSectorBattleInstanceStatus.Live)
			{
				if (ongoingBattle.Type == eFusionSectorBattleInstanceType.Empire)
				{
					this.audioEvent = FusionAudio.eEvent.Music_SectorMap_Hi_Imperial;
				}
				else
				{
					this.audioEvent = FusionAudio.eEvent.Music_SectorMap_Hi_Rebel;
				}
			}
			else if (ongoingBattle != null && ongoingBattle.Status == eFusionSectorBattleInstanceStatus.Preparation)
			{
				this.audioEvent = FusionAudio.eEvent.Music_SectorMap_Med;
			}
			else
			{
				this.audioEvent = FusionAudio.eEvent.Music_SectorMap_Lo;
			}
			if (this.Window != null && this.Window.IsOpen())
			{
				base.PostAudioEvent(true);
			}
		}
		if (this._titleBanner != null)
		{
			SectorMapTitleUIComponent component = this._titleBanner.GetComponent<SectorMapTitleUIComponent>();
			if (component != null)
			{
				component.SetMapElement(this._mapElement);
			}
		}
		this.ChangeMapElement(this._mapElement);
	}

	// Token: 0x06003935 RID: 14645 RVA: 0x00143058 File Offset: 0x00141258
	protected void Update()
	{
		if (this._shouldPlayIntro)
		{
			base.StartCoroutine(this.PlayIntroAnimation());
			this._shouldPlayIntro = false;
		}
	}

	// Token: 0x06003936 RID: 14646 RVA: 0x0014307C File Offset: 0x0014127C
	protected virtual void ChangeMapElement(T mapElementBase)
	{
	}

	// Token: 0x06003937 RID: 14647 RVA: 0x00143080 File Offset: 0x00141280
	protected virtual IEnumerator PlayIntroAnimation()
	{
		this._hasPlayedIntro = false;
		if (this.battleStatusDisplay != null)
		{
			this.battleStatusDisplay.ClearBarsForAnimation();
		}
		UITweener titleTweener = null;
		if (this._titleBanner != null)
		{
			this._titleBanner.SetActive(true);
			titleTweener = this._titleBanner.GetComponent<UITweener>();
			titleTweener.ResetToBeginning();
		}
		yield return base.StartCoroutine(UIHierarchyHelper.Instance.WaitForLoadAndPlace());
		UITweenActivator panelTweener = new UITweenActivator(base.gameObject, 1, true);
		panelTweener.SetGameObjectsInvisible();
		while (WipeTransitionUIController.IsInTransition)
		{
			yield return null;
		}
		if (this._titleBanner != null)
		{
			titleTweener.PlayForward();
			while (titleTweener.enabled)
			{
				yield return null;
			}
			this._titleBanner.SetActive(false);
		}
		panelTweener.PlayForward();
		if (this.battleStatusDisplay != null)
		{
			yield return base.StartCoroutine(this.battleStatusDisplay.AnimateBars());
		}
		CharacterRecord characterRecord = CharacterManager.Instance.CurrentCharacter;
		FusionSectorBattleInstance ongoingBattle = SectorMapHelper.GetOngoingBattle();
		if (characterRecord != null && ongoingBattle != null && characterRecord.ProgressFlagsRecord.lastSectorBattleWhereReadinessConverted != ongoingBattle.SectorBattleInstanceId)
		{
			FusionSectorBattleParticipant participant = SectorMapHelper.GetParticipant();
			if (participant != null && participant.BattlePlansConverted > 0)
			{
				BattlePlansConvertedModalModel modalModel = new BattlePlansConvertedModalModel(participant.ReadinessEarned, participant.BattlePlansConverted);
				modalModel.CreateAndShow();
				characterRecord.ProgressFlagsRecord.lastSectorBattleWhereReadinessConverted = ongoingBattle.SectorBattleInstanceId;
				CharacterManager.Instance.UpdateCharacter(characterRecord, false, null, true, false);
				yield return base.StartCoroutine(modalModel.WaitForClose());
			}
		}
		this._hasPlayedIntro = true;
		yield break;
	}

	// Token: 0x06003938 RID: 14648 RVA: 0x0014309C File Offset: 0x0014129C
	protected virtual void CleanUp()
	{
		if (this._instantiatedVFX != null)
		{
			this._instantiatedVFX.SetActive(false);
			UnityEngine.Object.Destroy(this._instantiatedVFX);
		}
	}

	// Token: 0x06003939 RID: 14649 RVA: 0x001430D4 File Offset: 0x001412D4
	public static void Preload(FusionStarSystem starSystem = null)
	{
		SectorMapUICache.sectorMapUIController = GameUtils.LoadChild(UIWindowingSystem.Instance.gameObject, "UIPrefabs/SectorMap/UI_SectorMap_Container").GetComponent<SectorMapUIController>();
		SectorMapUICache.sectorMapUIController.gameObject.SetActive(false);
		SectorMapUICache.sectorMapUIController._shouldPlayIntro = false;
		SectorMapUICache.systemMapUIController = GameUtils.LoadChild(UIWindowingSystem.Instance.gameObject, "UIPrefabs/SectorMap/UI_SystemMap_Container").GetComponent<SystemMapUIController>();
		SectorMapUICache.systemMapUIController.gameObject.SetActive(false);
		starSystem = ((starSystem == null) ? SectorMapHelper.GetCurrentStarSystem() : starSystem);
		if (starSystem != null)
		{
			SectorMapUICache.systemMapUIController.SetMapElement(starSystem);
		}
		SectorMapUICache.systemMapUIController._shouldPlayIntro = false;
	}

	// Token: 0x0600393A RID: 14650 RVA: 0x00143178 File Offset: 0x00141378
	public static IEnumerator WaitForStarSystemLoad()
	{
		while (SectorMapUICache.systemMapUIController != null && !SectorMapUICache.systemMapUIController.IsLoaded)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x0600393B RID: 14651 RVA: 0x0014318C File Offset: 0x0014138C
	public static void Unload()
	{
		if (SectorMapUICache.sectorMapUIController != null)
		{
			if (SectorMapUICache.sectorMapUIController.IsOpen())
			{
				SectorMapUICache.sectorMapUIController.DestroyOnClose = true;
				SectorMapUICache.sectorMapUIController.Close();
			}
			else
			{
				UnityEngine.Object.Destroy(SectorMapUICache.sectorMapUIController.gameObject);
			}
		}
		if (SectorMapUICache.systemMapUIController != null)
		{
			if (SectorMapUICache.systemMapUIController.IsOpen())
			{
				SectorMapUICache.systemMapUIController.DestroyOnClose = true;
				SectorMapUICache.systemMapUIController.Close();
			}
			else
			{
				UnityEngine.Object.Destroy(SectorMapUICache.systemMapUIController.gameObject);
			}
		}
		SectorMapUICache.sectorMapUIController = null;
		SectorMapUICache.systemMapUIController = null;
	}

	// Token: 0x0600393C RID: 14652 RVA: 0x00143238 File Offset: 0x00141438
	public static SectorMapUIController ShowSectorMap()
	{
		SectorMapUIController sectorMapUIController = UIWindowingSystem.Instance.FindTopmostWindowable<SectorMapUIController>();
		if (sectorMapUIController == null)
		{
			sectorMapUIController = SectorMapUICache.sectorMapUIController;
		}
		if (sectorMapUIController != null)
		{
			TransitionFactory.CreateWipeTransition(WipeTransitionUIController.eDirection.RightToLeft, sectorMapUIController.gameObject);
		}
		else
		{
			sectorMapUIController = TransitionFactory.CreateWipeTransition(WipeTransitionUIController.eDirection.RightToLeft, "UIPrefabs/SectorMap/UI_SectorMap_Container").NewUI.GetComponent<SectorMapUIController>();
			SectorMapUICache.sectorMapUIController = sectorMapUIController;
		}
		sectorMapUIController.SetMapElement(SectorMapHelper.GetSectorRoot().Sectors[0]);
		sectorMapUIController._shouldPlayIntro = true;
		sectorMapUIController.ApplyDuckingSettings();
		return sectorMapUIController;
	}

	// Token: 0x0600393D RID: 14653 RVA: 0x001432C0 File Offset: 0x001414C0
	public static SystemMapUIController ShowSystemMap(FusionStarSystem starSystem, bool skipTransition = false)
	{
		SystemMapUIController systemMap = UIWindowingSystem.Instance.FindTopmostWindowable<SystemMapUIController>();
		if (systemMap == null)
		{
			systemMap = SectorMapUICache.systemMapUIController;
		}
		TransitionUIController transitionUIController = null;
		if (systemMap != null)
		{
			if (skipTransition)
			{
				TransitionUIController.BringUIToFront(systemMap.gameObject, true);
			}
			else
			{
				transitionUIController = TransitionFactory.CreateWipeTransition(WipeTransitionUIController.eDirection.RightToLeft, systemMap.gameObject);
			}
		}
		else
		{
			transitionUIController = TransitionFactory.CreateWipeTransition(WipeTransitionUIController.eDirection.RightToLeft, "UIPrefabs/SectorMap/UI_SystemMap_Container");
			systemMap = transitionUIController.NewUI.GetComponent<SystemMapUIController>();
			SectorMapUICache.systemMapUIController = systemMap;
		}
		transitionUIController.onReady += delegate()
		{
			systemMap.SetMapElement(starSystem);
			systemMap._shouldPlayIntro = true;
		};
		SectorMapHelper.FireMapBIEvent(FusionTelemetry.eTutorialEvent.TapMapIcon);
		return systemMap;
	}

	// Token: 0x0600393E RID: 14654 RVA: 0x00143394 File Offset: 0x00141594
	public static void OpenSectorMap()
	{
		if (GlobalUIData.Instance.sectorBattlesAvailable.EvaluateCondition())
		{
			SectorMapBaseUIController<T>.ShowSectorMap();
		}
		else
		{
			SectorMapBaseUIController<T>.ShowSystemMap(SectorMapHelper.GetCurrentStarSystem(), false);
		}
	}

	// Token: 0x0600393F RID: 14655 RVA: 0x001433C4 File Offset: 0x001415C4
	public static WorldDetailsUIController ShowWorldDetails(FusionWorld world, WorldDetailsUIController.eTab tab, UIAnchor.Side side = UIAnchor.Side.Left)
	{
		Window window = UIWindowingSystem.Instance.FindTopmostWindowableExcludingTypes(new Type[]
		{
			typeof(TutorialControlSet)
		}).Window;
		if (window == null || window.windowObject == null)
		{
			DebugSystem.LogError("Cannot open world details without system map");
			return null;
		}
		SystemMapUIController systemMap = window.windowObject.GetComponent<SystemMapUIController>();
		if (systemMap == null)
		{
			DebugSystem.LogError("Cannot open world details without system map");
			return null;
		}
		SectorMapHelper.FireMapBIEvent(FusionTelemetry.eTutorialEvent.TapWorld);
		List<QuestLine> eligibleQuestLines = WorldDetailsUIController.GetEligibleQuestLines(world);
		if (eligibleQuestLines.Count == 1 && world.SocialSpaces.Count == 0)
		{
			Coroutines.Run(StoryManager.Instance.UIManager.FailTasksOrStartQuestLine(eligibleQuestLines[0]));
			return null;
		}
		if (eligibleQuestLines.Count == 0 && world.SocialSpaces.Count == 1 && ServerConditionTests.ArePrereqsMet(world.SocialSpaces[0].Conditions))
		{
			SectorMapHelper.ShowGoToSocialSpaceModal(world.SocialSpaces[0]);
			return null;
		}
		systemMap.HideUI();
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/SectorMap/UI_SystemLocation_Container", UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(side), false);
		if (gameObject == null)
		{
			return null;
		}
		WorldDetailsUIController component = gameObject.GetComponent<WorldDetailsUIController>();
		component.SetEligibleQuests(eligibleQuestLines);
		component.SetMapElement(world);
		component.SetSide(side);
		component.SetTab(tab);
		component.onClosed += delegate()
		{
			if (systemMap != null)
			{
				systemMap.ShowUI();
			}
		};
		return component;
	}

	// Token: 0x06003940 RID: 14656 RVA: 0x0014354C File Offset: 0x0014174C
	public static WorldDetailsUIController ShowSocialSpaces(FusionWorld world, UIAnchor.Side side = UIAnchor.Side.Left)
	{
		return SectorMapBaseUIController<FusionStarSystem>.ShowWorldDetails(world, WorldDetailsUIController.eTab.Locations, side);
	}

	// Token: 0x06003941 RID: 14657 RVA: 0x00143564 File Offset: 0x00141764
	public static BattleLeaderboardUIController ShowBattleLeaderboard(FusionStarSystem system, eBattleLeaderboardTime time = eBattleLeaderboardTime.Last, bool hasBackButton = false)
	{
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/SectorMap/UI_SectorBattleLeaderboard_Container", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
		BattleLeaderboardUIController component = gameObject.GetComponent<BattleLeaderboardUIController>();
		BattleLeaderboard component2 = gameObject.GetComponent<BattleLeaderboard>();
		component2.CurrentStarSystem = system;
		component2.SetTimeAndType(time, eBattleLeaderboardType.Player);
		component.SetStarSystem(system, hasBackButton);
		return component;
	}

	// Token: 0x06003942 RID: 14658 RVA: 0x001435B0 File Offset: 0x001417B0
	public static SectorBattleRewardDetailsUIController ShowBattlePrizes()
	{
		FusionSectorBattleInstance ongoingBattle = SectorMapHelper.GetOngoingBattle();
		if (ongoingBattle != null)
		{
			SectorBattleRewardDetailsUIController component = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/SectorMap/UI_BattleRankedPrizes_Container", UIHierarchyHelper.eUIType.None, null, false).GetComponent<SectorBattleRewardDetailsUIController>();
			FusionSectorBattleParticipant participant = Hub.Instance.GetManager<FusionSectorBattleManager>().Participant;
			component.Initialize(ongoingBattle, ongoingBattle.GetRankBracket(participant.CurrentRank));
			return component;
		}
		return null;
	}

	// Token: 0x04004262 RID: 16994
	public GameObject backgroundHolder;

	// Token: 0x04004263 RID: 16995
	public GameObject backButtonHolder;

	// Token: 0x04004264 RID: 16996
	public UILabel nameLabel;

	// Token: 0x04004265 RID: 16997
	[Tutorial("Sector Battle Status", null, null, true, -1, null)]
	public UIWidget battleStatusDisplayTarget;

	// Token: 0x04004266 RID: 16998
	public Camera vfxCamera;

	// Token: 0x04004267 RID: 16999
	public UIButton goToMeButton;

	// Token: 0x04004268 RID: 17000
	protected T _mapElement;

	// Token: 0x04004269 RID: 17001
	protected FusionSectorBattleManager _manager;

	// Token: 0x0400426A RID: 17002
	protected SectorMapBackButtonUIComponent[] _backButtons;

	// Token: 0x0400426B RID: 17003
	private SectorBattleStatusUIController battleStatusDisplay;

	// Token: 0x0400426C RID: 17004
	protected eBattleStatusType _battleStatus;

	// Token: 0x0400426D RID: 17005
	protected FusionStarSystem _battleSystem;

	// Token: 0x0400426E RID: 17006
	protected GameObject _instantiatedVFX;

	// Token: 0x0400426F RID: 17007
	protected bool _shouldPlayIntro;

	// Token: 0x04004270 RID: 17008
	private bool _hasPlayedIntro;

	// Token: 0x04004271 RID: 17009
	private GameObject _titleBanner;
}

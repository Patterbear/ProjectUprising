using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007C1 RID: 1985
[Tutorial("System Map", null, null, false, -1, null)]
public class SystemMapUIController : SectorMapBaseUIController<FusionStarSystem>
{
	// Token: 0x170007B2 RID: 1970
	// (get) Token: 0x06003990 RID: 14736 RVA: 0x00144A8C File Offset: 0x00142C8C
	public override bool AutoCloseWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007B3 RID: 1971
	// (get) Token: 0x06003991 RID: 14737 RVA: 0x00144A90 File Offset: 0x00142C90
	// (set) Token: 0x06003992 RID: 14738 RVA: 0x00144A98 File Offset: 0x00142C98
	public bool IsLoaded { get; private set; }

	// Token: 0x170007B4 RID: 1972
	// (get) Token: 0x06003993 RID: 14739 RVA: 0x00144AA4 File Offset: 0x00142CA4
	// (set) Token: 0x06003994 RID: 14740 RVA: 0x00144AAC File Offset: 0x00142CAC
	public static bool IsSystemMapOpen { get; private set; }

	// Token: 0x06003995 RID: 14741 RVA: 0x00144AB4 File Offset: 0x00142CB4
	public override void Awake()
	{
		base.Awake();
		base.DestroyOnClose = false;
		this.DisableOnClose = true;
	}

	// Token: 0x06003996 RID: 14742 RVA: 0x00144ACC File Offset: 0x00142CCC
	protected override void ChangeMapElement(FusionStarSystem starSystem)
	{
		SystemMapUIController.IsSystemMapOpen = true;
		this.IsLoaded = false;
		foreach (GameObject gameObject in this._banners)
		{
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		this._banners.Clear();
		base.ChangeMapElement(starSystem);
		this._instantiatedVFX = GameUtils.LoadChild(this.backgroundHolder, SectorMapBaseUIController<FusionStarSystem>.GetVFXPath(starSystem.Prefab));
		if (this.goToMeButton != null)
		{
			this.goToMeButton.isEnabled = (SectorMapHelper.GetCurrentStarSystem() != starSystem);
		}
		if (this.influenceTooltip != null)
		{
			this.influenceTooltip.SetSystem(starSystem);
		}
		UITextureAsync[] componentsInChildren = this._instantiatedVFX.GetComponentsInChildren<UITextureAsync>(true);
		int remainingTextures = componentsInChildren.Length;
		if (remainingTextures == 0)
		{
			this.IsLoaded = true;
		}
		else
		{
			UITextureAsync[] array = componentsInChildren;
			UITextureAsync asyncTexture;
			for (int i = 0; i < array.Length; i++)
			{
				asyncTexture = array[i];
				EventDelegate.Callback onTexLoad = null;
				onTexLoad = delegate()
				{
					EventDelegate.Remove(asyncTexture.onTextureLoaded, onTexLoad);
					EventDelegate.Remove(asyncTexture.onTextureFailedToLoad, onTexLoad);
					remainingTextures--;
					if (remainingTextures <= 0)
					{
						this.IsLoaded = true;
					}
				};
				if (asyncTexture.IsTextureLoaded)
				{
					onTexLoad();
				}
				else
				{
					EventDelegate.Add(asyncTexture.onTextureLoaded, onTexLoad);
					EventDelegate.Add(asyncTexture.onTextureFailedToLoad, onTexLoad);
				}
			}
		}
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.ScaleMarkersAndLoadBanners());
		}
	}

	// Token: 0x06003997 RID: 14743 RVA: 0x00144CDC File Offset: 0x00142EDC
	public void LoadSocialSpaces()
	{
		GameObject gameObject = (GameObject)this.socialSpaceHeaderPrefab.Value;
		GameObject gameObject2 = (GameObject)this.socialSpaceHeaderPrefabFlipped.Value;
		Dictionary<string, SectorMapLocator> locatorsInChildren = SectorMapLocator.GetLocatorsInChildren(this._instantiatedVFX, SectorMapLocator.eLocatorType.SocialSpace);
		foreach (FusionWorld fusionWorld in this._mapElement.Worlds)
		{
			foreach (FusionSocialSpace fusionSocialSpace in fusionWorld.SocialSpaces)
			{
				if (ServerConditionTests.ArePrereqsMet(fusionSocialSpace.Conditions))
				{
					if (locatorsInChildren.ContainsKey(fusionSocialSpace.Id))
					{
						SectorMapLocator sectorMapLocator = locatorsInChildren[fusionSocialSpace.Id];
						GameObject prefab = (sectorMapLocator.direction != SectorMapLocator.eDirection.Left) ? gameObject : gameObject2;
						SocialSpaceBannerUIComponent component = this.CreateBanner(sectorMapLocator.transform, prefab).GetComponent<SocialSpaceBannerUIComponent>();
						component.SetMapElement(fusionSocialSpace);
					}
				}
			}
		}
		Assets.Unload(gameObject);
		Assets.Unload(gameObject2);
	}

	// Token: 0x06003998 RID: 14744 RVA: 0x00144E3C File Offset: 0x0014303C
	private void LoadBanners()
	{
		this.bannersPanel.alpha = 0f;
		GameObject gameObject = (GameObject)this.worldHeaderPrefab.Value;
		Dictionary<string, SectorMapLocator> locatorsInChildren = SectorMapLocator.GetLocatorsInChildren(this._instantiatedVFX, SectorMapLocator.eLocatorType.World);
		foreach (FusionWorld fusionWorld in this._mapElement.Worlds)
		{
			if (locatorsInChildren.ContainsKey(fusionWorld.Id))
			{
				if (fusionWorld.Conditions == null || fusionWorld.Conditions.SectorBattleConditions == null || fusionWorld.Conditions.SectorBattleConditions.Count <= 0 || GlobalUIData.Instance.sectorBattlesAvailable.EvaluateCondition())
				{
					SectorMapLocator sectorMapLocator = locatorsInChildren[fusionWorld.Id];
					WorldBannerUIComponent component = this.CreateBanner(sectorMapLocator.transform, gameObject).GetComponent<WorldBannerUIComponent>();
					component.SetMapElement(fusionWorld);
					if (!string.IsNullOrEmpty(fusionWorld.ActivatePrefab))
					{
						sectorMapLocator.LoadPrefab(SectorMapBaseUIController<FusionSector>.GetVFXPath(fusionWorld.ActivatePrefab));
					}
					sectorMapLocator.onClick += component.OnClick;
				}
			}
		}
		Assets.Unload(gameObject);
		this.LoadSocialSpaces();
	}

	// Token: 0x06003999 RID: 14745 RVA: 0x00144F98 File Offset: 0x00143198
	private IEnumerator ScaleMarkersAndLoadBanners()
	{
		if (this._instantiatedVFX != null)
		{
			UIStretch stretch = this._instantiatedVFX.GetComponentInChildren<UIStretch>();
			if (stretch != null)
			{
				UIWidget stretchedWidget = stretch.GetComponent<UIWidget>();
				if (stretchedWidget != null)
				{
					float width = (float)stretchedWidget.width;
					yield return null;
					float scale = width / (float)stretchedWidget.width;
					SectorMapLocatorGroup locators = base.GetComponentInChildren<SectorMapLocatorGroup>();
					if (locators != null)
					{
						locators.transform.localScale = new Vector3(1f / scale, 1f / scale, 1f);
					}
				}
			}
		}
		this.LoadBanners();
		yield break;
	}

	// Token: 0x0600399A RID: 14746 RVA: 0x00144FB4 File Offset: 0x001431B4
	protected override IEnumerator PlayIntroAnimation()
	{
		yield return base.StartCoroutine(base.PlayIntroAnimation());
		CharacterRecord characterRecord = CharacterManager.Instance.CurrentCharacter;
		FusionSectorBattleCartelRankReward rankReward = SectorMapHelper.GetCartelInfluenceInSystem(this._mapElement);
		if (characterRecord != null && !FTETutorialManager.Instance.IsTutorialOngoing && !characterRecord.ProgressFlagsRecord.seenInfluenceBuffs.Contains(this._mapElement.LastBattleId) && rankReward != null)
		{
			CartelInfluenceAwardedModalModel modalModel = new CartelInfluenceAwardedModalModel(this._mapElement, rankReward);
			modalModel.CreateAndShow();
			characterRecord.ProgressFlagsRecord.seenInfluenceBuffs.Add(this._mapElement.LastBattleId);
			CharacterManager.Instance.UpdateCharacter(characterRecord, false, null, true, false);
			yield return base.StartCoroutine(modalModel.WaitForClose());
		}
		EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.MapBannersAppeared));
		yield break;
	}

	// Token: 0x0600399B RID: 14747 RVA: 0x00144FD0 File Offset: 0x001431D0
	public void GoToCurrentStarSystem()
	{
		base.SetMapElement(SectorMapHelper.GetCurrentStarSystem());
	}

	// Token: 0x0600399C RID: 14748 RVA: 0x00144FE0 File Offset: 0x001431E0
	public void ShowLeaderboard()
	{
		SectorMapBaseUIController<FusionStarSystem>.ShowBattleLeaderboard(this._mapElement, eBattleLeaderboardTime.Last, false);
	}

	// Token: 0x0600399D RID: 14749 RVA: 0x00144FF0 File Offset: 0x001431F0
	public void HideUI()
	{
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, 100, true);
		uitweenActivator.PlayForward();
	}

	// Token: 0x0600399E RID: 14750 RVA: 0x00145014 File Offset: 0x00143214
	public void ShowUI()
	{
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, 100, true);
		uitweenActivator.PlayReverse();
	}

	// Token: 0x0600399F RID: 14751 RVA: 0x00145038 File Offset: 0x00143238
	private GameObject CreateBanner(Transform locator, GameObject prefab)
	{
		GameObject gameObject = NGUITools.AddChild(this.bannersPanel.gameObject, prefab);
		gameObject.transform.position = locator.position;
		this._banners.Add(gameObject);
		return gameObject;
	}

	// Token: 0x060039A0 RID: 14752 RVA: 0x00145078 File Offset: 0x00143278
	protected override void OnDestroy()
	{
		base.OnDestroy();
		SystemMapUIController.IsSystemMapOpen = false;
	}

	// Token: 0x060039A1 RID: 14753 RVA: 0x00145088 File Offset: 0x00143288
	public override bool TakeBackButtonAction()
	{
		if (base.TakeBackButtonAction())
		{
			return true;
		}
		SectorMapUIController x = UIWindowingSystem.Instance.FindTopmostWindowable<SectorMapUIController>();
		if (x != null)
		{
			SectorMapBaseUIController<FusionSector>.ShowSectorMap();
		}
		return true;
	}

	// Token: 0x040042BE RID: 17086
	private const int kFadeInTweenGroup = 100;

	// Token: 0x040042BF RID: 17087
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference worldHeaderPrefab;

	// Token: 0x040042C0 RID: 17088
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference socialSpaceHeaderPrefab;

	// Token: 0x040042C1 RID: 17089
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference socialSpaceHeaderPrefabFlipped;

	// Token: 0x040042C2 RID: 17090
	public UIPanel uiPanel;

	// Token: 0x040042C3 RID: 17091
	public UIPanel bannersPanel;

	// Token: 0x040042C4 RID: 17092
	public CartelInfluenceTooltipHandler influenceTooltip;

	// Token: 0x040042C5 RID: 17093
	[Tutorial("All Systems Button", null, null, true, -1, null)]
	public UIButton allSystems;

	// Token: 0x040042C6 RID: 17094
	private List<GameObject> _banners = new List<GameObject>();
}

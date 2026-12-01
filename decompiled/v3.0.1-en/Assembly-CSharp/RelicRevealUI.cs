using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A57 RID: 2647
[Tutorial("Reveal", null, null, false, -1, null)]
public class RelicRevealUI : FusionScreenUI
{
	// Token: 0x17000D07 RID: 3335
	// (get) Token: 0x060050AF RID: 20655 RVA: 0x0019EA70 File Offset: 0x0019CC70
	public override bool AutoOpenWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D08 RID: 3336
	// (get) Token: 0x060050B0 RID: 20656 RVA: 0x0019EA74 File Offset: 0x0019CC74
	public override bool AutoCloseWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060050B1 RID: 20657 RVA: 0x0019EA78 File Offset: 0x0019CC78
	public override IEnumerator OnOpened()
	{
		yield return base.StartCoroutine(base.OnOpened());
		if (this.onOpened != null)
		{
			this.onOpened();
		}
		yield break;
	}

	// Token: 0x060050B2 RID: 20658 RVA: 0x0019EA94 File Offset: 0x0019CC94
	public void SetPullAgain(int cost, ProfileManager.eCurrencyType type)
	{
		this._pullAgainCost = new int?(cost);
		this._pullAgainCurrency = new ProfileManager.eCurrencyType?(type);
	}

	// Token: 0x060050B3 RID: 20659 RVA: 0x0019EAB0 File Offset: 0x0019CCB0
	public void RevealSpirit(SpiritInstance spirit, System.Action onContinuePress, System.Action onFinishPress = null, Func<bool> onPullAgainPress = null, bool fromFusion = false, SpiritInstance originSpirit = null)
	{
		base.gameObject.SetActive(true);
		EventManager.instance.Raise(new ScreenOpenedEvent(this.screenType));
		base.Open();
		this._spirit = spirit;
		this._item = null;
		this._originSpirit = originSpirit;
		this._originItem = null;
		this._onRevealEndContinuePress = onContinuePress;
		this._onRevealEndFinishPress = onFinishPress;
		this._onRevealEndPullAgainPress = onPullAgainPress;
		this._fromFusion = fromFusion;
	}

	// Token: 0x060050B4 RID: 20660 RVA: 0x0019EB20 File Offset: 0x0019CD20
	public void RevealItem(ItemInstance item, System.Action onContinuePress, System.Action onFinishPress = null, Func<bool> onPullAgainPress = null, bool fromFusion = false, ItemInstance originItem = null)
	{
		base.gameObject.SetActive(true);
		EventManager.instance.Raise(new ScreenOpenedEvent(this.screenType));
		base.Open();
		this._item = item;
		this._spirit = null;
		this._originItem = originItem;
		this._originSpirit = null;
		this._onRevealEndContinuePress = onContinuePress;
		this._onRevealEndFinishPress = onFinishPress;
		this._onRevealEndPullAgainPress = onPullAgainPress;
		this._fromFusion = fromFusion;
	}

	// Token: 0x060050B5 RID: 20661 RVA: 0x0019EB90 File Offset: 0x0019CD90
	private void Start()
	{
		this.starsPopInTweenGroupActivator = new UITweenActivator(base.gameObject, 2, true);
		this.starsPopInTweenGroupActivator.ResetToBeginning();
		this.panelSlideTweenGroupActivator = new UITweenActivator(base.gameObject, 3, true);
		this.panelSlideTweenGroupActivator.ResetToBeginning();
		this.statsSpiritsTweenGroupActivator = new UITweenActivator(base.gameObject, 4, true);
		this.statsSpiritsTweenGroupActivator.ResetToBeginning();
		this.starsSlideDownTweenGroupActivator = new UITweenActivator(base.gameObject, 6, true);
		this.starsSlideDownTweenGroupActivator.ResetToBeginning();
		this.statsReplaceLevelTweenGroupActivator = new UITweenActivator(base.gameObject, 7, true);
		this.statsReplaceLevelTweenGroupActivator.ResetToBeginning();
		if (this.currencyBar != null)
		{
			this.currencyBar.SetActive(false);
		}
		this.DerivedSetupGearInstance((this._spirit == null) ? this._item : this._spirit);
		this.StartInterruptibleCoroutine(this.PlayReveal());
	}

	// Token: 0x060050B6 RID: 20662 RVA: 0x0019EC80 File Offset: 0x0019CE80
	private void Awake()
	{
		this._evolveSlotVFXPrefab = Assets.Load<GameObject>("Bundles/VFX/FX_SWAT_UI/SW_FX_UI_CrewUpgrade");
		this._gearDetailsPrefab = Assets.Load<GameObject>("UIPrefabs/GachaMachine/UI_GachaItemDetails_Container");
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
	}

	// Token: 0x060050B7 RID: 20663 RVA: 0x0019ECBC File Offset: 0x0019CEBC
	protected override void OnDestroy()
	{
		base.OnDestroy();
		Assets.Unload(this._evolveSlotVFXPrefab);
		Assets.Unload(this._gearDetailsPrefab);
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
	}

	// Token: 0x060050B8 RID: 20664 RVA: 0x0019ED00 File Offset: 0x0019CF00
	public void DestroyRelic()
	{
		if (this._relic != null)
		{
			UnityEngine.Object.Destroy(this._relic);
			this._relic = null;
		}
	}

	// Token: 0x060050B9 RID: 20665 RVA: 0x0019ED28 File Offset: 0x0019CF28
	public override IEnumerator OnClosed()
	{
		if (this._spirit != null)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_Spirit_RelicOpen_Crew, false);
		}
		Assets.Unload(this._prefab);
		this.DestroyRelic();
		this._prefab = null;
		UnityEngine.Object.Destroy(this._revealScene);
		this._revealScene = null;
		this._revealSceneUI = null;
		return base.OnClosed();
	}

	// Token: 0x060050BA RID: 20666 RVA: 0x0019ED84 File Offset: 0x0019CF84
	public void CloseReveal()
	{
		this._relic.transform.parent = this._relicOpenTarget.transform.parent;
		UnityEngine.Object.Destroy(this._relicOpenTarget);
	}

	// Token: 0x060050BB RID: 20667 RVA: 0x0019EDBC File Offset: 0x0019CFBC
	public void OnContinue()
	{
		if (this._onRevealEndContinuePress != null)
		{
			this._onRevealEndContinuePress();
			this._onRevealEndContinuePress = null;
			this._onRevealEndFinishPress = null;
			this._onRevealEndPullAgainPress = null;
		}
	}

	// Token: 0x060050BC RID: 20668 RVA: 0x0019EDEC File Offset: 0x0019CFEC
	public void OnFinish()
	{
		if (this._onRevealEndFinishPress != null)
		{
			this._onRevealEndFinishPress();
			this._onRevealEndContinuePress = null;
			this._onRevealEndFinishPress = null;
			this._onRevealEndPullAgainPress = null;
		}
	}

	// Token: 0x060050BD RID: 20669 RVA: 0x0019EE1C File Offset: 0x0019D01C
	public void OnPullAgain()
	{
		if (this._onRevealEndPullAgainPress != null && this._onRevealEndPullAgainPress())
		{
			this._onRevealEndContinuePress = null;
			this._onRevealEndFinishPress = null;
			this._onRevealEndPullAgainPress = null;
		}
	}

	// Token: 0x060050BE RID: 20670 RVA: 0x0019EE5C File Offset: 0x0019D05C
	private void Update()
	{
		if (this._isAnimationPlaying)
		{
			bool flag = false;
			for (int i = 0; i < Input.touchCount; i++)
			{
				if (Input.touches[i].phase == TouchPhase.Began)
				{
					flag = true;
					break;
				}
			}
			flag = (flag || Input.GetMouseButtonDown(0));
			if (flag)
			{
				this._interrupt = true;
				this.SkipRevealItemAnimation();
			}
		}
	}

	// Token: 0x060050BF RID: 20671 RVA: 0x0019EECC File Offset: 0x0019D0CC
	private void SkipRevealItemAnimation()
	{
		if (this._isAnimationPlaying)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_Spirit_Evolve, false);
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_Spirit_RelicOpen_Common, false);
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_Spirit_RelicOpen_Uncommon, false);
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_Spirit_RelicOpen_Crew, false);
			this._isAnimationPlaying = false;
			this.InterruptAllCoroutines();
			if (this._relic != null)
			{
				if (this._spirit != null)
				{
					this._relic.SetActive(true);
					Animator component = this._relic.GetComponent<Animator>();
					component.Update(999999f);
					ParticleSystem[] componentsInChildren = this._relic.GetComponentsInChildren<ParticleSystem>();
					foreach (ParticleSystem particleSystem in componentsInChildren)
					{
						if (particleSystem != null && !particleSystem.loop)
						{
							UnityEngine.Object.Destroy(particleSystem.gameObject);
						}
					}
				}
				else
				{
					UnityEngine.Object.Destroy(this._relic);
				}
			}
			for (int j = 0; j < this.evoMaterialsForAnimation.Length; j++)
			{
				this.evoMaterialsForAnimation[j].transform.parent.gameObject.SetActive(false);
			}
			this.SetNewGearRarityDisplay();
			this.SetNewGearPrefab();
			this.SetNewGearLevelLabel();
			this.starsSlideDownTweenGroupActivator.ForceToEnd();
			this.starsPopInTweenGroupActivator.ForceToEnd();
			this.statsReplaceLevelTweenGroupActivator.ForceToEnd();
			if (!this._rarityAnimationStarted)
			{
				base.StartCoroutine(this.PlayRarityAnimation(true));
			}
			base.StartCoroutine(this.PanelSlidesFromRightAnimation());
		}
	}

	// Token: 0x060050C0 RID: 20672 RVA: 0x0019F054 File Offset: 0x0019D254
	private IEnumerator PlayReveal()
	{
		bool isComponent = this._item != null && this._item.isComponent();
		this.centerContainer.transform.localPosition = new Vector3(0f, 0f, 0f);
		if (this.continueButton != null)
		{
			this.continueButton.gameObject.SetActive(false);
		}
		if (this.finishButton != null)
		{
			this.finishButton.gameObject.SetActive(false);
		}
		NGUITools.SetActive(this.titleBarLevelContainer, !isComponent);
		IEnumerator coroutine = null;
		if (this._fromFusion)
		{
			this.SetOldGearRarityDisplay();
			this.SetOldGearLevelLabel();
			this.starsSlideDownTweenGroupActivator.ForceToEnd();
			coroutine = this.Evo3DAnimation();
		}
		else
		{
			coroutine = this.Reveal3DAnimation();
		}
		yield return this.StartInterruptibleCoroutine(coroutine);
		this.SetNewGearPrefab();
		this.SetNewGearRarityDisplay();
		if (CharacterManager.HasBeenCreated && CharacterManager.Instance.CurrentCharacter != null)
		{
			if (this._spirit != null)
			{
				CharacterManager.Instance.CurrentCharacter.SpiritsRecord.MarkSpiritAsSeen(this._spirit.Model);
				CharacterManager.Instance.CurrentCharacter.SpiritsRecord.Update(null, false);
			}
			else if (this._item != null)
			{
				CharacterManager.Instance.CurrentCharacter.EquipmentRecord.MarkItemAsSeen(this._item.Model);
				CharacterManager.Instance.CurrentCharacter.EquipmentRecord.Update(null, false);
			}
		}
		yield return new WaitForSeconds(0.5f);
		if (this._spirit != null)
		{
			this.SetupTitleBarSpirit();
		}
		else if (this._item != null)
		{
			this.SetupTitleBarItem();
		}
		yield return this.StartInterruptibleCoroutine(this.SetNewStarAndLevel());
		if (!isComponent)
		{
			yield return new WaitForSeconds(0.8f);
			yield return this.StartInterruptibleCoroutine(this.StatsReplaceLevelAnimation());
			yield return new WaitForSeconds(0.8f);
		}
		this._isAnimationPlaying = false;
		this._interrupt = true;
		yield return base.StartCoroutine(this.PanelSlidesFromRightAnimation());
		yield break;
	}

	// Token: 0x060050C1 RID: 20673 RVA: 0x0019F070 File Offset: 0x0019D270
	private IEnumerator Reveal3DAnimation()
	{
		WaitForSeconds wait = new WaitForSeconds(2f);
		this.CreateSpiritScene();
		this._revealSceneUI.CenterSpirit();
		yield return new WaitForSeconds(0.2f);
		this._isAnimationPlaying = true;
		int rarity;
		string prefabPath;
		if (this._spirit != null)
		{
			rarity = this._spirit.Model.rarity;
			prefabPath = UIConstants.GetValidVisualRarityPath("Bundles/VFX/FX_SWAT_Misc/Gacha_Crate_Crew_0{0}", rarity);
		}
		else
		{
			if (this._item == null)
			{
				DebugSystem.LogError("RelicReveal without valid spirit or item");
				yield break;
			}
			rarity = this._item.Model.DisplayRarity;
			if (this._item.Model.itemType != eItemType.Equipment)
			{
				prefabPath = UIConstants.GetValidVisualRarityPath("Bundles/VFX/FX_SWAT_Misc/Gacha_Crate_Crystal_0{0}", rarity);
			}
			else if (this._item.Model.slot != eItemSlot.Weapon)
			{
				prefabPath = UIConstants.GetValidVisualRarityPath("Bundles/VFX/FX_SWAT_Misc/Gacha_Crate_Armor_0{0}", rarity);
			}
			else
			{
				prefabPath = UIConstants.GetValidVisualRarityPath("Bundles/VFX/FX_SWAT_Misc/Gacha_Crate_Weapon_0{0}", rarity);
			}
		}
		this.PostSlowRelicOpenAudioEvent(rarity);
		this._prefab = Assets.Load<GameObject>(prefabPath);
		Vector3 hudScale = NGUITools.FindInParents<UIRoot>(base.transform).transform.localScale;
		this._relicOpenTarget.transform.localScale = new Vector3(1f / hudScale.x, 1f / hudScale.y, 1f / hudScale.z);
		this._relic = NGUITools.AddChild(this._relicOpenTarget, this._prefab);
		this._relic.SetActive(false);
		yield return new WaitForSeconds(0.25f);
		this._relic.SetActive(true);
		if (this._spirit == null)
		{
			UnityEngine.Object.Destroy(this._relic, 4f);
		}
		RelicObjectSwap objHider = this._relic.GetComponent<RelicObjectSwap>();
		if (objHider != null)
		{
			while (!objHider.spawnItem)
			{
				yield return 0;
			}
		}
		else
		{
			yield return wait;
		}
		yield break;
	}

	// Token: 0x060050C2 RID: 20674 RVA: 0x0019F08C File Offset: 0x0019D28C
	private IEnumerator Evo3DAnimation()
	{
		float initialWait = 0f;
		float zoomTime = 0f;
		float powerUpVFXTime = 0f;
		this.alphaTweener.enabled = false;
		this.SetOldGearPrefab();
		if (this._originSpirit != null)
		{
			this.evolvePreloader.LoadMainTexture(this._spirit.Model.PortraitImagePath);
		}
		else if (this._originItem != null)
		{
			this.evolvePreloader.LoadMainTexture(this._item.Model.icon.fileName);
		}
		this._revealSceneUI.CenterSpirit();
		List<GameObject> powerUpSlotVfx = new List<GameObject>();
		this.evolutionMaterialsPane.SetActive(true);
		for (int i = 0; i < this.evoMaterialsForAnimation.Length; i++)
		{
			UITextureAsync tex = this.evoMaterialsForAnimation[i];
			Transform holderObject = (!tex.transform.parent.GetComponent<FusionIcon>()) ? tex.transform : tex.transform.parent;
			GearModel ingredientModel = null;
			if (this._originSpirit != null)
			{
				if (i < this._originSpirit.Model.evolutionIngredients.Count)
				{
					ingredientModel = this._originSpirit.Model.evolutionIngredients[i];
				}
				else if (i - this._originSpirit.Model.evolutionIngredients.Count < this._originSpirit.Model.itemIngredients.Count)
				{
					ingredientModel = this._originSpirit.Model.itemIngredients[i - this._originSpirit.Model.evolutionIngredients.Count];
				}
			}
			else if (this._originItem != null && this._originItem.Model.evolutionIngredients.Count > i)
			{
				ingredientModel = this._originItem.Model.evolutionIngredients[i];
			}
			if (ingredientModel != null)
			{
				tex.LoadMainTexture(ingredientModel.TexturePath);
				GameObject vfx = UnityEngine.Object.Instantiate(this._evolveSlotVFXPrefab, holderObject.position, holderObject.rotation) as GameObject;
				vfx.transform.parent = holderObject;
				vfx.SetActive(false);
				powerUpSlotVfx.Add(vfx);
				UISpiritFuseVFX fuseVFX = vfx.GetComponent<UISpiritFuseVFX>();
				initialWait = fuseVFX.initialWait;
				zoomTime = fuseVFX.zoomTime;
				powerUpVFXTime = fuseVFX.powerUpVFXTime;
			}
			else
			{
				holderObject.gameObject.SetActive(false);
			}
		}
		yield return new WaitForSeconds(initialWait);
		this._isAnimationPlaying = true;
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_Spirit_Evolve, true);
		foreach (GameObject vfx2 in powerUpSlotVfx)
		{
			vfx2.SetActive(true);
			vfx2.GetComponent<UISpiritFuseVFX>().MoveParent(this.centerContainer.transform.position);
		}
		yield return new WaitForSeconds(zoomTime);
		GameObject evoVfx = null;
		if (this.evolveVFXPrefab.Value != null)
		{
			evoVfx = (UnityEngine.Object.Instantiate(this.evolveVFXPrefab.Value, (this.evolveVFXPrefab.Value as GameObject).transform.position, (this.evolveVFXPrefab.Value as GameObject).transform.rotation) as GameObject);
			GameUtils.ChangeChildrenLayers(evoVfx, "ParticleFX");
			float timer = powerUpVFXTime;
			while (timer > 0f && !this._interrupt)
			{
				yield return null;
				timer -= UnityEngine.Time.deltaTime;
			}
		}
		this.evolutionMaterialsPane.SetActive(false);
		foreach (GameObject vfx3 in powerUpSlotVfx)
		{
			UnityEngine.Object.Destroy(vfx3);
		}
		if (evoVfx != null)
		{
			UnityEngine.Object.Destroy(evoVfx, 2f);
		}
		yield break;
	}

	// Token: 0x060050C3 RID: 20675 RVA: 0x0019F0A8 File Offset: 0x0019D2A8
	private IEnumerator SetNewStarAndLevel()
	{
		if (!this._fromFusion)
		{
			this.SetNewGearLevelLabel();
			yield return this.StartInterruptibleCoroutine(this.SlideStarsAndLevelDown());
		}
		yield return base.StartCoroutine(this.PlayRarityAnimation(true));
		if (this._fromFusion)
		{
			yield return new WaitForSeconds(0.8f);
			this.SetNewGearLevelLabel();
			GameUtils.PulseUI(this.titleBarLevelLabel.gameObject, this.bigStarTweenTime);
			yield return new WaitForSeconds(0.8f);
		}
		yield break;
	}

	// Token: 0x060050C4 RID: 20676 RVA: 0x0019F0C4 File Offset: 0x0019D2C4
	private void SetOldGearLevelLabel()
	{
		this.SetLevelLabel((this._originItem == null) ? this._originSpirit.Level : this._originItem.PowerUpLevel, (this._originItem == null) ? this._originSpirit.Model.maxLevel : this._originItem.Model.maxPowerUpLevel);
	}

	// Token: 0x060050C5 RID: 20677 RVA: 0x0019F130 File Offset: 0x0019D330
	private void SetNewGearLevelLabel()
	{
		this.SetLevelLabel((this._item == null) ? this._spirit.Level : this._item.PowerUpLevel, (this._item == null) ? this._spirit.Model.maxLevel : this._item.Model.maxPowerUpLevel);
	}

	// Token: 0x060050C6 RID: 20678 RVA: 0x0019F19C File Offset: 0x0019D39C
	private void SetLevelLabel(int level, int maxLevel)
	{
		if (level < maxLevel)
		{
			this.titleBarLevelLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_DUNGEON_LEVEL", true), string.Format("[{0}]{1}/{2}[-]", NGUIText.EncodeColor(GlobalUIData.Instance.genericYellow), level, maxLevel));
		}
		else
		{
			this.titleBarLevelLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_MILESTONE_LEVEL", true), string.Format("[{0}]{1}[-]", NGUIText.EncodeColor(GlobalUIData.Instance.genericYellow), GlobalStringData.GetLocalizedString("ID_UIPREFAB_Maxed", true).ToUpper()));
		}
	}

	// Token: 0x060050C7 RID: 20679 RVA: 0x0019F23C File Offset: 0x0019D43C
	private IEnumerator SlideStarsAndLevelDown()
	{
		this.starsSlideDownTweenGroupActivator.PlayForward();
		while (this.starsSlideDownTweenGroupActivator.IsRunning)
		{
			yield return null;
		}
		UITweenActivator tweenButton = new UITweenActivator(base.gameObject, 5, true);
		tweenButton.PlayForward();
		yield break;
	}

	// Token: 0x060050C8 RID: 20680 RVA: 0x0019F258 File Offset: 0x0019D458
	private IEnumerator StatsReplaceLevelAnimation()
	{
		this.statsReplaceLevelTweenGroupActivator.PlayForward();
		while (this.statsReplaceLevelTweenGroupActivator.IsRunning)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x060050C9 RID: 20681 RVA: 0x0019F274 File Offset: 0x0019D474
	private IEnumerator PanelSlidesFromRightAnimation()
	{
		string pullAgainSprite = null;
		if (this._pullAgainCurrency != null)
		{
			switch (this._pullAgainCurrency.Value)
			{
			case ProfileManager.eCurrencyType.Hard:
				pullAgainSprite = "SWK_Icon_Currency_MoonStone";
				break;
			case ProfileManager.eCurrencyType.Social:
				pullAgainSprite = "Icon_RequisitionTicket";
				break;
			}
		}
		if (this.currencyBar != null && this._pullAgainCurrency != null && this._pullAgainCurrency.Value == ProfileManager.eCurrencyType.Hard)
		{
			this.currencyBar.SetActive(true);
			new UITweenActivator(this.currencyBar, -1, true).PlayForward();
		}
		GameObject detailsObj = NGUITools.AddChild(this.statsContainer, this._gearDetailsPrefab);
		this.details = detailsObj.GetComponent<SpiritDetailsUIController>();
		base.ForceRefreshPanelList();
		if (this.details != null)
		{
			this.details.SetGear((this._spirit == null) ? this._item : this._spirit);
			if (this._pullAgainCost != null && !string.IsNullOrEmpty(pullAgainSprite))
			{
				this.details.SetPullAgain(this._pullAgainCost.Value, pullAgainSprite);
			}
		}
		bool foundPanel = false;
		CrewStatsPanel crewStats = detailsObj.GetComponentInChildren<CrewStatsPanel>();
		if (crewStats != null && this._spirit != null)
		{
			crewStats.Spirit = this._spirit;
			foundPanel = true;
		}
		EquipmentStatsUIController gearStats = detailsObj.GetComponentInChildren<EquipmentStatsUIController>();
		if (gearStats != null && this._item != null)
		{
			gearStats.SetItem(this._item);
			foundPanel = true;
		}
		ComponentStatsUIController componentStats = detailsObj.GetComponentInChildren<ComponentStatsUIController>();
		if (componentStats != null && this._item != null)
		{
			componentStats.SetItem(this._item);
			foundPanel = true;
		}
		if (this.details != null)
		{
			if (!foundPanel)
			{
				this.details.SetSpirit(this._spirit);
			}
			this.details.VerticalAnchorTo(base.gameObject);
			this.details.OnContinue += this.OnContinue;
			this.continueButton = this.details.continueButton;
			this.finishButton = this.details.finishButton;
			SpiritDetailsUIController spiritDetailsUIController = this.details;
			spiritDetailsUIController.OnFinish = (System.Action)Delegate.Combine(spiritDetailsUIController.OnFinish, new System.Action(this.OnFinish));
			if (this.finishButton != null && this._onRevealEndFinishPress == null)
			{
				this.finishButton.gameObject.SetActive(false);
			}
			this.pullAgainButton = this.details.pullAgainButton;
			this.details.OnPullAgain += this.OnPullAgain;
			if (this.pullAgainButton != null && this._onRevealEndPullAgainPress == null)
			{
				this.pullAgainButton.gameObject.SetActive(false);
			}
			if (this.details.buttonsContainer != null)
			{
				this.details.buttonsContainer.alpha = 0f;
				TweenAlpha.Begin(this.details.buttonsContainer.gameObject, 0.2f, 1f);
				UIGrid grid = this.details.buttonsContainer.GetComponentInChildren<UIGrid>();
				if (grid != null)
				{
					UIGrid uigrid = grid;
					uigrid.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid.onReposition, new UIGrid.OnReposition(delegate()
					{
						if (grid != null)
						{
							UIFusionWidgetContainer uifusionWidgetContainer = (!(this.pullAgainButton != null)) ? null : this.pullAgainButton.GetComponent<UIFusionWidgetContainer>();
							if (uifusionWidgetContainer != null)
							{
								uifusionWidgetContainer.Center();
							}
							uifusionWidgetContainer = grid.GetComponent<UIFusionWidgetContainer>();
							if (uifusionWidgetContainer != null)
							{
								uifusionWidgetContainer.Center();
							}
						}
					}));
					grid.Reposition();
				}
			}
			else
			{
				this.continueButton.alpha = 0f;
				TweenAlpha.Begin(this.continueButton.gameObject, 0.2f, 1f);
				if (null != this.finishButton && this._onRevealEndFinishPress != null)
				{
					this.finishButton.alpha = 0f;
					TweenAlpha.Begin(this.finishButton.gameObject, 0.2f, 1f);
				}
				if (null != this.pullAgainButton && this._onRevealEndPullAgainPress != null)
				{
					this.pullAgainButton.alpha = 0f;
					TweenAlpha.Begin(this.pullAgainButton.gameObject, 0.2f, 1f);
				}
			}
		}
		if (this._spirit != null && this.statsView != null)
		{
			this.statsView.SetSpirit(this._spirit);
		}
		if (this.continueButton != null)
		{
			this.continueButton.gameObject.SetActive(true);
		}
		if (this._onRevealEndFinishPress != null && this.finishButton != null)
		{
			this.finishButton.gameObject.SetActive(true);
		}
		if (this.continueButton != null && this.continueButton.parent != null)
		{
			UIGrid grid2 = this.continueButton.transform.parent.GetComponent<UIGrid>();
			if (grid2 != null)
			{
				UIGrid uigrid2 = grid2;
				uigrid2.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid2.onReposition, new UIGrid.OnReposition(delegate()
				{
					if (grid2 != null)
					{
						UIFusionWidgetContainer uifusionWidgetContainer = (!(this.pullAgainButton != null)) ? null : this.pullAgainButton.GetComponent<UIFusionWidgetContainer>();
						if (uifusionWidgetContainer != null)
						{
							uifusionWidgetContainer.Center();
						}
						uifusionWidgetContainer = grid2.GetComponent<UIFusionWidgetContainer>();
						if (uifusionWidgetContainer != null)
						{
							uifusionWidgetContainer.Center();
						}
					}
				}));
				grid2.Reposition();
			}
		}
		if (this.autoContinue)
		{
			this.OnContinue();
		}
		Vector3 worldPos = this.statsContainer.transform.TransformPoint(this.statsContainer.GetComponent<TweenPosition>().to);
		this._revealSceneUI.ViewportWidth = UICamera.mainCamera.WorldToViewportPoint(worldPos).x;
		this._revealSceneUI.AnimateSpirit(0.5f, 0.5f, this.centerContainer.GetComponent<UITweener>().animationCurve);
		this.statsSpiritsTweenGroupActivator.PlayForward();
		this.panelSlideTweenGroupActivator.PlayForward();
		while (this.panelSlideTweenGroupActivator.IsRunning)
		{
			yield return null;
		}
		EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.RevealFinished));
		yield break;
	}

	// Token: 0x060050CA RID: 20682 RVA: 0x0019F290 File Offset: 0x0019D490
	private void SetupTitleBarSpirit()
	{
		if (this.titleBarNameLabel != null)
		{
			this.titleBarNameLabel.text = this._spirit.Model.displayName;
			this.titleBarNameLabel.color = this._spirit.Model.TierColor;
		}
		if (this.titleBarTypeIcon != null)
		{
			this.titleBarTypeIcon.spriteName = this._spirit.Model.GetTypeIcon();
			this.titleBarTypeIcon.color = this._spirit.Model.GetAlternativeTypeColor();
		}
	}

	// Token: 0x060050CB RID: 20683 RVA: 0x0019F32C File Offset: 0x0019D52C
	private void SetupTitleBarItem()
	{
		if (this.titleBarNameLabel != null)
		{
			this.titleBarNameLabel.text = this._item.Model.displayName;
			this.titleBarNameLabel.color = Color.white;
		}
		if (this.titleBarTypeIcon != null)
		{
			this.titleBarTypeIcon.spriteName = string.Empty;
			this.titleBarTypeIcon.color = Color.white;
		}
	}

	// Token: 0x060050CC RID: 20684 RVA: 0x0019F3A8 File Offset: 0x0019D5A8
	private void SetupRotationComponent()
	{
		if (this._rotationSetup)
		{
			return;
		}
		this._rotationSetup = true;
		Quaternion rhs = Quaternion.Euler(this._revealSceneUI.scene.defaultOrientation);
		if (this._revealSceneUI.scene.vertRotation != 0f)
		{
			rhs = Quaternion.AngleAxis(this._revealSceneUI.scene.vertRotation, Vector3.right) * rhs;
		}
		this._revealSceneUI.scene.portraitController.GetComponent<TweenPosition>().to = new Vector3(0f, this._revealSceneUI.scene.hoverCenter, 0f);
		TweenRotation component = this._revealSceneUI.scene.portraitController.GetComponent<TweenRotation>();
		if (this._spirit != null)
		{
			component.from = rhs.eulerAngles;
			component.to = rhs.eulerAngles;
		}
		else
		{
			component.from = rhs.eulerAngles - new Vector3(0f, 360f, 0f);
			component.to = rhs.eulerAngles;
		}
		UITweenActivator uitweenActivator = new UITweenActivator(this._revealSceneUI.scene.portraitController.gameObject, 1, false);
		if (this._fromFusion)
		{
			uitweenActivator.ForceToEnd();
		}
		else
		{
			RotateCharacter rotateComp = this.modelLocator.GetComponentInChildren<RotateCharacter>();
			rotateComp.enabled = false;
			this._revealSceneUI.scene.SetPaused(true);
			uitweenActivator.onFinished += delegate()
			{
				if (rotateComp != null)
				{
					rotateComp.enabled = true;
				}
				this._revealSceneUI.scene.SetPaused(false);
			};
			uitweenActivator.PlayForward();
		}
	}

	// Token: 0x060050CD RID: 20685 RVA: 0x0019F54C File Offset: 0x0019D74C
	private void PostSlowRelicOpenAudioEvent(int rarity)
	{
		FusionAudio.eEvent eEvent;
		if (this._spirit != null)
		{
			eEvent = FusionAudio.eEvent.SFX_Interact_Spirit_RelicOpen_Crew;
		}
		else if (rarity <= 3)
		{
			eEvent = FusionAudio.eEvent.SFX_Interact_Spirit_RelicOpen_Common;
		}
		else
		{
			eEvent = FusionAudio.eEvent.SFX_Interact_Spirit_RelicOpen_Uncommon;
		}
		if (eEvent != FusionAudio.eEvent.None)
		{
			FusionAudio.PostEvent(eEvent, true);
		}
	}

	// Token: 0x060050CE RID: 20686 RVA: 0x0019F598 File Offset: 0x0019D798
	private void SetNewGearPrefab()
	{
		this.SetGearPrefab((this._spirit == null) ? this._item : this._spirit);
	}

	// Token: 0x060050CF RID: 20687 RVA: 0x0019F5C8 File Offset: 0x0019D7C8
	private void SetOldGearPrefab()
	{
		this.SetGearPrefab((this._originSpirit == null) ? this._originItem : this._originSpirit);
	}

	// Token: 0x060050D0 RID: 20688 RVA: 0x0019F5F8 File Offset: 0x0019D7F8
	private void SetGearPrefab(GearInstance gear)
	{
		this.CreateSpiritScene();
		this._revealSceneUI.Gear = gear;
		this.SetupRotationComponent();
	}

	// Token: 0x060050D1 RID: 20689 RVA: 0x0019F614 File Offset: 0x0019D814
	private void SetOldGearRarityDisplay()
	{
		this._currentRarity = (int)((this._originSpirit == null) ? this._originItem.Model.rarity : ((eItemRarity)(this._originSpirit.Model.rarity - 1)));
		this._currentMaxRarity = ((this._originSpirit == null) ? this._originItem.Model.MaxEvoRarity : (this._originSpirit.Model.MaxEvoRarity - 1));
		this.titleBarStarsContainer.GetComponent<UIRarityStars>().SetStars(this._currentRarity, this._currentMaxRarity);
		UIFusionWidgetContainer component = this.titleBarStarsContainer.GetComponent<UIFusionWidgetContainer>();
		if (component != null)
		{
			component.Center();
		}
	}

	// Token: 0x060050D2 RID: 20690 RVA: 0x0019F6CC File Offset: 0x0019D8CC
	private void SetNewGearRarityDisplay()
	{
		this._currentRarity = (int)((this._spirit == null) ? this._item.Model.rarity : ((eItemRarity)(this._spirit.Model.rarity - 1)));
		this._currentMaxRarity = ((this._spirit == null) ? this._item.Model.MaxEvoRarity : (this._spirit.Model.MaxEvoRarity - 1));
		UIRarityStars component = this.titleBarStarsContainer.GetComponent<UIRarityStars>();
		component.TryAddStars(this._currentMaxRarity);
		for (int i = 0; i < this.titleBarStarsContainer.transform.childCount; i++)
		{
			this.titleBarStarsContainer.transform.GetChild(i).gameObject.SetActive(i <= this._currentMaxRarity);
		}
		component.Reposition(this._currentMaxRarity);
		UIFusionWidgetContainer component2 = this.titleBarStarsContainer.GetComponent<UIFusionWidgetContainer>();
		if (component2 != null)
		{
			component2.Center();
		}
	}

	// Token: 0x060050D3 RID: 20691 RVA: 0x0019F7D4 File Offset: 0x0019D9D4
	private IEnumerator PlayRarityAnimation(bool celebrate = false)
	{
		this._rarityAnimationStarted = true;
		if (this.rarityLabel != null)
		{
			this.rarityLabel.alpha = 0f;
			UITweenActivator tween_label = new UITweenActivator(this.rarityLabel.gameObject, 1, false);
			tween_label.PlayForward();
			while (tween_label.IsRunning)
			{
				yield return null;
			}
		}
		yield return new WaitForSeconds(0.5f);
		string starVFX;
		string celebrationVFX;
		((eItemRarity)this._currentRarity).GetVFXPrefabNames(out starVFX, out celebrationVFX);
		GameObject starVFXPrefab = Assets.Load<GameObject>(starVFX);
		for (int childIndex = 0; childIndex < this.titleBarStarsContainer.transform.childCount; childIndex++)
		{
			UISprite star = this.titleBarStarsContainer.transform.GetChild(childIndex).GetComponent<UISprite>();
			if (childIndex <= this._currentRarity)
			{
				yield return new WaitForSeconds(1f / (float)(this._currentRarity + 1));
				star.spriteName = ((eItemRarity)this._currentRarity).GetFullStarSpriteName();
				star.color = ((eItemRarity)this._currentRarity).GetColor();
				GameObject newStarVFX = NGUITools.AddChild(star.gameObject, starVFXPrefab);
				newStarVFX.GetComponent<UIInsert>().Depth = star.depth + 1;
			}
			if (childIndex <= this._currentMaxRarity)
			{
				star.color = ((eItemRarity)this._currentRarity).GetColor();
			}
		}
		Assets.Unload(starVFXPrefab);
		if (celebrate)
		{
			GameObject celebrationVFXPrefab = Assets.Load<GameObject>(celebrationVFX);
			NGUITools.AddChild(this.titleBarStarsContainer.transform.parent.gameObject, celebrationVFXPrefab).GetComponent<UIInsert>().Depth = 101;
			Assets.Unload(celebrationVFXPrefab);
		}
		yield break;
	}

	// Token: 0x060050D4 RID: 20692 RVA: 0x0019F800 File Offset: 0x0019DA00
	private void CreateSpiritScene()
	{
		if (this._revealScene == null)
		{
			this._revealScene = SpiritSceneUIController.LoadScene("UI_CrewPortrait_Container", true);
			this._revealSceneUI = this._revealScene.GetComponent<SpiritSceneUIController>();
			if (this.rotator != null)
			{
				this.rotator.scene = this._revealSceneUI.scene;
			}
		}
	}

	// Token: 0x060050D5 RID: 20693 RVA: 0x0019F868 File Offset: 0x0019DA68
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		if (!this._interrupt)
		{
			this._interrupt = true;
			this.SkipRevealItemAnimation();
		}
		else
		{
			this.OnContinue();
		}
	}

	// Token: 0x060050D6 RID: 20694 RVA: 0x0019F894 File Offset: 0x0019DA94
	protected virtual void DerivedSetupGearInstance(GearInstance gear)
	{
	}

	// Token: 0x060050D7 RID: 20695 RVA: 0x0019F898 File Offset: 0x0019DA98
	public void ShowStore()
	{
		StoreUIController.ShowStore(eShopScreen.Moonstones);
	}

	// Token: 0x060050D8 RID: 20696 RVA: 0x0019F8A4 File Offset: 0x0019DAA4
	private Coroutine StartInterruptibleCoroutine(IEnumerator coroutine)
	{
		Coroutine result = base.StartCoroutine(coroutine);
		this._coroutinesToInterrupt.Add(coroutine);
		return result;
	}

	// Token: 0x060050D9 RID: 20697 RVA: 0x0019F8C8 File Offset: 0x0019DAC8
	private void InterruptAllCoroutines()
	{
		while (this._coroutinesToInterrupt.Count > 0)
		{
			IEnumerator enumerator = this._coroutinesToInterrupt[0];
			this._coroutinesToInterrupt.RemoveAt(0);
			if (enumerator != null)
			{
				base.StopCoroutine(enumerator);
			}
		}
	}

	// Token: 0x060050DA RID: 20698 RVA: 0x0019F914 File Offset: 0x0019DB14
	public static bool ShouldRevealReward(RedeemerItem redeemer)
	{
		GearModel prizeGear = redeemer.GetPrizeGear();
		return RelicRevealUI.ShouldRevealReward(prizeGear);
	}

	// Token: 0x060050DB RID: 20699 RVA: 0x0019F930 File Offset: 0x0019DB30
	public static bool ShouldRevealReward(GearModel model)
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (model != null && currentCharacter != null)
		{
			if (model is SpiritModel)
			{
				SpiritModel spiritModel = model as SpiritModel;
				return !spiritModel.alwaysSkipRevealSequence && (spiritModel.rarity >= GlobalUIData.Instance.minRarityToAlwaysReveal || !currentCharacter.SpiritsRecord.HasSeenSpirit(spiritModel));
			}
			if (model is ItemModel)
			{
				ItemModel itemModel = model as ItemModel;
				return !itemModel.alwaysSkipRevealSequence && (itemModel.DisplayRarity >= GlobalUIData.Instance.minRarityToAlwaysReveal || !currentCharacter.EquipmentRecord.HasSeenItem(itemModel));
			}
		}
		return false;
	}

	// Token: 0x060050DC RID: 20700 RVA: 0x0019F9EC File Offset: 0x0019DBEC
	public static void ShowReveal(GearInstance instance, System.Action onRevealStart = null, System.Action onRevealEnd = null)
	{
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GachaMachine/UI_GachaReveal_Container", UIHierarchyHelper.eUIType.None, null, false);
		if (gameObject != null)
		{
			RelicRevealUI revealScript = gameObject.GetComponent<RelicRevealUI>();
			System.Action onContinuePress = delegate()
			{
				if (revealScript == null)
				{
					return;
				}
				revealScript.Close();
				if (onRevealEnd != null)
				{
					onRevealEnd();
				}
			};
			if (onRevealStart != null)
			{
				onRevealStart();
			}
			if (instance is ItemInstance)
			{
				revealScript.RevealItem(instance as ItemInstance, onContinuePress, null, null, false, null);
			}
			else
			{
				revealScript.RevealSpirit(instance as SpiritInstance, onContinuePress, null, null, false, null);
			}
		}
	}

	// Token: 0x04005542 RID: 21826
	private const int TweenGroupUnknown1 = 1;

	// Token: 0x04005543 RID: 21827
	private const int StarsPopInTweenGroup = 2;

	// Token: 0x04005544 RID: 21828
	private const int PanelSlideTweenGroup = 3;

	// Token: 0x04005545 RID: 21829
	private const int StatsSpiritsTweenGroup = 4;

	// Token: 0x04005546 RID: 21830
	private const int TweenGroupUnknown5 = 5;

	// Token: 0x04005547 RID: 21831
	private const int StarsSlideDownTweenGroup = 6;

	// Token: 0x04005548 RID: 21832
	private const int StatsReplaceLevelTweenGroup = 7;

	// Token: 0x04005549 RID: 21833
	public System.Action onOpened;

	// Token: 0x0400554A RID: 21834
	public TweenAlpha alphaTweener;

	// Token: 0x0400554B RID: 21835
	public float tweenTime = 2f;

	// Token: 0x0400554C RID: 21836
	public UIWidget continueButton;

	// Token: 0x0400554D RID: 21837
	public UIWidget finishButton;

	// Token: 0x0400554E RID: 21838
	public UIWidget pullAgainButton;

	// Token: 0x0400554F RID: 21839
	public SpiritStatsUIView statsView;

	// Token: 0x04005550 RID: 21840
	public SpiritDetailsUIController details;

	// Token: 0x04005551 RID: 21841
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference[] relicPrefabs = new ResourcesReference[0];

	// Token: 0x04005552 RID: 21842
	public GameObject tweenMiddleTarget;

	// Token: 0x04005553 RID: 21843
	public GameObject tweenEndTarget;

	// Token: 0x04005554 RID: 21844
	public float timeToPlayRelicVFX = 1.5f;

	// Token: 0x04005555 RID: 21845
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference evolveVFXPrefab = new ResourcesReference();

	// Token: 0x04005556 RID: 21846
	private GameObject _evolveSlotVFXPrefab;

	// Token: 0x04005557 RID: 21847
	public GameObject evolveVFXTarget;

	// Token: 0x04005558 RID: 21848
	public GameObject evolutionMaterialsPane;

	// Token: 0x04005559 RID: 21849
	public UITextureAsync[] evoMaterialsForAnimation;

	// Token: 0x0400555A RID: 21850
	public UITextureAsync evolvePreloader;

	// Token: 0x0400555B RID: 21851
	public RotateCharacter rotator;

	// Token: 0x0400555C RID: 21852
	public GameObject _simpleSpiritImage;

	// Token: 0x0400555D RID: 21853
	private GameObject _revealScene;

	// Token: 0x0400555E RID: 21854
	private SpiritSceneUIController _revealSceneUI;

	// Token: 0x0400555F RID: 21855
	public UILabel rarityLabel;

	// Token: 0x04005560 RID: 21856
	public GameObject centerContainer;

	// Token: 0x04005561 RID: 21857
	public GameObject statsContainer;

	// Token: 0x04005562 RID: 21858
	public GameObject titleBar;

	// Token: 0x04005563 RID: 21859
	public GameObject[] titleBarStars;

	// Token: 0x04005564 RID: 21860
	public GameObject titleBarStarsContainer;

	// Token: 0x04005565 RID: 21861
	public UILabel titleBarNameLabel;

	// Token: 0x04005566 RID: 21862
	public UISprite titleBarTypeIcon;

	// Token: 0x04005567 RID: 21863
	public GameObject titleBarLevelContainer;

	// Token: 0x04005568 RID: 21864
	public UILabel titleBarLevelLabel;

	// Token: 0x04005569 RID: 21865
	public bool autoContinue;

	// Token: 0x0400556A RID: 21866
	public GameObject _relicOpenTarget;

	// Token: 0x0400556B RID: 21867
	public float smallStarTweenTime = 0.2f;

	// Token: 0x0400556C RID: 21868
	public float smallStarOriginScale = 1.5f;

	// Token: 0x0400556D RID: 21869
	public float bigStarTweenTime = 0.4f;

	// Token: 0x0400556E RID: 21870
	public float bigStarTargetScale = 8f;

	// Token: 0x0400556F RID: 21871
	private ItemInstance _item;

	// Token: 0x04005570 RID: 21872
	private ItemInstance _originItem;

	// Token: 0x04005571 RID: 21873
	private SpiritInstance _spirit;

	// Token: 0x04005572 RID: 21874
	private SpiritInstance _originSpirit;

	// Token: 0x04005573 RID: 21875
	private System.Action _onRevealEndContinuePress;

	// Token: 0x04005574 RID: 21876
	private System.Action _onRevealEndFinishPress;

	// Token: 0x04005575 RID: 21877
	private Func<bool> _onRevealEndPullAgainPress;

	// Token: 0x04005576 RID: 21878
	private GameObject _relic;

	// Token: 0x04005577 RID: 21879
	private GameObject _prefab;

	// Token: 0x04005578 RID: 21880
	private bool _interrupt;

	// Token: 0x04005579 RID: 21881
	private bool _fromFusion;

	// Token: 0x0400557A RID: 21882
	private GameObject _gearDetailsPrefab;

	// Token: 0x0400557B RID: 21883
	public GameObject modelLocator;

	// Token: 0x0400557C RID: 21884
	public GameObject currencyBar;

	// Token: 0x0400557D RID: 21885
	private int _currentRarity;

	// Token: 0x0400557E RID: 21886
	private int _currentMaxRarity;

	// Token: 0x0400557F RID: 21887
	private bool _isAnimationPlaying;

	// Token: 0x04005580 RID: 21888
	private List<IEnumerator> _coroutinesToInterrupt = new List<IEnumerator>();

	// Token: 0x04005581 RID: 21889
	private bool _rarityAnimationStarted;

	// Token: 0x04005582 RID: 21890
	private UITweenActivator starsPopInTweenGroupActivator;

	// Token: 0x04005583 RID: 21891
	private UITweenActivator panelSlideTweenGroupActivator;

	// Token: 0x04005584 RID: 21892
	private UITweenActivator statsSpiritsTweenGroupActivator;

	// Token: 0x04005585 RID: 21893
	private UITweenActivator starsSlideDownTweenGroupActivator;

	// Token: 0x04005586 RID: 21894
	private UITweenActivator statsReplaceLevelTweenGroupActivator;

	// Token: 0x04005587 RID: 21895
	private int? _pullAgainCost;

	// Token: 0x04005588 RID: 21896
	private ProfileManager.eCurrencyType? _pullAgainCurrency;

	// Token: 0x04005589 RID: 21897
	private bool _rotationSetup;
}

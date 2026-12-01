using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A58 RID: 2648
[Tutorial("Relic Shop", null, null, false, -1, null)]
public class RelicShopUI : FusionScreenUI
{
	// Token: 0x17000D09 RID: 3337
	// (get) Token: 0x060050DE RID: 20702 RVA: 0x0019FAE0 File Offset: 0x0019DCE0
	public RelicCartUI SelectedCart
	{
		get
		{
			return (this._selectedCartIndex < 0 || this._selectedCartIndex >= this.cartUIs.Count) ? null : this.cartUIs[this._selectedCartIndex];
		}
	}

	// Token: 0x17000D0A RID: 3338
	// (get) Token: 0x060050DF RID: 20703 RVA: 0x0019FB1C File Offset: 0x0019DD1C
	public override bool AutoCloseWindow
	{
		get
		{
			return base.AllowBackButtonAndClose;
		}
	}

	// Token: 0x060050E0 RID: 20704 RVA: 0x0019FB24 File Offset: 0x0019DD24
	public override IEnumerator OnOpened()
	{
		if (EventManager.HasBeenCreated)
		{
			EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
		}
		UIHierarchyHelper.Instance.dynamicContainer.GetComponent<UIPanel>().alpha = 0f;
		return base.OnOpened();
	}

	// Token: 0x060050E1 RID: 20705 RVA: 0x0019FB74 File Offset: 0x0019DD74
	public override IEnumerator OnClosed()
	{
		if (EventManager.HasBeenCreated)
		{
			EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		}
		UIHierarchyHelper.Instance.dynamicContainer.GetComponent<UIPanel>().alpha = 1f;
		if (GameStateManager.Instance != null && GameStateManager.Instance.State == eGameState.GachaMachine)
		{
			GameStateManager.Instance.GetGameState<GameStateGachaMachine>().OnLeaveGacha();
		}
		return base.OnClosed();
	}

	// Token: 0x060050E2 RID: 20706 RVA: 0x0019FBF0 File Offset: 0x0019DDF0
	private void Awake()
	{
		this._gachaManager = Hub.Instance.GetManager<GachaManager>();
		this._notifManager = Hub.Instance.GetManager<CharacterNotificationManager>();
		CharacterNotificationManager notifManager = this._notifManager;
		notifManager.OnSpiritsChanged = (EB.Action<SpiritsChangedData>)Delegate.Combine(notifManager.OnSpiritsChanged, new EB.Action<SpiritsChangedData>(this.OnSpiritsChanged));
		CharacterNotificationManager notifManager2 = this._notifManager;
		notifManager2.OnInventoryChanged = (EB.Action<InventoryChangedData>)Delegate.Combine(notifManager2.OnInventoryChanged, new EB.Action<InventoryChangedData>(this.OnInventoryChanged));
	}

	// Token: 0x060050E3 RID: 20707 RVA: 0x0019FC6C File Offset: 0x0019DE6C
	private IEnumerator Start()
	{
		GameObject localPlayer = global::PlayerManager.LocalPlayerGameObject();
		List<GachaSet> availableBoxes = this._gachaManager.GetGachaSetsSorted();
		if (localPlayer == null || availableBoxes == null || availableBoxes.Count == 0)
		{
			yield return null;
			base.Close();
			yield break;
		}
		this.isFromTutorial = !CharacterManager.Instance.CurrentCharacter.GeneralRecord.hasRedeemedFTESpirit;
		this._spiritInventoryComponent = localPlayer.GetComponent<SpiritInventoryComponent>();
		this._itemInventoryComponent = localPlayer.GetComponent<ItemInventoryComponent>();
		this._cameraComponent = Camera.main.gameObject.GetComponent<PlayerCameraComponent>();
		this._tutorialComponent = base.GetComponent<TutorialComponent>();
		if (this._tutorialComponent != null)
		{
			this._tutorialComponent.SetPage(1);
		}
		this._cameraComponent.TargetNormal = base.transform;
		this._cameraComponent.EnterWorldCamera(WorldCameraCatalog.Instance.GetModel("Gacha/FlyInStart"), GlobalCameraData.Instance.FindLerpByInternalName("cut"));
		for (int i = 0; i < this.cartUIs.Count; i++)
		{
			if (i < availableBoxes.Count)
			{
				this.cartUIs[i].SetGachaSet(availableBoxes[i].Group, availableBoxes[i]);
				this.cartUIs[i].CartIndex = i;
			}
			else
			{
				this.cartUIs[i].CartIndex = -1;
			}
		}
		this.basicBonusModel.LoadFromGachaSet("Basic_Bonus_Machine", this._gachaManager.GetGachaSet("Basic_Bonus_Machine"), 0);
		GachaSet premiumSet = this._gachaManager.GetGachaSet("Premium_Bonus_Machine");
		for (int j = 0; j < premiumSet.Boxes.Count; j++)
		{
			if (j >= this.premium10PullModel.Count)
			{
				this.premium10PullModel.Add(new RelicMachineModel());
			}
			else
			{
				this.premium10PullModel[j] = new RelicMachineModel();
			}
			this.premium10PullModel[j].LoadFromGachaSet("Premium_Bonus_Machine", premiumSet, j);
		}
		yield return base.StartCoroutine(UIHierarchyHelper.Instance.WaitForLoadAndPlace());
		this._areCartsBlocked = true;
		yield return 0;
		CameraLerp lerp = GlobalCameraData.Instance.FindLerpByInternalName("GachaLerp");
		this._cameraComponent.EnterWorldCamera(WorldCameraCatalog.Instance.GetModel("Gacha/Platform"), lerp);
		yield return new WaitForSeconds(lerp.LerpTime);
		this._cameraComponent.EnterWorldCamera(WorldCameraCatalog.Instance.GetModel("Gacha/Platform"), GlobalCameraData.Instance.FindLerpByInternalName("cut"));
		this.ShowSpeechBubble();
		this.PlayWelcome();
		yield break;
	}

	// Token: 0x060050E4 RID: 20708 RVA: 0x0019FC88 File Offset: 0x0019DE88
	protected override void OnDestroy()
	{
		base.OnDestroy();
		Dialogue.RemoveEndCallback(new Dialogue.InteractionEndDelegate(this.OnDialogueEnded));
		if (this._notifManager != null)
		{
			CharacterNotificationManager notifManager = this._notifManager;
			notifManager.OnSpiritsChanged = (EB.Action<SpiritsChangedData>)Delegate.Remove(notifManager.OnSpiritsChanged, new EB.Action<SpiritsChangedData>(this.OnSpiritsChanged));
			CharacterNotificationManager notifManager2 = this._notifManager;
			notifManager2.OnInventoryChanged = (EB.Action<InventoryChangedData>)Delegate.Remove(notifManager2.OnInventoryChanged, new EB.Action<InventoryChangedData>(this.OnInventoryChanged));
		}
	}

	// Token: 0x060050E5 RID: 20709 RVA: 0x0019FD08 File Offset: 0x0019DF08
	private void ShowCornerUI()
	{
		this.currencyUI.SetActive(true);
		this.closeButton.gameObject.SetActive(true);
		UITweenActivator uitweenActivator = new UITweenActivator(this.currencyUI, 0, true);
		uitweenActivator.PlayForward();
		uitweenActivator = new UITweenActivator(this.closeButton.gameObject, 0, true);
		uitweenActivator.PlayForward();
	}

	// Token: 0x060050E6 RID: 20710 RVA: 0x0019FD60 File Offset: 0x0019DF60
	private void HideCornerUI()
	{
		UITweenActivator uitweenActivator = new UITweenActivator(this.currencyUI, 0, true);
		uitweenActivator.PlayReverse();
		uitweenActivator = new UITweenActivator(this.closeButton.gameObject, 0, true);
		uitweenActivator.PlayReverse();
	}

	// Token: 0x060050E7 RID: 20711 RVA: 0x0019FD9C File Offset: 0x0019DF9C
	private void ShowSpeechBubble()
	{
		string name = "Relic_Shop_Standard";
		if (this.isFromTutorial)
		{
			name = "Relic_Shop_Tutorial";
		}
		ConversationModel model = ConversationCatalog.Instance.GetModel(name);
		if (model != null)
		{
			this._tweenAlpha = TweenAlpha.Begin(base.gameObject, 0.3f, 0f);
			Dialogue.Play(model);
			if (Dialogue.HudLogic != null && UICamera.mainCamera != null && this.merchantBubble != null)
			{
				Dialogue.HudLogic.SetFixedTailTarget(UICamera.mainCamera.WorldToScreenPoint(this.merchantBubble.transform.position));
			}
			Dialogue.AddEndCallback(new Dialogue.InteractionEndDelegate(this.OnDialogueEnded));
		}
		else
		{
			this.OnDialogueEnded();
		}
	}

	// Token: 0x060050E8 RID: 20712 RVA: 0x0019FE6C File Offset: 0x0019E06C
	private void PlayWelcome()
	{
		if (this.isFromTutorial)
		{
			return;
		}
		GameObject gameObject = CharacterComponent.FindCharacter(CharacterCatalog.Instance.GetModel("NPC/Gacha/Brask"), SpawnerLocationComponent.eConversationTag.None);
		if (null != gameObject)
		{
			AnimationSequence.SetAnimationState(eDialogueAnimationSubState.Calm, gameObject.GetComponent<CharacterComponent>(), false, true, false, false, false, false);
		}
	}

	// Token: 0x060050E9 RID: 20713 RVA: 0x0019FEBC File Offset: 0x0019E0BC
	private void OnDialogueEnded()
	{
		if (this._tweenAlpha != null)
		{
			this._tweenAlpha.PlayReverse();
		}
		this.ShowCartInfoPanels();
		this.ShowCornerUI();
		this._areCartsBlocked = false;
		GameObject gameObject = CharacterComponent.FindCharacter(CharacterCatalog.Instance.GetModel("NPC/Gacha/Brask"), SpawnerLocationComponent.eConversationTag.None);
		AnimationSequence.SetAnimationState(eDialogueAnimationSubState.Idle, gameObject.GetComponent<CharacterComponent>(), false, true, false, false, false, false);
	}

	// Token: 0x060050EA RID: 20714 RVA: 0x0019FF20 File Offset: 0x0019E120
	private void ShowCartInfoPanels()
	{
		this._areCartsBlocked = true;
		this.relicButtonsContainer.SetActive(true);
		UITweenActivator uitweenActivator = new UITweenActivator(this.relicButtonsContainer, 0, false);
		uitweenActivator.onFinished += delegate()
		{
			this._areCartsBlocked = false;
			EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.RelicCartUIShown));
		};
		uitweenActivator.PlayForward();
		if (this._tutorialComponent != null)
		{
			this._tutorialComponent.SetPage(1);
		}
	}

	// Token: 0x060050EB RID: 20715 RVA: 0x0019FF84 File Offset: 0x0019E184
	private void HideCartInfoPanels()
	{
		UITweenActivator uitweenActivator = new UITweenActivator(this.relicButtonsContainer, 1, false);
		uitweenActivator.onFinished += delegate()
		{
			this.relicButtonsContainer.SetActive(false);
		};
		uitweenActivator.PlayForward();
		if (this._tutorialComponent != null)
		{
			this._tutorialComponent.SetPage(2);
		}
	}

	// Token: 0x060050EC RID: 20716 RVA: 0x0019FFD4 File Offset: 0x0019E1D4
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		this.OnBackButtonPressed();
	}

	// Token: 0x060050ED RID: 20717 RVA: 0x0019FFE4 File Offset: 0x0019E1E4
	public void OnBackButtonPressed()
	{
		if (!base.AllowBackButtonAndClose)
		{
			return;
		}
		if (this.SelectedCart != null)
		{
			this.ReturnCartsToStart();
			base.StartCoroutine(this.BackButtonCoroutine());
		}
		else
		{
			base.Close();
		}
	}

	// Token: 0x060050EE RID: 20718 RVA: 0x001A002C File Offset: 0x0019E22C
	public void OnExitButtonPressed()
	{
		if (!base.AllowBackButtonAndClose)
		{
			return;
		}
		base.Close();
	}

	// Token: 0x060050EF RID: 20719 RVA: 0x001A0040 File Offset: 0x0019E240
	private void ReturnCartsToStart()
	{
		this.cartDetailsUI.Hide(null);
		this.backButton.isEnabled = false;
		this.labelTitle.text = "ID_UIPREFAB_SUPPLIES";
		this.labelTitle.leftAnchor.absolute = 30;
		this.labelTitle.UpdateAnchors();
		this._canPlay = false;
		this._cameraComponent.EnterWorldCamera(WorldCameraCatalog.Instance.GetModel("Gacha/Platform"), GlobalCameraData.Instance.FindLerpByInternalName("GachaLerp"));
		GachaLootContainer lootContainer = GachaLootContainer.GetLootContainer(this._selectedCartIndex);
		if (lootContainer != null)
		{
			lootContainer.ZoomOut();
		}
		this._selectedCartIndex = -1;
	}

	// Token: 0x060050F0 RID: 20720 RVA: 0x001A00E8 File Offset: 0x0019E2E8
	public IEnumerator BackButtonCoroutine()
	{
		yield return new WaitForSeconds(0.5f);
		this._areCartsBlocked = false;
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_CelestialEnter, true);
		this.ShowCartInfoPanels();
		yield break;
	}

	// Token: 0x060050F1 RID: 20721 RVA: 0x001A0104 File Offset: 0x0019E304
	public void OnCartSelected(int index)
	{
		if (this._areCartsBlocked)
		{
			return;
		}
		this._selectedCartIndex = ((index >= this.cartUIs.Count) ? -1 : index);
		GachaLootContainer lootContainer = GachaLootContainer.GetLootContainer(this._selectedCartIndex);
		if (lootContainer != null)
		{
			lootContainer.ZoomIn();
			this._cameraComponent.EnterWorldCamera(WorldCameraCatalog.Instance.GetModel(string.Format("Gacha/Crane{0}", index)), GlobalCameraData.Instance.FindLerpByInternalName("GachaLerp"));
		}
		if (this.SelectedCart != null && this.SelectedCart.MachineModel != null)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_CelestialExit, true);
			this._areCartsBlocked = true;
			this.HideCartInfoPanels();
			this.cartDetailsUI.ShowDetailsForMachine(true);
			this._canPlay = true;
			this.backButton.isEnabled = true;
			this.labelTitle.leftAnchor.absolute = 180;
			this.labelTitle.UpdateAnchors();
			EventManager.instance.Raise(new RelicCartSelectedEvent());
			EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.RelicCartSelected));
		}
	}

	// Token: 0x060050F2 RID: 20722 RVA: 0x001A0228 File Offset: 0x0019E428
	public void OnLeftCartSelected()
	{
		this.OnCartSelected(0);
	}

	// Token: 0x060050F3 RID: 20723 RVA: 0x001A0234 File Offset: 0x0019E434
	public void OnRightCartSelected()
	{
		this.OnCartSelected(1);
	}

	// Token: 0x060050F4 RID: 20724 RVA: 0x001A0240 File Offset: 0x0019E440
	public void OnBuyButtonPressed()
	{
		if (this.SelectedCart != null)
		{
			RelicMachineModel machineModel = this.SelectedCart.MachineModel;
			if (!this.isFromTutorial && machineModel.hardCurrencyCost > 0 && machineModel.NumAvailableTries == 0)
			{
				StoreUIController.ShowGoToStoreConfirmation(machineModel.hardCurrencyCost, "ID_UI_NeedMoreCurrency_PremiumCrane", null);
			}
			else
			{
				this.OnBuyButtonPressedMultiSpin(1, true);
			}
		}
	}

	// Token: 0x060050F5 RID: 20725 RVA: 0x001A02AC File Offset: 0x0019E4AC
	public void OnBuyButtonPressedMultiSpin5X()
	{
		if (this.SelectedCart != null)
		{
			RelicMachineModel machineModel = this.SelectedCart.MachineModel;
			if (machineModel.hardCurrencyCost > 0 && machineModel.NumAvailableTries < 5)
			{
				StoreUIController.ShowGoToStoreConfirmation(5 * machineModel.hardCurrencyCost, "ID_UI_NeedMoreCurrency_PremiumCrane", null);
			}
			else
			{
				this.OnBuyButtonPressedMultiSpin(5, true);
			}
		}
	}

	// Token: 0x060050F6 RID: 20726 RVA: 0x001A0310 File Offset: 0x0019E510
	public void OnBuyButtonPressedMultiSpin10X()
	{
		if (this.SelectedCart != null)
		{
			RelicMachineModel machineModel = this.SelectedCart.MachineModel;
			int num = (machineModel.hardCurrencyCost <= 0 && machineModel.NumAvailableTries <= 10) ? this.SelectedCart.MachineModel.NumAvailableTries : 10;
			if (machineModel.hardCurrencyCost > 0 && machineModel.NumAvailableTries < num)
			{
				StoreUIController.ShowGoToStoreConfirmation(num * machineModel.hardCurrencyCost, "ID_UI_NeedMoreCurrency_PremiumCrane", null);
			}
			else
			{
				this.OnBuyButtonPressedMultiSpin(num, true);
			}
		}
	}

	// Token: 0x060050F7 RID: 20727 RVA: 0x001A03A4 File Offset: 0x0019E5A4
	private void OnBuyButtonPressedMultiSpin(int numSpinsRequired, bool fromCart)
	{
		DebugSystem.Log(UnityEngine.Time.timeSinceLevelLoad + ": RelicShopUI.OnBuyButtonPressed: _canPlay=" + this._canPlay.ToString(), LogType.Log);
		if (!this._canPlay)
		{
			return;
		}
		if (this._spiritInventoryComponent == null)
		{
			this._spiritInventoryComponent = global::PlayerManager.LocalPlayerGameObject().GetComponent<SpiritInventoryComponent>();
			if (this._spiritInventoryComponent == null)
			{
				this.OnBackButtonPressed();
				return;
			}
		}
		if (this.SelectedCart == null || this.SelectedCart.MachineModel == null)
		{
			this.OnBackButtonPressed();
			return;
		}
		GameUtils.LeaveCrittercismBreadcrumb("Relic machine pulled");
		EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.GachaPull));
		this._canPlay = false;
		base.SetAllowBackAndClose(false);
		this.tutorialButton.enabled = false;
		RelicMachineModel relicMachineModel = this.SelectedCart.MachineModel;
		this._gachaGear.Clear();
		this._numSpinsAwaiting = numSpinsRequired;
		SparxAPI.ShowLoadingSpinner();
		if (fromCart)
		{
			this._processGachaSpin = new System.Action(this.FinishSpinFromCart);
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_RelicPurchase, base.gameObject);
		}
		else if (numSpinsRequired > 1)
		{
			this._processGachaSpin = new System.Action(this.FinishSpinFromSpinAgainMultipull);
		}
		else
		{
			this._processGachaSpin = new System.Action(this.FinishSpinFromSpinAgain);
		}
		if (this.isFromTutorial)
		{
			this._groupNameChosen = "Tutorial_Machine";
			this._setNameChosen = "tutorial_machine";
			this._boxNameChosen = "tutorial_cart";
			this._gachaManager.PickFromBox(this._groupNameChosen, this._boxNameChosen, "token", numSpinsRequired, new EB.Action<string, GachaPickResult>(this.OnPurchaseResult));
		}
		else
		{
			if (numSpinsRequired == 10 && relicMachineModel.hardCurrencyCost > 0)
			{
				relicMachineModel = this.premium10PullModel[this.SelectedCart.GachaBoxIndex];
				numSpinsRequired = 1;
			}
			this._groupNameChosen = relicMachineModel.GroupName;
			this._setNameChosen = relicMachineModel.GachaSet.Name;
			this._boxNameChosen = relicMachineModel.GachaBox.Name;
			this._gachaManager.PickFromBox(this._groupNameChosen, this._boxNameChosen, relicMachineModel.SparxPaymentString, numSpinsRequired, new EB.Action<string, GachaPickResult>(this.OnPurchaseResult));
		}
	}

	// Token: 0x060050F8 RID: 20728 RVA: 0x001A05DC File Offset: 0x0019E7DC
	private void OnSpiritsChanged(SpiritsChangedData change)
	{
		DebugSystem.Log("Received spirits change push notif", LogType.Log);
		SpiritInstance item = SpiritInstance.FromHashtable(change.NewSpirit, null);
		this._gachaGear.Add(item);
	}

	// Token: 0x060050F9 RID: 20729 RVA: 0x001A0610 File Offset: 0x0019E810
	private void OnInventoryChanged(InventoryChangedData change)
	{
		DebugSystem.Log("Received inventory change push notif", LogType.Log);
		ItemInstance item = ItemInstance.FromHashtable(change.NewItem);
		this._gachaGear.Add(item);
	}

	// Token: 0x060050FA RID: 20730 RVA: 0x001A0640 File Offset: 0x0019E840
	private void OnPurchaseResult(string error, GachaPickResult result)
	{
		if (this == null)
		{
			return;
		}
		if (error != null)
		{
			this.OnError("Got error: " + error + " from gacha pick");
			return;
		}
		EventManager.instance.Raise(new RelicCartPlayEvent());
		this._numBonusSpinsAwaiting = 0;
		int num = -1;
		GearModel newGearModel = null;
		foreach (RedeemerItem redeemer in result.Items)
		{
			if (redeemer.GetPrizeType() == PrizeData.PrizeType.GachaSpinToken)
			{
				this._numBonusSpinsAwaiting++;
			}
			GearModel prizeGear = redeemer.GetPrizeGear();
			if (prizeGear != null)
			{
				int uniformRarity = GearUtils.GetUniformRarity(prizeGear);
				if (uniformRarity > num)
				{
					newGearModel = prizeGear;
					num = uniformRarity;
				}
			}
		}
		this.CheckSendOutGatchaNotification(newGearModel);
		Coroutines.Run(this.WaitForPushResponseCoroutine());
	}

	// Token: 0x060050FB RID: 20731 RVA: 0x001A0740 File Offset: 0x0019E940
	private void OnBonusResult(string error, GachaPickResult result)
	{
		if (this != null && error != null)
		{
			this.OnError("Got error: " + error + " from gacha bonus pick");
		}
	}

	// Token: 0x060050FC RID: 20732 RVA: 0x001A0778 File Offset: 0x0019E978
	private void OnError(string errorMsg)
	{
		SparxAPI.HideLoadingSpinner();
		this._gachaGear.Clear();
		this._selectedCartIndex = -1;
		this._canPlay = true;
		base.SetAllowBackAndClose(true);
		eResponseCode.Unknown.ShowErrorModal(null, null);
		DebugSystem.LogError(errorMsg);
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter != null)
		{
			currentCharacter.SpiritsRecord.Update(null, true);
			currentCharacter.EquipmentRecord.Update(null, true);
		}
	}

	// Token: 0x060050FD RID: 20733 RVA: 0x001A07E4 File Offset: 0x0019E9E4
	private IEnumerator WaitForNumItems(float startTime, int numSpinsAwaiting)
	{
		while (this._gachaGear.Count < numSpinsAwaiting)
		{
			if (UnityEngine.Time.time - startTime >= 30f)
			{
				this.OnError("Timing out, not enough relic push notification's received.");
				this.OnBackButtonPressed();
				GameUtils.LeaveCrittercismBreadcrumb("Relic machine timed out");
				yield break;
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x060050FE RID: 20734 RVA: 0x001A081C File Offset: 0x0019EA1C
	private IEnumerator WaitForPushResponseCoroutine()
	{
		float startTime = UnityEngine.Time.time;
		yield return Coroutines.Run(this.WaitForNumItems(startTime, this._numSpinsAwaiting));
		List<GearInstance> gachaGear = new List<GearInstance>(this._gachaGear);
		if (this._numBonusSpinsAwaiting > 0)
		{
			this._gachaGear.Clear();
			RelicMachineModel model = (this._selectedCartIndex != 0) ? this.premium10PullModel[0] : this.basicBonusModel;
			this._gachaManager.PickFromBox(model.GroupName, model.GachaBox.Name, model.SparxPaymentString, this._numBonusSpinsAwaiting, new EB.Action<string, GachaPickResult>(this.OnBonusResult));
			yield return Coroutines.Run(this.WaitForNumItems(startTime, this._numBonusSpinsAwaiting));
		}
		SparxAPI.HideLoadingSpinner();
		gachaGear.Sort((GearInstance g1, GearInstance g2) => g1.RarityValue.CompareTo(g2.RarityValue));
		if (gachaGear != null && gachaGear.Count > 0)
		{
			int spiritCount = 0;
			int itemCount = 0;
			for (int i = 0; i < gachaGear.Count; i++)
			{
				SpiritInstance si = gachaGear[i] as SpiritInstance;
				ItemInstance ii = gachaGear[i] as ItemInstance;
				Hashtable eventData = new Hashtable();
				if (si != null)
				{
					eventData["spirit_id"] = si.SpiritId;
					eventData["spirit_name"] = si.Model.internalName;
					eventData["spirit_rarity"] = si.Model.rarity;
					eventData["delta_feed"] = si.GetSacrificeXPValue(null);
					spiritCount++;
				}
				else if (ii != null)
				{
					eventData["item_id"] = ii.ItemId;
					eventData["item_name"] = ii.Model.itemName;
					eventData["item_rarity"] = (int)ii.Model.rarity;
					itemCount++;
				}
				eventData["store_group_name"] = this._groupNameChosen;
				eventData["store_set_name"] = this._setNameChosen;
				eventData["store_box_name"] = this._boxNameChosen;
				eventData["cost"] = this.SelectedCart.MachineModel.Cost;
				eventData["currency"] = this.SelectedCart.MachineModel.SparxPaymentString;
				eventData["balance"] = this.SelectedCart.MachineModel.BalanceInMachineCurrency;
				FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.SPIRIT_PURCHASE, 1, eventData, false);
			}
			if (spiritCount > 0)
			{
				this._spiritInventoryComponent.MarkInventoryChanged();
				CharacterManager.Instance.CurrentCharacter.SpiritsRecord.Update(null, false);
			}
			if (itemCount > 0)
			{
				this._itemInventoryComponent.MarkInventoryChanged();
				CharacterManager.Instance.CurrentCharacter.EquipmentRecord.Update(null, false);
			}
			GameUtils.LeaveCrittercismBreadcrumb("Relic pull successful");
			if (this.SelectedCart.MachineModel.hardCurrencyCost > 0)
			{
				Hashtable eventData2 = new Hashtable();
				eventData2["hard_currency"] = this.SelectedCart.MachineModel.hardCurrencyCost;
				eventData2["purchase_type"] = FusionTelemetry.ePurchaseType.SpiritGacha;
				FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.PURCHASES, 1, eventData2, false);
			}
			CharacterManager.Instance.CurrentCharacter.ProgressFlagsRecord.hardCurrencySpent += this.SelectedCart.MachineModel.hardCurrencyCost;
			CharacterManager.Instance.UpdateCharacter(CharacterManager.Instance.CurrentCharacter, false, null, true, false);
			this.SelectedCart.SetBonusItems((this._numBonusSpinsAwaiting <= 0) ? null : this._gachaGear);
			this.SelectedCart.SetGear(gachaGear);
			this._processGachaSpin();
		}
		yield break;
	}

	// Token: 0x060050FF RID: 20735 RVA: 0x001A0838 File Offset: 0x0019EA38
	private void FinishSpinFromCart()
	{
		this.HideCornerUI();
		this.SelectedCart.SetLock(false);
		this.SelectedCart.onRevealEnded = new System.Action(this.OnRevealEnded);
		this.cartDetailsUI.Hide(delegate
		{
			this.instructions.gameObject.SetActive(true);
			UITweenActivator uitweenActivator = new UITweenActivator(this.instructions.gameObject, 0, true);
			uitweenActivator.PlayForward();
		});
	}

	// Token: 0x06005100 RID: 20736 RVA: 0x001A0888 File Offset: 0x0019EA88
	private void FinishSpinFromSpinAgain()
	{
		this.SelectedCart.RevealRelicsNoAnimation(false);
	}

	// Token: 0x06005101 RID: 20737 RVA: 0x001A0898 File Offset: 0x0019EA98
	private void FinishSpinFromSpinAgainMultipull()
	{
		this.SelectedCart.RevealRelicsNoAnimation(true);
	}

	// Token: 0x06005102 RID: 20738 RVA: 0x001A08A8 File Offset: 0x0019EAA8
	public bool TryPullAgain(int numSpins = 1)
	{
		if (this.isFromTutorial)
		{
			this.isFromTutorial = false;
		}
		if (this.SelectedCart.MachineModel.NumAvailableTries < numSpins)
		{
			return false;
		}
		this._canPlay = true;
		base.SetAllowBackAndClose(true);
		this.OnBuyButtonPressedMultiSpin(numSpins, false);
		return true;
	}

	// Token: 0x06005103 RID: 20739 RVA: 0x001A08F8 File Offset: 0x0019EAF8
	private void CheckSendOutGatchaNotification(GearModel newGearModel)
	{
		if (null != newGearModel && GearUtils.GetUniformRarity(newGearModel) >= 4 && UnityEngine.Random.value < Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.GachaPullBroadcastChance)
		{
			ChatAnnouncementUI.OnSubmitGatchaNotification(newGearModel.GetId());
		}
	}

	// Token: 0x06005104 RID: 20740 RVA: 0x001A0948 File Offset: 0x0019EB48
	private void OnRevealEnded()
	{
		this.ShowCornerUI();
		this.SelectedCart.SetLock(true);
		this.SelectedCart.onRevealEnded = null;
		this.SelectedCart.tweenTransform.ResetToBeginning();
		this._canPlay = true;
		base.SetAllowBackAndClose(true);
		this.tutorialButton.enabled = true;
		this.instructions.gameObject.SetActive(false);
		if (this.isFromTutorial)
		{
			this.isFromTutorial = false;
		}
		this.cartDetailsUI.ShowDetailsForMachine(false);
		SpecialOffersUI.CheckAndShowOffers(SpecialOffersUI.eOfferType.Gacha, null, false);
	}

	// Token: 0x06005105 RID: 20741 RVA: 0x001A09D4 File Offset: 0x0019EBD4
	public IEnumerator TutorialEndCoroutine()
	{
		yield return new WaitForSeconds(0.5f);
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_CelestialEnter, true);
		yield return new WaitForSeconds(0.25f);
		ConversationModel model = ConversationCatalog.Instance.GetModel("Relic_Shop_Tutorial_End");
		Dialogue.Play(model);
		Dialogue.HudLogic.SetFixedTailTarget(UICamera.mainCamera.WorldToScreenPoint(this.merchantBubble.transform.position));
		Dialogue.AddEndCallback(new Dialogue.InteractionEndDelegate(this.OnDialogueEnded));
		yield break;
	}

	// Token: 0x06005106 RID: 20742 RVA: 0x001A09F0 File Offset: 0x0019EBF0
	public override void Show(bool isShowing, float uiFadeTime)
	{
		if (!isShowing)
		{
			foreach (Camera camera in base.GetComponentsInChildren<Camera>())
			{
				camera.enabled = false;
			}
			if (this.cartDetailsUI != null && this.SelectedCart != null)
			{
				this.cartDetailsUI.HideScene();
			}
		}
		else
		{
			foreach (Camera camera2 in base.GetComponentsInChildren<Camera>())
			{
				camera2.enabled = true;
			}
			if (this.cartDetailsUI != null && this.SelectedCart != null)
			{
				this.cartDetailsUI.ShowScene();
			}
		}
		base.Show(isShowing, uiFadeTime);
	}

	// Token: 0x0400558A RID: 21898
	public const string BasicBonusGroup = "Basic_Bonus_Machine";

	// Token: 0x0400558B RID: 21899
	public const string Premium10Pull = "Premium_Bonus_Machine";

	// Token: 0x0400558C RID: 21900
	public RelicMachineModel basicBonusModel = new RelicMachineModel();

	// Token: 0x0400558D RID: 21901
	private List<RelicMachineModel> premium10PullModel = new List<RelicMachineModel>();

	// Token: 0x0400558E RID: 21902
	[Tutorial("Carts", null, null, false, -1, null)]
	public List<RelicCartUI> cartUIs = new List<RelicCartUI>();

	// Token: 0x0400558F RID: 21903
	public UILabel instructions;

	// Token: 0x04005590 RID: 21904
	public GameObject merchantBubble;

	// Token: 0x04005591 RID: 21905
	public GameObject relicButtonsContainer;

	// Token: 0x04005592 RID: 21906
	public RelicCartDetailsUI cartDetailsUI;

	// Token: 0x04005593 RID: 21907
	public UILabel labelTitle;

	// Token: 0x04005594 RID: 21908
	public UIButton backButton;

	// Token: 0x04005595 RID: 21909
	public UIButton tutorialButton;

	// Token: 0x04005596 RID: 21910
	public GameObject currencyUI;

	// Token: 0x04005597 RID: 21911
	public bool isFromTutorial;

	// Token: 0x04005598 RID: 21912
	private TweenAlpha _tweenAlpha;

	// Token: 0x04005599 RID: 21913
	private PlayerCameraComponent _cameraComponent;

	// Token: 0x0400559A RID: 21914
	private SpiritInventoryComponent _spiritInventoryComponent;

	// Token: 0x0400559B RID: 21915
	private ItemInventoryComponent _itemInventoryComponent;

	// Token: 0x0400559C RID: 21916
	private TutorialComponent _tutorialComponent;

	// Token: 0x0400559D RID: 21917
	private bool _areCartsBlocked;

	// Token: 0x0400559E RID: 21918
	private bool _canPlay;

	// Token: 0x0400559F RID: 21919
	private int _selectedCartIndex = -1;

	// Token: 0x040055A0 RID: 21920
	private GachaManager _gachaManager;

	// Token: 0x040055A1 RID: 21921
	private CharacterNotificationManager _notifManager;

	// Token: 0x040055A2 RID: 21922
	private List<GearInstance> _gachaGear = new List<GearInstance>();

	// Token: 0x040055A3 RID: 21923
	private int _numSpinsAwaiting;

	// Token: 0x040055A4 RID: 21924
	private int _numBonusSpinsAwaiting;

	// Token: 0x040055A5 RID: 21925
	private string _groupNameChosen;

	// Token: 0x040055A6 RID: 21926
	private string _setNameChosen;

	// Token: 0x040055A7 RID: 21927
	private string _boxNameChosen;

	// Token: 0x040055A8 RID: 21928
	private System.Action _processGachaSpin;
}

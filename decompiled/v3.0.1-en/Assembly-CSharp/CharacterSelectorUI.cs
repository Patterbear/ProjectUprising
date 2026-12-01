using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200093A RID: 2362
public class CharacterSelectorUI : FusionScreenUI
{
	// Token: 0x17000BD8 RID: 3032
	// (get) Token: 0x06004727 RID: 18215 RVA: 0x0016ED8C File Offset: 0x0016CF8C
	// (set) Token: 0x06004728 RID: 18216 RVA: 0x0016ED94 File Offset: 0x0016CF94
	public CharacterPanelUI CurrentCharacter
	{
		get
		{
			return this._currentCharacter;
		}
		set
		{
			if (this._currentCharacter != value)
			{
				if (this._currentCharacter != null)
				{
					this._currentCharacter.CharacterUnselected();
				}
				this._currentCharacter = value;
				if (this._currentCharacter != null)
				{
					this._currentCharacter.CharacterSelected();
				}
			}
		}
	}

	// Token: 0x17000BD9 RID: 3033
	// (get) Token: 0x06004729 RID: 18217 RVA: 0x0016EDF4 File Offset: 0x0016CFF4
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600472A RID: 18218 RVA: 0x0016EDF8 File Offset: 0x0016CFF8
	private void Awake()
	{
		CharacterSelectorUI.instance = this;
		GameStateOverworld.IsInitialVisit = true;
		LightingUtils.SetDefaultLightingSettings();
		QualitySettings.blendWeights = BlendWeights.FourBones;
		this.Window = new Window(this);
	}

	// Token: 0x0600472B RID: 18219 RVA: 0x0016EE20 File Offset: 0x0016D020
	protected override void OnDestroy()
	{
		base.OnDestroy();
		QualitySettings.blendWeights = BlendWeights.TwoBones;
		base.StopAllCoroutines();
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
	}

	// Token: 0x0600472C RID: 18220 RVA: 0x0016EE58 File Offset: 0x0016D058
	private void Start()
	{
		UIUtils.HideLoadingScreen(null);
		FusionAudio.StopAmbience();
		List<int> characterIdList = CharacterManager.Instance.GetCharacterIdList();
		int latestCharacterId = CharacterManager.Instance.LatestCharacterId;
		if (characterIdList.Remove(latestCharacterId))
		{
			characterIdList.Insert(0, latestCharacterId);
		}
		if (characterIdList.Count < ProfileManager.Instance.MaxCharacterSlots)
		{
			this._newCharacterPanel = (this.carousel.AddPanel(new CharacterPanelUI.CharacterPanelModel
			{
				characterRecord = null
			}) as CharacterPanelUI);
			this._characterPanels.Add(this._newCharacterPanel);
		}
		for (int i = 0; i < characterIdList.Count; i++)
		{
			CarouselPanel carouselPanel = this.carousel.AddPanel(new CharacterPanelUI.CharacterPanelModel
			{
				characterRecord = CharacterManager.Instance.GetCharacterRecordPreview(characterIdList[i])
			});
			this._characterPanels.Add(carouselPanel as CharacterPanelUI);
		}
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
	}

	// Token: 0x0600472D RID: 18221 RVA: 0x0016EF54 File Offset: 0x0016D154
	private void Update()
	{
		if (Input.GetKey(KeyCode.D))
		{
			this.ShowDeleteConfirmation(this.CurrentCharacter);
		}
		this.CurrentCharacter = (this.carousel.GetCurrentPanel() as CharacterPanelUI);
		bool flag = this.CurrentCharacter.CharacterRecord == null;
		this._leftBtn.SetActive(!flag);
		this._rightBtn.SetActive(!flag);
		if (this.newCharacterUI != null && this.existingCharacterUI != null)
		{
			this.newCharacterUI.SetActive(flag);
			this.existingCharacterUI.SetActive(!flag);
		}
	}

	// Token: 0x0600472E RID: 18222 RVA: 0x0016EFFC File Offset: 0x0016D1FC
	public override IEnumerator OnOpened()
	{
		base.OnOpened();
		yield return new WaitForEndOfFrame();
		List<Camera> sharedRTCameras = new List<Camera>();
		sharedRTCameras.Add(GameObject.Find("Main Camera").GetComponent<Camera>());
		sharedRTCameras.Add(GameObject.Find("BackgroundCamera").GetComponent<Camera>());
		sharedRTCameras.Add(GameObject.Find("ModelCamera").GetComponent<Camera>());
		sharedRTCameras.Add(GameObject.Find("UICamera").GetComponent<Camera>());
		LightingUtils.ToggleUILighting(true, sharedRTCameras, sharedRTCameras[2], true, null);
		LightingUtils.SetZoomDistance(1f);
		LightsaberController.SetTrail(false);
		yield return null;
		yield break;
	}

	// Token: 0x0600472F RID: 18223 RVA: 0x0016F018 File Offset: 0x0016D218
	private void DeleteCharacter(CharacterPanelUI character)
	{
		if (this._requestPending)
		{
			return;
		}
		this._requestPending = true;
		SparxAPI.ShowLoadingSpinner();
		CharacterManager.Instance.DeleteCharacter(character.CharID, delegate(eResponseCode response)
		{
			SparxAPI.HideLoadingSpinner();
			if (response == eResponseCode.Success)
			{
				this._characterPanels.Remove(character);
				int num = this.carousel.Panels.IndexOf(character);
				if (num >= 0)
				{
					this.carousel.RemovePanelAtIndex(num);
					if (this._newCharacterPanel == null)
					{
						this._newCharacterPanel = (this.carousel.AddPanelAtBeginning(new CharacterPanelUI.CharacterPanelModel
						{
							characterRecord = null
						}) as CharacterPanelUI);
					}
					else
					{
						this._newCharacterPanel.UpdateDisplay();
					}
					UICamera.selectedObject = this._newCharacterPanel.gameObject;
					if (this.carousel.PanelCount > 0)
					{
						CharacterPanelUI characterPanelUI = this.carousel.Panels[0] as CharacterPanelUI;
						for (int i = 0; i < this.carousel.PanelCount; i++)
						{
							characterPanelUI = (this.carousel.Panels[i] as CharacterPanelUI);
							if (characterPanelUI.CharID != 0)
							{
								break;
							}
						}
						CharacterRecord characterRecordPreview = CharacterManager.Instance.GetCharacterRecordPreview(characterPanelUI.CharID);
						this.carousel.centerOnChild.CenterOn(characterPanelUI.transform);
						if (characterRecordPreview != null)
						{
							CharacterPortraitManager.Instance.TakeCharacterPortrait(characterRecordPreview);
						}
					}
				}
				CharacterManager.Instance.LatestCharacterId = -1;
			}
			this._requestPending = false;
		});
	}

	// Token: 0x06004730 RID: 18224 RVA: 0x0016F074 File Offset: 0x0016D274
	public void OnSelectClick(CharacterPanelUI character)
	{
		if (character != this._currentCharacter || this._requestPending)
		{
			return;
		}
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_CharacterSelect_Tap, true);
		if (NGUITools.GetActive(this._leftBtn))
		{
			CharacterRecord characterRecordPreview = CharacterManager.Instance.GetCharacterRecordPreview(this._currentCharacter.CharID);
			if (characterRecordPreview != null)
			{
				DebugSystem.Log("Checking portrait", "CharacterSelectorUI", LogType.Log);
				if (string.IsNullOrEmpty(characterRecordPreview.PortraitId))
				{
					this._requestPending = true;
					EventManager.instance.AddListener<PlayerPortraitChangedEvent>(new EventManager.EventDelegate<PlayerPortraitChangedEvent>(this.OnPlayerPortraitChanged), 0);
					CharacterPortraitManager.Instance.TakeCharacterPortrait(characterRecordPreview);
				}
				else
				{
					this._leftBtn.GetComponent<UIButton>().enabled = false;
					this._rightBtn.GetComponent<UIButton>().enabled = false;
					EventManager.instance.Raise(new CharacterSelectionCompleteEvent(this._currentCharacter.CharID));
				}
			}
			else
			{
				DebugSystem.Log("No valid character record for CharacterID: " + this._currentCharacter.CharID, "CharacterSelectorUI", LogType.Error);
			}
		}
		else if (this._characterPanels.Count < ProfileManager.Instance.MaxCharacterSlots + 1)
		{
			if (this._characterPanels.Count <= ProfileManager.Instance.NumCharacterSlots)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["start_event"] = FusionTelemetry.eStartEvent.CharacterCreateStarted;
				FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.START_FLOW, 1, hashtable, false);
				this.ToNewCharacter();
			}
			else
			{
				this.ShowBuySlotConfirmation();
			}
		}
		else
		{
			this.ShowSlotCapConfirmation();
		}
	}

	// Token: 0x06004731 RID: 18225 RVA: 0x0016F204 File Offset: 0x0016D404
	private void ShowBuySlotConfirmation()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralDialogue;
		uimodalModel.textBody = "ID_UI_MODAL_UNLOCKCHARACTERSLOT";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_UNLOCK";
		uimodalModel.buttons[eModalButtons.Decline].text = "ID_UI_CANCEL";
		uimodalModel.action = delegate(eModalButtons button)
		{
			if ((button & eModalButtons.Accept) > (eModalButtons)0)
			{
				if (ProfileManager.Instance.HardCurrency >= ProfileManager.Instance.CharacterSlotCost)
				{
					Hub.Instance.GetManager<EB.Sparx.PlayerManager>().BuyCharacterSlot(delegate(bool success)
					{
						if (success)
						{
							this.ToNewCharacter();
						}
					});
				}
				else
				{
					StoreUIController.ShowGoToStoreConfirmation(ProfileManager.Instance.CharacterSlotCost, "ID_UI_NeedMoreCurrency_NewCharacter", null);
				}
			}
		};
		uimodalModel.CreateAndShow();
	}

	// Token: 0x06004732 RID: 18226 RVA: 0x0016F270 File Offset: 0x0016D470
	private void OnPlayerPortraitChanged(PlayerPortraitChangedEvent evt)
	{
		if (evt.PlayerID == Hub.Instance.LoginManager.LocalUserId && evt.CharacterID == this._currentCharacter.CharID)
		{
			EventManager.instance.RemoveListener<PlayerPortraitChangedEvent>(new EventManager.EventDelegate<PlayerPortraitChangedEvent>(this.OnPlayerPortraitChanged));
			EventManager.instance.Raise(new CharacterSelectionCompleteEvent(this._currentCharacter.CharID));
		}
		this._requestPending = false;
	}

	// Token: 0x06004733 RID: 18227 RVA: 0x0016F2EC File Offset: 0x0016D4EC
	private void ShowSlotCapConfirmation()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textTitle = "ID_UI_WARNING";
		uimodalModel.textBody = "ID_CHARACTERSELECTOR_CREATE_MAXCHARACTER";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_OK";
		uimodalModel.CreateAndShow();
	}

	// Token: 0x06004734 RID: 18228 RVA: 0x0016F33C File Offset: 0x0016D53C
	private void OnDeleteClick()
	{
		this.ShowDeleteConfirmation(this.CurrentCharacter);
	}

	// Token: 0x06004735 RID: 18229 RVA: 0x0016F34C File Offset: 0x0016D54C
	private void ShowDeleteConfirmation(CharacterPanelUI characterPanel)
	{
		CharacterRecord characterRecordPreview = CharacterManager.Instance.GetCharacterRecordPreview(characterPanel.CharID);
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textTitle = "ID_UI_WARNING";
		uimodalModel.PreLocalizedTextBody = Localizer.Format("ID_UI_CHARACTER_INFO", new object[]
		{
			characterRecordPreview.GeneralRecord.name,
			characterRecordPreview.GeneralRecord.level.ToString(),
			characterRecordPreview.ProgressFlagsRecord.hardCurrencySpent.ToString()
		});
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_DELETE";
		uimodalModel.action = delegate(eModalButtons button)
		{
			if (button == eModalButtons.Accept)
			{
				this.DeleteCharacter(characterPanel);
			}
		};
		uimodalModel.CreateAndShow();
	}

	// Token: 0x06004736 RID: 18230 RVA: 0x0016F414 File Offset: 0x0016D614
	private void OnCustomizeClick()
	{
		if (this._requestPending)
		{
			return;
		}
		CharacterManager.Instance.LatestCharacterId = this._currentCharacter.CharID;
		Customization.GoToCustomization();
	}

	// Token: 0x06004737 RID: 18231 RVA: 0x0016F448 File Offset: 0x0016D648
	private void ToNewCharacter()
	{
		SparxAPI.ShowLoadingSpinner();
		Assets.LoadLevel("NewCharacter", null);
		SparxAPI.HideLoadingSpinner();
	}

	// Token: 0x06004738 RID: 18232 RVA: 0x0016F460 File Offset: 0x0016D660
	public override IEnumerator OnClosed()
	{
		yield break;
	}

	// Token: 0x06004739 RID: 18233 RVA: 0x0016F474 File Offset: 0x0016D674
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		if (GameStateManager.Instance.State == eGameState.CharacterSelector)
		{
			GameState.ShowAndroidQuitDialog(evt);
		}
	}

	// Token: 0x04004C94 RID: 19604
	public GameObject _leftBtn;

	// Token: 0x04004C95 RID: 19605
	public GameObject _rightBtn;

	// Token: 0x04004C96 RID: 19606
	public GameObject newCharacterUI;

	// Token: 0x04004C97 RID: 19607
	public GameObject existingCharacterUI;

	// Token: 0x04004C98 RID: 19608
	public UICarousel carousel;

	// Token: 0x04004C99 RID: 19609
	private CharacterPanelUI _newCharacterPanel;

	// Token: 0x04004C9A RID: 19610
	private List<CharacterPanelUI> _characterPanels = new List<CharacterPanelUI>();

	// Token: 0x04004C9B RID: 19611
	private bool _requestPending;

	// Token: 0x04004C9C RID: 19612
	private CharacterPanelUI _currentCharacter;

	// Token: 0x04004C9D RID: 19613
	public static CharacterSelectorUI instance;
}

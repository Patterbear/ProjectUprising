using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000615 RID: 1557
public class Customization : FusionScreenUI
{
	// Token: 0x1700072E RID: 1838
	// (get) Token: 0x0600323E RID: 12862 RVA: 0x0011D894 File Offset: 0x0011BA94
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600323F RID: 12863 RVA: 0x0011D898 File Offset: 0x0011BA98
	public static void GoToCustomization()
	{
		UIUtils.ShowLoadingScreen(delegate
		{
			Assets.LoadLevel("Customization", null);
		}, null, null);
	}

	// Token: 0x1700072F RID: 1839
	// (get) Token: 0x06003240 RID: 12864 RVA: 0x0011D8CC File Offset: 0x0011BACC
	private IList tattooColorList
	{
		get
		{
			if (this._tattooColorList == null)
			{
				if (this._characterRace.IsTwilek)
				{
					List<DyeModel> list = new List<DyeModel>();
					foreach (DyeModel dyeModel in DyeCatalog.Instance.LoadAndGetAllModels())
					{
						if (dyeModel.type == DyeModel.eType.Tattoo)
						{
							list.Add(dyeModel);
						}
					}
					this._tattooColorList = list;
				}
				else
				{
					this._tattooColorList = this._characterRace.GetTattooColors();
				}
			}
			return this._tattooColorList;
		}
	}

	// Token: 0x06003241 RID: 12865 RVA: 0x0011D988 File Offset: 0x0011BB88
	private void Awake()
	{
		QualitySettings.blendWeights = BlendWeights.FourBones;
		this._hairColorList = new List<DyeModel>();
		this._skinColorList = new List<DyeModel>();
		this._hairList = new List<EquipmentModel>();
		this._headList = new List<EquipmentModel>();
		this._tattooList = new List<TattooModel>();
		this.Window = new Window(this);
		this._disableOptionsForCustomization = new List<GameObject>();
		this._disableOptionsForCustomization.Add(this.typeBtns[1]);
		this._disableOptionsForCustomization.Add(this.typeBtns[3]);
		this._maleExpressionList = new List<FacialExpressionModel>();
		this._femaleExpressionList = new List<FacialExpressionModel>();
		List<FacialExpressionModel> list = FacialExpressionCatalog.Instance.LoadAndGetAllModels();
		for (int i = 0; i < list.Count; i++)
		{
			FacialExpressionModel facialExpressionModel = list[i];
			if (facialExpressionModel.facialExpressionCatalogName.EndsWith("/00"))
			{
				if (facialExpressionModel.facialExpressionCatalogName.StartsWith("Player_Base_F"))
				{
					this._femaleExpressionList.Add(facialExpressionModel);
				}
				else if (facialExpressionModel.facialExpressionCatalogName.StartsWith("Player_Base_M"))
				{
					this._maleExpressionList.Add(facialExpressionModel);
				}
			}
		}
		this._maleExpressionList.Sort((FacialExpressionModel m1, FacialExpressionModel m2) => m1.facialExpressionCatalogName.CompareTo(m2.facialExpressionCatalogName));
		this._femaleExpressionList.Sort((FacialExpressionModel m1, FacialExpressionModel m2) => m1.facialExpressionCatalogName.CompareTo(m2.facialExpressionCatalogName));
		this._isFirstTimeEnabled = true;
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
	}

	// Token: 0x06003242 RID: 12866 RVA: 0x0011DB1C File Offset: 0x0011BD1C
	protected override void OnDestroy()
	{
		base.OnDestroy();
		this.DestroyModels();
		QualitySettings.blendWeights = BlendWeights.TwoBones;
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
	}

	// Token: 0x06003243 RID: 12867 RVA: 0x0011DB54 File Offset: 0x0011BD54
	private void Start()
	{
		if (!this.Init())
		{
			return;
		}
		this._isFirstTimeEnabled = false;
		FusionAudio.StopAmbience();
		UIUtils.HideLoadingScreen(null);
		LightingUtils.RevertLighting(true);
	}

	// Token: 0x06003244 RID: 12868 RVA: 0x0011DB88 File Offset: 0x0011BD88
	public override IEnumerator OnClosed()
	{
		yield break;
	}

	// Token: 0x06003245 RID: 12869 RVA: 0x0011DB9C File Offset: 0x0011BD9C
	public void EnableCustomization(CharacterRecord cRecord)
	{
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
		this._characterRecord = cRecord;
		Camera.main.transform.rotation = Quaternion.identity;
		Camera.main.transform.Rotate(this._cameraRotation[0], this._cameraRotation[1], this._cameraRotation[2]);
		Camera.main.transform.position = this._cameraPosition;
		if (this.fader != null)
		{
			this.fader.GetComponent<SceneFader>().FadeIn(null);
		}
		base.gameObject.SetActive(true);
		if (this._isFirstTimeEnabled)
		{
			this.Window.Close();
			return;
		}
		this.Init();
	}

	// Token: 0x06003246 RID: 12870 RVA: 0x0011DC64 File Offset: 0x0011BE64
	public void DisableCustomization()
	{
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		this._isCreated = false;
		this._isRequestPending = false;
		this.ClearOutwardOptionsLists();
		this.backBtn.GetComponent<UIButton>().isEnabled = true;
		if (this.fader != null)
		{
			this.fader.GetComponent<SceneFader>().FadeOut(new EB.Action(this.TransitScene));
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x06003247 RID: 12871 RVA: 0x0011DCE8 File Offset: 0x0011BEE8
	public void TransitScene()
	{
		if (this._models != null)
		{
			this.DestroyModels();
		}
		GameObject gameObject = base.gameObject.transform.parent.Find("UI_CharacterCreate_Container").gameObject;
		gameObject.GetComponent<NewCharacter>().EnableNewCharacter();
	}

	// Token: 0x06003248 RID: 12872 RVA: 0x0011DD34 File Offset: 0x0011BF34
	private bool Init()
	{
		if (!this.RetriveCharacterRecord())
		{
			Assets.LoadLevel("CharacterSelector", null);
			return false;
		}
		this.LoadOutwardOptionsLists();
		this.InitModels();
		this._isCreated = false;
		this._currentGenderSelection = string.Empty;
		if (this._characterRecord.ProgressFlagsRecord.IsFirstCreated)
		{
			this._currentType = eCustomizeType.Face;
			this._isNewCharacter = true;
		}
		else
		{
			this.ToggleSaveButn(!this._characterRecord.ProgressFlagsRecord.IsFirstCreated && !this._isCreated);
			this._currentType = ((!this._characterRace.IsTwilek) ? eCustomizeType.HairColor : eCustomizeType.Hair);
		}
		this.UpdateCustomizeLabel();
		this.SetAvailableUI(this._characterRecord.ProgressFlagsRecord.IsFirstCreated);
		this.ToggleOptions(this._currentType);
		bool active = false;
		for (int i = 0; i < this.typeBtns.Length; i++)
		{
			if (this.typeBtns[i] != null && this.typeBtns[i].activeSelf)
			{
				active = true;
			}
		}
		this.highlight.SetActive(active);
		if (this._isNewCharacter)
		{
			base.StartCoroutine(this.BIHeartbeat());
		}
		return true;
	}

	// Token: 0x06003249 RID: 12873 RVA: 0x0011DE74 File Offset: 0x0011C074
	private bool RetriveCharacterRecord()
	{
		if (this._characterRecord == null)
		{
			this._characterRecord = CharacterManager.Instance.GetCharacterRecordPreview(CharacterManager.Instance.LatestCharacterId);
			if (this._characterRecord == null)
			{
				return false;
			}
			this._wasHelmHidden = this._characterRecord.CustomizationRecord.GetHelmHidden();
			this._characterRecord.CustomizationRecord.SetHideHelm(true);
		}
		this._characterGender = this._characterRecord.GeneralRecord.gender;
		this._characterRace = this._characterRecord.GeneralRecord.race;
		this.classTypeLabel.text = this._characterRace.displayName;
		this.classDescription.text = this._characterRace.displayName + "_Desc";
		this.classHomeLabel.text = this._characterRace.displayName + "_Homeland";
		this.classClassification.text = ((!(this._characterRace.GetName() == eCharacterRace.Human.ToString())) ? "ID_Near-Human" : "ID_Human");
		return true;
	}

	// Token: 0x0600324A RID: 12874 RVA: 0x0011DF98 File Offset: 0x0011C198
	private void InitModels()
	{
		if (!this._characterRecord.ProgressFlagsRecord.IsFirstCreated)
		{
			this._character = this.CreateModel(this._characterRace, this._characterGender, false);
			this._character.SetActive(true);
			this._playerInventory = this._character.GetComponent<UIEquipmentComponent>();
			this._playerInventory.Initialize(null, eClass.Player, this._characterGender, this._characterRecord, false);
		}
		else if (this._models == null)
		{
			this._models = new GameObject[2];
			this._models[0] = this.CreateModel(this._characterRace, eGender.Male, true);
			this._models[1] = this.CreateModel(this._characterRace, eGender.Female, true);
			this.SwitchModelGender();
		}
	}

	// Token: 0x0600324B RID: 12875 RVA: 0x0011E058 File Offset: 0x0011C258
	private void DestroyModels()
	{
		if (this._models != null)
		{
			for (int i = 0; i < 2; i++)
			{
				UnityEngine.Object.Destroy(this._models[i]);
			}
			Assets.Unload("InventoryPlayerUI");
			this._models = null;
			this._character = null;
			this._playerInventory = null;
		}
	}

	// Token: 0x0600324C RID: 12876 RVA: 0x0011E0B0 File Offset: 0x0011C2B0
	private GameObject CreateModel(RaceModel raceModel, eGender gender, bool isDefault = true)
	{
		GameObject gameObject = NGUITools.AddChild(this.modelHolder, Assets.Load<GameObject>("InventoryPlayerUI"));
		InventoryPlayerUIController component = gameObject.GetComponent<InventoryPlayerUIController>();
		component.SetPlayerUI(this._characterRecord, false, new eClass?(eClass.Player), new eGender?(gender), raceModel, InventoryPlayerUIController.eAnimatorControllerType.Selection);
		if (!isDefault)
		{
			return gameObject;
		}
		UIEquipmentComponent component2 = gameObject.GetComponent<UIEquipmentComponent>();
		if (component2)
		{
			component2.SetEquipment(raceModel.defaultHead.id, Equipment.eSlot.Head, false);
			component2.SetHair(raceModel.defaultHair.id, false);
			component2.SetHairDye(raceModel.defaultHairDye, false);
			component2.SetSkin(raceModel.defaultSkinDye, false);
			component2.SetTattooDye(raceModel.defaultTattooColor, false);
			if (gender == eGender.Male)
			{
				component2.SetTattoo(raceModel.defaultMaleTattoo.id, false);
			}
			else
			{
				component2.SetTattoo(raceModel.defaultFemaleTattoo.id, false);
			}
			for (int i = 0; i < raceModel.defaultEquipment.Count; i++)
			{
				component2.SetEquipment(raceModel.defaultEquipment[i].GetId(), raceModel.defaultEquipment[i].slot, false);
			}
		}
		gameObject.SetActive(false);
		return gameObject;
	}

	// Token: 0x0600324D RID: 12877 RVA: 0x0011E1DC File Offset: 0x0011C3DC
	private void LoadOutwardOptionsLists()
	{
		if (this._characterRace == null)
		{
			UnityEngine.Debug.LogError("[ERROR] Customization.LoadOutwardOptionsLists(): No RaceModel for race " + this._characterRace.GetName());
			return;
		}
		for (int i = 0; i < this.typeBtns.Length; i++)
		{
			if (this.typeBtns[i] != null)
			{
				if (i < this._characterRace.customizationOptionStrings.Length && !string.IsNullOrEmpty(this._characterRace.customizationOptionStrings[i]))
				{
					this.typeBtns[i].GetComponentsInChildren<UILabel>(true)[0].text = this._characterRace.customizationOptionStrings[i];
					NGUITools.SetActive(this.typeBtns[i], true);
				}
				else
				{
					NGUITools.SetActive(this.typeBtns[i], false);
				}
			}
		}
		foreach (EquipmentModel item in this._characterRace.hairParts)
		{
			this._hairList.Add(item);
		}
		foreach (EquipmentModel item2 in this._characterRace.headParts)
		{
			this._headList.Add(item2);
		}
		foreach (DyeModel item3 in this._characterRace.hairDyes)
		{
			this._hairColorList.Add(item3);
		}
		foreach (DyeModel item4 in this._characterRace.skinDyes)
		{
			this._skinColorList.Add(item4);
		}
		this._tattooList = this._characterRace.GetTattoos(this._characterGender);
		this.SortDyeColor();
		this._faceIndex = this.GetCurrentExpressionList().FindIndex((FacialExpressionModel x) => x.id == this._characterRecord.CustomizationRecord.faceID);
		if (this._faceIndex < 0)
		{
			this._faceIndex = 0;
		}
		this._headIndex = Mathf.Max(this._headList.FindIndex((EquipmentModel x) => x.id == this._characterRecord.CustomizationRecord.headID), 0);
		this._skinIndex = Mathf.Max(this._skinColorList.FindIndex((DyeModel x) => x.id == this._characterRecord.CustomizationRecord.skinDyeID), 0);
		this._hairIndex = Mathf.Max(this._hairList.FindIndex((EquipmentModel x) => x.id == this._characterRecord.CustomizationRecord.hairID), 0);
		this._hairColorIndex = Mathf.Max(this._hairColorList.FindIndex((DyeModel x) => x.id == this._characterRecord.CustomizationRecord.hairDyeID), 0);
		this._tattooIndex = Mathf.Max(this._tattooList.FindIndex((TattooModel x) => x.id == this._characterRecord.CustomizationRecord.tattooID), 0);
		this._tattooColorIndex = 0;
	}

	// Token: 0x0600324E RID: 12878 RVA: 0x0011E53C File Offset: 0x0011C73C
	private void ClearOutwardOptionsLists()
	{
		this._hairColorList.Clear();
		this._skinColorList.Clear();
		this.tattooColorList.Clear();
		this._tattooColorList = null;
		this._headList.Clear();
		this._hairList.Clear();
		this._tattooList.Clear();
	}

	// Token: 0x0600324F RID: 12879 RVA: 0x0011E594 File Offset: 0x0011C794
	private void SetAvailableUI(bool isFirstTimeCustomized)
	{
		if (!isFirstTimeCustomized)
		{
			this.femaleBtn.gameObject.SetActive(false);
			this.maleBtn.gameObject.SetActive(false);
			foreach (GameObject gameObject in this._disableOptionsForCustomization)
			{
				if (!this._characterRace.IsTwilek || !(gameObject == this.typeBtns[1]))
				{
					gameObject.gameObject.SetActive(false);
				}
			}
			this.firstNameInput.value = this._characterRecord.GeneralRecord.firstname;
			this.firstNameInput.enabled = false;
			this.firstNameInput.GetComponent<BoxCollider>().enabled = false;
			this.firstnameLabel.GetComponent<TweenColor>().enabled = false;
			this.lastNameInput.value = this._characterRecord.GeneralRecord.lastname;
			this.lastNameInput.enabled = false;
			this.lastNameInput.GetComponent<BoxCollider>().enabled = false;
			this.lastnameLabel.GetComponent<TweenColor>().enabled = false;
			this.firstNameRandomizationButton.SetActive(false);
			this.lastNameRandomizationButton.SetActive(false);
		}
		else
		{
			this.SetRandomFirstName();
			this.SetRandomLastName();
			this.UpdateGenderButtons();
			EventDelegate.Add(this.firstNameInput.onChange, new EventDelegate.Callback(this.UpdateWarningLabel));
			EventDelegate.Add(this.lastNameInput.onChange, new EventDelegate.Callback(this.UpdateWarningLabel));
			this.firstNameRandomizationButton.SetActive(true);
			this.lastNameRandomizationButton.SetActive(true);
		}
		this.UpdateWarningLabel();
		this._isFromGame = GameStateCharacterSelector.isFromGameToCustomization;
		this.saveBtnLabel.text = ((!isFirstTimeCustomized) ? ((!this._isFromGame) ? "ID_UI_START" : "ID_UI_SAVE_AND_CLOSE") : "ID_UI_CREATE");
		GameStateCharacterSelector.isFromGameToCustomization = false;
	}

	// Token: 0x06003250 RID: 12880 RVA: 0x0011E7B0 File Offset: 0x0011C9B0
	private void ToggleOptions(eCustomizeType currentType)
	{
		GameObject defaultTypeBtn = this.typeBtns[(int)currentType];
		this.UpdateCustomizeBtn(defaultTypeBtn);
		UIGrid uigrid = this.buttonGrid;
		uigrid.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid.onReposition, new UIGrid.OnReposition(delegate()
		{
			this.UpdateCustomizeBtn(defaultTypeBtn);
		}));
		this.buttonGrid.Reposition();
	}

	// Token: 0x06003251 RID: 12881 RVA: 0x0011E818 File Offset: 0x0011CA18
	private void ToggleSaveButn(bool flag)
	{
		this.saveBtn.GetComponent<UIButton>().isEnabled = flag;
	}

	// Token: 0x06003252 RID: 12882 RVA: 0x0011E82C File Offset: 0x0011CA2C
	private void UpdateWarningLabel()
	{
		bool flag = this.firstNameInput.value.Length < 3 || this.lastNameInput.value.Length < 3 || this.firstNameInput.value.Length > 10 || this.lastNameInput.value.Length > 10;
		bool flag2 = StringUtils.HasEmoji(this.firstNameInput.value) || StringUtils.HasEmoji(this.lastNameInput.value);
		if (flag)
		{
			this.labelWarning.gameObject.SetActive(true);
			this.labelWarning.SetFormattedText("ID_SPARX_ERROR_NAME_SHORT", new object[]
			{
				3,
				10
			});
		}
		else if (flag2)
		{
			this.labelWarning.gameObject.SetActive(true);
			this.labelWarning.text = "ID_SPARX_ERROR_NAME_INVALID";
		}
		bool flag3 = !flag && !flag2;
		this.ToggleSaveButn(flag3 && !this._isCreated);
	}

	// Token: 0x06003253 RID: 12883 RVA: 0x0011E950 File Offset: 0x0011CB50
	private void SortDyeColor()
	{
		DyeColorVComparer comparer = new DyeColorVComparer();
		this._hairColorList.Sort(comparer);
		DyeColorVComparer comparer2 = new DyeColorVComparer();
		this._skinColorList.Sort(comparer2);
	}

	// Token: 0x06003254 RID: 12884 RVA: 0x0011E984 File Offset: 0x0011CB84
	private void OnSaveClick()
	{
		if (this._isRequestPending)
		{
			return;
		}
		this._isRequestPending = true;
		this._characterRecord.GeneralRecord.firstname = this.firstNameInput.value;
		this._characterRecord.GeneralRecord.lastname = this.lastNameInput.value;
		if (this._characterRecord.ProgressFlagsRecord.IsFirstCreated)
		{
			Hashtable properties = new Hashtable();
			this._characterRecord.Dump(properties);
			CharacterManager.Instance.CreateCharacter(properties, CharacterRecord.GetRecordHashtable(this._characterRecord.GeneralRecord), new EB.Action<eResponseCode, CharacterRecord, Hashtable>(this.FinializeCharacterCallback));
		}
		else
		{
			this._characterRecord.CustomizationRecord.hideHelm = ((!this._wasHelmHidden) ? 0 : 1);
			this.portraitUpdater.CreateNewPortrait();
			CharacterManager.Instance.UpdateCharacter(this._characterRecord, true, delegate(eResponseCode response)
			{
				this.FinializeCharacterCallback(response, null, null);
			}, false, false);
		}
		this._isCreated = true;
	}

	// Token: 0x06003255 RID: 12885 RVA: 0x0011EA80 File Offset: 0x0011CC80
	private void PrepRecordForFteSkip(CharacterRecord record)
	{
		record.ProgressFlagsRecord.adminFlags[global::QuestManager.ForceCompleteFTE] = true;
	}

	// Token: 0x06003256 RID: 12886 RVA: 0x0011EAA0 File Offset: 0x0011CCA0
	private void FinializeCharacterCallback(eResponseCode response, CharacterRecord characterRecord = null, Hashtable result = null)
	{
		if (this == null)
		{
			return;
		}
		if (response == eResponseCode.Success)
		{
			if (this.labelWarning != null)
			{
				this.labelWarning.gameObject.SetActive(false);
			}
			if (this.audioEvent != FusionAudio.eEvent.None)
			{
				FusionAudio.PostEvent(this.audioEvent, false);
			}
			if (this._isNewCharacter && characterRecord != null)
			{
				FusionTelemetry.PostPrologueEvent(FusionTelemetry.eTutorialEvent.CreateCharacter);
				this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.FinishCharacterOptions, eResponseCode.Success);
				this._characterRecord = characterRecord;
				this._characterRecord.ProgressFlagsRecord.IsFirstCreated = false;
				CharacterManager.Instance.LatestCharacterId = this._characterRecord.Id;
				this._isNewCharacter = false;
			}
			EventManager.instance.Raise(new CharacterSelectionCompleteEvent(this._characterRecord.Id));
			return;
		}
		if (response != eResponseCode.Profanity && response != eResponseCode.CharacterNameBlackList && response != eResponseCode.InvalidCharacterName && response != eResponseCode.CharacterNameAlreadyTaken)
		{
			this._isCreated = false;
			if (this.labelWarning != null)
			{
				this.labelWarning.gameObject.SetActive(false);
			}
			UIModalModel uimodalModel = new UIModalModel();
			uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
			uimodalModel.ShowOverLoadingScreen();
			uimodalModel.textBody = "ID_UI_COULD_NOT_CREATE_CHARACTERS";
			uimodalModel.CreateAndShow();
		}
		else
		{
			this._isCreated = false;
			if (this.labelWarning != null)
			{
				this.labelWarning.text = response.TranslateToUIText();
				this.labelWarning.gameObject.SetActive(true);
			}
			this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.NameRejected, response);
			if (result != null && result.ContainsKey("characterNameSuggestion"))
			{
				string text = result["characterNameSuggestion"] as string;
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split(new char[0]);
					if (array.Length >= 2)
					{
						this.firstNameInput.value = array[0];
						this.lastNameInput.value = array[1];
					}
				}
			}
		}
		this._isRequestPending = false;
	}

	// Token: 0x06003257 RID: 12887 RVA: 0x0011ECA4 File Offset: 0x0011CEA4
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		this.OnBackClick();
	}

	// Token: 0x06003258 RID: 12888 RVA: 0x0011ECB4 File Offset: 0x0011CEB4
	public void OnBackClick()
	{
		if (this._isRequestPending)
		{
			return;
		}
		this._isRequestPending = true;
		if (this.backBtn != null && this.backBtn.activeInHierarchy)
		{
			this.backBtn.GetComponent<UIButton>().isEnabled = false;
		}
		if (this._characterRecord == null)
		{
			Assets.LoadLevel("CharacterSelector", null);
		}
		else if (this._characterRecord.ProgressFlagsRecord.IsFirstCreated)
		{
			this.DisableCustomization();
		}
		else if (CharacterManager.Instance != null)
		{
			if (this._isFromGame)
			{
				EventManager.instance.Raise(new CharacterSelectionCompleteEvent(this._characterRecord.Id));
			}
			else
			{
				Assets.LoadLevel("CharacterSelector", null);
			}
		}
	}

	// Token: 0x06003259 RID: 12889 RVA: 0x0011ED84 File Offset: 0x0011CF84
	private void OnCharacterDeleted(eResponseCode response)
	{
		if (response == eResponseCode.Success)
		{
			this.DisableCustomization();
		}
	}

	// Token: 0x0600325A RID: 12890 RVA: 0x0011ED94 File Offset: 0x0011CF94
	public void SetRandomCustomization()
	{
		if (this._characterRecord.ProgressFlagsRecord.IsFirstCreated)
		{
			this._faceIndex = UnityEngine.Random.Range(0, this.GetCurrentExpressionList().Count);
			this._hairIndex = UnityEngine.Random.Range(0, this._hairList.Count);
			this._hairColorIndex = UnityEngine.Random.Range(0, this._hairColorList.Count);
			this._headIndex = UnityEngine.Random.Range(0, this._headList.Count);
			this._skinIndex = UnityEngine.Random.Range(0, this._skinColorList.Count);
			this._tattooColorIndex = UnityEngine.Random.Range(0, this.tattooColorList.Count);
			this._tattooIndex = UnityEngine.Random.Range(0, this._tattooList.Count);
		}
		else
		{
			if (this._characterRace.IsTwilek)
			{
				this._hairIndex = UnityEngine.Random.Range(0, this._hairList.Count);
			}
			else
			{
				this._hairColorIndex = UnityEngine.Random.Range(0, this._hairColorList.Count);
			}
			this._tattooColorIndex = UnityEngine.Random.Range(0, this.tattooColorList.Count);
			this._tattooIndex = UnityEngine.Random.Range(0, this._tattooList.Count);
			this._faceIndex = UnityEngine.Random.Range(0, this.GetCurrentExpressionList().Count);
		}
		if (this.GetCurrentExpressionList().Count > 0)
		{
			this.SetFace(this.GetCurrentExpressionList()[this._faceIndex]);
		}
		if (this._hairList.Count > 0)
		{
			this._playerInventory.SetHair(this._hairList[this._hairIndex].id, true);
		}
		if (this._hairColorList.Count > 0)
		{
			this._playerInventory.SetHairDye(this._hairColorList[this._hairColorIndex], true);
		}
		if (this._headList.Count > 0)
		{
			this._playerInventory.SetEquipment(this._headList[this._headIndex].id, Equipment.eSlot.Head, true);
		}
		if (this._skinColorList.Count > 0)
		{
			this.SetSkinColor(this._skinIndex, true);
		}
		if (this._tattooList.Count > 0)
		{
			this._playerInventory.SetTattoo(this._tattooList[this._tattooIndex].id, true);
		}
		if (this.tattooColorList.Count > 0)
		{
			this.SetTattooColor(this._tattooColorIndex);
		}
		this.UpdateCustomizeLabel();
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.SelectRandomizedCustomizations, eResponseCode.Success);
	}

	// Token: 0x0600325B RID: 12891 RVA: 0x0011F020 File Offset: 0x0011D220
	public void SetRandomFirstName()
	{
		this.firstNameInput.value = NameGenerator.GenerateCharacterFirstName(this._characterGender == eGender.Male);
		if ((NameGenerator.IsBlacklisted(this.firstNameInput.value.Trim()) || NameGenerator.IsBlacklisted(this.firstNameInput.value.Trim() + " " + this.lastNameInput.value.Trim())) && !NameGenerator.IsBlacklisted(this.lastNameInput.value.Trim()))
		{
			DebugSystem.LogWarning("Random first name matched blacklist: " + this.firstNameInput.value + " " + this.lastNameInput.value);
			this.SetRandomFirstName();
		}
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.SelectRandomOnFirstName, eResponseCode.Success);
	}

	// Token: 0x0600325C RID: 12892 RVA: 0x0011F0E8 File Offset: 0x0011D2E8
	public void SetRandomLastName()
	{
		this.lastNameInput.value = NameGenerator.GenerateCharacterLastName();
		if ((NameGenerator.IsBlacklisted(this.lastNameInput.value.Trim()) || NameGenerator.IsBlacklisted(this.firstNameInput.value.Trim() + " " + this.lastNameInput.value.Trim())) && !NameGenerator.IsBlacklisted(this.firstNameInput.value.Trim()))
		{
			DebugSystem.LogWarning("Random last name matched blacklist: " + this.firstNameInput.value + " " + this.lastNameInput.value);
			this.SetRandomLastName();
		}
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.SelectRandomOnLastName, eResponseCode.Success);
	}

	// Token: 0x0600325D RID: 12893 RVA: 0x0011F1A8 File Offset: 0x0011D3A8
	public void OnGenderSelect(GameObject genderSelction)
	{
		if (this._currentGenderSelection != genderSelction.name)
		{
			this._currentGenderSelection = genderSelction.name;
			string name = genderSelction.name;
			if (name != null)
			{
				if (Customization.<>f__switch$map14 == null)
				{
					Customization.<>f__switch$map14 = new Dictionary<string, int>(2)
					{
						{
							"UI_Button_Male",
							0
						},
						{
							"UI_Button_Female",
							1
						}
					};
				}
				int num;
				if (Customization.<>f__switch$map14.TryGetValue(name, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							this._characterGender = eGender.Female;
							this._characterRecord.CustomizationRecord.tattooID = this._characterRace.defaultFemaleTattoo.id;
						}
					}
					else
					{
						this._characterGender = eGender.Male;
						this._characterRecord.CustomizationRecord.tattooID = this._characterRace.defaultMaleTattoo.id;
					}
				}
			}
			this._characterRecord.GeneralRecord.gender = this._characterGender;
			this._tattooList = this._characterRace.GetTattoos(this._characterGender);
			this.SwitchModelGender();
			this.UpdateGenderButtons();
			this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.SwitchGenderOnCustomizationScreen, eResponseCode.Success);
		}
	}

	// Token: 0x0600325E RID: 12894 RVA: 0x0011F2D4 File Offset: 0x0011D4D4
	private void SwitchModelGender()
	{
		if (this._character != null)
		{
			this._character.SetActive(false);
		}
		this._character = this._models[(int)this._characterGender];
		this._character.SetActive(true);
		this._playerInventory = this._character.GetComponent<UIEquipmentComponent>();
		this._playerInventory.Initialize(null, eClass.Player, this._characterGender, this._characterRecord, false);
		this.SetFace(this.GetCurrentExpressionList()[this._faceIndex]);
		this._tattooIndex %= this._tattooList.Count;
		this._playerInventory.SetTattoo(this._tattooList[this._tattooIndex].id, true);
		this.UpdateCustomizeLabel();
	}

	// Token: 0x0600325F RID: 12895 RVA: 0x0011F3A0 File Offset: 0x0011D5A0
	private void UpdateGenderButtons()
	{
		this.UpdateGenderButtonImage(this.maleBtn, "Male", this._characterGender == eGender.Male);
		this.UpdateGenderButtonImage(this.femaleBtn, "Female", this._characterGender == eGender.Female);
	}

	// Token: 0x06003260 RID: 12896 RVA: 0x0011F3E4 File Offset: 0x0011D5E4
	private void UpdateGenderButtonImage(GameObject target, string gender, bool isSelected)
	{
		GameObject gameObject = target.transform.Find("Highlight").gameObject;
		if (gameObject)
		{
			gameObject.SetActive(isSelected);
		}
	}

	// Token: 0x06003261 RID: 12897 RVA: 0x0011F41C File Offset: 0x0011D61C
	private void OnSwitchClick(GameObject go)
	{
		switch (this._currentType)
		{
		case eCustomizeType.Face:
			this.SetFace(go.name.Contains("Left"));
			break;
		case eCustomizeType.Hair:
			this.SetHair(go);
			break;
		case eCustomizeType.HairColor:
			this.SetHairColor(go);
			break;
		case eCustomizeType.SkinColor:
			this.SetSkinColor(go);
			break;
		case eCustomizeType.Tattoo:
			this.SetTattoo(go);
			break;
		case eCustomizeType.TattooColor:
			this.SetTattooColor(go);
			break;
		case eCustomizeType.Head:
			this.SetHead(go);
			break;
		}
		this.UpdateCustomizeLabel();
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.ChangeCustomizationOption, eResponseCode.Success);
	}

	// Token: 0x06003262 RID: 12898 RVA: 0x0011F4C8 File Offset: 0x0011D6C8
	public void OnFaceClick(GameObject go)
	{
		this._currentType = eCustomizeType.Face;
		this.UpdateCustomizeLabel();
		this.UpdateCustomizeBtn(go);
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.ChangeCustomizationType, eResponseCode.Success);
	}

	// Token: 0x06003263 RID: 12899 RVA: 0x0011F4E8 File Offset: 0x0011D6E8
	public void OnHairClick(GameObject go)
	{
		this._currentType = eCustomizeType.Hair;
		this.UpdateCustomizeLabel();
		this.UpdateCustomizeBtn(go);
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.ChangeCustomizationType, eResponseCode.Success);
	}

	// Token: 0x06003264 RID: 12900 RVA: 0x0011F508 File Offset: 0x0011D708
	public void OnHairColorClick(GameObject go)
	{
		this._currentType = eCustomizeType.HairColor;
		this.UpdateCustomizeLabel();
		this.UpdateCustomizeBtn(go);
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.ChangeCustomizationType, eResponseCode.Success);
	}

	// Token: 0x06003265 RID: 12901 RVA: 0x0011F528 File Offset: 0x0011D728
	public void OnHeadClick(GameObject go)
	{
		this._currentType = eCustomizeType.Head;
		this.UpdateCustomizeLabel();
		this.UpdateCustomizeBtn(go);
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.ChangeCustomizationType, eResponseCode.Success);
	}

	// Token: 0x06003266 RID: 12902 RVA: 0x0011F548 File Offset: 0x0011D748
	public void OnSkinColorClick(GameObject go)
	{
		this._currentType = eCustomizeType.SkinColor;
		this.UpdateCustomizeLabel();
		this.UpdateCustomizeBtn(go);
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.ChangeCustomizationType, eResponseCode.Success);
	}

	// Token: 0x06003267 RID: 12903 RVA: 0x0011F568 File Offset: 0x0011D768
	private void OnArmorColorClick(GameObject go)
	{
		this._currentType = eCustomizeType.ArmorColor;
		this.UpdateCustomizeLabel();
		this.UpdateCustomizeBtn(go);
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.ChangeCustomizationType, eResponseCode.Success);
	}

	// Token: 0x06003268 RID: 12904 RVA: 0x0011F588 File Offset: 0x0011D788
	public void OnTattooColorClick(GameObject go)
	{
		this._currentType = eCustomizeType.TattooColor;
		this.UpdateCustomizeLabel();
		this.UpdateCustomizeBtn(go);
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.ChangeCustomizationType, eResponseCode.Success);
	}

	// Token: 0x06003269 RID: 12905 RVA: 0x0011F5A8 File Offset: 0x0011D7A8
	public void OnTattooClick(GameObject go)
	{
		this._currentType = eCustomizeType.Tattoo;
		this.UpdateCustomizeLabel();
		this.UpdateCustomizeBtn(go);
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.ChangeCustomizationType, eResponseCode.Success);
	}

	// Token: 0x0600326A RID: 12906 RVA: 0x0011F5C8 File Offset: 0x0011D7C8
	private void UpdateCustomizeLabel()
	{
		this.typeLabel.text = this._characterRace.customizationOptionStrings[(int)this._currentType];
		int num = 1;
		IList list = null;
		switch (this._currentType)
		{
		case eCustomizeType.Face:
			num = this._faceIndex;
			list = this.GetCurrentExpressionList();
			break;
		case eCustomizeType.Hair:
			num = this._hairIndex;
			list = this._hairList;
			break;
		case eCustomizeType.HairColor:
			num = this._hairColorIndex;
			list = this._hairColorList;
			break;
		case eCustomizeType.SkinColor:
			num = this._skinIndex;
			list = this._skinColorList;
			break;
		case eCustomizeType.Tattoo:
			num = this._tattooIndex;
			list = this._tattooList;
			break;
		case eCustomizeType.TattooColor:
			num = this._tattooColorIndex;
			list = this.tattooColorList;
			break;
		case eCustomizeType.Head:
			num = this._headIndex;
			list = this._headList;
			break;
		}
		if (list != null)
		{
			this.numLabel.SetFormattedText("ID_UI_LIST_INDEX", new object[]
			{
				num + 1,
				list.Count
			});
		}
	}

	// Token: 0x0600326B RID: 12907 RVA: 0x0011F6E0 File Offset: 0x0011D8E0
	private void UpdateCustomizeBtn(GameObject go)
	{
		this.highlight.transform.position = go.transform.position;
		UILabel component;
		foreach (GameObject gameObject in this.typeBtns)
		{
			if (gameObject != null)
			{
				component = gameObject.transform.Find("Label").gameObject.GetComponent<UILabel>();
				component.color = this.BLUE_COLOR;
			}
		}
		component = go.transform.Find("Label").gameObject.GetComponent<UILabel>();
		component.color = Color.white;
	}

	// Token: 0x0600326C RID: 12908 RVA: 0x0011F788 File Offset: 0x0011D988
	private void SetFace(bool previous = false)
	{
		int num = (!previous) ? 1 : -1;
		int count = this.GetCurrentExpressionList().Count;
		this._faceIndex = ((this._faceIndex + num) % count + count) % count;
		this.SetFace(this.GetCurrentExpressionList()[this._faceIndex]);
	}

	// Token: 0x0600326D RID: 12909 RVA: 0x0011F7DC File Offset: 0x0011D9DC
	private void SetFace(FacialExpressionModel faceModel)
	{
		this._characterRecord.CustomizationRecord.faceID = faceModel.id;
		this._playerInventory.SetFace(this.GetCurrentExpressionList()[this._faceIndex].id, true);
	}

	// Token: 0x0600326E RID: 12910 RVA: 0x0011F824 File Offset: 0x0011DA24
	private List<FacialExpressionModel> GetCurrentExpressionList()
	{
		return (this._characterGender != eGender.Female) ? this._maleExpressionList : this._femaleExpressionList;
	}

	// Token: 0x0600326F RID: 12911 RVA: 0x0011F844 File Offset: 0x0011DA44
	private void SetHair(GameObject go)
	{
		if (this._hairList.Count <= 1)
		{
			return;
		}
		do
		{
			if (go.name.Contains("Left"))
			{
				if (this._hairIndex < 0)
				{
					this._hairIndex = 0;
				}
				else if (this._hairIndex > 0)
				{
					this._hairIndex--;
				}
				else
				{
					this._hairIndex = this._hairList.Count - 1;
				}
			}
			else if (go.name.Contains("Right"))
			{
				if (this._hairIndex + 1 < this._hairList.Count)
				{
					this._hairIndex++;
				}
				else
				{
					this._hairIndex = 0;
				}
			}
		}
		while (!this._playerInventory.SetHair(this._hairList[this._hairIndex].id, true));
	}

	// Token: 0x06003270 RID: 12912 RVA: 0x0011F93C File Offset: 0x0011DB3C
	private void SetHairColor(GameObject go)
	{
		if (this._hairColorList.Count <= 1)
		{
			return;
		}
		if (go.name.Contains("Left"))
		{
			if (this._hairColorIndex > 0)
			{
				this._hairColorIndex--;
			}
			else
			{
				this._hairColorIndex = this._hairColorList.Count - 1;
			}
		}
		else if (go.name.Contains("Right"))
		{
			if (this._hairColorIndex + 1 < this._hairColorList.Count)
			{
				this._hairColorIndex++;
			}
			else
			{
				this._hairColorIndex = 0;
			}
		}
		this._playerInventory.SetHairDye(this._hairColorList[this._hairColorIndex], true);
	}

	// Token: 0x06003271 RID: 12913 RVA: 0x0011FA0C File Offset: 0x0011DC0C
	private void SetHead(GameObject go)
	{
		if (this._headList.Count <= 1)
		{
			return;
		}
		do
		{
			if (go.name.Contains("Left"))
			{
				if (this._headIndex < 0)
				{
					this._headIndex = 0;
				}
				else if (this._headIndex > 0)
				{
					this._headIndex--;
				}
				else
				{
					this._headIndex = this._headList.Count - 1;
				}
			}
			else if (go.name.Contains("Right"))
			{
				if (this._headIndex + 1 < this._headList.Count)
				{
					this._headIndex++;
				}
				else
				{
					this._headIndex = 0;
				}
			}
		}
		while (!this._playerInventory.SetEquipment(this._headList[this._headIndex].id, Equipment.eSlot.Head, true));
	}

	// Token: 0x06003272 RID: 12914 RVA: 0x0011FB04 File Offset: 0x0011DD04
	private void SetSkinColor(GameObject go)
	{
		if (this._skinColorList.Count <= 1)
		{
			return;
		}
		if (go.name.Contains("Left"))
		{
			if (this._skinIndex > 0)
			{
				this._skinIndex--;
			}
			else
			{
				this._skinIndex = this._skinColorList.Count - 1;
			}
		}
		else if (go.name.Contains("Right"))
		{
			if (this._skinIndex + 1 < this._skinColorList.Count)
			{
				this._skinIndex++;
			}
			else
			{
				this._skinIndex = 0;
			}
		}
		this.SetSkinColor(this._skinIndex, true);
	}

	// Token: 0x06003273 RID: 12915 RVA: 0x0011FBC4 File Offset: 0x0011DDC4
	private void SetSkinColor(int skinIndex, bool ifSaved)
	{
		this._skinIndex = skinIndex;
		this._playerInventory.SetSkin(this._skinColorList[this._skinIndex], ifSaved);
		if (this._characterRace.IsTwilek)
		{
			this._playerInventory.SetHairDye(this._hairColorList[this._skinIndex], ifSaved);
		}
	}

	// Token: 0x06003274 RID: 12916 RVA: 0x0011FC24 File Offset: 0x0011DE24
	private void SetTattoo(GameObject go)
	{
		if (this._tattooList.Count <= 1)
		{
			return;
		}
		if (go.name.Contains("Left"))
		{
			if (this._tattooIndex < 0)
			{
				this._tattooIndex = 0;
			}
			else if (this._tattooIndex > 0)
			{
				this._tattooIndex--;
			}
			else
			{
				this._tattooIndex = this._tattooList.Count - 1;
			}
		}
		else if (go.name.Contains("Right"))
		{
			if (this._tattooIndex + 1 < this._tattooList.Count)
			{
				this._tattooIndex++;
			}
			else
			{
				this._tattooIndex = 0;
			}
		}
		this._playerInventory.SetTattoo(this._tattooList[this._tattooIndex].id, true);
	}

	// Token: 0x06003275 RID: 12917 RVA: 0x0011FD10 File Offset: 0x0011DF10
	private void SetTattooColor(GameObject go)
	{
		if (this.tattooColorList.Count <= 1)
		{
			return;
		}
		if (go.name.Contains("Left"))
		{
			if (this._tattooColorIndex > 0)
			{
				this._tattooColorIndex--;
			}
			else
			{
				this._tattooColorIndex = this.tattooColorList.Count - 1;
			}
		}
		else if (go.name.Contains("Right"))
		{
			if (this._tattooColorIndex + 1 < this.tattooColorList.Count)
			{
				this._tattooColorIndex++;
			}
			else
			{
				this._tattooColorIndex = 0;
			}
		}
		this.SetTattooColor(this._tattooColorIndex);
	}

	// Token: 0x06003276 RID: 12918 RVA: 0x0011FDD0 File Offset: 0x0011DFD0
	private void SetTattooColor(int _tattooIndex)
	{
		this._tattooColorIndex = _tattooIndex;
		if (this._characterRace.IsTwilek)
		{
			DyeModel inTattooDye = (DyeModel)this.tattooColorList[this._tattooColorIndex];
			this._playerInventory.SetTattooDye(inTattooDye, true);
		}
		else
		{
			Color inTattooDye2 = (Color)this.tattooColorList[this._tattooColorIndex];
			this._playerInventory.SetTattooDye(inTattooDye2, true);
		}
	}

	// Token: 0x06003277 RID: 12919 RVA: 0x0011FE44 File Offset: 0x0011E044
	private void FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent evt, eResponseCode response = eResponseCode.Success)
	{
		if (this._isNewCharacter)
		{
			int customizationOption = 0;
			if (this._characterRecord != null && this._characterRecord.CustomizationRecord != null)
			{
				switch (this._currentType)
				{
				case eCustomizeType.Face:
					customizationOption = this._characterRecord.CustomizationRecord.faceID;
					break;
				case eCustomizeType.Hair:
					customizationOption = this._characterRecord.CustomizationRecord.hairID;
					break;
				case eCustomizeType.HairColor:
					customizationOption = this._characterRecord.CustomizationRecord.hairDyeID;
					break;
				case eCustomizeType.SkinColor:
					customizationOption = this._characterRecord.CustomizationRecord.skinDyeID;
					break;
				case eCustomizeType.Tattoo:
					customizationOption = this._characterRecord.CustomizationRecord.tattooID;
					break;
				case eCustomizeType.Head:
					customizationOption = this._characterRecord.CustomizationRecord.headID;
					break;
				}
			}
			eCustomizeType? customizationType = new eCustomizeType?(this._currentType);
			FusionTelemetry.PostCharacterCreateEvent(evt, this._characterRace, new eGender?(this._characterGender), customizationOption, customizationType, this.firstNameInput.value, this.lastNameInput.value, response);
		}
	}

	// Token: 0x06003278 RID: 12920 RVA: 0x0011FF6C File Offset: 0x0011E16C
	private IEnumerator BIHeartbeat()
	{
		WaitForSeconds wait = new WaitForSeconds(5f);
		for (;;)
		{
			yield return wait;
			this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.Heartbeat, eResponseCode.Success);
		}
		yield break;
	}

	// Token: 0x06003279 RID: 12921 RVA: 0x0011FF88 File Offset: 0x0011E188
	public void OnInputClicked()
	{
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.InputClicked, eResponseCode.Success);
	}

	// Token: 0x0600327A RID: 12922 RVA: 0x0011FF94 File Offset: 0x0011E194
	public void OnInputSubmitted()
	{
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.InputSubmitted, eResponseCode.Success);
	}

	// Token: 0x040039EA RID: 14826
	public const int MinNameLength = 3;

	// Token: 0x040039EB RID: 14827
	public const int MaxNameLength = 10;

	// Token: 0x040039EC RID: 14828
	public UIInput firstNameInput;

	// Token: 0x040039ED RID: 14829
	public UIInput lastNameInput;

	// Token: 0x040039EE RID: 14830
	public UILabel firstnameLabel;

	// Token: 0x040039EF RID: 14831
	public UILabel lastnameLabel;

	// Token: 0x040039F0 RID: 14832
	public GameObject firstNameRandomizationButton;

	// Token: 0x040039F1 RID: 14833
	public GameObject lastNameRandomizationButton;

	// Token: 0x040039F2 RID: 14834
	public UILabel typeLabel;

	// Token: 0x040039F3 RID: 14835
	public UILabel numLabel;

	// Token: 0x040039F4 RID: 14836
	public UILabel saveBtnLabel;

	// Token: 0x040039F5 RID: 14837
	public UILabel classTypeLabel;

	// Token: 0x040039F6 RID: 14838
	public UILabel classClassification;

	// Token: 0x040039F7 RID: 14839
	public UILabel classDescription;

	// Token: 0x040039F8 RID: 14840
	public UILabel classHomeLabel;

	// Token: 0x040039F9 RID: 14841
	public UILabel labelWarning;

	// Token: 0x040039FA RID: 14842
	public GameObject modelHolder;

	// Token: 0x040039FB RID: 14843
	public GameObject fader;

	// Token: 0x040039FC RID: 14844
	public GameObject[] typeBtns;

	// Token: 0x040039FD RID: 14845
	public GameObject backBtn;

	// Token: 0x040039FE RID: 14846
	public GameObject saveBtn;

	// Token: 0x040039FF RID: 14847
	public GameObject maleBtn;

	// Token: 0x04003A00 RID: 14848
	public GameObject femaleBtn;

	// Token: 0x04003A01 RID: 14849
	public GameObject highlight;

	// Token: 0x04003A02 RID: 14850
	public UIGrid buttonGrid;

	// Token: 0x04003A03 RID: 14851
	public PortraitUpdateController portraitUpdater;

	// Token: 0x04003A04 RID: 14852
	private Color32 BLUE_COLOR = new Color32(108, 156, 238, byte.MaxValue);

	// Token: 0x04003A05 RID: 14853
	private float[] _cameraRotation = new float[]
	{
		2.78009f,
		-83.4411f,
		0.3296963f
	};

	// Token: 0x04003A06 RID: 14854
	private Vector3 _cameraPosition = new Vector3(45.7f, 1.78f, 38.03f);

	// Token: 0x04003A07 RID: 14855
	private CharacterRecord _characterRecord;

	// Token: 0x04003A08 RID: 14856
	private UIEquipmentComponent _playerInventory;

	// Token: 0x04003A09 RID: 14857
	private GameObject _character;

	// Token: 0x04003A0A RID: 14858
	private GameObject[] _models;

	// Token: 0x04003A0B RID: 14859
	private eGender _characterGender;

	// Token: 0x04003A0C RID: 14860
	private RaceModel _characterRace;

	// Token: 0x04003A0D RID: 14861
	private List<DyeModel> _hairColorList;

	// Token: 0x04003A0E RID: 14862
	private List<DyeModel> _skinColorList;

	// Token: 0x04003A0F RID: 14863
	private IList _tattooColorList;

	// Token: 0x04003A10 RID: 14864
	private List<EquipmentModel> _hairList;

	// Token: 0x04003A11 RID: 14865
	private List<EquipmentModel> _headList;

	// Token: 0x04003A12 RID: 14866
	private List<TattooModel> _tattooList;

	// Token: 0x04003A13 RID: 14867
	private List<FacialExpressionModel> _maleExpressionList;

	// Token: 0x04003A14 RID: 14868
	private List<FacialExpressionModel> _femaleExpressionList;

	// Token: 0x04003A15 RID: 14869
	private int _faceIndex;

	// Token: 0x04003A16 RID: 14870
	private int _hairColorIndex;

	// Token: 0x04003A17 RID: 14871
	private int _skinIndex;

	// Token: 0x04003A18 RID: 14872
	private int _armorIndex;

	// Token: 0x04003A19 RID: 14873
	private int _hairIndex;

	// Token: 0x04003A1A RID: 14874
	private int _headIndex;

	// Token: 0x04003A1B RID: 14875
	private int _tattooIndex;

	// Token: 0x04003A1C RID: 14876
	private int _tattooColorIndex;

	// Token: 0x04003A1D RID: 14877
	private eCustomizeType _currentType;

	// Token: 0x04003A1E RID: 14878
	private bool _isCreated;

	// Token: 0x04003A1F RID: 14879
	private bool _isNewCharacter;

	// Token: 0x04003A20 RID: 14880
	private bool _isFirstTimeEnabled = true;

	// Token: 0x04003A21 RID: 14881
	private bool _isRequestPending;

	// Token: 0x04003A22 RID: 14882
	private bool _isFromGame;

	// Token: 0x04003A23 RID: 14883
	private string _currentGenderSelection;

	// Token: 0x04003A24 RID: 14884
	private List<GameObject> _disableOptionsForCustomization;

	// Token: 0x04003A25 RID: 14885
	private bool _wasHelmHidden;
}

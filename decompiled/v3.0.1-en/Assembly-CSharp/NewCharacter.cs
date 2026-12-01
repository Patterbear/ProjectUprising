using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000618 RID: 1560
public class NewCharacter : FusionScreenUI
{
	// Token: 0x17000730 RID: 1840
	// (get) Token: 0x0600328A RID: 12938 RVA: 0x00120194 File Offset: 0x0011E394
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600328B RID: 12939 RVA: 0x00120198 File Offset: 0x0011E398
	private void Awake()
	{
		QualitySettings.blendWeights = BlendWeights.FourBones;
		this.Window = new Window(this);
		this._isFirstTimeVisited = true;
		base.StartCoroutine(this.BIHeartbeat());
	}

	// Token: 0x0600328C RID: 12940 RVA: 0x001201CC File Offset: 0x0011E3CC
	private void Start()
	{
		if (this._isFirstTimeVisited)
		{
			this.InitSpeciesModels();
			this.InitUI();
			this._isFirstTimeVisited = false;
			if (CharacterManager.Instance.GetCharacterIdList().Count < 1)
			{
				if (this.showTopBar != null)
				{
					this.showTopBar.SetActive(false);
				}
				if (this.hideTopBar != null)
				{
					this.hideTopBar.SetActive(true);
				}
			}
			else
			{
				if (this.showTopBar != null)
				{
					this.showTopBar.SetActive(true);
				}
				if (this.hideTopBar != null)
				{
					this.hideTopBar.SetActive(false);
				}
			}
			for (int i = 0; i < this.raceSelectionData.Length; i++)
			{
				this.raceSelectionData[i].selectionWidget.SetActive(false);
			}
		}
		EventManager.instance.AddListener<PopulateZonesPlayingEvent>(new EventManager.EventDelegate<PopulateZonesPlayingEvent>(this.OnPopulateZones), 0);
		GameObject gameObject = base.gameObject.transform.parent.Find("UI_CharacterCustomize_Container").gameObject;
		gameObject.SetActive(false);
		Hashtable hashtable = new Hashtable();
		hashtable["start_event"] = FusionTelemetry.eStartEvent.CharacterCreateLoaded;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.START_FLOW, 1, hashtable, false);
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.StartCharacterCreate);
		base.KeepHidden = true;
		UIUtils.HideLoadingScreen(null);
	}

	// Token: 0x0600328D RID: 12941 RVA: 0x00120328 File Offset: 0x0011E528
	public void OnPopulateZones(PopulateZonesPlayingEvent evt)
	{
		if (this._startAnimation == null)
		{
			this._startAnimation = Cinematic.FindCinematic("CharacterSelectCamera_02");
		}
		Cinematic.Play(this._startAnimation, null);
		if (null != PlayerCameraComponent.Instance)
		{
			PlayerCameraComponent.Instance.EnterWorldCamera(WorldCameraCatalog.Instance.GetModel("CharacterCreateScreen"), null);
		}
		EventManager.instance.AddListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicComplete), 0);
		EventManager.instance.RemoveListener<PopulateZonesPlayingEvent>(new EventManager.EventDelegate<PopulateZonesPlayingEvent>(this.OnPopulateZones));
	}

	// Token: 0x0600328E RID: 12942 RVA: 0x001203BC File Offset: 0x0011E5BC
	public void OnCinematicComplete(CinematicEvent e)
	{
		if (e.GetCinematicEventType() == CinematicEvent.CinematicEventType.ending)
		{
			Camera main = Camera.main;
			if (null != main)
			{
				this._cameraDefaultRotation = main.transform.rotation;
				this._cameraDefaultPosition = main.transform.position;
				PlayerCameraComponent component = main.GetComponent<PlayerCameraComponent>();
				if (null != component)
				{
					component.enabled = false;
				}
			}
			EventManager.instance.RemoveListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicComplete));
			for (int i = 0; i < this.raceSelectionData.Length; i++)
			{
				if (null != this.raceSelectionData[i].selectionWidget)
				{
					this.raceSelectionData[i].selectionWidget.SetActive(true);
				}
			}
			base.KeepHidden = false;
			EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
		}
	}

	// Token: 0x0600328F RID: 12943 RVA: 0x0012049C File Offset: 0x0011E69C
	protected override void OnDestroy()
	{
		base.OnDestroy();
		QualitySettings.blendWeights = BlendWeights.TwoBones;
		for (int i = 0; i < this.raceSelectionData.Length; i++)
		{
			NewCharacter.RaceSelectionData raceSelectionData = this.raceSelectionData[i];
			if (raceSelectionData.femaleModel != null)
			{
				UnityEngine.Object.Destroy(this.raceSelectionData[i].femaleModel.gameObject);
				raceSelectionData.femaleModel = null;
			}
			if (raceSelectionData.maleModel != null)
			{
				UnityEngine.Object.Destroy(this.raceSelectionData[i].maleModel.gameObject);
				raceSelectionData.maleModel = null;
			}
			if (raceSelectionData.selectionWidget != null)
			{
				UnityEngine.Object.Destroy(raceSelectionData.selectionWidget);
				raceSelectionData.selectionWidget = null;
			}
		}
		Assets.Unload("InventoryPlayerUI");
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		EventManager.instance.RemoveListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicComplete));
	}

	// Token: 0x06003290 RID: 12944 RVA: 0x00120590 File Offset: 0x0011E790
	public void EnableNewCharacter()
	{
		NGUITools.SetActive(this.topUI, true);
		Camera.main.transform.rotation = Quaternion.identity;
		Camera.main.transform.rotation = this._cameraDefaultRotation;
		Camera.main.transform.position = this._cameraDefaultPosition;
		for (int i = 0; i < this.raceSelectionData.Length; i++)
		{
			this.raceSelectionData[i].Show(true);
		}
		for (int j = 0; j < this.raceSelectionData.Length; j++)
		{
			this.raceSelectionData[j].SetAnimationValues((this._currentSelection != this.raceSelectionData[j]) ? eInventoryControllerStateCommand.WaitForSpeciesSelection : eInventoryControllerStateCommand.ConsideredForSpeciesSelection);
		}
		base.gameObject.SetActive(true);
		this.InitUI();
		this.fader.GetComponent<SceneFader>().FadeIn(null);
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
	}

	// Token: 0x06003291 RID: 12945 RVA: 0x00120688 File Offset: 0x0011E888
	private void DisableNewCharacter()
	{
		this.fader.GetComponent<SceneFader>().FadeOut(new EB.Action(this.TransitScene));
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
	}

	// Token: 0x06003292 RID: 12946 RVA: 0x001206C8 File Offset: 0x0011E8C8
	public void TransitScene()
	{
		for (int i = 0; i < this.raceSelectionData.Length; i++)
		{
			this.raceSelectionData[i].Show(false);
			this.raceSelectionData[i].selectionWidget.SetActive(false);
		}
		base.gameObject.SetActive(false);
		GameObject gameObject = base.gameObject.transform.parent.Find("UI_CharacterCustomize_Container").gameObject;
		gameObject.GetComponent<Customization>().EnableCustomization(this._characterRecord);
	}

	// Token: 0x06003293 RID: 12947 RVA: 0x0012074C File Offset: 0x0011E94C
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		this.OnBackClick();
	}

	// Token: 0x06003294 RID: 12948 RVA: 0x0012075C File Offset: 0x0011E95C
	public void OnBackClick()
	{
		Assets.LoadLevel("CharacterSelector", null);
	}

	// Token: 0x06003295 RID: 12949 RVA: 0x0012076C File Offset: 0x0011E96C
	public override IEnumerator OnClosed()
	{
		yield break;
	}

	// Token: 0x06003296 RID: 12950 RVA: 0x00120780 File Offset: 0x0011E980
	public void OnMaleButtonClicked()
	{
		this._currentSelection.SetGender(eGender.Male);
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.SwitchGenderOnSpecies);
	}

	// Token: 0x06003297 RID: 12951 RVA: 0x00120798 File Offset: 0x0011E998
	public void OnFemaleButtonClicked()
	{
		this._currentSelection.SetGender(eGender.Female);
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.SwitchGenderOnSpecies);
	}

	// Token: 0x06003298 RID: 12952 RVA: 0x001207B0 File Offset: 0x0011E9B0
	public void OnSelectClicked()
	{
		NGUITools.SetActive(this.topUI, false);
		this._isSelected = true;
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SpeciesSelect_Walk, true);
		this.selectWidget.Hide();
		this._currentSelection.SetAnimationValues(eInventoryControllerStateCommand.SpeciesSelected);
		AnimationController componentInChildren = this._currentSelection.GetCurrentModel().GetComponentInChildren<AnimationController>();
		base.StartCoroutine(this.WaitForWalkOutEnds(componentInChildren));
	}

	// Token: 0x06003299 RID: 12953 RVA: 0x00120814 File Offset: 0x0011EA14
	public void OnGenderSelect(eGender selectedGender)
	{
		this._currentSelection.SetGender(selectedGender);
	}

	// Token: 0x0600329A RID: 12954 RVA: 0x00120824 File Offset: 0x0011EA24
	private IEnumerator WaitForWalkOutEnds(AnimationController animController)
	{
		while (!animController.IsInState(new int[]
		{
			Animator.StringToHash("Base Layer.SpeciesSelection.End")
		}) || animController.GetNormalizedTime(0) < 0.99f)
		{
			yield return null;
		}
		this.CreateCharacter();
		yield break;
	}

	// Token: 0x0600329B RID: 12955 RVA: 0x00120850 File Offset: 0x0011EA50
	private NewCharacter.RaceSelectionData GetDataForRace(RaceModel model)
	{
		for (int i = 0; i < this.raceSelectionData.Length; i++)
		{
			if (this.raceSelectionData[i].model == model.GetId())
			{
				return this.raceSelectionData[i];
			}
		}
		return null;
	}

	// Token: 0x0600329C RID: 12956 RVA: 0x00120898 File Offset: 0x0011EA98
	private void InitCharacterRecord(CharacterRecord cRecord = null)
	{
		this._characterRecord = new CharacterRecord(null);
		this._characterRecord.GeneralRecord.Class = eClass.Player;
		this._characterRecord.GeneralRecord.gender = this._currentSelection.genderCurrentlyShowing;
		this._characterRecord.GeneralRecord.race = this._currentSelection.Race;
		Hashtable hashtable = new Hashtable();
		this._characterRecord.Dump(hashtable);
		Hashtable hashtable2 = new Hashtable();
		hashtable2.Add("properties", hashtable);
		hashtable2.Add("stats", new Hashtable());
		CharacterData characterData = new CharacterData(null);
		characterData.InitWithNoID(hashtable2);
		this._characterRecord = new CharacterRecord(characterData);
		this._characterRecord.Load(characterData, true, true);
	}

	// Token: 0x0600329D RID: 12957 RVA: 0x00120954 File Offset: 0x0011EB54
	private void InitSpeciesModels()
	{
		for (int i = 0; i < this.raceSelectionData.Length; i++)
		{
			NewCharacter.RaceSelectionData raceSelectionData = this.raceSelectionData[i];
			if (raceSelectionData.Race.isPlayerRace)
			{
				raceSelectionData.Preload(this);
				NewCharacter.RaceSelectionData raceSelectionData2 = raceSelectionData;
				raceSelectionData2.onRaceSelected = (System.Action<NewCharacter.RaceSelectionData>)Delegate.Combine(raceSelectionData2.onRaceSelected, new System.Action<NewCharacter.RaceSelectionData>(this.OnRaceSelected));
			}
		}
	}

	// Token: 0x0600329E RID: 12958 RVA: 0x001209C4 File Offset: 0x0011EBC4
	private void OnRaceSelected(NewCharacter.RaceSelectionData data)
	{
		if (this._currentSelection != data && !this._isSelected)
		{
			if (this._currentSelection != null)
			{
				this._currentSelection.SetAnimationValues(eInventoryControllerStateCommand.WaitForSpeciesSelection);
			}
			this._currentSelection = data;
			this.selectWidget.SetGender(data.genderCurrentlyShowing);
			this.selectWidget.Move(this._currentSelection.widgetPosition, this._currentSelection.Race);
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SpeciesSelect_Toast, true);
			this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.SelectSpecies);
		}
	}

	// Token: 0x0600329F RID: 12959 RVA: 0x00120A4C File Offset: 0x0011EC4C
	private void InitUI()
	{
		this._isSelected = false;
		this.selectWidget.SetGender((this._currentSelection != null) ? this._currentSelection.genderCurrentlyShowing : eGender.Female);
		this.selectWidget.Hide();
		if (this._currentSelection != null)
		{
			this.selectWidget.Move(this._currentSelection.widgetPosition, this._currentSelection.Race);
		}
	}

	// Token: 0x060032A0 RID: 12960 RVA: 0x00120AC0 File Offset: 0x0011ECC0
	private IEnumerator BIHeartbeat()
	{
		WaitForSeconds wait = new WaitForSeconds(5f);
		for (;;)
		{
			yield return wait;
			this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.Heartbeat);
		}
		yield break;
	}

	// Token: 0x060032A1 RID: 12961 RVA: 0x00120ADC File Offset: 0x0011ECDC
	private void FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent evt)
	{
		if (this._currentSelection == null)
		{
			FusionTelemetry.PostCharacterCreateEvent(evt, null, null, 0, null, null, null, eResponseCode.Success);
		}
		else
		{
			FusionTelemetry.PostCharacterCreateEvent(evt, this._currentSelection.Race, new eGender?(this._currentSelection.genderCurrentlyShowing), 0, null, null, null, eResponseCode.Success);
		}
	}

	// Token: 0x060032A2 RID: 12962 RVA: 0x00120B44 File Offset: 0x0011ED44
	private void CreateCharacter()
	{
		if (this._characterRecord == null)
		{
			this.InitCharacterRecord(null);
		}
		Hashtable hashtable = new Hashtable();
		hashtable["start_event"] = FusionTelemetry.eStartEvent.CharacterBasicsSelected;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.START_FLOW, 1, hashtable, false);
		FusionTelemetry.PostPrologueEvent(FusionTelemetry.eTutorialEvent.SelectGender);
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.FinishSpeciesGenderSelection);
		RaceModel race = this._currentSelection.Race;
		this._characterRecord.GeneralRecord.Class = eClass.Player;
		this._characterRecord.GeneralRecord.gender = this._currentSelection.genderCurrentlyShowing;
		this._characterRecord.GeneralRecord.race = race;
		this._characterRecord.ProgressFlagsRecord.IsFirstCreated = true;
		this._characterRecord.CustomizationRecord.skinDyeID = race.defaultSkinDye.id;
		this._characterRecord.CustomizationRecord.hairDyeID = race.defaultHairDye.id;
		this._characterRecord.CustomizationRecord.hairID = race.defaultHair.id;
		this._characterRecord.CustomizationRecord.headID = race.defaultHead.id;
		this._characterRecord.CustomizationRecord.tattooDye = race.defaultTattooColor;
		if (this._currentSelection.genderCurrentlyShowing == eGender.Male)
		{
			this._characterRecord.CustomizationRecord.tattooID = race.defaultMaleTattoo.id;
		}
		else
		{
			this._characterRecord.CustomizationRecord.tattooID = race.defaultFemaleTattoo.id;
		}
		this.DisableNewCharacter();
	}

	// Token: 0x060032A3 RID: 12963 RVA: 0x00120CC0 File Offset: 0x0011EEC0
	public void OnSettingsButtonClicked()
	{
		this.FireCharacterCreateEvent(FusionTelemetry.eCharacterCreateEvent.SelectSettingsButton);
	}

	// Token: 0x04003A2A RID: 14890
	public SpeciesSelectUIController selectWidget;

	// Token: 0x04003A2B RID: 14891
	public GameObject fader;

	// Token: 0x04003A2C RID: 14892
	public GameObject showTopBar;

	// Token: 0x04003A2D RID: 14893
	public GameObject hideTopBar;

	// Token: 0x04003A2E RID: 14894
	public GameObject topUI;

	// Token: 0x04003A2F RID: 14895
	private UIPanel uiPanel;

	// Token: 0x04003A30 RID: 14896
	private CharacterRecord _characterRecord;

	// Token: 0x04003A31 RID: 14897
	private Quaternion _cameraDefaultRotation;

	// Token: 0x04003A32 RID: 14898
	private Vector3 _cameraDefaultPosition;

	// Token: 0x04003A33 RID: 14899
	private NewCharacter.RaceSelectionData _currentSelection;

	// Token: 0x04003A34 RID: 14900
	private bool _isFirstTimeVisited;

	// Token: 0x04003A35 RID: 14901
	private bool _isSelected;

	// Token: 0x04003A36 RID: 14902
	public NewCharacter.RaceSelectionData[] raceSelectionData = new NewCharacter.RaceSelectionData[0];

	// Token: 0x04003A37 RID: 14903
	private Cinematic _startAnimation;

	// Token: 0x02000619 RID: 1561
	[System.Serializable]
	public class RaceSelectionData
	{
		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x060032A5 RID: 12965 RVA: 0x00120CE8 File Offset: 0x0011EEE8
		public RaceModel Race
		{
			get
			{
				return RaceCatalog.Instance.GetModel(this.model);
			}
		}

		// Token: 0x060032A6 RID: 12966 RVA: 0x00120CFC File Offset: 0x0011EEFC
		public GameObject GetCurrentModel()
		{
			return (this.genderCurrentlyShowing != eGender.Female) ? this.maleModel.gameObject : this.femaleModel.gameObject;
		}

		// Token: 0x060032A7 RID: 12967 RVA: 0x00120D28 File Offset: 0x0011EF28
		public void Show(bool show)
		{
			if (show)
			{
				this.ApplyCurrentGender();
				NGUITools.SetActive(this.selectionWidget, true);
			}
			else
			{
				this.GetCurrentModel().SetActive(false);
			}
		}

		// Token: 0x060032A8 RID: 12968 RVA: 0x00120D54 File Offset: 0x0011EF54
		public void SetGender(eGender gender)
		{
			if (gender != this.genderCurrentlyShowing)
			{
				this.genderCurrentlyShowing = gender;
				if ((this.genderCurrentlyShowing == eGender.Female && this.femaleModel == null) || (this.genderCurrentlyShowing == eGender.Male && this.maleModel == null))
				{
					this.CreateModel(this.genderCurrentlyShowing);
				}
				this.ApplyCurrentGender();
				this.SetAnimationValues(eInventoryControllerStateCommand.ConsideredForSpeciesSelection);
			}
		}

		// Token: 0x060032A9 RID: 12969 RVA: 0x00120DC8 File Offset: 0x0011EFC8
		public void SetAnimationValues(eInventoryControllerStateCommand command)
		{
			AnimationController componentInChildren = this.GetCurrentModel().GetComponentInChildren<AnimationController>();
			componentInChildren.SetDesiredState(command);
		}

		// Token: 0x060032AA RID: 12970 RVA: 0x00120DE8 File Offset: 0x0011EFE8
		public void Preload(NewCharacter newCharacter)
		{
			if (global::PerformanceManager.ObjectManagerPolicy == ObjectManager.ePolicy.SaveMemory)
			{
				this.CreateModel(this.genderCurrentlyShowing);
			}
			else if (global::PerformanceManager.ObjectManagerPolicy == ObjectManager.ePolicy.ImprovePerformance)
			{
				this.CreateModel(eGender.Female);
				this.CreateModel(eGender.Male);
			}
			this.ApplyCurrentGender();
			UIRoot root = newCharacter.GetComponent<UIPanel>().root;
			float num = (float)root.activeHeight / 1536f;
			this.selectionWidget = NGUITools.AddChild(newCharacter.gameObject);
			this.selectionWidget.transform.localPosition = new Vector3(this.widgetPosition * num, 0f, 0f);
			this.selectionWidget.AddComponent<BoxCollider>();
			this.selectionWidget.AddComponent<UIEventListener>().onClick = new UIEventListener.VoidDelegate(this.OnModelClicked);
			UIWidget uiwidget = this.selectionWidget.AddComponent<UIWidget>();
			uiwidget.autoResizeBoxCollider = true;
			uiwidget.height = root.activeHeight;
			uiwidget.width = (int)(350f * num);
			this.selectionWidget.name = this.Race.GetName() + "Collider";
		}

		// Token: 0x060032AB RID: 12971 RVA: 0x00120EFC File Offset: 0x0011F0FC
		private GameObject CreateModel(eGender gender)
		{
			RaceModel race = this.Race;
			GameObject parent = (gender != eGender.Female) ? this.malePositionTarget : this.femalePositionTarget;
			GameObject gameObject = NGUITools.AddChild(parent, Assets.Load<GameObject>("InventoryPlayerUI"));
			ResourcesReference resourcesReference = (gender != eGender.Female) ? race.charCreateMalePrefab : race.charCreateFemalePrefab;
			GameObject gameObject2 = resourcesReference.LoadAsChild(gameObject);
			Animator component = gameObject2.GetComponent<Animator>();
			AnimationController animationController = gameObject.AddComponent<AnimationController>();
			animationController.Initialize(component);
			if (gender == eGender.Female)
			{
				this.femaleModel = gameObject;
			}
			else
			{
				this.maleModel = gameObject;
			}
			this.ApplyCurrentGender();
			return gameObject;
		}

		// Token: 0x060032AC RID: 12972 RVA: 0x00120F98 File Offset: 0x0011F198
		private void ApplyCurrentGender()
		{
			if (this.femaleModel != null)
			{
				this.femaleModel.gameObject.SetActive(this.genderCurrentlyShowing == eGender.Female);
			}
			if (this.maleModel != null)
			{
				this.maleModel.gameObject.SetActive(this.genderCurrentlyShowing == eGender.Male);
			}
			AnimationController component = this.GetCurrentModel().GetComponent<AnimationController>();
			component.SetFloat(eCharacterAnimationParameter.Species, (float)((int)Enum.Parse(typeof(eCharacterRace), this.Race.GetName())));
			component.SetDesiredState(eInventoryControllerStateCommand.WaitForSpeciesSelection);
		}

		// Token: 0x060032AD RID: 12973 RVA: 0x00121034 File Offset: 0x0011F234
		private void OnModelClicked(GameObject go)
		{
			if (this.onRaceSelected != null)
			{
				this.onRaceSelected(this);
				this.SetAnimationValues(eInventoryControllerStateCommand.ConsideredForSpeciesSelection);
			}
		}

		// Token: 0x04003A38 RID: 14904
		public System.Action<NewCharacter.RaceSelectionData> onRaceSelected;

		// Token: 0x04003A39 RID: 14905
		[DataModel(typeof(RaceModel), "Race", false)]
		public int model;

		// Token: 0x04003A3A RID: 14906
		public float widgetPosition;

		// Token: 0x04003A3B RID: 14907
		public GameObject femalePositionTarget;

		// Token: 0x04003A3C RID: 14908
		[HideInInspector]
		public GameObject femaleModel;

		// Token: 0x04003A3D RID: 14909
		public GameObject malePositionTarget;

		// Token: 0x04003A3E RID: 14910
		[HideInInspector]
		public GameObject maleModel;

		// Token: 0x04003A3F RID: 14911
		public eGender genderCurrentlyShowing = eGender.Female;

		// Token: 0x04003A40 RID: 14912
		public GameObject selectionWidget;

		// Token: 0x04003A41 RID: 14913
		public string facialExpression = "Set_000";
	}
}

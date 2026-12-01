using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A5F RID: 2655
public class SettingsUIController : FusionScreenUI
{
	// Token: 0x17000D0D RID: 3341
	// (get) Token: 0x0600513F RID: 20799 RVA: 0x001A1AFC File Offset: 0x0019FCFC
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000D0E RID: 3342
	// (get) Token: 0x06005140 RID: 20800 RVA: 0x001A1B00 File Offset: 0x0019FD00
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06005141 RID: 20801 RVA: 0x001A1B04 File Offset: 0x0019FD04
	public void OpenSalesforceInWebBrowser()
	{
		GameUtils.OpenSalesforceInWebBrowser();
	}

	// Token: 0x06005142 RID: 20802 RVA: 0x001A1B0C File Offset: 0x0019FD0C
	public void OpenPrivacyPolicyInWebBrowser()
	{
		Application.OpenURL(GameConstants.PrivacyPolicyURL);
	}

	// Token: 0x06005143 RID: 20803 RVA: 0x001A1B18 File Offset: 0x0019FD18
	public void OpenForumsInWebBrowser()
	{
		GameUtils.OpenForumsInWebBrowser();
	}

	// Token: 0x06005144 RID: 20804 RVA: 0x001A1B20 File Offset: 0x0019FD20
	public void OpenMOTDPanel()
	{
		EventManager.instance.AddListener<ScreenClosedEvent>(new EventManager.EventDelegate<ScreenClosedEvent>(this.OnScreenClosed), 0);
		this._motdButton.GetComponentInChildren<UIButton>().isEnabled = false;
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_MotD_Container", UIHierarchyHelper.eUIType.None, null, false);
		if (gameObject != null)
		{
			gameObject.GetComponent<MOTDPanel>().waitForNoWindows = false;
		}
	}

	// Token: 0x06005145 RID: 20805 RVA: 0x001A1B88 File Offset: 0x0019FD88
	public void OpenCreditScreen()
	{
		UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_Credits_Container", UIHierarchyHelper.eUIType.None, null, false);
	}

	// Token: 0x06005146 RID: 20806 RVA: 0x001A1BB0 File Offset: 0x0019FDB0
	public void OpenAccountNameChangeScreen()
	{
		UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_AccountName_Container", UIHierarchyHelper.eUIType.None, null, false);
	}

	// Token: 0x06005147 RID: 20807 RVA: 0x001A1BD8 File Offset: 0x0019FDD8
	private void OnScreenClosed(ScreenClosedEvent e)
	{
		if (e.Screen == eScreens.MOTD)
		{
			EventManager.instance.RemoveListener<ScreenClosedEvent>(new EventManager.EventDelegate<ScreenClosedEvent>(this.OnScreenClosed));
			this._motdButton.GetComponentInChildren<UIButton>().isEnabled = true;
		}
	}

	// Token: 0x06005148 RID: 20808 RVA: 0x001A1C1C File Offset: 0x0019FE1C
	private void Awake()
	{
		this._isMotionEnabled = UserData.MotionEnabled;
		this._isDamageTextEnabled = UserData.DamageTextEnabled;
		this._isPhotosensitiveFXEnabled = UserData.PhotosensitiveFXEnabled;
		EventManager.instance.AddListener<GameStateChangedEvent>(new EventManager.EventDelegate<GameStateChangedEvent>(this.OnGameStateChanged), 0);
		this.UpdateControlSchemeUI();
	}

	// Token: 0x06005149 RID: 20809 RVA: 0x001A1C68 File Offset: 0x0019FE68
	protected override void OnDestroy()
	{
		base.OnDestroy();
		this.SaveAudioSettings();
		EventManager.instance.RemoveListener<GameStateChangedEvent>(new EventManager.EventDelegate<GameStateChangedEvent>(this.OnGameStateChanged));
		EventManager.instance.RemoveListener<ScreenClosedEvent>(new EventManager.EventDelegate<ScreenClosedEvent>(this.OnScreenClosed));
	}

	// Token: 0x0600514A RID: 20810 RVA: 0x001A1CB0 File Offset: 0x0019FEB0
	private void SaveAudioSettings()
	{
		UserData.IsAmbienceMute = this._isAmbienceMute;
		UserData.IsMusicMute = this._isMusicMute;
		UserData.IsSfxMute = this._isSfxMute;
		UserData.SerializePrefs();
	}

	// Token: 0x0600514B RID: 20811 RVA: 0x001A1CE4 File Offset: 0x0019FEE4
	private void Start()
	{
		this._isAmbienceMute = UserData.IsAmbienceMute;
		this._isMusicMute = UserData.IsMusicMute;
		this._isSfxMute = UserData.IsSfxMute;
		this.UpdateSettingUI();
	}

	// Token: 0x0600514C RID: 20812 RVA: 0x001A1D10 File Offset: 0x0019FF10
	private void OnGameStateChanged(GameStateChangedEvent e)
	{
		this.UpdateVPadAndChangeHeroButtons();
		this.UpdateExitButtonLabel();
	}

	// Token: 0x0600514D RID: 20813 RVA: 0x001A1D20 File Offset: 0x0019FF20
	private void CheckIfInTutorial()
	{
		this._isTutorialFinished = GlobalUIData.Instance.IsFirstLevelFinished();
	}

	// Token: 0x0600514E RID: 20814 RVA: 0x001A1D34 File Offset: 0x0019FF34
	private void UpdateVPadAndChangeHeroButtons()
	{
		if (this._controlSchemeUI != null)
		{
			bool flag = GameStateManager.Instance.State == eGameState.Dungeon;
			this._controlSchemeUI.gameObject.SetActive(flag);
			this._characterBtn.gameObject.SetActive(!flag);
		}
	}

	// Token: 0x0600514F RID: 20815 RVA: 0x001A1D88 File Offset: 0x0019FF88
	private bool IsInForcedDungeon()
	{
		bool result = false;
		List<QuestLine> currentQuestLinesInLogAwaitingCompletion = StoryLogQuery.GetCurrentQuestLinesInLogAwaitingCompletion(new QuestLine.eType?(QuestLine.eType.Main));
		foreach (QuestLine questLine in currentQuestLinesInLogAwaitingCompletion)
		{
			if (questLine.ForceIntoDungeonId != -1)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	// Token: 0x06005150 RID: 20816 RVA: 0x001A1E04 File Offset: 0x001A0004
	private void UpdateExitButtonLabel()
	{
		this.CheckIfInTutorial();
		bool flag = this.IsInForcedDungeon();
		bool active = this._isTutorialFinished && (GameStateManager.Instance.State == eGameState.Dungeon || GameStateManager.Instance.State == eGameState.Town) && !flag;
		this._exitBtn.SetActive(active);
	}

	// Token: 0x06005151 RID: 20817 RVA: 0x001A1E60 File Offset: 0x001A0060
	private void UpdateAudioUI()
	{
		this.SetAudioBtn(this._ambienceBtn, this._ambienceLabel, this._isAmbienceMute);
		this.SetAudioBtn(this._musicBtn, this._musicLabel, this._isMusicMute);
		this.SetAudioBtn(this._sfxBtn, this._sfxLabel, this._isSfxMute);
	}

	// Token: 0x06005152 RID: 20818 RVA: 0x001A1EB8 File Offset: 0x001A00B8
	private void SetAudioBtn(GameObject btnObj, UILabel btnLabel, bool isMute)
	{
		btnLabel.text = ((!isMute) ? "ID_UI_ON" : "ID_UI_OFF");
		this.UpdateButton(btnObj, !isMute);
	}

	// Token: 0x06005153 RID: 20819 RVA: 0x001A1EEC File Offset: 0x001A00EC
	private void UpdateMotionUI()
	{
		this._motionBtnLabel.text = ((!this._isMotionEnabled) ? "ID_UI_OFF" : "ID_UI_ON");
		this.UpdateButton(this._motionBtn, this._isMotionEnabled);
	}

	// Token: 0x06005154 RID: 20820 RVA: 0x001A1F28 File Offset: 0x001A0128
	private void UpdateDamageUI()
	{
		this._damageBtnLabel.text = ((!this._isDamageTextEnabled) ? "ID_UI_OFF" : "ID_UI_ON");
		this.UpdateButton(this._damageBtn, this._isDamageTextEnabled);
	}

	// Token: 0x06005155 RID: 20821 RVA: 0x001A1F64 File Offset: 0x001A0164
	private void UpdatePhotosensitivityUI()
	{
		if (this._photosensitiveBtnLabel != null && this._photosensitivityBtn != null)
		{
			this._photosensitiveBtnLabel.text = ((!this._isPhotosensitiveFXEnabled) ? "ID_UI_OFF" : "ID_UI_ON");
			this.UpdateButton(this._photosensitivityBtn, this._isPhotosensitiveFXEnabled);
		}
	}

	// Token: 0x06005156 RID: 20822 RVA: 0x001A1FCC File Offset: 0x001A01CC
	private void UpdateButton(GameObject buttonObj, bool isOn)
	{
		UISprite component = buttonObj.GetComponent<UISprite>();
		UIButton component2 = buttonObj.GetComponent<UIButton>();
		UILabel componentInChildren = buttonObj.GetComponentInChildren<UILabel>();
		Color color = (!isOn) ? GlobalUIData.Instance.redButtonColor : GlobalUIData.Instance.blueButtonColor;
		Color color2 = (!isOn) ? GlobalUIData.Instance.redButtonTextColor : GlobalUIData.Instance.blueButtonTextColor;
		if (component != null)
		{
			component.color = color;
		}
		if (component2 != null)
		{
			component2.pressed = color;
			component2.hover = color;
			component2.defaultColor = color;
			component2.disabledColor = color;
		}
		if (componentInChildren != null)
		{
			componentInChildren.color = color2;
		}
	}

	// Token: 0x06005157 RID: 20823 RVA: 0x001A2080 File Offset: 0x001A0280
	private void UpdateControlSchemeUI()
	{
		if (this._controlSchemeUI != null)
		{
			if (!VpadInput.CanUseVPad)
			{
				NGUITools.SetActive(this._controlSchemeUI.gameObject, false);
			}
			else
			{
				this._controlSchemeUI.value = ((UserData.ControlScheme != VpadInput.eControlScheme.FixedVPad) ? ((UserData.ControlScheme != VpadInput.eControlScheme.TouchOnly) ? "ID_UI_FloatingVPad" : "ID_UI_TouchOnly") : "ID_UI_FixedVPad");
			}
		}
	}

	// Token: 0x06005158 RID: 20824 RVA: 0x001A20F8 File Offset: 0x001A02F8
	private void UpdateSettingUI()
	{
		this.CheckIfInTutorial();
		eGameState state = GameStateManager.Instance.State;
		if (state != eGameState.CharacterSelector)
		{
			bool flag = this.IsInForcedDungeon();
			if (flag)
			{
				this._exitBtn.SetActive(false);
				this._characterBtn.SetActive(true);
			}
			else
			{
				if (state != eGameState.Dungeon || !this._isTutorialFinished)
				{
					this._characterBtn.SetActive(true);
				}
				this._exitBtn.SetActive(true);
				this.UpdateExitButtonLabel();
			}
		}
		else
		{
			this._characterBtn.SetActive(false);
			this._exitBtn.SetActive(false);
		}
		if (this._motdButton != null)
		{
			this._motdButton.SetActive(state != eGameState.CharacterSelector && state != eGameState.Dungeon && this._isTutorialFinished);
		}
		this.UpdateAudioUI();
		this.UpdateMotionUI();
		this.UpdateDamageUI();
		this.UpdatePhotosensitivityUI();
		this.UpdateVPadAndChangeHeroButtons();
		this._grid.Reposition();
	}

	// Token: 0x06005159 RID: 20825 RVA: 0x001A21F0 File Offset: 0x001A03F0
	public void OnAmbienceBtnClick()
	{
		this._isAmbienceMute = !this._isAmbienceMute;
		if (this._isAmbienceMute)
		{
			AudioManager.Instance.SetUserVolumeMute(AudioManager.eSoundFolders.Ambience);
		}
		else
		{
			AudioManager.Instance.RevertUserVolumeToDefault(AudioManager.eSoundFolders.Ambience);
		}
		this.UpdateAudioUI();
		this.SaveAudioSettings();
	}

	// Token: 0x0600515A RID: 20826 RVA: 0x001A2240 File Offset: 0x001A0440
	public void OnMusicBtnClick()
	{
		this._isMusicMute = !this._isMusicMute;
		if (this._isMusicMute)
		{
			AudioManager.Instance.SetUserVolumeMute(AudioManager.eSoundFolders.Music | AudioManager.eSoundFolders.UIMusic | AudioManager.eSoundFolders.SectorMap);
		}
		else
		{
			AudioManager.Instance.RevertUserVolumeToDefault(AudioManager.eSoundFolders.Music | AudioManager.eSoundFolders.UIMusic | AudioManager.eSoundFolders.SectorMap);
		}
		this.UpdateAudioUI();
		this.SaveAudioSettings();
	}

	// Token: 0x0600515B RID: 20827 RVA: 0x001A2290 File Offset: 0x001A0490
	public void OnSfxBtnClick()
	{
		this._isSfxMute = !this._isSfxMute;
		if (this._isSfxMute)
		{
			AudioManager.Instance.SetUserVolumeMute(AudioManager.eSoundFolders.SFX | AudioManager.eSoundFolders.UI | AudioManager.eSoundFolders.Dialogue);
		}
		else
		{
			AudioManager.Instance.RevertUserVolumeToDefault(AudioManager.eSoundFolders.SFX | AudioManager.eSoundFolders.UI | AudioManager.eSoundFolders.Dialogue);
		}
		this.UpdateAudioUI();
		this.SaveAudioSettings();
	}

	// Token: 0x0600515C RID: 20828 RVA: 0x001A22E0 File Offset: 0x001A04E0
	public void OnMotionBtnClick()
	{
		this._isMotionEnabled = !this._isMotionEnabled;
		UserData.MotionEnabled = this._isMotionEnabled;
		UserData.SerializePrefs();
		this.UpdateMotionUI();
	}

	// Token: 0x0600515D RID: 20829 RVA: 0x001A2308 File Offset: 0x001A0508
	public void OnDamageBtnClick()
	{
		this._isDamageTextEnabled = !this._isDamageTextEnabled;
		UserData.DamageTextEnabled = this._isDamageTextEnabled;
		UserData.SerializePrefs();
		this.UpdateDamageUI();
	}

	// Token: 0x0600515E RID: 20830 RVA: 0x001A2330 File Offset: 0x001A0530
	public void OnChangeHeroClick()
	{
		if (GameStateManager.Instance.IsInHostileDungeon)
		{
			SettingsUIController.ShowLeaveDungeonWarning(delegate
			{
				UIUtils.ShowLoadingScreen(delegate
				{
					GameStateManager.ToCharacterSelect();
				}, null, null);
			});
		}
		else
		{
			UIUtils.ShowLoadingScreen(delegate
			{
				GameStateManager.ToCharacterSelect();
			}, null, null);
		}
	}

	// Token: 0x0600515F RID: 20831 RVA: 0x001A2398 File Offset: 0x001A0598
	public void OnCustomizeClick()
	{
		GameStateCharacterSelector.isGoToCustomization = true;
		GameStateManager.ToCharacterSelect();
	}

	// Token: 0x06005160 RID: 20832 RVA: 0x001A23A8 File Offset: 0x001A05A8
	public void OnExitDungeonClick()
	{
		this.CheckIfInTutorial();
		if (this._isTutorialFinished)
		{
			if (GameStateManager.Instance.State == eGameState.Dungeon)
			{
				SettingsUIController.ShowLeaveDungeonWarning(delegate
				{
					GameStateManager.ToOverworld(false, CharacterManager.Instance.GetCurrentCharacterRegion(), -1, null, null);
				});
			}
			else if (GameStateManager.Instance.State == eGameState.Town)
			{
				GameStateManager.ToOverworld(true, CharacterManager.Instance.GetCurrentCharacterRegion(), -1, null, null);
			}
		}
	}

	// Token: 0x06005161 RID: 20833 RVA: 0x001A2428 File Offset: 0x001A0628
	public void OnPhotosensitiveFXToggled()
	{
		this._isPhotosensitiveFXEnabled = !this._isPhotosensitiveFXEnabled;
		UserData.PhotosensitiveFXEnabled = this._isPhotosensitiveFXEnabled;
		UserData.SerializePrefs();
		this.UpdatePhotosensitivityUI();
		EventManager.instance.Raise(new PhotosensitiveFXToggleEvent(UserData.PhotosensitiveFXEnabled));
	}

	// Token: 0x06005162 RID: 20834 RVA: 0x001A2470 File Offset: 0x001A0670
	public void OnControlSchemeSelected(string mControlSchemeString)
	{
		switch (mControlSchemeString)
		{
		case "ID_UI_TouchOnly":
			UserData.ControlScheme = VpadInput.eControlScheme.TouchOnly;
			break;
		case "ID_UI_FixedVPad":
			UserData.ControlScheme = VpadInput.eControlScheme.FixedVPad;
			break;
		case "ID_UI_FloatingVPad":
			UserData.ControlScheme = VpadInput.eControlScheme.FloatingVPad;
			break;
		}
		UserData.SerializePrefs();
	}

	// Token: 0x06005163 RID: 20835 RVA: 0x001A2510 File Offset: 0x001A0710
	public static void ShowLeaveDungeonWarning(Action onAccept)
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textTitle = "ID_UI_WARNING";
		uimodalModel.textBody = "ID_EVERYTHING_LOST_IF_LEAVE";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_LEAVE";
		uimodalModel.action = delegate(eModalButtons button)
		{
			if (button == eModalButtons.Accept)
			{
				onAccept();
			}
		};
		uimodalModel.CreateAndShow();
	}

	// Token: 0x040055D3 RID: 21971
	public UILabel _ambienceLabel;

	// Token: 0x040055D4 RID: 21972
	public UILabel _musicLabel;

	// Token: 0x040055D5 RID: 21973
	public UILabel _sfxLabel;

	// Token: 0x040055D6 RID: 21974
	public UILabel _motionBtnLabel;

	// Token: 0x040055D7 RID: 21975
	public UILabel _damageBtnLabel;

	// Token: 0x040055D8 RID: 21976
	public UILabel _photosensitiveBtnLabel;

	// Token: 0x040055D9 RID: 21977
	public GameObject _ambienceBtn;

	// Token: 0x040055DA RID: 21978
	public GameObject _musicBtn;

	// Token: 0x040055DB RID: 21979
	public GameObject _sfxBtn;

	// Token: 0x040055DC RID: 21980
	public GameObject _motionBtn;

	// Token: 0x040055DD RID: 21981
	public GameObject _damageBtn;

	// Token: 0x040055DE RID: 21982
	public GameObject _photosensitivityBtn;

	// Token: 0x040055DF RID: 21983
	public UIGrid _grid;

	// Token: 0x040055E0 RID: 21984
	public GameObject _characterBtn;

	// Token: 0x040055E1 RID: 21985
	public GameObject _exitBtn;

	// Token: 0x040055E2 RID: 21986
	public UILabel _exitButtonLabel;

	// Token: 0x040055E3 RID: 21987
	public GameObject _motdButton;

	// Token: 0x040055E4 RID: 21988
	public UIPopupList _controlSchemeUI;

	// Token: 0x040055E5 RID: 21989
	private bool _isMusicMute;

	// Token: 0x040055E6 RID: 21990
	private bool _isAmbienceMute;

	// Token: 0x040055E7 RID: 21991
	private bool _isSfxMute;

	// Token: 0x040055E8 RID: 21992
	private bool _isTutorialFinished;

	// Token: 0x040055E9 RID: 21993
	private bool _isMotionEnabled;

	// Token: 0x040055EA RID: 21994
	private bool _isDamageTextEnabled;

	// Token: 0x040055EB RID: 21995
	private bool _isPhotosensitiveFXEnabled;
}

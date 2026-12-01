using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000747 RID: 1863
public class CrewInventory : SpiritScreen
{
	// Token: 0x06003680 RID: 13952 RVA: 0x00132924 File Offset: 0x00130B24
	public static void ShowStatePopup(SpiritInventoryComponent.eSpiritState state, SpiritInstance spirit, System.Action callback = null)
	{
		UIModalModel uimodalModel = new UIModalModel();
		switch (state)
		{
		case SpiritInventoryComponent.eSpiritState.Missing:
			uimodalModel.visualStyle = eModalVisualStyle.CrewWarning;
			uimodalModel.textTitle = "ID_UI_MODAL_MISSING_TITLE";
			uimodalModel.textBody = "ID_UI_MODAL_MISSING_BODY";
			break;
		case SpiritInventoryComponent.eSpiritState.Found:
			uimodalModel.visualStyle = eModalVisualStyle.CrewConfirmation;
			uimodalModel.textTitle = "ID_UI_MODAL_FOUND_TITLE";
			uimodalModel.textBody = "ID_UI_MODAL_FOUND_BODY";
			break;
		case SpiritInventoryComponent.eSpiritState.Dead:
			uimodalModel.visualStyle = eModalVisualStyle.CrewDead;
			uimodalModel.textTitle = "ID_UI_MODAL_DEAD_TITLE";
			uimodalModel.textBody = "ID_UI_MODAL_DEAD_BODY";
			break;
		}
		uimodalModel.iconTexture = spirit.Model.TexturePath;
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_CONTINUE";
		if (callback != null)
		{
			uimodalModel.action = delegate(eModalButtons result)
			{
				callback();
			};
		}
		uimodalModel.CreateAndShow();
	}

	// Token: 0x17000760 RID: 1888
	// (get) Token: 0x06003681 RID: 13953 RVA: 0x00132A14 File Offset: 0x00130C14
	// (set) Token: 0x06003682 RID: 13954 RVA: 0x00132A1C File Offset: 0x00130C1C
	public SpiritInstance SelectedSpirit
	{
		get
		{
			return this._selectedSpirit;
		}
		set
		{
			if (this._selectedSpirit != value)
			{
				this._selectedSpirit = value;
				GearController<SpiritInstance> selectedController = this._selectedController;
				this._selectedController = base.FindControllerForGear(value);
				base.UpdateLock(false);
				this.spiritStatus.Spirit = this._selectedSpirit;
				this.nextUpgrade.Gear = this._selectedSpirit;
				this.SetSpiritScene(this._selectedSpirit);
				this.BannerSelection();
				if (selectedController != null)
				{
					selectedController.UpdateIconStatus();
				}
				if (this._selectedController != null)
				{
					this._selectedController.UpdateIconStatus();
				}
				this.UpdateState();
			}
		}
	}

	// Token: 0x17000761 RID: 1889
	// (get) Token: 0x06003683 RID: 13955 RVA: 0x00132AC0 File Offset: 0x00130CC0
	public override GearInstance SelectedItem
	{
		get
		{
			return this._selectedSpirit;
		}
	}

	// Token: 0x17000762 RID: 1890
	// (get) Token: 0x06003684 RID: 13956 RVA: 0x00132AC8 File Offset: 0x00130CC8
	public GearController<SpiritInstance> SelectedController
	{
		get
		{
			return this._selectedController;
		}
	}

	// Token: 0x17000763 RID: 1891
	// (get) Token: 0x06003685 RID: 13957 RVA: 0x00132AD0 File Offset: 0x00130CD0
	protected override eGearDisplayMode MainDisplayMode
	{
		get
		{
			return eGearDisplayMode.ManageSpiritsListScreen;
		}
	}

	// Token: 0x06003686 RID: 13958 RVA: 0x00132AD4 File Offset: 0x00130CD4
	public override void UpdateInventory()
	{
		base.UpdateInventory();
		this.SelectionCheck();
		this.UpdateState();
		this.PopupCheck();
	}

	// Token: 0x06003687 RID: 13959 RVA: 0x00132AF0 File Offset: 0x00130CF0
	public override void HandleSelect(GearController<SpiritInstance> controller)
	{
		this.SelectedSpirit = controller.GearInstance;
	}

	// Token: 0x06003688 RID: 13960 RVA: 0x00132B00 File Offset: 0x00130D00
	public void ToggleModelDisplay()
	{
		if (this._characterScene.IsShowing)
		{
			this._characterScene.Hide();
		}
		else
		{
			this._characterScene.Show();
		}
	}

	// Token: 0x06003689 RID: 13961 RVA: 0x00132B30 File Offset: 0x00130D30
	protected override void Awake()
	{
		base.Awake();
		this._spiritInventoryComponent.SpiritInventoryChangedEvent += base.ForceUpdateInventory;
		UINextUpgrade uinextUpgrade = this.nextUpgrade;
		uinextUpgrade.onUpgrading = (System.Action<GearInstance>)Delegate.Combine(uinextUpgrade.onUpgrading, new System.Action<GearInstance>(this.OnSpiritEvolving));
		UINextUpgrade uinextUpgrade2 = this.nextUpgrade;
		uinextUpgrade2.onUpgraded = (System.Action<bool, GearInstance>)Delegate.Combine(uinextUpgrade2.onUpgraded, new System.Action<bool, GearInstance>(this.OnSpiritEvolve));
		this._tutorialComponent = base.GetComponent<TutorialComponent>();
		if (this._tutorialComponent != null)
		{
			this._tutorialComponent.SetPage(0);
		}
		this._characterScene = UIScene.LoadScene(false);
		this._characterScene.Hide();
		this._characterScene.PlaceBehindNewUI();
		this.UpdateState();
	}

	// Token: 0x0600368A RID: 13962 RVA: 0x00132BFC File Offset: 0x00130DFC
	protected override void Start()
	{
		base.Start();
		Coroutines.NextFrame(delegate
		{
			if (this == null)
			{
				return;
			}
			this.InitialSelection();
			this.PopupCheck();
		});
	}

	// Token: 0x0600368B RID: 13963 RVA: 0x00132C18 File Offset: 0x00130E18
	protected override void OnDestroy()
	{
		base.OnDestroy();
		Assets.Unload(this._highlightVfxResource);
		this._spiritInventoryComponent.SpiritInventoryChangedEvent -= base.ForceUpdateInventory;
		UINextUpgrade uinextUpgrade = this.nextUpgrade;
		uinextUpgrade.onUpgrading = (System.Action<GearInstance>)Delegate.Remove(uinextUpgrade.onUpgrading, new System.Action<GearInstance>(this.OnSpiritEvolving));
		UINextUpgrade uinextUpgrade2 = this.nextUpgrade;
		uinextUpgrade2.onUpgraded = (System.Action<bool, GearInstance>)Delegate.Remove(uinextUpgrade2.onUpgraded, new System.Action<bool, GearInstance>(this.OnSpiritEvolve));
		if (this._characterScene != null)
		{
			this._characterScene.Destroy();
			this._characterScene = null;
		}
		CharacterManager.Instance.CurrentCharacter.SpiritsRecord.ClearNewSpirits();
		CharacterManager.Instance.CurrentCharacter.SpiritsRecord.Update(null, false);
	}

	// Token: 0x0600368C RID: 13964 RVA: 0x00132CEC File Offset: 0x00130EEC
	protected void PopupCheck()
	{
		SpiritInstance spiritByState = this._spiritInventoryComponent.GetSpiritByState(SpiritInventoryComponent.eSpiritState.Dead);
		SpiritInstance spiritByState2 = this._spiritInventoryComponent.GetSpiritByState(SpiritInventoryComponent.eSpiritState.Missing);
		SpiritInstance spiritByState3 = this._spiritInventoryComponent.GetSpiritByState(SpiritInventoryComponent.eSpiritState.Found);
		if (spiritByState != null)
		{
			CrewInventory.ShowStatePopup(SpiritInventoryComponent.eSpiritState.Dead, spiritByState, new System.Action(this.PopupConfirmation));
		}
		else if (spiritByState2 != null)
		{
			CrewInventory.ShowStatePopup(SpiritInventoryComponent.eSpiritState.Missing, spiritByState2, new System.Action(this.PopupConfirmation));
		}
		if (spiritByState3 != null)
		{
			CrewInventory.ShowStatePopup(SpiritInventoryComponent.eSpiritState.Found, spiritByState3, new System.Action(this.PopupConfirmation));
		}
		if (spiritByState != null || spiritByState3 != null || spiritByState2 != null)
		{
			this._characterScene.Hide();
			this._spiritInventoryComponent.ResetAllStates();
		}
	}

	// Token: 0x0600368D RID: 13965 RVA: 0x00132D98 File Offset: 0x00130F98
	protected void PopupConfirmation()
	{
		this._characterScene.Show();
	}

	// Token: 0x0600368E RID: 13966 RVA: 0x00132DA8 File Offset: 0x00130FA8
	protected override void SortInventory()
	{
		base.SortInventory();
		this.UpdateState();
	}

	// Token: 0x0600368F RID: 13967 RVA: 0x00132DB8 File Offset: 0x00130FB8
	protected void InitialSelection()
	{
		if (this._infoList.Count > 0)
		{
			for (int i = 0; i < this._infoList.Count; i++)
			{
				FusionDragDropInventory<SpiritInstance>.GearInfo gearInfo = this._infoList[i];
				SpiritInstance gearInstance = gearInfo.gearController.GearInstance;
				if (!gearInstance.Missing)
				{
					gearInfo.gearController.OnItemClick();
					break;
				}
			}
		}
		else
		{
			this.UpdateState();
		}
	}

	// Token: 0x06003690 RID: 13968 RVA: 0x00132E34 File Offset: 0x00131034
	public override bool TakeBackButtonAction()
	{
		UISlidingHeroStats component = this.statsSlider.GetComponent<UISlidingHeroStats>();
		if (component.AreStatsExpanded)
		{
			component.SlideOutStats();
			this.ToggleModelDisplay();
			return true;
		}
		return false;
	}

	// Token: 0x06003691 RID: 13969 RVA: 0x00132E68 File Offset: 0x00131068
	private void OnSpiritEvolving(GearInstance gear)
	{
		this._characterScene.Hide();
	}

	// Token: 0x06003692 RID: 13970 RVA: 0x00132E78 File Offset: 0x00131078
	private void OnSpiritEvolve(bool success, GearInstance newGear)
	{
		GearController<SpiritInstance> gearController = base.FindControllerForGear(newGear as SpiritInstance);
		if (gearController != null)
		{
			gearController.SetGearInstance(gearController.DisplayMode, newGear as SpiritInstance);
		}
		this._selectedController = null;
		this.SelectedSpirit = (newGear as SpiritInstance);
		base.ForceUpdateInventory();
	}

	// Token: 0x06003693 RID: 13971 RVA: 0x00132ECC File Offset: 0x001310CC
	private void BannerSelection()
	{
		if (this._selectedSpirit == null || !this._selectedSpirit.Model.HasEvolution || this._selectedSpirit.Model.Blueprints.Count == 0)
		{
			this.blueprintBanner.gameObject.SetActive(false);
			return;
		}
		this.blueprintLabel.SetFormattedText("ID_UI_BLUEPRINTS_ACQUIRED", new object[]
		{
			this._selectedSpirit.Model.TotalBlueprintsCompleted,
			this._selectedSpirit.Model.Blueprints.Count
		});
		this.blueprintBanner.alpha = 1f;
		this.blueprintBanner.gameObject.SetActive(true);
		this.blueprintBanner.GetComponent<TweenAlpha>().ResetToBeginning();
		this.blueprintBanner.GetComponent<TweenAlpha>().PlayForward();
	}

	// Token: 0x06003694 RID: 13972 RVA: 0x00132FB4 File Offset: 0x001311B4
	private void SelectionCheck()
	{
		if (this.nextUpgrade.isUpgrading)
		{
			return;
		}
		if (this._selectedSpirit != null && CharacterManager.Instance.CurrentCharacter.SpiritsRecord.GetSpiritByUID(this._selectedSpirit.UID) == null)
		{
			this.InitialSelection();
		}
	}

	// Token: 0x06003695 RID: 13973 RVA: 0x00133014 File Offset: 0x00131214
	private void UpdateState()
	{
		foreach (GameObject gameObject in this.selectionDetails)
		{
			gameObject.SetActive(this._selectedSpirit != null);
		}
		this.upgradeButton.GetComponent<UIButton>().isEnabled = (this._selectedSpirit != null);
		if (this._selectedSpirit != null)
		{
			if (this.nextUpgrade.MeetsRequirements)
			{
				this.AddHighlight();
			}
			else if (!this.nextUpgrade.MeetsRequirements)
			{
				this.RemoveHighlight();
			}
			this.statsPanel.Spirit = this._selectedSpirit;
			this.typeIcon.spriteName = this._selectedSpirit.Model.GetTypeIcon();
			this.typeIcon.color = this._selectedSpirit.Model.GetAlternativeTypeColor();
			this.backgroundIcon.spriteName = this._selectedSpirit.Model.GetBackgroundIcon();
			this.largeBackgroundIcon.LoadMainTexture(this._selectedSpirit.Model.GetBackgroundPortraitTexture());
			this.largeBackgroundIcon.color = this._selectedSpirit.Model.AlternativeTierColor;
			this.uniqueIcon.SetActive(this._selectedSpirit.Model.unique);
			this.nameLabel.text = this._selectedSpirit.Model.displayName;
			this.currentExpLabel.LiteralText = this._selectedSpirit.GetNormalizedCurrentXP().ToString();
			this.nextExpLabel.LiteralText = "/" + this._selectedSpirit.GetNormalizedNextXP().ToString();
			this.selectionText.LiteralText = string.Empty;
			if (this._selectedSpirit.Level == this._selectedSpirit.Model.maxLevel)
			{
				this.levelLabel.LiteralText = GlobalStringData.GetLocalizedString("ID_UI_MAX", true);
				this.maxLevelLabel.LiteralText = string.Empty;
				this.levelBar.gameObject.SetActive(false);
			}
			else
			{
				this.levelLabel.LiteralText = this._selectedSpirit.Level.ToString();
				this.maxLevelLabel.LiteralText = "/" + this._selectedSpirit.Model.maxLevel.ToString();
				this.levelBar.gameObject.SetActive(true);
			}
			this.levelBar.value = this._selectedSpirit.GetNormalizedXP();
			this.stars.SetSpirit(this._selectedSpirit);
			this.colorStats.SetSpirit(this._selectedSpirit.Model);
			List<string> modifierIcons = this._selectedSpirit.GetModifierIcons();
			int num = 0;
			for (int i = 0; i <= this.skills.Count - 1; i++)
			{
				bool flag = i + 1 <= modifierIcons.Count;
				UISprite uisprite = this.skills[i];
				uisprite.gameObject.SetActive(flag);
				if (flag)
				{
					uisprite.spriteName = modifierIcons[i];
					num++;
				}
			}
			for (int j = 0; j <= this.skillBackgrounds.Count - 1; j++)
			{
				this.skillBackgrounds[j].gameObject.SetActive(j == num - 1);
			}
		}
		else
		{
			this.selectionText.text = ((this._spiritInventoryComponent.SpiritCount <= 0) ? "ID_UI_FIND_CREW" : "ID_UI_SELECT_CREW");
		}
	}

	// Token: 0x06003696 RID: 13974 RVA: 0x001333E4 File Offset: 0x001315E4
	private void SetSpiritScene(SpiritInstance spirit)
	{
		if (spirit == null)
		{
			this._characterScene.Hide();
		}
		else
		{
			this._characterScene.InitializeFullSpiritPortrait(spirit.Model, true);
			this._characterScene.SetLocator(this.modelLocator);
			if (this.rotateCharacter != null && this._characterScene != null)
			{
				this.rotateCharacter.scene = this._characterScene;
			}
			if (this.statsSlider.AreStatsExpanded)
			{
				this._characterScene.Hide();
			}
			else
			{
				this._characterScene.Show();
			}
		}
	}

	// Token: 0x06003697 RID: 13975 RVA: 0x00133488 File Offset: 0x00131688
	private void AddHighlight()
	{
		if (this.highlightVfx != null)
		{
			return;
		}
		if (this._highlightVfxResource == null)
		{
			this._highlightVfxResource = Assets.Load<GameObject>("Bundles/VFX/FX_SWAT_UI/SW_FX_UI_ButtonSquare_blue");
		}
		this.highlightVfx = (UnityEngine.Object.Instantiate(this._highlightVfxResource, this.upgradeButton.transform.position, this.upgradeButton.transform.rotation) as GameObject);
		this.highlightVfx.transform.parent = this.upgradeButton.transform;
		UIInsert.InsertAtDepth(this.highlightVfx, this.upgradeButton.GetComponentInChildren<UISprite>().depth + 1, false, false, false, false);
	}

	// Token: 0x06003698 RID: 13976 RVA: 0x0013353C File Offset: 0x0013173C
	private void RemoveHighlight()
	{
		if (this.highlightVfx == null)
		{
			return;
		}
		UnityEngine.Object.Destroy(this.highlightVfx);
	}

	// Token: 0x04003F08 RID: 16136
	private const string FIND_CREW_ID = "ID_UI_FIND_CREW";

	// Token: 0x04003F09 RID: 16137
	private const string SELECT_CREW_ID = "ID_UI_SELECT_CREW";

	// Token: 0x04003F0A RID: 16138
	public UISprite typeIcon;

	// Token: 0x04003F0B RID: 16139
	public UISprite backgroundIcon;

	// Token: 0x04003F0C RID: 16140
	public UITextureAsync largeBackgroundIcon;

	// Token: 0x04003F0D RID: 16141
	public UISlider levelBar;

	// Token: 0x04003F0E RID: 16142
	public UILabel nameLabel;

	// Token: 0x04003F0F RID: 16143
	public UILabel maxLevelLabel;

	// Token: 0x04003F10 RID: 16144
	public UILabel levelLabel;

	// Token: 0x04003F11 RID: 16145
	public UILabel currentExpLabel;

	// Token: 0x04003F12 RID: 16146
	public UILabel nextExpLabel;

	// Token: 0x04003F13 RID: 16147
	public UILabel selectionText;

	// Token: 0x04003F14 RID: 16148
	public UILabel blueprintLabel;

	// Token: 0x04003F15 RID: 16149
	public UIButton retireButton;

	// Token: 0x04003F16 RID: 16150
	public UIWidget blueprintBanner;

	// Token: 0x04003F17 RID: 16151
	public GameObject statsContainer;

	// Token: 0x04003F18 RID: 16152
	public GameObject uniqueIcon;

	// Token: 0x04003F19 RID: 16153
	public GameObject skillBackground;

	// Token: 0x04003F1A RID: 16154
	public GameObject upgradeButton;

	// Token: 0x04003F1B RID: 16155
	public UIWidget modelLocator;

	// Token: 0x04003F1C RID: 16156
	public RotateCharacter rotateCharacter;

	// Token: 0x04003F1D RID: 16157
	public CrewStatsPanel statsPanel;

	// Token: 0x04003F1E RID: 16158
	public UISlidingHeroStats statsSlider;

	// Token: 0x04003F1F RID: 16159
	public List<GameObject> selectionDetails;

	// Token: 0x04003F20 RID: 16160
	public UIRarityStars stars;

	// Token: 0x04003F21 RID: 16161
	public List<UISprite> skills;

	// Token: 0x04003F22 RID: 16162
	public List<UISprite> skillBackgrounds;

	// Token: 0x04003F23 RID: 16163
	public UIColorizedStats colorStats;

	// Token: 0x04003F24 RID: 16164
	public UISpiritStatus spiritStatus;

	// Token: 0x04003F25 RID: 16165
	public UINextUpgrade nextUpgrade;

	// Token: 0x04003F26 RID: 16166
	private UIScene _characterScene;

	// Token: 0x04003F27 RID: 16167
	private SpiritModel _evolvingModel;

	// Token: 0x04003F28 RID: 16168
	private TutorialComponent _tutorialComponent;

	// Token: 0x04003F29 RID: 16169
	private GameObject _highlightVfxResource;

	// Token: 0x04003F2A RID: 16170
	private GameObject highlightVfx;

	// Token: 0x04003F2B RID: 16171
	private SpiritInstance _selectedSpirit;

	// Token: 0x04003F2C RID: 16172
	private GearController<SpiritInstance> _selectedController;

	// Token: 0x02000748 RID: 1864
	public enum eCrewBlueprint
	{
		// Token: 0x04003F2E RID: 16174
		Weapon,
		// Token: 0x04003F2F RID: 16175
		Armor
	}
}

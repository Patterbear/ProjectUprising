using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009E6 RID: 2534
public class SpiritItemController : GearController<SpiritInstance>
{
	// Token: 0x17000CA0 RID: 3232
	// (get) Token: 0x06004D47 RID: 19783 RVA: 0x0018CC7C File Offset: 0x0018AE7C
	public override bool IsDraggable
	{
		get
		{
			return base.GearInstance != null && !this.IsBlocked && base.GearInstance.Status != SpiritInstance.eSpiritStatus.InMission && (base.DisplayMode != eGearDisplayMode.ManageSpiritsListScreen || base.GearInstance.Model.canDestroy) && ((base.DisplayMode == eGearDisplayMode.ManageSpiritsListScreen && base.ParentInventory is CrewInventory && (base.ParentInventory as CrewInventory).SelectedSpirit != base.GearInstance) || (base.DisplayMode == eGearDisplayMode.EquipSpiritsListScreen && !base.GearInstance.IsInCurrentSet(this._spiritInventoryComponent)) || base.DisplayMode == eGearDisplayMode.EquipGearScreen || base.DisplayMode == eGearDisplayMode.DragDrop || base.DisplayMode == eGearDisplayMode.PowerUpSpiritsScreen || (base.DisplayMode == eGearDisplayMode.SpiritMissionListScreen && !this._isSelected && !base.GearInstance.IsOnMission));
		}
	}

	// Token: 0x17000CA1 RID: 3233
	// (get) Token: 0x06004D48 RID: 19784 RVA: 0x0018CD80 File Offset: 0x0018AF80
	public override bool IsEquipped
	{
		get
		{
			return base.GearInstance != null && ((base.DisplayMode == eGearDisplayMode.EquipSpiritsListScreen && base.GearInstance.IsInCurrentSet(this._spiritInventoryComponent)) || ((base.DisplayMode == eGearDisplayMode.ManageSpiritsListScreen || base.DisplayMode == eGearDisplayMode.PowerUpSpiritsScreen || base.DisplayMode == eGearDisplayMode.SpiritMissionListScreen) && base.GearInstance.IsInSet(this._spiritInventoryComponent)));
		}
	}

	// Token: 0x17000CA2 RID: 3234
	// (get) Token: 0x06004D49 RID: 19785 RVA: 0x0018CDF8 File Offset: 0x0018AFF8
	public override bool IsGreyedOut
	{
		get
		{
			return base.GearInstance != null && !(base.GearInstance.Model == null) && !(this._spiritInventoryComponent == null) && (this._clickHighlight || (base.DisplayMode == eGearDisplayMode.EquipSpiritsListScreen && base.GearInstance.IsInCurrentSet(this._spiritInventoryComponent) && this._missionOverlay == null) || (base.DisplayMode == eGearDisplayMode.SpiritMissionListScreen && base.GearInstance.IsInSet(this._spiritInventoryComponent) && this._missionOverlay == null));
		}
	}

	// Token: 0x17000CA3 RID: 3235
	// (get) Token: 0x06004D4A RID: 19786 RVA: 0x0018CEAC File Offset: 0x0018B0AC
	public override bool IsHighlighted
	{
		get
		{
			return base.GearInstance != null && (base.IsHighlighted || (base.ParentInventory is CrewInventory && base.GearInstance.IsEqual((base.ParentInventory as CrewInventory).SelectedSpirit)));
		}
	}

	// Token: 0x17000CA4 RID: 3236
	// (get) Token: 0x06004D4B RID: 19787 RVA: 0x0018CF04 File Offset: 0x0018B104
	protected override bool UseDoubleClickDelay
	{
		get
		{
			return base.DisplayMode == eGearDisplayMode.EquipSpiritsListScreen;
		}
	}

	// Token: 0x17000CA5 RID: 3237
	// (get) Token: 0x06004D4C RID: 19788 RVA: 0x0018CF10 File Offset: 0x0018B110
	public string SelectedIconSpriteName
	{
		get
		{
			if (base.DisplayMode == eGearDisplayMode.SpiritMissionListScreen || base.DisplayMode == eGearDisplayMode.SpiritMissionViewScreen)
			{
				return "Icon_HourglassGray";
			}
			return "SWK_Icon_Currency_Gold";
		}
	}

	// Token: 0x17000CA6 RID: 3238
	// (get) Token: 0x06004D4D RID: 19789 RVA: 0x0018CF38 File Offset: 0x0018B138
	public override bool IsBlocked
	{
		get
		{
			if (base.GearInstance == null || base.DisplayMode != eGearDisplayMode.EquipSpiritsListScreen)
			{
				return false;
			}
			SpiritModel model = base.GearInstance.Model;
			if (model.equippableInAutoAttack && CharacterManager.Instance.CurrentCharacter.SpiritsRecord.IsSlotUnlocked(0))
			{
				return false;
			}
			for (eSlotNumber eSlotNumber = eSlotNumber.Mobility; eSlotNumber <= eSlotNumber.Ultimate; eSlotNumber++)
			{
				if (model.EquippableInSlot(eSlotNumber) && CharacterManager.Instance.CurrentCharacter.SpiritsRecord.IsSlotUnlocked((int)eSlotNumber))
				{
					return false;
				}
			}
			return true;
		}
	}

	// Token: 0x17000CA7 RID: 3239
	// (get) Token: 0x06004D4E RID: 19790 RVA: 0x0018CFCC File Offset: 0x0018B1CC
	protected override GearModel Model
	{
		get
		{
			return base.GearInstance.Model;
		}
	}

	// Token: 0x06004D4F RID: 19791 RVA: 0x0018CFDC File Offset: 0x0018B1DC
	public static SpiritItemController Create(GameObject parent)
	{
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/Crew/UI_CrewItem_Container");
		GameObject gameObject2 = NGUITools.AddChild(parent, gameObject);
		Assets.Unload(gameObject);
		return gameObject2.GetComponent<SpiritItemController>();
	}

	// Token: 0x06004D50 RID: 19792 RVA: 0x0018D00C File Offset: 0x0018B20C
	protected override void UpdateGearInstance()
	{
		if (this.uniqueBanner != null)
		{
			bool active = base.GearInstance != null && base.GearInstance.Model.unique;
			this.uniqueBanner.SetActive(active);
		}
		if (this.spiritActiveAbilityVFX != null && this.spiritStrengthHighlight != null)
		{
			this.UpdateSpiritMatchMissionVFX();
		}
		if (this._elementTypeIcon != null)
		{
			this._elementTypeIcon.gameObject.SetActive(true);
		}
		if (this._selectedIcon != null)
		{
			this._selectedIcon.SetActive(false);
			this._selectedIcon.GetComponent<UISprite>().spriteName = this.SelectedIconSpriteName;
		}
		if (base.GearInstance != null)
		{
			if (this.starLabel != null)
			{
				this.starLabel.LiteralText = base.GearInstance.Model.rarity.ToString();
			}
			if (this.spiritTypeLabel != null)
			{
				NGUITools.SetActive(this.spiritTypeLabel.gameObject, base.DisplayMode != eGearDisplayMode.Other && base.DisplayMode != eGearDisplayMode.VictoryScreen && (base.GearInstance.Model.spiritType == SpiritModel.eType.EvoMaterial || base.GearInstance.Model.spiritType == SpiritModel.eType.EnhanceMaterial));
				if (base.GearInstance.Model.spiritType == SpiritModel.eType.EvoMaterial)
				{
					this.spiritTypeLabel.text = "ID_EVO";
				}
				else if (base.GearInstance.Model.spiritType == SpiritModel.eType.EnhanceMaterial)
				{
					this.spiritTypeLabel.text = "ID_POW";
				}
			}
			if (this.backgroundIcon != null)
			{
				this.backgroundIcon.spriteName = base.GearInstance.Model.GetBackgroundIcon();
			}
			if (this.spiritTypeIcon != null)
			{
				this.spiritTypeIcon.spriteName = base.GearInstance.Model.GetTypeIcon();
				this.spiritTypeIcon.color = base.GearInstance.Model.GetAlternativeTypeColor();
			}
			if (base.DisplayMode.IsListScreen())
			{
				SmartScroll component = base.GetComponent<SmartScroll>();
				if (component != null)
				{
					component.OnSetVisible -= base.OnSetVisible;
					component.OnSetVisible += base.OnSetVisible;
				}
			}
			if (this.bottomBar != null)
			{
				if (base.DisplayMode == eGearDisplayMode.BasicIcon || base.DisplayMode == eGearDisplayMode.PowerUpSpiritsScreen)
				{
					this.bottomBar.SetActive(false);
				}
				else
				{
					this.bottomBar.SetActive(true);
				}
			}
			if (CharacterManager.Instance.CurrentCharacter.SpiritsRecord.IsSpiritNew(base.GearInstance) && base.DisplayMode != eGearDisplayMode.GachaReveal)
			{
				if (this._newFlag == null)
				{
					GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_NewBanner_Container");
					this._newFlag = NGUITools.AddChild(base.gameObject, gameObject);
					Assets.Unload(gameObject);
				}
				this._newFlag.SetActive(true);
			}
			else if (this._newFlag != null)
			{
				UnityEngine.Object.Destroy(this._newFlag);
			}
			this.UpdateLevelLabel();
			int num = Array.IndexOf<SpiritInstance>(this._spiritInventoryComponent.GetActiveSpirits(), base.GearInstance);
			if (num == 0)
			{
				this.OnAutoAttackSpiritActivated(base.GearInstance);
			}
			else if (num > 0)
			{
				this.OnSpiritActivated(base.GearInstance, (eSlotNumber)num);
			}
			if (this.stars != null)
			{
				this.stars.SetSpirit(base.GearInstance.Model);
			}
		}
		else
		{
			DebugSystem.LogError("Spirit is Null!");
		}
		this.UpdateSpiritSorting(this._sortType, true);
		this.CheckSpiritMissionOverlay();
		base.UpdateIconStatus();
	}

	// Token: 0x06004D51 RID: 19793 RVA: 0x0018D3F0 File Offset: 0x0018B5F0
	public void OnDisable()
	{
		if (this._clickHighlight)
		{
			this.ShowClickFeedback(false);
		}
		this._spiritInventoryComponent.SpiritActivatedEvent -= this.OnSpiritActivated;
		this._spiritInventoryComponent.SpiritDeactivatedEvent -= this.OnSpiritDeactivated;
		this._spiritInventoryComponent.AutoAttackSpiritActivatedEvent -= this.OnAutoAttackSpiritActivated;
		this._spiritInventoryComponent.AutoAttackSpiritDeactivatedEvent -= this.OnAutoAttackSpiritDeactivated;
		this._spiritInventoryComponent.SpiritSetSwitchedEvent -= this.OnSpiritSetChanged;
		this._spiritInventoryComponent.SpiritPowerUpEvent -= this.OnSpiritUpdate;
		if (base.ParentInventory != null)
		{
			FusionDragDropInventory<SpiritInstance> parentInventory = base.ParentInventory;
			parentInventory.onSortTypeChanged = (System.Action<FusionDragDropInventory.eSortType>)Delegate.Remove(parentInventory.onSortTypeChanged, new System.Action<FusionDragDropInventory.eSortType>(this.OnSpiritSortingChanged));
		}
	}

	// Token: 0x06004D52 RID: 19794 RVA: 0x0018D4D4 File Offset: 0x0018B6D4
	public override void OnTooltipped(ITooltipController tooltip)
	{
		base.OnTooltipped(tooltip);
		this.MarkAsNotNew();
	}

	// Token: 0x06004D53 RID: 19795 RVA: 0x0018D4E4 File Offset: 0x0018B6E4
	protected override void OnSelected(bool isSelected)
	{
		EventManager.instance.Raise(new OnSpiritSelectedEvent(base.GearInstance, isSelected, base.gameObject));
		this.MarkAsNotNew();
	}

	// Token: 0x06004D54 RID: 19796 RVA: 0x0018D514 File Offset: 0x0018B714
	protected override void SetEquippedStatus(bool equipped)
	{
		if (this._equippedIcon != null)
		{
			this._equippedIcon.SetActive(equipped && !this._isSelected && this._missionOverlay == null);
		}
	}

	// Token: 0x06004D55 RID: 19797 RVA: 0x0018D560 File Offset: 0x0018B760
	public void MarkAsNotNew()
	{
		CharacterManager.Instance.CurrentCharacter.SpiritsRecord.MarkSpiritAsNotNew(base.GearInstance);
		if (this._newFlag != null)
		{
			this._newFlag.SetActive(false);
		}
	}

	// Token: 0x06004D56 RID: 19798 RVA: 0x0018D5A4 File Offset: 0x0018B7A4
	protected void OnEnable()
	{
		this._spiritInventoryComponent.SpiritActivatedEvent += this.OnSpiritActivated;
		this._spiritInventoryComponent.SpiritDeactivatedEvent += this.OnSpiritDeactivated;
		this._spiritInventoryComponent.AutoAttackSpiritActivatedEvent += this.OnAutoAttackSpiritActivated;
		this._spiritInventoryComponent.AutoAttackSpiritDeactivatedEvent += this.OnAutoAttackSpiritDeactivated;
		this._spiritInventoryComponent.SpiritSetSwitchedEvent += this.OnSpiritSetChanged;
		this._spiritInventoryComponent.SpiritPowerUpEvent += this.OnSpiritUpdate;
		if (base.ParentInventory != null && base.GearInstance != null)
		{
			this.UpdateSpiritSorting(base.ParentInventory.SortType, true);
			FusionDragDropInventory<SpiritInstance> parentInventory = base.ParentInventory;
			parentInventory.onSortTypeChanged = (System.Action<FusionDragDropInventory.eSortType>)Delegate.Combine(parentInventory.onSortTypeChanged, new System.Action<FusionDragDropInventory.eSortType>(this.OnSpiritSortingChanged));
		}
	}

	// Token: 0x06004D57 RID: 19799 RVA: 0x0018D690 File Offset: 0x0018B890
	private void OnSpiritSortingChanged(FusionDragDropInventory.eSortType newSortingType)
	{
		this.UpdateSpiritSorting(newSortingType, false);
	}

	// Token: 0x06004D58 RID: 19800 RVA: 0x0018D69C File Offset: 0x0018B89C
	private void UpdateSpiritSorting(FusionDragDropInventory.eSortType newSortingType, bool force = false)
	{
		if (base.DisplayMode == eGearDisplayMode.EquipGearScreen)
		{
			newSortingType = FusionDragDropInventory.eSortType.SpiritCost;
		}
		else if (base.DisplayMode != eGearDisplayMode.EquipSpiritsListScreen && base.DisplayMode != eGearDisplayMode.ManageSpiritsListScreen)
		{
			newSortingType = FusionDragDropInventory.eSortType.Level;
		}
		if (this._sortType == newSortingType && !force)
		{
			return;
		}
		this._sortType = newSortingType;
		this.UpdateLevelLabel();
		int num = -1;
		if (this.infoLabel != null)
		{
			NGUITools.SetActive(this.infoLabel.gameObject, this._sortType == FusionDragDropInventory.eSortType.Rarity || this._sortType == FusionDragDropInventory.eSortType.AbilityPower || this._sortType == FusionDragDropInventory.eSortType.FeedPower || this._sortType == FusionDragDropInventory.eSortType.SpiritCost);
			switch (this._sortType)
			{
			case FusionDragDropInventory.eSortType.AbilityPower:
				num = Mathf.RoundToInt(base.GearInstance.GetAbilityPowerRating());
				this.infoLabel.color = base.GearInstance.Model.element.GetColor();
				break;
			case FusionDragDropInventory.eSortType.FeedPower:
				num = base.GearInstance.GetSacrificeXPValue(null);
				this.infoLabel.color = new Color(0.97f, 0.68f, 0f);
				break;
			case FusionDragDropInventory.eSortType.Element:
				this._elementTypeIcon.spriteName = base.GearInstance.Model.element.GetSpriteName();
				this._elementTypeIcon.color = Color.white;
				break;
			case FusionDragDropInventory.eSortType.SpiritCost:
				num = base.GearInstance.Model.cost;
				this.infoLabel.color = new Color(0.33f, 0.81f, 0.96f);
				break;
			}
			NGUITools.SetActive(this.infoLabel.gameObject, num >= 0);
			NGUITools.SetActive(this._elementTypeIcon.gameObject, num < 0);
			if (num >= 0)
			{
				string literalText = (num >= 1000) ? string.Format("{0}K", num / 1000) : num.ToString();
				this.infoLabel.LiteralText = literalText;
			}
		}
		if (this._elementTypeIcon != null && this._sortType != FusionDragDropInventory.eSortType.Element && num < 0)
		{
			string typeIcon = base.GearInstance.Model.GetTypeIcon();
			if (string.IsNullOrEmpty(typeIcon))
			{
				this._elementTypeIcon.gameObject.SetActive(false);
			}
			else
			{
				this._elementTypeIcon.spriteName = base.GearInstance.Model.GetTypeIcon();
				this._elementTypeIcon.color = base.GearInstance.Model.GetTypeColor();
			}
		}
		if (this.gestureIcon != null)
		{
			this.gestureIcon.spriteName = base.GearInstance.Model.GetGestureIcon();
			this.gestureIcon.color = base.GearInstance.Model.element.GetColor();
		}
	}

	// Token: 0x06004D59 RID: 19801 RVA: 0x0018D9A4 File Offset: 0x0018BBA4
	private void OnAutoAttackSpiritActivated(SpiritInstance instance)
	{
		if (instance == base.GearInstance)
		{
			this._currentSlotIndex = 0;
			base.UpdateIconStatus();
		}
	}

	// Token: 0x06004D5A RID: 19802 RVA: 0x0018D9C0 File Offset: 0x0018BBC0
	private void OnAutoAttackSpiritDeactivated()
	{
		if (this._currentSlotIndex == 0)
		{
			this._currentSlotIndex = -1;
			base.UpdateIconStatus();
		}
	}

	// Token: 0x06004D5B RID: 19803 RVA: 0x0018D9DC File Offset: 0x0018BBDC
	private void OnSpiritActivated(SpiritInstance instance, eSlotNumber slot)
	{
		if (instance == base.GearInstance && slot != eSlotNumber.None)
		{
			this._currentSlotIndex = (int)slot;
			base.UpdateIconStatus();
		}
	}

	// Token: 0x06004D5C RID: 19804 RVA: 0x0018DA00 File Offset: 0x0018BC00
	private void OnSpiritDeactivated(eSlotNumber slot)
	{
		if (slot != eSlotNumber.None && this._currentSlotIndex == (int)slot)
		{
			this._currentSlotIndex = -1;
			base.UpdateIconStatus();
		}
	}

	// Token: 0x06004D5D RID: 19805 RVA: 0x0018DA24 File Offset: 0x0018BC24
	private void OnSpiritUpdate(SpiritInstance instance, SpiritInstance oldSpirit)
	{
		if (instance.UID == base.GearInstance.UID)
		{
			base.SetGearInstance(base.DisplayMode, instance);
		}
	}

	// Token: 0x06004D5E RID: 19806 RVA: 0x0018DA54 File Offset: 0x0018BC54
	private void UpdateLevelLabel()
	{
		if (base.GearInstance != null && base.GearInstance.Model != null && this._levelLabel != null)
		{
			NGUITools.SetActive(this.maxBanner.gameObject, false);
			if (base.DisplayMode == eGearDisplayMode.Other || base.DisplayMode == eGearDisplayMode.CalendarReward)
			{
				NGUITools.SetActive(this._levelLabel.gameObject, false);
			}
			else
			{
				NGUITools.SetActive(this._levelLabel.gameObject, true);
				if (base.GearInstance.Level >= base.GearInstance.Model.maxLevel)
				{
					if (this.maxBanner != null)
					{
						NGUITools.SetActive(this.maxBanner.gameObject, true);
						NGUITools.SetActive(this._levelLabel.gameObject, false);
						if (this.maxBanner.activeInHierarchy && this.maxBannerSprite != null)
						{
							this.maxBannerSprite.color = GlobalUIData.Instance.GetMaxLabelColor(base.GearInstance);
						}
					}
					else
					{
						this._levelLabel.text = "ID_UI_MAX";
					}
				}
				else
				{
					this._levelLabel.SetFormattedText("ID_UI_SPIRIT_LEVEL", new object[]
					{
						base.GearInstance.Level.ToString()
					});
				}
			}
		}
	}

	// Token: 0x06004D5F RID: 19807 RVA: 0x0018DBBC File Offset: 0x0018BDBC
	private void OnSpiritSetChanged()
	{
		base.UpdateIconStatus();
	}

	// Token: 0x06004D60 RID: 19808 RVA: 0x0018DBC4 File Offset: 0x0018BDC4
	public override void SetSelected(bool isSelected)
	{
		base.SetSelected(isSelected);
		base.UpdateIconStatus();
		this.UpdateSpiritMatchMissionVFX();
	}

	// Token: 0x06004D61 RID: 19809 RVA: 0x0018DBDC File Offset: 0x0018BDDC
	protected override void ShowClickFeedback(bool show)
	{
		if (base.DisplayMode == eGearDisplayMode.EquipSpiritsListScreen)
		{
			this._clickHighlight = show;
			base.UpdateIconStatus();
		}
	}

	// Token: 0x06004D62 RID: 19810 RVA: 0x0018DBF8 File Offset: 0x0018BDF8
	private void CheckSpiritMissionOverlay()
	{
		FusionMission currentMission = base.GearInstance.GetCurrentMission();
		if (currentMission != null)
		{
			this._missionOverlay = base.GetComponentInChildren<SpiritMissionSpiritOverlayUIComponent>();
			if (this._missionOverlay == null)
			{
				GameObject gameObject = (GameObject)this.missionOverlayPrefab.Value;
				this._missionOverlay = NGUITools.AddChild(base.gameObject, gameObject).GetComponent<SpiritMissionSpiritOverlayUIComponent>();
				Assets.Unload(gameObject);
			}
			this._missionOverlay.SetMission(currentMission);
			if (this._levelLabel != null)
			{
				this._levelLabel.gameObject.SetActive(false);
			}
			if (this._elementTypeIcon != null)
			{
				this._elementTypeIcon.gameObject.SetActive(false);
			}
			if (this.spiritTypeLabel != null)
			{
				this.spiritTypeLabel.gameObject.SetActive(false);
			}
			if (this.infoLabel != null)
			{
				this.infoLabel.gameObject.SetActive(false);
			}
		}
		else if (this._missionOverlay != null)
		{
			UnityEngine.Object.Destroy(this._missionOverlay.gameObject);
			this._missionOverlay = null;
		}
	}

	// Token: 0x06004D63 RID: 19811 RVA: 0x0018DD24 File Offset: 0x0018BF24
	public void UpdateSpiritMatchMissionVFX()
	{
		bool active = !this._isSelected && this.showVFX && !base.GearInstance.IsOnMission && !base.GearInstance.Missing;
		this.spiritActiveAbilityVFX.SetActive(active);
		bool active2 = !this._isSelected && this.showHighlight && !base.GearInstance.IsOnMission && !base.GearInstance.Missing;
		this.spiritStrengthHighlight.SetActive(active2);
	}

	// Token: 0x040051B9 RID: 20921
	public UILabel _levelLabel;

	// Token: 0x040051BA RID: 20922
	public UISprite _elementTypeIcon;

	// Token: 0x040051BB RID: 20923
	public UISprite _oversizeFrame;

	// Token: 0x040051BC RID: 20924
	public UILabel spiritTypeLabel;

	// Token: 0x040051BD RID: 20925
	public UILabel infoLabel;

	// Token: 0x040051BE RID: 20926
	public UISprite gestureIcon;

	// Token: 0x040051BF RID: 20927
	public GameObject bottomBar;

	// Token: 0x040051C0 RID: 20928
	public SpiritItemStars stars;

	// Token: 0x040051C1 RID: 20929
	public GameObject uniqueBanner;

	// Token: 0x040051C2 RID: 20930
	public GameObject maxBanner;

	// Token: 0x040051C3 RID: 20931
	public UISprite maxBannerSprite;

	// Token: 0x040051C4 RID: 20932
	public UISprite backgroundIcon;

	// Token: 0x040051C5 RID: 20933
	public UISprite spiritTypeIcon;

	// Token: 0x040051C6 RID: 20934
	public UILabel starLabel;

	// Token: 0x040051C7 RID: 20935
	public ResourcesReference missionOverlayPrefab;

	// Token: 0x040051C8 RID: 20936
	public GameObject spiritActiveAbilityVFX;

	// Token: 0x040051C9 RID: 20937
	public GameObject spiritStrengthHighlight;

	// Token: 0x040051CA RID: 20938
	[HideInInspector]
	public bool showVFX;

	// Token: 0x040051CB RID: 20939
	[HideInInspector]
	public bool showHighlight;

	// Token: 0x040051CC RID: 20940
	private FusionDragDropInventory.eSortType _sortType = FusionDragDropInventory.eSortType.Level;

	// Token: 0x040051CD RID: 20941
	private SpiritMissionSpiritOverlayUIComponent _missionOverlay;

	// Token: 0x040051CE RID: 20942
	private bool _clickHighlight;

	// Token: 0x040051CF RID: 20943
	private GameObject _newFlag;

	// Token: 0x040051D0 RID: 20944
	private int _currentSlotIndex = -1;
}

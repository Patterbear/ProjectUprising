using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020009D5 RID: 2517
public class InventoryEquipSlotsController : SlotGroupController<ItemInstance>
{
	// Token: 0x06004CBC RID: 19644 RVA: 0x0018AB8C File Offset: 0x00188D8C
	protected override void Awake()
	{
		base.Awake();
		if (this._record != null)
		{
			this._record.EquipmentRecord.ItemEquippedEvent += this.OnItemEquipped;
			this._record.EquipmentRecord.ItemSetChangedEvent += this.OnItemSetChanged;
		}
		this._itemInventoryComponent.ItemEvolveEvent += this.OnItemEvolve;
		this._itemInventoryComponent.ItemPowerUpEvent += this.OnItemPowerUp;
		NGUITools.SetActive(this.showVanityContainer, CharacterManager.Instance.CurrentCharacter.CustomizationRecord.vanitySet != null);
		this.UpdateAppearance();
		base.MainDisplayMode = eGearDisplayMode.EquipGearScreen;
	}

	// Token: 0x06004CBD RID: 19645 RVA: 0x0018AC44 File Offset: 0x00188E44
	private void OnDestroy()
	{
		if (this._record != null)
		{
			this._record.EquipmentRecord.ItemEquippedEvent -= this.OnItemEquipped;
			this._record.EquipmentRecord.ItemSetChangedEvent -= this.OnItemSetChanged;
		}
		if (this._itemInventoryComponent)
		{
			this._itemInventoryComponent.ItemEvolveEvent -= this.OnItemEvolve;
			this._itemInventoryComponent.ItemPowerUpEvent -= this.OnItemPowerUp;
		}
	}

	// Token: 0x06004CBE RID: 19646 RVA: 0x0018ACD4 File Offset: 0x00188ED4
	private void Start()
	{
		this.UpdateSlots();
		this.UpdateInventory();
		this.UpdateHelmAndBackpackButtons();
	}

	// Token: 0x06004CBF RID: 19647 RVA: 0x0018ACE8 File Offset: 0x00188EE8
	private void OnItemEvolve(ItemInstance newItem)
	{
		this.UpdateSlots();
	}

	// Token: 0x06004CC0 RID: 19648 RVA: 0x0018ACF0 File Offset: 0x00188EF0
	private void OnItemPowerUp(ItemInstance newItem)
	{
		base.RefreshSlots();
	}

	// Token: 0x06004CC1 RID: 19649 RVA: 0x0018ACF8 File Offset: 0x00188EF8
	private void OnItemStateChange(ItemInstance newItem)
	{
		this.UpdateSlots();
		base.RefreshSlots();
	}

	// Token: 0x06004CC2 RID: 19650 RVA: 0x0018AD08 File Offset: 0x00188F08
	private void OnItemEquipped(eItemSlot slot, ItemInstance item)
	{
		this.UpdateSlots();
		this.UpdateHelmAndBackpackButtons();
	}

	// Token: 0x06004CC3 RID: 19651 RVA: 0x0018AD18 File Offset: 0x00188F18
	private void OnItemSetChanged()
	{
		this.UpdateSlots();
		this.UpdateHelmAndBackpackButtons();
		this.UpdateLabels();
	}

	// Token: 0x06004CC4 RID: 19652 RVA: 0x0018AD2C File Offset: 0x00188F2C
	public void ToggleShowHelmet()
	{
		CharacterRecordEntryCustomization customizationRecord = this._record.CustomizationRecord;
		customizationRecord.SetHideHelm(!customizationRecord.GetHelmHidden());
		this.UpdateSlots();
		this.UpdateHelmAndBackpackButtons();
	}

	// Token: 0x06004CC5 RID: 19653 RVA: 0x0018AD60 File Offset: 0x00188F60
	public void ToggleShowBackpack()
	{
		CharacterRecordEntryCustomization customizationRecord = this._record.CustomizationRecord;
		customizationRecord.SetHideBackpack(!customizationRecord.GetHideBackpack());
		this.UpdateSlots();
		this.UpdateHelmAndBackpackButtons();
	}

	// Token: 0x06004CC6 RID: 19654 RVA: 0x0018AD94 File Offset: 0x00188F94
	public void UpdateInventory()
	{
		this.UpdateLabels();
	}

	// Token: 0x06004CC7 RID: 19655 RVA: 0x0018AD9C File Offset: 0x00188F9C
	public void UpdateLabels()
	{
		if (this.setTitleLabel != null)
		{
			this.setTitleLabel.SetFormattedText("ID_UI_GEAR_SET", new object[]
			{
				this._record.EquipmentRecord.currentItemSet + 1
			});
		}
		if (this.nameLabel && this.levelLabel)
		{
			this.nameLabel.LiteralText = this._record.GeneralRecord.name;
			this.levelLabel.SetLiteralText(this._record.GeneralRecord.level.ToString());
		}
		if (this._itemInventoryComponent != null && this.powerLabel)
		{
			IBasicPlayerStats stats = PlayerManager.LocalPlayerController().Stats;
			this.powerLabel.SetLiteralText(MetaPowerCalculator.GetMetaPower(stats).ToString());
		}
		else if (this.powerLabel)
		{
			IBasicPlayerStats stats2 = new RemotePlayerStats(this._record);
			List<AbilityModel> list = ArrayUtils.Map<SpiritInstance, AbilityModel>(this._record.SpiritsRecord.GetSpiritSet(this._record.SpiritsRecord.currentSpiritSet).GetSpiritList(), (SpiritInstance si) => si.Model.GetAbility(this._record.GeneralRecord.characterClass));
			SpiritInstance spirit = this._record.SpiritsRecord.GetSpiritSet(this._record.SpiritsRecord.currentSpiritSet).GetSpirit(0);
			eElement value = (spirit == null) ? eElement.None : spirit.Model.element;
			this.powerLabel.SetLiteralText((MetaPowerCalculator.GetOffense(stats2, null, new eElement?(value), list.ToArray()) + MetaPowerCalculator.GetDefense(stats2, eDamageType.None, false)).ToString());
		}
	}

	// Token: 0x06004CC8 RID: 19656 RVA: 0x0018AF60 File Offset: 0x00189160
	public override void HandleDrop(FusionDragDropItem dropped)
	{
		if (InventoryUIController.inventoryInstance != null)
		{
			InventoryItemController component = dropped.originalGearController.gameObject.GetComponent<InventoryItemController>();
			InventoryUIController.inventoryInstance.HandleSelect(component);
		}
	}

	// Token: 0x06004CC9 RID: 19657 RVA: 0x0018AF9C File Offset: 0x0018919C
	protected override ItemInstance[] GetSlotContents()
	{
		eInventoryEquipSlotType[] array = Enum.GetValues(typeof(eInventoryEquipSlotType)) as eInventoryEquipSlotType[];
		ItemInstance[] array2 = new ItemInstance[array.Length];
		ItemSet currentItemSet = this._record.EquipmentRecord.GetCurrentItemSet();
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i] = currentItemSet.GetItem((int)((eInventoryEquipSlotType)i).GetEquipmentSlotEquivalent());
		}
		return array2;
	}

	// Token: 0x06004CCA RID: 19658 RVA: 0x0018AFFC File Offset: 0x001891FC
	public void UpdateState()
	{
		if (this.heroStats != null)
		{
			IBasicPlayerStats stats = PlayerManager.LocalPlayerController().Stats;
			if (this._record.Id != CharacterManager.Instance.CurrentCharacter.Id)
			{
				stats = new RemotePlayerStats(this._record);
			}
			this.heroStats.SetStatSource(this._record.GeneralRecord, stats);
		}
		this.UpdateLabels();
		this.UpdateSlots();
	}

	// Token: 0x06004CCB RID: 19659 RVA: 0x0018B074 File Offset: 0x00189274
	public void OnLeftArrowClick()
	{
		this._record.EquipmentRecord.SwitchItemSet(true);
		this.UpdateState();
		this.UpdateAppearance();
	}

	// Token: 0x06004CCC RID: 19660 RVA: 0x0018B094 File Offset: 0x00189294
	public void OnRightArrowClick()
	{
		this._record.EquipmentRecord.SwitchItemSet(false);
		this.UpdateState();
		this.UpdateAppearance();
	}

	// Token: 0x06004CCD RID: 19661 RVA: 0x0018B0B4 File Offset: 0x001892B4
	public void ToggleAppearance()
	{
		CharacterManager.Instance.CurrentCharacter.CustomizationRecord.SetShowVanity(!CharacterManager.Instance.CurrentCharacter.CustomizationRecord.GetShowVanity());
		this.UpdateAppearance();
	}

	// Token: 0x06004CCE RID: 19662 RVA: 0x0018B0F4 File Offset: 0x001892F4
	private void UpdateAppearance()
	{
		NGUITools.SetActive(this.showVanityCheckmark, CharacterManager.Instance.CurrentCharacter.CustomizationRecord.GetShowVanity());
	}

	// Token: 0x06004CCF RID: 19663 RVA: 0x0018B120 File Offset: 0x00189320
	private void UpdateHelmAndBackpackButtons()
	{
		CharacterRecordEntryCustomization customizationRecord = this._record.CustomizationRecord;
		if (this.showHelmetSprite != null)
		{
			this.showHelmetSprite.transform.parent.gameObject.SetActive(this._record.EquipmentRecord.GetEquippedItemBySlot(eItemSlot.Helm) != null);
			this.showHelmetSprite.color = ((!customizationRecord.GetHelmHidden()) ? GlobalUIData.Instance.showHelmetButtonColor : GlobalUIData.Instance.hideHelmetButtonColor);
		}
		if (this.showBackpackSprite != null)
		{
			this.showBackpackSprite.transform.parent.gameObject.SetActive(this._record.EquipmentRecord.GetEquippedItemBySlot(eItemSlot.Utility) != null);
			this.showBackpackSprite.color = ((!customizationRecord.GetHideBackpack()) ? GlobalUIData.Instance.showHelmetButtonColor : GlobalUIData.Instance.hideHelmetButtonColor);
		}
	}

	// Token: 0x0400515F RID: 20831
	public UILabel setTitleLabel;

	// Token: 0x04005160 RID: 20832
	public bool shouldPlayEquipAnimations = true;

	// Token: 0x04005161 RID: 20833
	public HeroStatsUIController heroStats;

	// Token: 0x04005162 RID: 20834
	public UILabel nameLabel;

	// Token: 0x04005163 RID: 20835
	public UILabel levelLabel;

	// Token: 0x04005164 RID: 20836
	public UILabel powerLabel;

	// Token: 0x04005165 RID: 20837
	public UISprite showHelmetSprite;

	// Token: 0x04005166 RID: 20838
	public UISprite showBackpackSprite;

	// Token: 0x04005167 RID: 20839
	public Transform characterModelPositionTarget;

	// Token: 0x04005168 RID: 20840
	public GameObject showVanityContainer;

	// Token: 0x04005169 RID: 20841
	public GameObject showVanityCheckmark;
}

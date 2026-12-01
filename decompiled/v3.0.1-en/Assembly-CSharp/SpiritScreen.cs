using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009E9 RID: 2537
public abstract class SpiritScreen : FusionDragDropInventory<SpiritInstance>
{
	// Token: 0x06004D75 RID: 19829 RVA: 0x0018E098 File Offset: 0x0018C298
	public override void UpdateInventory()
	{
		base.UpdateInventory();
		this.UpdateCostSlider();
		base.UpdateNumLabel();
	}

	// Token: 0x06004D76 RID: 19830 RVA: 0x0018E0AC File Offset: 0x0018C2AC
	public virtual void OnSellBtnClick()
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter != null)
		{
			if (!GameStateManager.Instance.IsInHostileDungeon)
			{
				currentCharacter.SpiritsRecord.Update(null, false);
			}
			UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_SpiritManagement_Container", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
		}
	}

	// Token: 0x06004D77 RID: 19831 RVA: 0x0018E100 File Offset: 0x0018C300
	protected override void BuyEmptySlots()
	{
		this._spiritInventoryComponent.BuySpiritSlots(new Action<eResponseCode, int, int>(base.BuyMoreSlotsCallback));
	}

	// Token: 0x06004D78 RID: 19832 RVA: 0x0018E11C File Offset: 0x0018C31C
	protected override void OnSortTypeChanged()
	{
		base.OnSortTypeChanged();
		SpiritScreen._spiritScreenSortType = base.SortType;
		SpiritScreen._spiritScreenSortUp = base.SortUp;
	}

	// Token: 0x06004D79 RID: 19833 RVA: 0x0018E13C File Offset: 0x0018C33C
	protected override List<SpiritInstance> GetGearInventory()
	{
		return this._spiritInventoryComponent.GetMutableSpiritInventory();
	}

	// Token: 0x06004D7A RID: 19834 RVA: 0x0018E14C File Offset: 0x0018C34C
	protected override int GetGearInventoryCount(bool filtered = false)
	{
		if (filtered)
		{
			return this.GetGearInventory().FindAll(this.GetFilterPredicate()).Count;
		}
		return this._spiritInventoryComponent.GetSpiritInventoryCount();
	}

	// Token: 0x06004D7B RID: 19835 RVA: 0x0018E184 File Offset: 0x0018C384
	protected override int GetMaxGearAmount()
	{
		return this._spiritInventoryComponent.MaxSpirits;
	}

	// Token: 0x06004D7C RID: 19836 RVA: 0x0018E194 File Offset: 0x0018C394
	protected override IComparer<SpiritInstance> GetComparer()
	{
		return new SpiritComparer(this);
	}

	// Token: 0x06004D7D RID: 19837 RVA: 0x0018E19C File Offset: 0x0018C39C
	protected override void Awake()
	{
		base.Awake();
		this._spiritInventoryComponent.SpiritInventoryChangedEvent += base.ForceUpdateInventory;
		this._spiritInventoryComponent.SpiritSetSwitchedEvent += this.OnSpiritSetSwitched;
		this._spiritInventoryComponent.SpiritInventoryChangedEvent += this.OnSpiritInventoryChanged;
		this._spiritInventoryComponent.SpiritActivatedEvent += this.OnSpiritActivated;
		this._spiritInventoryComponent.AutoAttackSpiritActivatedEvent += this.OnSpiritActivated;
		this._spiritInventoryComponent.SpiritDeactivatedEvent += this.OnSpiritDeactivated;
		this._spiritInventoryComponent.AutoAttackSpiritDeactivatedEvent += this.OnSpiritInventoryChanged;
		SpiritScreen._spiritScreenSortType = base.SortType;
		SpiritScreen._spiritScreenSortUp = base.SortUp;
	}

	// Token: 0x06004D7E RID: 19838 RVA: 0x0018E268 File Offset: 0x0018C468
	protected override void OnDestroy()
	{
		if (this._spiritInventoryComponent != null)
		{
			this._spiritInventoryComponent.SpiritInventoryChangedEvent -= base.ForceUpdateInventory;
			this._spiritInventoryComponent.SpiritSetSwitchedEvent -= this.OnSpiritSetSwitched;
			this._spiritInventoryComponent.SpiritInventoryChangedEvent -= this.OnSpiritInventoryChanged;
			this._spiritInventoryComponent.SpiritActivatedEvent -= this.OnSpiritActivated;
			this._spiritInventoryComponent.AutoAttackSpiritActivatedEvent -= this.OnSpiritActivated;
			this._spiritInventoryComponent.SpiritDeactivatedEvent -= this.OnSpiritDeactivated;
			this._spiritInventoryComponent.AutoAttackSpiritDeactivatedEvent -= this.OnSpiritInventoryChanged;
		}
		base.OnDestroy();
	}

	// Token: 0x06004D7F RID: 19839 RVA: 0x0018E330 File Offset: 0x0018C530
	protected void OnSpiritSetSwitched()
	{
		this.UpdateCostSlider();
		this.UpdateInventory();
	}

	// Token: 0x06004D80 RID: 19840 RVA: 0x0018E340 File Offset: 0x0018C540
	protected void OnSpiritInventoryChanged()
	{
		this.UpdateCostSlider();
	}

	// Token: 0x06004D81 RID: 19841 RVA: 0x0018E348 File Offset: 0x0018C548
	protected void OnSpiritActivated(SpiritInstance spirit)
	{
		this.UpdateCostSlider();
	}

	// Token: 0x06004D82 RID: 19842 RVA: 0x0018E350 File Offset: 0x0018C550
	protected void OnSpiritActivated(SpiritInstance spirit, eSlotNumber slot)
	{
		this.UpdateCostSlider();
	}

	// Token: 0x06004D83 RID: 19843 RVA: 0x0018E358 File Offset: 0x0018C558
	protected void OnSpiritDeactivated(eSlotNumber slot)
	{
		this.UpdateCostSlider();
	}

	// Token: 0x06004D84 RID: 19844 RVA: 0x0018E360 File Offset: 0x0018C560
	protected void UpdateCostSlider()
	{
		if (this.spiritCostSlider != null)
		{
			this.spiritCostSlider.value = (float)this._spiritInventoryComponent.SpiritCost / (float)this._spiritInventoryComponent.MaxSpiritCost;
		}
		if (this.spiritCostSliderLabel != null)
		{
			this.spiritCostSliderLabel.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				this._spiritInventoryComponent.SpiritCost,
				this._spiritInventoryComponent.MaxSpiritCost
			});
		}
	}

	// Token: 0x040051D5 RID: 20949
	protected static FusionDragDropInventory.eSortType _spiritScreenSortType = FusionDragDropInventory.eSortType.Rarity;

	// Token: 0x040051D6 RID: 20950
	protected static bool _spiritScreenSortUp;

	// Token: 0x040051D7 RID: 20951
	public UISlider spiritCostSlider;

	// Token: 0x040051D8 RID: 20952
	public UILabel spiritCostSliderLabel;

	// Token: 0x040051D9 RID: 20953
	public GameObject filterBar;

	// Token: 0x040051DA RID: 20954
	public UILabel filterNameLabel;
}

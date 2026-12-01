using System;
using System.Collections.Generic;

// Token: 0x020009E8 RID: 2536
public class SpiritManagementController : FusionDragDropInventoryManagement<SpiritInstance>
{
	// Token: 0x17000CA8 RID: 3240
	// (get) Token: 0x06004D67 RID: 19815 RVA: 0x0018DF70 File Offset: 0x0018C170
	protected override uint[] ExposedFilters
	{
		get
		{
			return this.sellFilters;
		}
	}

	// Token: 0x17000CA9 RID: 3241
	// (get) Token: 0x06004D68 RID: 19816 RVA: 0x0018DF78 File Offset: 0x0018C178
	protected override bool IsCurrentlySelling
	{
		get
		{
			return this._spiritInventoryComponent.IsSelling;
		}
	}

	// Token: 0x06004D69 RID: 19817 RVA: 0x0018DF88 File Offset: 0x0018C188
	protected override void Awake()
	{
		base.SetFilterType((FusionDragDropInventory.eGlobalFilters)2147483648U, true);
		base.Awake();
		this._spiritInventoryComponent.SpiritInventoryChangedEvent += base.ForceUpdateInventory;
		EventManager.instance.AddListener<SellSpiritEvent>(new EventManager.EventDelegate<SellSpiritEvent>(this.OnSpiritSold), 0);
	}

	// Token: 0x06004D6A RID: 19818 RVA: 0x0018DFDC File Offset: 0x0018C1DC
	protected override void OnDestroy()
	{
		base.OnDestroy();
		this._spiritInventoryComponent.SpiritInventoryChangedEvent -= base.ForceUpdateInventory;
		EventManager.instance.RemoveListener<SellSpiritEvent>(new EventManager.EventDelegate<SellSpiritEvent>(this.OnSpiritSold));
	}

	// Token: 0x06004D6B RID: 19819 RVA: 0x0018E01C File Offset: 0x0018C21C
	protected override int GetMinRarityForConfirmation()
	{
		return GlobalUIData.Instance.minCrewRarityToConfirmSellSalvage;
	}

	// Token: 0x06004D6C RID: 19820 RVA: 0x0018E028 File Offset: 0x0018C228
	protected override InventorySellSalvage.eInventoryManagement GetInventoryManagementType()
	{
		return InventorySellSalvage.eInventoryManagement.RetireCrew;
	}

	// Token: 0x06004D6D RID: 19821 RVA: 0x0018E02C File Offset: 0x0018C22C
	protected override void SellGear(Action<bool> onComplete)
	{
		this._spiritInventoryComponent.SellSpirits(base.SelectedGear, onComplete);
	}

	// Token: 0x06004D6E RID: 19822 RVA: 0x0018E040 File Offset: 0x0018C240
	protected override List<SpiritInstance> GetGearInventory()
	{
		return this._spiritInventoryComponent.GetCurrentSpiritInventory();
	}

	// Token: 0x06004D6F RID: 19823 RVA: 0x0018E050 File Offset: 0x0018C250
	protected override int GetGearInventoryCount(bool filtered = false)
	{
		return this.GetGearInventory().Count;
	}

	// Token: 0x06004D70 RID: 19824 RVA: 0x0018E060 File Offset: 0x0018C260
	protected override IComparer<SpiritInstance> GetComparer()
	{
		return new SpiritComparer(this);
	}

	// Token: 0x06004D71 RID: 19825 RVA: 0x0018E068 File Offset: 0x0018C268
	protected override int GetMaxGearAmount()
	{
		return this._spiritInventoryComponent.MaxSpirits;
	}

	// Token: 0x06004D72 RID: 19826 RVA: 0x0018E078 File Offset: 0x0018C278
	private void OnSpiritSold(SellSpiritEvent evt)
	{
		base.ClearSelectedItems();
		base.Close();
	}

	// Token: 0x040051D4 RID: 20948
	private uint[] sellFilters = new uint[]
	{
		536870912U,
		1048576U,
		2097152U,
		402653184U,
		100663296U,
		29360128U
	};
}

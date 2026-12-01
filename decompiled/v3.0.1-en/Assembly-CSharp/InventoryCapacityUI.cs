using System;
using UnityEngine;

// Token: 0x020009C1 RID: 2497
public class InventoryCapacityUI : MonoBehaviour
{
	// Token: 0x17000C62 RID: 3170
	// (get) Token: 0x06004BA6 RID: 19366 RVA: 0x00186084 File Offset: 0x00184284
	private bool IsItems
	{
		get
		{
			return this.inventoryType == InventoryCapacityUI.eInventoryType.Equipment || this.inventoryType == InventoryCapacityUI.eInventoryType.Components;
		}
	}

	// Token: 0x06004BA7 RID: 19367 RVA: 0x001860A0 File Offset: 0x001842A0
	private void Start()
	{
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (gameObject != null)
		{
			if (this.IsItems)
			{
				this._itemInventory = gameObject.GetComponent<ItemInventoryComponent>();
				this._itemInventory.ItemInventoryChangedEvent += this.OnInventoryChanged;
			}
			else
			{
				this._spiritInventory = gameObject.GetComponent<SpiritInventoryComponent>();
				this._spiritInventory.SpiritInventoryChangedEvent += this.OnInventoryChanged;
			}
			this.OnInventoryChanged();
			this.CheckMaxNumber();
		}
	}

	// Token: 0x06004BA8 RID: 19368 RVA: 0x00186124 File Offset: 0x00184324
	public void CheckMaxNumber()
	{
		if (this.addSlotBtn != null)
		{
			if (this.IsItems)
			{
				if (this._itemInventory != null)
				{
					this.addSlotBtn.isEnabled = (this._itemInventory.MaxItems < ProfileManager.Instance.MaxItemSlots);
					this.slotsCount.SetActive(this._itemInventory.MaxItems < ProfileManager.Instance.MaxItemSlots);
					this.slotsMaxedLabel.SetActive(this._itemInventory.MaxItems >= ProfileManager.Instance.MaxItemSlots);
				}
			}
			else if (this.inventoryType == InventoryCapacityUI.eInventoryType.Spirits && this._spiritInventory != null)
			{
				this.addSlotBtn.isEnabled = (this._spiritInventory.MaxSpirits < ProfileManager.Instance.MaxSpiritSlots);
			}
		}
	}

	// Token: 0x06004BA9 RID: 19369 RVA: 0x0018620C File Offset: 0x0018440C
	private void OnInventoryChanged()
	{
		int num;
		int num2;
		if (this.IsItems)
		{
			num = ((this.inventoryType != InventoryCapacityUI.eInventoryType.Components) ? this._itemInventory.GetItemInventoryCount() : this._itemInventory.GetStackedComponentCount().Count);
			num2 = this._itemInventory.MaxItems;
		}
		else
		{
			num = this._spiritInventory.GetSpiritInventoryCount();
			num2 = this._spiritInventory.MaxSpirits;
		}
		this.slotsCapacity.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
		{
			num,
			num2
		});
		if (this.inventoryFullNotification != null)
		{
			this.inventoryFullNotification.SetActive(num >= num2);
		}
		this.CheckMaxNumber();
	}

	// Token: 0x06004BAA RID: 19370 RVA: 0x001862CC File Offset: 0x001844CC
	private void OnDestroy()
	{
		if (this._itemInventory != null || this._spiritInventory != null)
		{
			if (this.IsItems)
			{
				this._itemInventory.ItemInventoryChangedEvent -= this.OnInventoryChanged;
			}
			else
			{
				this._spiritInventory.SpiritInventoryChangedEvent -= this.OnInventoryChanged;
			}
		}
	}

	// Token: 0x04005091 RID: 20625
	public InventoryCapacityUI.eInventoryType inventoryType;

	// Token: 0x04005092 RID: 20626
	public UILabel slotsCapacity;

	// Token: 0x04005093 RID: 20627
	public GameObject inventoryFullNotification;

	// Token: 0x04005094 RID: 20628
	public UIButton addSlotBtn;

	// Token: 0x04005095 RID: 20629
	public GameObject slotsCount;

	// Token: 0x04005096 RID: 20630
	public GameObject slotsMaxedLabel;

	// Token: 0x04005097 RID: 20631
	private ItemInventoryComponent _itemInventory;

	// Token: 0x04005098 RID: 20632
	private SpiritInventoryComponent _spiritInventory;

	// Token: 0x020009C2 RID: 2498
	public enum eInventoryType
	{
		// Token: 0x0400509A RID: 20634
		Equipment,
		// Token: 0x0400509B RID: 20635
		Spirits,
		// Token: 0x0400509C RID: 20636
		Components
	}
}

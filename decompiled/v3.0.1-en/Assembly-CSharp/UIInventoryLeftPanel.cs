using System;
using UnityEngine;

// Token: 0x0200076C RID: 1900
public class UIInventoryLeftPanel : MonoBehaviour
{
	// Token: 0x060037A9 RID: 14249 RVA: 0x00139A6C File Offset: 0x00137C6C
	public void SetItem(InventoryUIController invUIController, ItemInstance item, bool refreshDisplay = true)
	{
		this._selectedItem = item;
		this._invUIController = invUIController;
		if (base.gameObject.activeInHierarchy && refreshDisplay)
		{
			this.RefreshItemDisplay();
		}
	}

	// Token: 0x060037AA RID: 14250 RVA: 0x00139AA4 File Offset: 0x00137CA4
	public virtual void RefreshItemDisplay()
	{
	}

	// Token: 0x060037AB RID: 14251 RVA: 0x00139AA8 File Offset: 0x00137CA8
	protected virtual void Awake()
	{
		ItemInventoryComponent component = PlayerManager.LocalPlayerGameObject().GetComponent<ItemInventoryComponent>();
		component.ItemPowerUpEvent += this.OnItemPowerUpOrEvoInternal;
		component.ItemEvolveEvent += this.OnItemPowerUpOrEvoInternal;
	}

	// Token: 0x060037AC RID: 14252 RVA: 0x00139AE4 File Offset: 0x00137CE4
	protected virtual void OnDestroy()
	{
		if (!GameEngine.IsShuttingDown)
		{
			ItemInventoryComponent component = PlayerManager.LocalPlayerGameObject().GetComponent<ItemInventoryComponent>();
			component.ItemPowerUpEvent -= this.OnItemPowerUpOrEvoInternal;
			component.ItemEvolveEvent -= this.OnItemPowerUpOrEvoInternal;
		}
	}

	// Token: 0x060037AD RID: 14253 RVA: 0x00139B2C File Offset: 0x00137D2C
	protected virtual void OnEnable()
	{
		if (this.screenType == eScreens.LevelUpItem)
		{
			EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.ItemLevelUpOpened));
		}
		if (this.screenType != eScreens.Undefined)
		{
			EventManager.instance.Raise(new ScreenOpenedEvent(this.screenType));
		}
	}

	// Token: 0x060037AE RID: 14254 RVA: 0x00139B78 File Offset: 0x00137D78
	protected virtual void OnDisable()
	{
		if (this.screenType == eScreens.InspectItem)
		{
			EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.ItemDetailsClosed));
		}
	}

	// Token: 0x060037AF RID: 14255 RVA: 0x00139B98 File Offset: 0x00137D98
	private void OnItemPowerUpOrEvoInternal(ItemInstance item)
	{
		if (NGUITools.GetActive(base.gameObject))
		{
			this.OnItemPowerUpOrEvo(item);
		}
	}

	// Token: 0x060037B0 RID: 14256 RVA: 0x00139BB4 File Offset: 0x00137DB4
	protected virtual void OnItemPowerUpOrEvo(ItemInstance item)
	{
	}

	// Token: 0x0400406D RID: 16493
	public eScreens screenType;

	// Token: 0x0400406E RID: 16494
	protected InventoryUIController _invUIController;

	// Token: 0x0400406F RID: 16495
	protected ItemInstance _selectedItem;
}

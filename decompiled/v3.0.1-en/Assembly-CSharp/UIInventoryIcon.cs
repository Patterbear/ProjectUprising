using System;
using UnityEngine;

// Token: 0x02000AF6 RID: 2806
public class UIInventoryIcon : MonoBehaviour
{
	// Token: 0x060055D7 RID: 21975 RVA: 0x001BA714 File Offset: 0x001B8914
	private void OnEnable()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		EventManager.instance.AddListener<OnCharacterLoadedEvent>(new EventManager.EventDelegate<OnCharacterLoadedEvent>(this.OnCharacterLoaded), 0);
		this.GetComponents();
		if (this._characterRecord != null)
		{
			this._characterRecord.EquipmentRecord.onNewItemsChange += this.OnNewItemsChange;
		}
		this.CheckLootedItems();
		this.UpdateBetterLootIcon();
	}

	// Token: 0x060055D8 RID: 21976 RVA: 0x001BA788 File Offset: 0x001B8988
	private void OnDisable()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
		EventManager.instance.RemoveListener<OnCharacterLoadedEvent>(new EventManager.EventDelegate<OnCharacterLoadedEvent>(this.OnCharacterLoaded));
		if (this._itemInventoryComponent != null)
		{
			this._itemInventoryComponent.ItemActivatedEvent -= this.OnEquipmentChanged;
			this._itemInventoryComponent.ItemDeactivatedEvent -= this.OnEquipmentChanged;
		}
		if (this._characterRecord != null)
		{
			this._characterRecord.EquipmentRecord.onNewItemsChange -= this.OnNewItemsChange;
		}
	}

	// Token: 0x060055D9 RID: 21977 RVA: 0x001BA828 File Offset: 0x001B8A28
	private void OnLevelStart(LevelStartEvent e)
	{
		this.GetComponents();
		this.CheckLootedItems();
		this.UpdateBetterLootIcon();
	}

	// Token: 0x060055DA RID: 21978 RVA: 0x001BA83C File Offset: 0x001B8A3C
	private void OnDestroy()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
	}

	// Token: 0x060055DB RID: 21979 RVA: 0x001BA854 File Offset: 0x001B8A54
	private void OnCharacterLoaded(OnCharacterLoadedEvent evt)
	{
		this.CheckLootedItems();
	}

	// Token: 0x060055DC RID: 21980 RVA: 0x001BA85C File Offset: 0x001B8A5C
	private void OnLootedItem(ItemInstance item)
	{
		this.UpdateBetterLootIcon();
		if (this._tweenActivator != null)
		{
			this._tweenActivator.PlayForward();
		}
	}

	// Token: 0x060055DD RID: 21981 RVA: 0x001BA87C File Offset: 0x001B8A7C
	private void OnEquipmentChanged(ItemInstance item, eItemSlot slot)
	{
		this.UpdateBetterLootIcon();
	}

	// Token: 0x060055DE RID: 21982 RVA: 0x001BA884 File Offset: 0x001B8A84
	private void OnItemInventoryChanged()
	{
		this.UpdateBetterLootIcon();
	}

	// Token: 0x060055DF RID: 21983 RVA: 0x001BA88C File Offset: 0x001B8A8C
	private void UpdateBetterLootIcon()
	{
		if (this._itemInventoryComponent != null)
		{
			NGUITools.SetActive(this.betterItemsIcon, this._itemInventoryComponent.IsBetterItemAvailable());
		}
	}

	// Token: 0x060055E0 RID: 21984 RVA: 0x001BA8B8 File Offset: 0x001B8AB8
	private void OnFailedDungeon(FailedDungeonEvent evt)
	{
		this.CheckLootedItems();
	}

	// Token: 0x060055E1 RID: 21985 RVA: 0x001BA8C0 File Offset: 0x001B8AC0
	private void OnNewItemsChange(SecureCharacterRecordEntryEquipment record)
	{
		this.CheckLootedItems();
	}

	// Token: 0x060055E2 RID: 21986 RVA: 0x001BA8C8 File Offset: 0x001B8AC8
	private void GetComponents()
	{
		this._tweenActivator = new UITweenActivator(base.gameObject, this.tweenGroup, false);
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (gameObject != null)
		{
			this._itemInventoryComponent = gameObject.GetComponent<ItemInventoryComponent>();
			if (this._itemInventoryComponent != null)
			{
				this._itemInventoryComponent.ItemInventoryChangedEvent += this.OnItemInventoryChanged;
				this._itemInventoryComponent.ItemActivatedEvent += this.OnEquipmentChanged;
				this._itemInventoryComponent.ItemDeactivatedEvent += this.OnEquipmentChanged;
			}
		}
		this._characterRecord = CharacterManager.Instance.CurrentCharacter;
	}

	// Token: 0x060055E3 RID: 21987 RVA: 0x001BA974 File Offset: 0x001B8B74
	private void CheckLootedItems()
	{
		if (this._itemInventoryComponent != null)
		{
			bool flag = this._itemInventoryComponent.IsOverflowingWithComponents || this._itemInventoryComponent.IsOverflowingWithItems;
			this.fullItemsIcon.SetActive(flag);
			if (flag && this._vfxFull == null)
			{
				this._vfxFull = GlobalPrefabData.Instance.notificationVFX.LoadAsChild(this.fullItemsIcon);
				UIInsert component = this._vfxFull.GetComponent<UIInsert>();
				if (component != null)
				{
					component.Depth = this.fullItemsIcon.GetComponentInChildren<UISprite>().depth - 1;
				}
			}
		}
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		int num = (currentCharacter == null) ? 0 : currentCharacter.EquipmentRecord.newItemUIDs.Count;
		if (num > 0)
		{
			if (this._vfxNew == null)
			{
				this._vfxNew = GlobalPrefabData.Instance.notificationVFX.LoadAsChild(this.newItemsIcon);
				UIInsert component2 = this._vfxNew.GetComponent<UIInsert>();
				if (component2 != null)
				{
					UISprite componentInChildren = this.newItemsIcon.GetComponentInChildren<UISprite>();
					if (componentInChildren != null)
					{
						component2.Depth = componentInChildren.depth - 1;
					}
				}
			}
			this.newItemsIcon.SetActive(true);
			this.newItemsLabel.LiteralText = Mathf.Min(99, num).ToString();
		}
		else
		{
			this.newItemsIcon.SetActive(false);
		}
	}

	// Token: 0x04005AB9 RID: 23225
	public int tweenGroup;

	// Token: 0x04005ABA RID: 23226
	public GameObject fullItemsIcon;

	// Token: 0x04005ABB RID: 23227
	public GameObject newItemsIcon;

	// Token: 0x04005ABC RID: 23228
	public GameObject betterItemsIcon;

	// Token: 0x04005ABD RID: 23229
	public UILabel newItemsLabel;

	// Token: 0x04005ABE RID: 23230
	private UITweenActivator _tweenActivator;

	// Token: 0x04005ABF RID: 23231
	private CharacterRecord _characterRecord;

	// Token: 0x04005AC0 RID: 23232
	private ItemInventoryComponent _itemInventoryComponent;

	// Token: 0x04005AC1 RID: 23233
	private GameObject _vfxNew;

	// Token: 0x04005AC2 RID: 23234
	private GameObject _vfxFull;
}

using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020005FE RID: 1534
public class SecureCharacterRecordEntryEquipment : SecureCharacterRecordEntry
{
	// Token: 0x060030E2 RID: 12514 RVA: 0x001182F0 File Offset: 0x001164F0
	public SecureCharacterRecordEntryEquipment(CharacterRecord record) : base(record)
	{
	}

	// Token: 0x14000083 RID: 131
	// (add) Token: 0x060030E3 RID: 12515 RVA: 0x00118334 File Offset: 0x00116534
	// (remove) Token: 0x060030E4 RID: 12516 RVA: 0x00118350 File Offset: 0x00116550
	public event System.Action LoadEvent;

	// Token: 0x14000084 RID: 132
	// (add) Token: 0x060030E5 RID: 12517 RVA: 0x0011836C File Offset: 0x0011656C
	// (remove) Token: 0x060030E6 RID: 12518 RVA: 0x00118388 File Offset: 0x00116588
	public event System.Action ItemSetChangedEvent;

	// Token: 0x14000085 RID: 133
	// (add) Token: 0x060030E7 RID: 12519 RVA: 0x001183A4 File Offset: 0x001165A4
	// (remove) Token: 0x060030E8 RID: 12520 RVA: 0x001183C0 File Offset: 0x001165C0
	public event System.Action<eItemSlot, ItemInstance> ItemEquippedEvent;

	// Token: 0x14000086 RID: 134
	// (add) Token: 0x060030E9 RID: 12521 RVA: 0x001183DC File Offset: 0x001165DC
	// (remove) Token: 0x060030EA RID: 12522 RVA: 0x001183F8 File Offset: 0x001165F8
	public event SecureCharacterRecordEntryEquipment.RecordChangeEventHandler onNewItemsChange;

	// Token: 0x14000087 RID: 135
	// (add) Token: 0x060030EB RID: 12523 RVA: 0x00118414 File Offset: 0x00116614
	// (remove) Token: 0x060030EC RID: 12524 RVA: 0x00118430 File Offset: 0x00116630
	public event SecureCharacterRecordEntryEquipment.RecordChangeEventHandler onMaxItemsChange;

	// Token: 0x1700070D RID: 1805
	// (get) Token: 0x060030ED RID: 12525 RVA: 0x0011844C File Offset: 0x0011664C
	public static int NumItemSlots
	{
		get
		{
			return 7;
		}
	}

	// Token: 0x1700070E RID: 1806
	// (get) Token: 0x060030EE RID: 12526 RVA: 0x00118450 File Offset: 0x00116650
	// (set) Token: 0x060030EF RID: 12527 RVA: 0x00118458 File Offset: 0x00116658
	public int maxItems
	{
		get
		{
			return this._maxItems;
		}
		set
		{
			if (this._maxItems != value)
			{
				this._maxItems = value;
				if (this.onMaxItemsChange != null)
				{
					this.onMaxItemsChange(this);
				}
			}
		}
	}

	// Token: 0x060030F0 RID: 12528 RVA: 0x00118490 File Offset: 0x00116690
	public override void Initialize()
	{
		this.items = new List<ItemInstance>();
		this.itemSets = new ItemSet[this.NumItemSets];
		this.itemIdsSeen = new HashSet<int>();
	}

	// Token: 0x060030F1 RID: 12529 RVA: 0x001184BC File Offset: 0x001166BC
	public override void PrepareData()
	{
	}

	// Token: 0x060030F2 RID: 12530 RVA: 0x001184C0 File Offset: 0x001166C0
	public override void SaveUniqueData(Hashtable record)
	{
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < this.NumItemSets; i++)
		{
			ArrayList arrayList2 = new ArrayList();
			foreach (ItemInstance itemInstance in this.itemSets[i])
			{
				if (itemInstance == null)
				{
					arrayList2.Add(0);
				}
				else
				{
					arrayList2.Add(itemInstance.UID);
				}
			}
			arrayList.Add(arrayList2);
		}
		record["sets"] = arrayList;
		ArrayList arrayList3 = new ArrayList();
		foreach (ItemInstance itemInstance2 in this.items)
		{
			arrayList3.Add(itemInstance2.ToHashtable());
		}
		record["items"] = arrayList3;
		ArrayList arrayList4 = new ArrayList();
		foreach (int num in this.newItemUIDs)
		{
			arrayList4.Add(num);
		}
		record["newItems"] = arrayList4;
		if (GameConstants.SaveItemsSeen)
		{
			ArrayList arrayList5 = new ArrayList();
			foreach (int num2 in this.itemIdsSeen)
			{
				arrayList5.Add(num2);
			}
			record["itemsSeen"] = arrayList5;
		}
	}

	// Token: 0x060030F3 RID: 12531 RVA: 0x001186EC File Offset: 0x001168EC
	public override void LoadUniqueData(Hashtable record)
	{
		List<ItemInstance> list = new List<ItemInstance>();
		ArrayList arrayList = Dot.Array("items", record, new ArrayList());
		for (int i = 0; i < arrayList.Count; i++)
		{
			ItemInstance itemInstance = this.ItemFromHashtable(arrayList[i] as Hashtable);
			if (itemInstance != null)
			{
				list.Add(itemInstance);
			}
		}
		this.items = list;
		this.maxItems = Dot.Integer("maxItems", record, this._maxItems);
		this.itemSets = new ItemSet[this.NumItemSets];
		for (int j = 0; j < this.NumItemSets; j++)
		{
			this.itemSets[j] = new ItemSet(SecureCharacterRecordEntryEquipment.NumItemSlots);
		}
		ArrayList arrayList2 = Dot.Array("sets", record, new ArrayList());
		int num = 0;
		while (num < this.NumItemSets && num < arrayList2.Count)
		{
			ArrayList arrayList3 = (ArrayList)arrayList2[num];
			int num2 = 0;
			foreach (object value in arrayList3)
			{
				int uid = Convert.ToInt32(value);
				ItemInstance itemByUID = this.GetItemByUID(uid);
				this.itemSets[num].SetItem(num2, itemByUID);
				num2++;
			}
			num++;
		}
		int[] array = new int[SecureCharacterRecordEntryEquipment.NumItemSlots];
		array[0] = Dot.Integer("chest", record, 0);
		array[1] = Dot.Integer("leg", record, 0);
		array[2] = Dot.Integer("glove", record, 0);
		array[3] = Dot.Integer("helm", record, 0);
		array[5] = Dot.Integer("weapon", record, 0);
		this.currentItemSet = Mathf.Clamp(this.currentItemSet, 0, this.NumItemSets);
		for (int k = 0; k < SecureCharacterRecordEntryEquipment.NumItemSlots; k++)
		{
			if (array[k] != 0)
			{
				ItemInstance itemByUID2 = this.GetItemByUID(array[k]);
				this.itemSets[this.currentItemSet].SetItem(k, itemByUID2);
			}
		}
		if (this.newItemUIDs == null)
		{
			this.newItemUIDs = new HashSet<int>();
		}
		int count = this.newItemUIDs.Count;
		ArrayList arrayList4 = Dot.Array("newItems", record, new ArrayList());
		foreach (object value2 in arrayList4)
		{
			int item = Convert.ToInt32(value2);
			this.newItemUIDs.Add(item);
		}
		if (count != this.newItemUIDs.Count && this.onNewItemsChange != null)
		{
			this.onNewItemsChange(this);
		}
		if (this.itemIdsSeen == null)
		{
			this.itemIdsSeen = new HashSet<int>();
		}
		if (GameConstants.SaveItemsSeen)
		{
			ArrayList arrayList5 = Dot.Array("itemsSeen", record, new ArrayList());
			foreach (object value3 in arrayList5)
			{
				int item2 = Convert.ToInt32(value3);
				if (!this.itemIdsSeen.Contains(item2))
				{
					this.itemIdsSeen.Add(item2);
				}
			}
		}
		if (this.LoadEvent != null)
		{
			this.LoadEvent();
		}
		base.IsDirty = false;
	}

	// Token: 0x060030F4 RID: 12532 RVA: 0x00118AD0 File Offset: 0x00116CD0
	public override void Update(System.Action<eResponseCode> callback = null, bool alwaysUpdate = false)
	{
		base.Update(callback, false);
		Hashtable hashtableForUpdate = this.GetHashtableForUpdate();
		if (hashtableForUpdate != null)
		{
			this._api.Update(this._characterRecord.Id, hashtableForUpdate, delegate(eResponseCode response, Hashtable data)
			{
				if (callback != null)
				{
					callback(response);
				}
			}, false);
		}
		else if (callback != null)
		{
			callback(eResponseCode.Success);
		}
	}

	// Token: 0x060030F5 RID: 12533 RVA: 0x00118B44 File Offset: 0x00116D44
	public ItemInstance ItemFromHashtable(Hashtable hashtable)
	{
		int uid = Dot.Integer("uid", hashtable, 0);
		ItemInstance itemInstance = this.GetItemByUID(uid) ?? new ItemInstance();
		itemInstance.SetDataFromHashtable(hashtable);
		if (itemInstance.Model == null)
		{
			UnityEngine.Debug.LogError(string.Concat(new object[]
			{
				"Inventory Item ",
				itemInstance.UID,
				" Doesn't have a valid Model: ",
				itemInstance.ItemId
			}));
			return null;
		}
		return itemInstance;
	}

	// Token: 0x060030F6 RID: 12534 RVA: 0x00118BCC File Offset: 0x00116DCC
	public Hashtable GetHashtableForUpdate()
	{
		if (base.IsDirty)
		{
			return CharacterRecord.GetRecordHashtable(this);
		}
		return null;
	}

	// Token: 0x060030F7 RID: 12535 RVA: 0x00118BE4 File Offset: 0x00116DE4
	public void ForceUpdate()
	{
		this._api.Update(this._characterRecord.Id, CharacterRecord.GetRecordHashtable(this), null, true);
	}

	// Token: 0x060030F8 RID: 12536 RVA: 0x00118C10 File Offset: 0x00116E10
	public override void Load(Hashtable record)
	{
		base.Load(record);
		CharacterRecord.ReadFromHashtable(this, record);
		GameObject gameObject = global::PlayerManager.LocalPlayerGameObject();
		if (gameObject != null && gameObject.GetComponent<ItemInventoryComponent>() != null)
		{
			gameObject.GetComponent<ItemInventoryComponent>().ValidateItemInstances();
		}
		base.IsDirty = false;
		Leaderboards.ReportOffenseDefensePowerAndItemScores();
	}

	// Token: 0x060030F9 RID: 12537 RVA: 0x00118C68 File Offset: 0x00116E68
	public ItemInstance GetEquippedItemBySlot(eItemSlot slot)
	{
		return this.itemSets[this.currentItemSet].GetItem((int)slot);
	}

	// Token: 0x060030FA RID: 12538 RVA: 0x00118C80 File Offset: 0x00116E80
	public EquipmentModel GetEquipmentInSlot(Equipment.eSlot slot)
	{
		EquipmentModel result = null;
		ArmorySetModel armorySetModel = (!this._characterRecord.CustomizationRecord.GetShowVanity()) ? null : this._characterRecord.CustomizationRecord.vanitySet;
		if (slot != Equipment.eSlot.Weapon && armorySetModel != null)
		{
			ItemModel itemModel = armorySetModel.GetMainItemForSlot((eItemSlot)slot) as ItemModel;
			if (itemModel != null)
			{
				result = itemModel.itemArt;
			}
		}
		else
		{
			ItemInstance equippedItemBySlot = this.GetEquippedItemBySlot((eItemSlot)slot);
			if (equippedItemBySlot != null)
			{
				result = equippedItemBySlot.Model.itemArt;
			}
		}
		return result;
	}

	// Token: 0x060030FB RID: 12539 RVA: 0x00118D10 File Offset: 0x00116F10
	public bool EquipItem(ItemInstance item)
	{
		return item != null && item.Equippable && this.SetItemInSlot(item.Model.slot, item);
	}

	// Token: 0x060030FC RID: 12540 RVA: 0x00118D38 File Offset: 0x00116F38
	public bool UnequipItem(ItemInstance item)
	{
		return item != null && this.UnequipSlot(item.Model.slot);
	}

	// Token: 0x060030FD RID: 12541 RVA: 0x00118D54 File Offset: 0x00116F54
	public bool UnequipSlot(eItemSlot slot)
	{
		return this.SetItemInSlot(slot, null);
	}

	// Token: 0x060030FE RID: 12542 RVA: 0x00118D60 File Offset: 0x00116F60
	public bool SetItemInSlot(eItemSlot slot, ItemInstance item)
	{
		if (this.itemSets[this.currentItemSet].SetItem((int)slot, item))
		{
			base.IsDirty = true;
			if (this.ItemEquippedEvent != null)
			{
				this.ItemEquippedEvent(slot, item);
			}
			return true;
		}
		return false;
	}

	// Token: 0x060030FF RID: 12543 RVA: 0x00118DA0 File Offset: 0x00116FA0
	public bool IsItemEquipped(ItemInstance item)
	{
		for (int i = 0; i < SecureCharacterRecordEntryEquipment.NumItemSlots; i++)
		{
			if (this.itemSets[this.currentItemSet][i] != null && this.itemSets[this.currentItemSet][i].UID == item.UID)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003100 RID: 12544 RVA: 0x00118E04 File Offset: 0x00117004
	public bool IsItemInAnyGearSet(ItemInstance item)
	{
		for (int i = 0; i < this.NumItemSets; i++)
		{
			for (int j = 0; j < SecureCharacterRecordEntryEquipment.NumItemSlots; j++)
			{
				if (this.itemSets[i][j] != null && this.itemSets[i][j].UID == item.UID)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06003101 RID: 12545 RVA: 0x00118E74 File Offset: 0x00117074
	public bool IsItemInAnyGearSet(ItemModel item)
	{
		return this.IsItemInAnyGearSet(item.GetId());
	}

	// Token: 0x06003102 RID: 12546 RVA: 0x00118E84 File Offset: 0x00117084
	public bool IsItemInAnyGearSet(int itemModelId)
	{
		for (int i = 0; i < this.NumItemSets; i++)
		{
			for (int j = 0; j < SecureCharacterRecordEntryEquipment.NumItemSlots; j++)
			{
				if (this.itemSets[i][j] != null && this.itemSets[i][j].Model.GetId() == itemModelId)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06003103 RID: 12547 RVA: 0x00118EF4 File Offset: 0x001170F4
	public ItemInstance GetItemByUID(int uid)
	{
		foreach (ItemInstance itemInstance in this.items)
		{
			if (itemInstance.UID == uid)
			{
				return itemInstance;
			}
		}
		return null;
	}

	// Token: 0x06003104 RID: 12548 RVA: 0x00118F6C File Offset: 0x0011716C
	public ItemSet GetItemSet(int index)
	{
		return this.itemSets[index];
	}

	// Token: 0x06003105 RID: 12549 RVA: 0x00118F78 File Offset: 0x00117178
	public ItemSet GetCurrentItemSet()
	{
		return this.GetItemSet(this.currentItemSet);
	}

	// Token: 0x06003106 RID: 12550 RVA: 0x00118F88 File Offset: 0x00117188
	public void RedoUIDs()
	{
		for (int i = 0; i < this.items.Count; i++)
		{
			this.items[i].UID = -1;
			DebugSystem.Log(this.items[i].UID.ToString(), "SecureCharacterRecordEntryEquipment", LogType.Log);
		}
	}

	// Token: 0x06003107 RID: 12551 RVA: 0x00118FE8 File Offset: 0x001171E8
	public ItemInstance GetItem(ItemModel item)
	{
		foreach (ItemInstance itemInstance in this.items)
		{
			if (itemInstance.Model.id == item.id)
			{
				return itemInstance;
			}
		}
		return null;
	}

	// Token: 0x06003108 RID: 12552 RVA: 0x00119068 File Offset: 0x00117268
	public ItemInstance GetItemMaxLevel(ItemModel item)
	{
		ItemInstance result = null;
		int num = 0;
		foreach (ItemInstance itemInstance in this.items)
		{
			if (itemInstance.Model.id == item.id && itemInstance.PowerUpLevel > num)
			{
				num = itemInstance.PowerUpLevel;
				result = itemInstance;
			}
		}
		return result;
	}

	// Token: 0x06003109 RID: 12553 RVA: 0x001190F8 File Offset: 0x001172F8
	public int GetTotalItems(ItemModel model)
	{
		return this.items.FindAll((ItemInstance item) => item.Model.id == model.id).Count;
	}

	// Token: 0x0600310A RID: 12554 RVA: 0x00119130 File Offset: 0x00117330
	public void MultiUpgrade(ItemModel item, out List<ItemInstance> itemsList, out List<List<ItemInstance>> ingredientsList)
	{
		List<ItemModel> evolutionIngredients = item.evolutionIngredients;
		List<ItemInstance> list = new List<ItemInstance>();
		List<List<ItemInstance>> list2 = new List<List<ItemInstance>>();
		List<int> list3 = new List<int>();
		bool flag = true;
		while (flag)
		{
			ItemInstance item2 = this.GetItem(item, list3);
			if (item2 == null)
			{
				flag = false;
				break;
			}
			list3.Add(item2.UID);
			List<ItemInstance> list4 = this.GetItems(evolutionIngredients, list3);
			if (list4.Count < evolutionIngredients.Count)
			{
				flag = false;
				break;
			}
			foreach (ItemInstance itemInstance in list4)
			{
				list3.Add(itemInstance.UID);
			}
			list.Add(item2);
			list2.Add(list4);
		}
		itemsList = list;
		ingredientsList = list2;
	}

	// Token: 0x0600310B RID: 12555 RVA: 0x00119224 File Offset: 0x00117424
	public ItemInstance GetItem(ItemModel requested, List<int> exclusion = null)
	{
		return this.items.Find((ItemInstance instance) => instance.Model.id == requested.id && (exclusion == null || !exclusion.Contains(instance.UID)));
	}

	// Token: 0x0600310C RID: 12556 RVA: 0x00119260 File Offset: 0x00117460
	public List<ItemInstance> GetItems(List<ItemModel> requested, List<int> exclusion = null)
	{
		List<ItemInstance> result = new List<ItemInstance>();
		if (requested == null)
		{
			return result;
		}
		requested.ForEach(delegate(ItemModel model)
		{
			ItemInstance itemInstance = this.items.Find((ItemInstance instance) => instance.Model.id == model.id && (exclusion == null || !exclusion.Contains(instance.UID)) && !result.Contains(instance));
			if (itemInstance != null)
			{
				result.Add(itemInstance);
			}
		});
		return result;
	}

	// Token: 0x0600310D RID: 12557 RVA: 0x001192B4 File Offset: 0x001174B4
	public bool HasItem(ItemModel item)
	{
		foreach (ItemInstance itemInstance in this.items)
		{
			if (itemInstance.Model.id == item.id)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600310E RID: 12558 RVA: 0x00119334 File Offset: 0x00117534
	public bool HasSeenItem(ItemModel itemModel)
	{
		return !(itemModel == null) && (!GameConstants.SaveItemsSeen || this.itemIdsSeen.Contains(itemModel.GetId()));
	}

	// Token: 0x0600310F RID: 12559 RVA: 0x00119364 File Offset: 0x00117564
	public bool MarkItemAsSeen(ItemModel itemModel)
	{
		if (itemModel == null || !GameConstants.SaveItemsSeen)
		{
			return false;
		}
		bool flag = this.itemIdsSeen.Add(itemModel.GetId());
		if (flag)
		{
			base.IsDirty = true;
		}
		return flag;
	}

	// Token: 0x06003110 RID: 12560 RVA: 0x001193AC File Offset: 0x001175AC
	public bool IsItemNew(ItemInstance item)
	{
		return this.newItemUIDs.Contains(item.UID);
	}

	// Token: 0x06003111 RID: 12561 RVA: 0x001193C0 File Offset: 0x001175C0
	public void MarkItemAsNew(int itemUID)
	{
		if (this.newItemUIDs.Add(itemUID) && this.onNewItemsChange != null)
		{
			base.IsDirty = true;
			this.onNewItemsChange(this);
		}
	}

	// Token: 0x06003112 RID: 12562 RVA: 0x001193F4 File Offset: 0x001175F4
	public void MarkItemAsNew(ItemInstance item)
	{
		this.MarkItemAsNew(item.UID);
	}

	// Token: 0x06003113 RID: 12563 RVA: 0x00119404 File Offset: 0x00117604
	public void MarkItemAsNotNew(ItemInstance item)
	{
		if (this.newItemUIDs.Remove(item.UID) && this.onNewItemsChange != null)
		{
			base.IsDirty = true;
			this.onNewItemsChange(this);
		}
	}

	// Token: 0x06003114 RID: 12564 RVA: 0x00119448 File Offset: 0x00117648
	public void ClearInvalidNewItems()
	{
		int count = this.newItemUIDs.Count;
		this.newItemUIDs.RemoveWhere((int itemUID) => this.items.Find((ItemInstance item) => item.UID == itemUID) == null);
		if (count != this.newItemUIDs.Count && this.onNewItemsChange != null)
		{
			base.IsDirty = true;
			this.onNewItemsChange(this);
		}
	}

	// Token: 0x06003115 RID: 12565 RVA: 0x001194A8 File Offset: 0x001176A8
	public void ClearNewItems()
	{
		if (this.newItemUIDs.Count > 0)
		{
			this.newItemUIDs.Clear();
			if (this.onNewItemsChange != null)
			{
				base.IsDirty = true;
				this.onNewItemsChange(this);
			}
		}
	}

	// Token: 0x06003116 RID: 12566 RVA: 0x001194F0 File Offset: 0x001176F0
	public void SwitchItemSet(bool previous = false)
	{
		int num = (!previous) ? 1 : -1;
		int num2 = this.currentItemSet + num;
		if (num2 >= this.NumItemSets)
		{
			num2 = 0;
		}
		else if (num2 < 0)
		{
			num2 = this.NumItemSets - 1;
		}
		this.SwitchItemSet(num2);
	}

	// Token: 0x06003117 RID: 12567 RVA: 0x00119540 File Offset: 0x00117740
	private void SwitchItemSet(int newSetIndex)
	{
		newSetIndex = Mathf.Clamp(newSetIndex, 0, this.NumItemSets - 1);
		if (newSetIndex != this.currentItemSet)
		{
			this.currentItemSet = newSetIndex;
			base.IsDirty = true;
			if (this.ItemSetChangedEvent != null)
			{
				this.ItemSetChangedEvent();
			}
		}
	}

	// Token: 0x04003962 RID: 14690
	public List<ItemInstance> items;

	// Token: 0x04003963 RID: 14691
	public HashSet<int> itemIdsSeen;

	// Token: 0x04003964 RID: 14692
	public int NumItemSets = 5;

	// Token: 0x04003965 RID: 14693
	private int _maxItems = 10;

	// Token: 0x04003966 RID: 14694
	public HashSet<int> newItemUIDs = new HashSet<int>();

	// Token: 0x04003967 RID: 14695
	protected EquipmentAPI _api = new EquipmentAPI(Hub.Instance.ApiEndPoint);

	// Token: 0x04003968 RID: 14696
	public int currentItemSet;

	// Token: 0x04003969 RID: 14697
	private ItemSet[] itemSets;

	// Token: 0x02000B8E RID: 2958
	// (Invoke) Token: 0x06005974 RID: 22900
	public delegate void RecordChangeEventHandler(SecureCharacterRecordEntryEquipment record);
}

using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x02000315 RID: 789
public class ItemInventoryComponent : BaseComponent
{
	// Token: 0x14000033 RID: 51
	// (add) Token: 0x06001A06 RID: 6662 RVA: 0x000B2694 File Offset: 0x000B0894
	// (remove) Token: 0x06001A07 RID: 6663 RVA: 0x000B26B0 File Offset: 0x000B08B0
	public event ItemInventoryComponent.OnDyeChange onDyeChange;

	// Token: 0x14000034 RID: 52
	// (add) Token: 0x06001A08 RID: 6664 RVA: 0x000B26CC File Offset: 0x000B08CC
	// (remove) Token: 0x06001A09 RID: 6665 RVA: 0x000B26E8 File Offset: 0x000B08E8
	public event System.Action<ItemInstance, eItemSlot> ItemActivatedEvent;

	// Token: 0x14000035 RID: 53
	// (add) Token: 0x06001A0A RID: 6666 RVA: 0x000B2704 File Offset: 0x000B0904
	// (remove) Token: 0x06001A0B RID: 6667 RVA: 0x000B2720 File Offset: 0x000B0920
	public event System.Action<ItemInstance, eItemSlot> ItemDeactivatedEvent;

	// Token: 0x14000036 RID: 54
	// (add) Token: 0x06001A0C RID: 6668 RVA: 0x000B273C File Offset: 0x000B093C
	// (remove) Token: 0x06001A0D RID: 6669 RVA: 0x000B2758 File Offset: 0x000B0958
	public event System.Action<ItemInstance> ItemPowerUpEvent;

	// Token: 0x14000037 RID: 55
	// (add) Token: 0x06001A0E RID: 6670 RVA: 0x000B2774 File Offset: 0x000B0974
	// (remove) Token: 0x06001A0F RID: 6671 RVA: 0x000B2790 File Offset: 0x000B0990
	public event System.Action<ItemInstance> ItemEvolveEvent;

	// Token: 0x14000038 RID: 56
	// (add) Token: 0x06001A10 RID: 6672 RVA: 0x000B27AC File Offset: 0x000B09AC
	// (remove) Token: 0x06001A11 RID: 6673 RVA: 0x000B27C8 File Offset: 0x000B09C8
	public event System.Action<List<ItemInstance>> MultiItemEvolveEvent;

	// Token: 0x14000039 RID: 57
	// (add) Token: 0x06001A12 RID: 6674 RVA: 0x000B27E4 File Offset: 0x000B09E4
	// (remove) Token: 0x06001A13 RID: 6675 RVA: 0x000B2800 File Offset: 0x000B0A00
	public event System.Action<ItemInstance> LootedItemEvent;

	// Token: 0x1400003A RID: 58
	// (add) Token: 0x06001A14 RID: 6676 RVA: 0x000B281C File Offset: 0x000B0A1C
	// (remove) Token: 0x06001A15 RID: 6677 RVA: 0x000B2838 File Offset: 0x000B0A38
	public event System.Action ResponseFailureEvent;

	// Token: 0x1400003B RID: 59
	// (add) Token: 0x06001A16 RID: 6678 RVA: 0x000B2854 File Offset: 0x000B0A54
	// (remove) Token: 0x06001A17 RID: 6679 RVA: 0x000B2870 File Offset: 0x000B0A70
	public event System.Action ItemInventoryChangedEvent;

	// Token: 0x1400003C RID: 60
	// (add) Token: 0x06001A18 RID: 6680 RVA: 0x000B288C File Offset: 0x000B0A8C
	// (remove) Token: 0x06001A19 RID: 6681 RVA: 0x000B28A8 File Offset: 0x000B0AA8
	public event System.Action ItemSetSwitchedEvent;

	// Token: 0x17000386 RID: 902
	// (get) Token: 0x06001A1A RID: 6682 RVA: 0x000B28C4 File Offset: 0x000B0AC4
	// (set) Token: 0x06001A1B RID: 6683 RVA: 0x000B28CC File Offset: 0x000B0ACC
	public bool IsSelling { get; private set; }

	// Token: 0x17000387 RID: 903
	// (get) Token: 0x06001A1C RID: 6684 RVA: 0x000B28D8 File Offset: 0x000B0AD8
	public ItemInstance[] ActiveItems
	{
		get
		{
			return this._activeItems;
		}
	}

	// Token: 0x17000388 RID: 904
	// (get) Token: 0x06001A1D RID: 6685 RVA: 0x000B28E0 File Offset: 0x000B0AE0
	public EquipmentSwapSystem EquipmentSwapSystem
	{
		get
		{
			return this._equipmentSwapSystem;
		}
	}

	// Token: 0x17000389 RID: 905
	// (get) Token: 0x06001A1E RID: 6686 RVA: 0x000B28E8 File Offset: 0x000B0AE8
	public ItemInstance DefaultWeapon
	{
		get
		{
			return this._defaultWeapon;
		}
	}

	// Token: 0x1700038A RID: 906
	// (get) Token: 0x06001A1F RID: 6687 RVA: 0x000B28F0 File Offset: 0x000B0AF0
	public List<ItemInstance> TempInventory
	{
		get
		{
			return this._tempInventory;
		}
	}

	// Token: 0x1700038B RID: 907
	// (get) Token: 0x06001A20 RID: 6688 RVA: 0x000B28F8 File Offset: 0x000B0AF8
	public bool IsFull
	{
		get
		{
			return this.GetItemInventoryCount() >= this.MaxItems;
		}
	}

	// Token: 0x1700038C RID: 908
	// (get) Token: 0x06001A21 RID: 6689 RVA: 0x000B290C File Offset: 0x000B0B0C
	public int MaxItems
	{
		get
		{
			if (this._characterRecord == null)
			{
				return 0;
			}
			return this._characterRecord.EquipmentRecord.maxItems;
		}
	}

	// Token: 0x1700038D RID: 909
	// (get) Token: 0x06001A22 RID: 6690 RVA: 0x000B292C File Offset: 0x000B0B2C
	public CharacterRecord CurrentCharacterRecord
	{
		get
		{
			return this._characterRecord;
		}
	}

	// Token: 0x1700038E RID: 910
	// (get) Token: 0x06001A23 RID: 6691 RVA: 0x000B2934 File Offset: 0x000B0B34
	public bool IsOverflowingWithItems
	{
		get
		{
			return this.GetItemInventoryCount() > this.MaxItems;
		}
	}

	// Token: 0x1700038F RID: 911
	// (get) Token: 0x06001A24 RID: 6692 RVA: 0x000B2944 File Offset: 0x000B0B44
	public bool IsOverflowingWithComponents
	{
		get
		{
			return this.GetStackedComponentCount().Count > this.MaxItems;
		}
	}

	// Token: 0x06001A25 RID: 6693 RVA: 0x000B2964 File Offset: 0x000B0B64
	public void Awake()
	{
		this._viewRPC = base.FindReplicationViewForComponent<ItemInventoryComponent>();
		this._equipmentAPI = new EquipmentAPI(Hub.Instance.ApiEndPoint);
		this._dungeonItems = new List<ItemInstance>();
	}

	// Token: 0x06001A26 RID: 6694 RVA: 0x000B29A0 File Offset: 0x000B0BA0
	public void OnEnable()
	{
		if (this._characterRecord != null)
		{
			this._characterRecord.EquipmentRecord.LoadEvent -= this.OnItemsLoad;
			this._characterRecord.EquipmentRecord.LoadEvent += this.OnItemsLoad;
			this._characterRecord.EquipmentRecord.ItemSetChangedEvent -= this.OnItemSetChanged;
			this._characterRecord.EquipmentRecord.ItemSetChangedEvent += this.OnItemSetChanged;
			this._characterRecord.CustomizationRecord.VanitySetChanged -= this.OnVanityChanged;
			this._characterRecord.CustomizationRecord.VanitySetChanged += this.OnVanityChanged;
			this._characterRecord.EquipmentRecord.ItemEquippedEvent -= this.OnItemEquipped;
			this._characterRecord.EquipmentRecord.ItemEquippedEvent += this.OnItemEquipped;
		}
	}

	// Token: 0x06001A27 RID: 6695 RVA: 0x000B2A98 File Offset: 0x000B0C98
	public void OnDisable()
	{
		if (this._characterRecord != null)
		{
			this._characterRecord.EquipmentRecord.LoadEvent -= this.OnItemsLoad;
			this._characterRecord.EquipmentRecord.ItemSetChangedEvent -= this.OnItemSetChanged;
			this._characterRecord.CustomizationRecord.VanitySetChanged -= this.OnVanityChanged;
			this._characterRecord.EquipmentRecord.ItemEquippedEvent -= this.OnItemEquipped;
		}
	}

	// Token: 0x06001A28 RID: 6696 RVA: 0x000B2B20 File Offset: 0x000B0D20
	public void Initialize(CharacterModel inCharacterModel, bool isUseCharacterRecord, CharacterRecord characterRecord, Hashtable playerAttributes)
	{
		if (isUseCharacterRecord)
		{
			this._characterRecord = characterRecord;
			if (this._characterRecord == null)
			{
				DebugSystem.Log("We can not find current character record", "Inventory", LogType.Error);
			}
		}
		this._activeItems = new ItemInstance[7];
		this._equipmentSwapSystem = base.GetComponentInChildren<EquipmentSwapSystem>();
		if (this._equipmentSwapSystem == null)
		{
			DebugSystem.Log("You need to put EquipmentSwapSystem in character model", "Inventory", LogType.Error);
			return;
		}
		this._gender = ((this._characterRecord == null) ? Dot.Enum<eGender>("gender", playerAttributes, eGender.Female) : this._characterRecord.GeneralRecord.gender);
		this._class = ((this._characterRecord == null) ? Dot.Enum<eClass>("class", playerAttributes, eClass.Player) : this._characterRecord.GeneralRecord.Class);
		if (this._characterRecord == null)
		{
			if (playerAttributes.ContainsKey("vanity") && Dot.Bool("showVanity", playerAttributes, false))
			{
				this._remoteVanitySet = ModelLoader.Instance.GetDataModel<ArmorySetModel>(Dot.Integer("vanity", playerAttributes, 0));
			}
			else
			{
				this._remoteVanitySet = null;
			}
			this._remoteItemSet = new ItemSet();
			ItemInventoryComponent.EachItemSlot(delegate(eItemSlot slot)
			{
				if (playerAttributes.ContainsKey(slot.ToString()))
				{
					this._remoteItemSet.SetItem((int)slot, ItemInstance.FromHashtable(playerAttributes[slot.ToString()] as Hashtable));
				}
			});
		}
		else
		{
			this._characterRecord.CustomizationRecord.onHideHelmChange += this.SetHideHelm;
			this._characterRecord.CustomizationRecord.onHideBackpackChange += this.SetHideBackpack;
			this._characterRecord.CustomizationRecord.SetHideHelm(this._characterRecord.CustomizationRecord.GetHelmHidden());
			this._characterRecord.CustomizationRecord.SetHideBackpack(this._characterRecord.CustomizationRecord.GetHideBackpack());
			this._characterRecord.CustomizationRecord.VanitySetChanged += this.OnVanityChanged;
			this._characterRecord.EquipmentRecord.LoadEvent += this.OnItemsLoad;
			this._characterRecord.EquipmentRecord.ItemSetChangedEvent += this.OnItemSetChanged;
			this._characterRecord.EquipmentRecord.ItemEquippedEvent += this.OnItemEquipped;
		}
		DyeModel model = DyeCatalog.Instance.GetModel((this._characterRecord == null) ? Dot.Integer("skinDyeID", playerAttributes, 0) : this._characterRecord.CustomizationRecord.skinDyeID);
		DyeModel model2 = DyeCatalog.Instance.GetModel((this._characterRecord == null) ? Dot.Integer("hairDyeID", playerAttributes, 0) : this._characterRecord.CustomizationRecord.hairDyeID);
		if (this.onDyeChange != null)
		{
			this.onDyeChange(model, DyeModel.eType.Skin);
			this.onDyeChange(model2, DyeModel.eType.Hair);
		}
		ItemModel defaultWeapon = this._class.GetDefaultWeapon();
		if (defaultWeapon == null)
		{
			UnityEngine.Debug.LogError("Default weapon could not be loaded");
		}
		this._defaultWeapon = new ItemInstance(defaultWeapon.id, eItemRarity.Common, new int[0]);
		this.ApplyBonuses(eItemSlot.Weapon, this._defaultWeapon);
		this._equipmentSwapSystem.InitBaseEquipment(this._gender, this._class);
		if (this._characterRecord != null)
		{
			CharacterUtils.SetupEquipment(this._equipmentSwapSystem, this._characterRecord);
		}
		else
		{
			CharacterUtils.SetupEquipment(this._equipmentSwapSystem, this._equipmentSwapSystem.GetComponentInChildren<FacialExpressionChanger>(), playerAttributes, CharacterUtils.eHashtableUseCase.Multiplayer);
		}
		this.ActivateSet();
		if (!PlayerPrefs.HasKey("DONT_COMBINE_PLAYERS"))
		{
			if (global::PlayerManager.IsLocalPlayer(this._equipmentSwapSystem.transform.parent.gameObject))
			{
				if (GameStateManager.Instance.State == eGameState.Dungeon || GameStateManager.Instance.State == eGameState.SpiritRealm)
				{
					PlayerCombiner.Combine(this._equipmentSwapSystem.gameObject, this._gender);
				}
			}
			else
			{
				PlayerCombiner.Combine(this._equipmentSwapSystem.gameObject, this._gender);
			}
		}
	}

	// Token: 0x06001A29 RID: 6697 RVA: 0x000B2F40 File Offset: 0x000B1140
	public DyeModel GetSkinDye()
	{
		if (this._equipmentSwapSystem)
		{
			return this._equipmentSwapSystem.GetSkinDye();
		}
		return null;
	}

	// Token: 0x06001A2A RID: 6698 RVA: 0x000B2F60 File Offset: 0x000B1160
	public DyeModel GetHairDye()
	{
		if (this._equipmentSwapSystem)
		{
			return this._equipmentSwapSystem.GetHairDye();
		}
		return null;
	}

	// Token: 0x06001A2B RID: 6699 RVA: 0x000B2F80 File Offset: 0x000B1180
	public DyeModel GetArmorDye()
	{
		if (this._equipmentSwapSystem)
		{
			return this._equipmentSwapSystem.GetArmorDye();
		}
		return null;
	}

	// Token: 0x06001A2C RID: 6700 RVA: 0x000B2FA0 File Offset: 0x000B11A0
	public int CompareItemWithCurrentlyEquipped(ItemInstance instance)
	{
		if (instance.Model.itemType != eItemType.Equipment || instance.Model.slot == eItemSlot.Invalid)
		{
			DebugSystem.LogError("Attempting to CompareItemWithCurrentlyEquipped with incorrect item data for: " + instance.Model.itemName);
			return 0;
		}
		ItemInstance current = this._activeItems[(int)instance.Model.slot];
		StatsComponent component = base.GetComponent<StatsComponent>();
		int currentMetaPower = component.GetCurrentMetaPower(instance.ElementType.GetDamageType(), 1);
		int replacedMetaPower = this.GetReplacedMetaPower(current, instance);
		return replacedMetaPower - currentMetaPower;
	}

	// Token: 0x06001A2D RID: 6701 RVA: 0x000B3024 File Offset: 0x000B1224
	public bool IsBetterItemAvailable()
	{
		List<ItemInstance> itemInventory = this.GetItemInventory();
		for (int i = 0; i < itemInventory.Count; i++)
		{
			ItemInstance itemInstance = itemInventory[i];
			if (itemInstance == null || itemInstance.Model == null)
			{
				DebugSystem.LogError((itemInstance != null) ? "Item Model is null!" : "Item");
			}
			else if (itemInstance.Model.itemType == eItemType.Equipment && this.CompareItemWithCurrentlyEquipped(itemInstance) > 0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001A2E RID: 6702 RVA: 0x000B30B0 File Offset: 0x000B12B0
	public void AddItemToTemporaryInventory(ItemInstance item)
	{
		if (this._tempInventory == null)
		{
			this._tempInventory = new List<ItemInstance>();
		}
		if (item.isWeapon())
		{
			this.numWeapons++;
		}
		else if (item.isComponent())
		{
			this.numComponents++;
		}
		else
		{
			this.numGear++;
		}
		this._tempInventory.Add(item);
	}

	// Token: 0x06001A2F RID: 6703 RVA: 0x000B312C File Offset: 0x000B132C
	public void UpdateEquipment()
	{
		if (this._characterRecord != null)
		{
			CharacterUtils.SetupEquipment(this._equipmentSwapSystem, this._characterRecord);
		}
		else
		{
			CharacterUtils.SetupEquipment(this._equipmentSwapSystem, this._remoteItemSet, this._remoteVanitySet, null);
		}
	}

	// Token: 0x06001A30 RID: 6704 RVA: 0x000B3168 File Offset: 0x000B1368
	private void OnVanityChanged()
	{
		ArmorySetModel armorySetModel = (!this._characterRecord.CustomizationRecord.GetShowVanity()) ? null : this._characterRecord.CustomizationRecord.vanitySet;
		this.UpdateEquipment();
		if (this._viewRPC)
		{
			this._viewRPC.RPC("OnVanityChangedRPC", RPCMode.Others, new object[]
			{
				(!(armorySetModel == null)) ? armorySetModel.GetId() : 0
			});
		}
	}

	// Token: 0x06001A31 RID: 6705 RVA: 0x000B31F0 File Offset: 0x000B13F0
	[FusionRPC]
	protected void OnVanityChangedRPC(int vanitySetId)
	{
		this._remoteVanitySet = ArmorySetCatalog.Instance.GetModel(vanitySetId);
		this.UpdateEquipment();
	}

	// Token: 0x06001A32 RID: 6706 RVA: 0x000B320C File Offset: 0x000B140C
	private void OnItemEquipped(eItemSlot slot, ItemInstance item)
	{
		this.ItemEquippedRPC((int)slot, item);
		if (this._viewRPC)
		{
			this._viewRPC.RPC("ItemEquippedRPC", RPCMode.Others, new object[]
			{
				(int)slot,
				item
			});
		}
	}

	// Token: 0x06001A33 RID: 6707 RVA: 0x000B3258 File Offset: 0x000B1458
	[FusionRPC]
	protected void ItemEquippedRPC(int slot, ItemInstance item)
	{
		if (this._remoteItemSet != null)
		{
			this._remoteItemSet.SetItem(slot, item);
		}
		this.ActivateItem((eItemSlot)slot, item);
		this.UpdateEquipment();
	}

	// Token: 0x06001A34 RID: 6708 RVA: 0x000B3284 File Offset: 0x000B1484
	private void ActivateItem(eItemSlot slot, ItemInstance item)
	{
		if (this._activeItems[(int)slot] != null)
		{
			ItemInstance item2 = this._activeItems[(int)slot];
			this.RemoveBonuses(item2);
			this.OnItemDeactivated(item2, slot);
		}
		this._activeItems[(int)slot] = item;
		if (item != null)
		{
			this.ApplyBonuses(slot, item);
			this.OnItemActivated(item, slot);
		}
		else if (slot == eItemSlot.Weapon)
		{
			this.ApplyBonuses(eItemSlot.Weapon, this._defaultWeapon);
		}
	}

	// Token: 0x06001A35 RID: 6709 RVA: 0x000B32F0 File Offset: 0x000B14F0
	public void SetHideHelm(bool hide)
	{
		if (this._equipmentSwapSystem == null)
		{
			this._equipmentSwapSystem = base.GetComponentInChildren<EquipmentSwapSystem>();
		}
		this._equipmentSwapSystem.SetHideHelm(hide);
		this.SetHideHelmRPC(hide);
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("SetHideHelmRPC", RPCMode.Others, new object[]
			{
				hide
			});
		}
	}

	// Token: 0x06001A36 RID: 6710 RVA: 0x000B3360 File Offset: 0x000B1560
	[FusionRPC]
	public void SetHideHelmRPC(bool hide)
	{
		if (this._equipmentSwapSystem == null)
		{
			this._equipmentSwapSystem = base.GetComponentInChildren<EquipmentSwapSystem>();
		}
		this._equipmentSwapSystem.SetHideHelm(hide);
	}

	// Token: 0x06001A37 RID: 6711 RVA: 0x000B338C File Offset: 0x000B158C
	public void SetHideBackpack(bool hide)
	{
		if (this._equipmentSwapSystem == null)
		{
			this._equipmentSwapSystem = base.GetComponentInChildren<EquipmentSwapSystem>();
		}
		this._equipmentSwapSystem.SetHideBackpack(hide);
		this.SetHideBackpackRPC(hide);
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("SetHideBackpackRPC", RPCMode.Others, new object[]
			{
				hide
			});
		}
	}

	// Token: 0x06001A38 RID: 6712 RVA: 0x000B33FC File Offset: 0x000B15FC
	[FusionRPC]
	public void SetHideBackpackRPC(bool hide)
	{
		if (this._equipmentSwapSystem == null)
		{
			this._equipmentSwapSystem = base.GetComponentInChildren<EquipmentSwapSystem>();
		}
		this._equipmentSwapSystem.SetHideBackpack(hide);
	}

	// Token: 0x06001A39 RID: 6713 RVA: 0x000B3428 File Offset: 0x000B1628
	public bool SetHead(Equipment inHead, bool inSaveRecord = true)
	{
		if (inHead == null)
		{
			return false;
		}
		this.SetHeadRPC(inHead.EquipmentModel.id, inSaveRecord);
		if (this._viewRPC != null)
		{
			DebugSystem.Log("SetHead: Sending RPC for id " + inHead.EquipmentModel.id, "Inventory", LogType.Log);
		}
		return true;
	}

	// Token: 0x06001A3A RID: 6714 RVA: 0x000B3488 File Offset: 0x000B1688
	[FusionRPC]
	private void SetHeadRPC(int inHeadID, bool inSaveRecord = true)
	{
		EquipmentModel model = EquipmentCatalog.Instance.GetModel(inHeadID);
		if (model != null)
		{
			Equipment equipment = Equipment.CreateEquipment(base.transform, model, this._gender);
			if (equipment != null)
			{
				if (this._characterRecord != null && inSaveRecord)
				{
					this._characterRecord.CustomizationRecord.headID = ((equipment != null) ? equipment.EquipmentModel.GetId() : 0);
				}
				this._equipmentSwapSystem.SwapEquipment(equipment, Equipment.eSlot.Head);
			}
		}
	}

	// Token: 0x06001A3B RID: 6715 RVA: 0x000B350C File Offset: 0x000B170C
	public bool SetHair(Equipment inHair, bool inSaveRecord = true)
	{
		if (inHair != null && !inHair.IsHair)
		{
			return false;
		}
		this.SetHairRPC(inHair.EquipmentModel.id, inSaveRecord);
		if (this._viewRPC != null)
		{
			DebugSystem.Log("SetHair: Sending RPC for id " + inHair.EquipmentModel.id, "Inventory", LogType.Log);
		}
		return true;
	}

	// Token: 0x06001A3C RID: 6716 RVA: 0x000B3578 File Offset: 0x000B1778
	[FusionRPC]
	public void SetHairRPC(int inHairID, bool inSaveRecord = true)
	{
		EquipmentModel model = EquipmentCatalog.Instance.GetModel(inHairID);
		if (model != null)
		{
			Equipment equipment = Equipment.CreateEquipment(base.transform, model, this._gender);
			if (equipment != null)
			{
				if (this._characterRecord != null && inSaveRecord)
				{
					this._characterRecord.CustomizationRecord.hairID = ((equipment != null) ? equipment.EquipmentModel.GetId() : 0);
				}
				this._equipmentSwapSystem.SwapHair(equipment);
			}
		}
	}

	// Token: 0x06001A3D RID: 6717 RVA: 0x000B35FC File Offset: 0x000B17FC
	public Equipment GetHair()
	{
		if (this._equipmentSwapSystem)
		{
			return this._equipmentSwapSystem.GetHair();
		}
		return null;
	}

	// Token: 0x06001A3E RID: 6718 RVA: 0x000B361C File Offset: 0x000B181C
	public Equipment GetHead()
	{
		if (this._equipmentSwapSystem)
		{
			return this._equipmentSwapSystem.GetHead();
		}
		return null;
	}

	// Token: 0x06001A3F RID: 6719 RVA: 0x000B363C File Offset: 0x000B183C
	public bool AddLootedItem(ItemInstance item)
	{
		this.AddItemToTemporaryInventory(item);
		if (this.LootedItemEvent != null)
		{
			this.LootedItemEvent(item);
		}
		return true;
	}

	// Token: 0x06001A40 RID: 6720 RVA: 0x000B3660 File Offset: 0x000B1860
	public void AddItemToInventory(ItemInstance item)
	{
		if (this._characterRecord != null)
		{
			this._characterRecord.EquipmentRecord.items.Add(item);
			if (item.IsNewInDungeon)
			{
				this._dungeonItems.Add(item);
				this._characterRecord.EquipmentRecord.MarkItemAsNew(item);
			}
			this.MarkInventoryChanged();
		}
	}

	// Token: 0x06001A41 RID: 6721 RVA: 0x000B36BC File Offset: 0x000B18BC
	public List<ItemInstance> GetDungeonItems()
	{
		return this._dungeonItems;
	}

	// Token: 0x06001A42 RID: 6722 RVA: 0x000B36C4 File Offset: 0x000B18C4
	public void CommitItemsFromDungeon()
	{
		if (this._tempInventory == null)
		{
			return;
		}
		foreach (ItemInstance item in this._tempInventory)
		{
			this.AddItemToInventory(item);
		}
		this._tempInventory = null;
		for (int i = 0; i < this._dungeonItems.Count; i++)
		{
			this._dungeonItems[i].IsNewInDungeon = false;
		}
	}

	// Token: 0x06001A43 RID: 6723 RVA: 0x000B376C File Offset: 0x000B196C
	public void RemoveItemFromInventory(ItemInstance item)
	{
		if (this._characterRecord != null)
		{
			this._characterRecord.EquipmentRecord.items.Remove(item);
			this._dungeonItems.Remove(item);
			this.MarkInventoryChanged();
		}
	}

	// Token: 0x06001A44 RID: 6724 RVA: 0x000B37A4 File Offset: 0x000B19A4
	public void DropItems(List<ItemInstance> items)
	{
		Simulator simulator = AStarPathfindingUtils.GetSimulator();
		for (int i = 0; i < items.Count; i++)
		{
			this.RemoveItemFromInventory(items[i]);
			FlippyComponent.DropSpecificItem(items[i], base.transform, simulator, 3f);
		}
	}

	// Token: 0x06001A45 RID: 6725 RVA: 0x000B37F4 File Offset: 0x000B19F4
	public int GetTotalByModel(ItemModel model)
	{
		int num = 0;
		foreach (ItemInstance itemInstance in this._characterRecord.EquipmentRecord.items)
		{
			if (itemInstance.Model.id == model.id)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06001A46 RID: 6726 RVA: 0x000B387C File Offset: 0x000B1A7C
	public Dictionary<string, int> GetStackedComponentCount()
	{
		if (this._characterRecord == null)
		{
			return new Dictionary<string, int>();
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < this._characterRecord.EquipmentRecord.items.Count; i++)
		{
			if (this._characterRecord.EquipmentRecord.items[i].Model.IsComponent)
			{
				string itemName = this._characterRecord.EquipmentRecord.items[i].Model.itemName;
				if (dictionary.ContainsKey(itemName))
				{
					Dictionary<string, int> dictionary3;
					Dictionary<string, int> dictionary2 = dictionary3 = dictionary;
					string key2;
					string key = key2 = itemName;
					int num = dictionary3[key2];
					dictionary2[key] = num + 1;
				}
				else
				{
					dictionary.Add(itemName, 1);
				}
			}
		}
		return dictionary;
	}

	// Token: 0x06001A47 RID: 6727 RVA: 0x000B3940 File Offset: 0x000B1B40
	public int GetItemInventoryCount()
	{
		return this.CountItemsOfType(eItemType.Equipment);
	}

	// Token: 0x06001A48 RID: 6728 RVA: 0x000B394C File Offset: 0x000B1B4C
	public int CountItemsOfType(eItemType type)
	{
		if (this._characterRecord == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < this._characterRecord.EquipmentRecord.items.Count; i++)
		{
			if (this._characterRecord.EquipmentRecord.items[i].Model != null)
			{
				num += ((this._characterRecord.EquipmentRecord.items[i].Model.itemType != type) ? 0 : 1);
			}
		}
		return num;
	}

	// Token: 0x06001A49 RID: 6729 RVA: 0x000B39E8 File Offset: 0x000B1BE8
	public int CountNewItemsOfType(eItemType type)
	{
		if (this._characterRecord == null || this._characterRecord.EquipmentRecord.items == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < this._characterRecord.EquipmentRecord.items.Count; i++)
		{
			ItemInstance itemInstance = this._characterRecord.EquipmentRecord.items[i];
			if (itemInstance != null)
			{
				num += ((itemInstance.Model.itemType != type || !this._characterRecord.EquipmentRecord.IsItemNew(itemInstance)) ? 0 : 1);
			}
		}
		return num;
	}

	// Token: 0x06001A4A RID: 6730 RVA: 0x000B3A90 File Offset: 0x000B1C90
	public List<ItemInstance> GetItemInventory()
	{
		return (this._characterRecord != null) ? this._characterRecord.EquipmentRecord.items : new List<ItemInstance>();
	}

	// Token: 0x06001A4B RID: 6731 RVA: 0x000B3AB8 File Offset: 0x000B1CB8
	public List<ItemInstance> GetMutableItemInventory()
	{
		return (this._characterRecord != null) ? new List<ItemInstance>(this._characterRecord.EquipmentRecord.items) : new List<ItemInstance>();
	}

	// Token: 0x06001A4C RID: 6732 RVA: 0x000B3AF0 File Offset: 0x000B1CF0
	public List<ItemInstance> GetEquippableItems()
	{
		List<ItemInstance> list = new List<ItemInstance>();
		foreach (ItemInstance itemInstance in this.GetItemInventory())
		{
			if (itemInstance.Model.itemType == eItemType.Equipment)
			{
				list.Add(itemInstance);
			}
		}
		return list;
	}

	// Token: 0x06001A4D RID: 6733 RVA: 0x000B3B70 File Offset: 0x000B1D70
	public List<ItemInstance> GetNonEquippableItems()
	{
		List<ItemInstance> list = new List<ItemInstance>();
		foreach (ItemInstance itemInstance in this.GetItemInventory())
		{
			if (itemInstance.Model.itemType != eItemType.Equipment)
			{
				list.Add(itemInstance);
			}
		}
		return list;
	}

	// Token: 0x06001A4E RID: 6734 RVA: 0x000B3BF0 File Offset: 0x000B1DF0
	public bool IsWeaponVarietyEquipped(eWeaponVariety variety)
	{
		Equipment equipment = this._equipmentSwapSystem.GetEquipment(Equipment.eSlot.Weapon);
		return equipment != null && equipment.EquipmentModel.weaponVariety == variety;
	}

	// Token: 0x06001A4F RID: 6735 RVA: 0x000B3C24 File Offset: 0x000B1E24
	public Equipment GetEquipmentInSlot(Equipment.eSlot slot)
	{
		return this._equipmentSwapSystem.GetEquipment(slot);
	}

	// Token: 0x06001A50 RID: 6736 RVA: 0x000B3C34 File Offset: 0x000B1E34
	public int GetEquippedItemScore()
	{
		if (this._characterRecord == null)
		{
			return 0;
		}
		float num = 0f;
		for (int i = 0; i < 7; i++)
		{
			ItemInstance equippedItemBySlot = this._characterRecord.EquipmentRecord.GetEquippedItemBySlot((eItemSlot)i);
			if (equippedItemBySlot != null)
			{
				num += equippedItemBySlot.ItemScore;
			}
		}
		return Convert.ToInt32(num);
	}

	// Token: 0x06001A51 RID: 6737 RVA: 0x000B3C90 File Offset: 0x000B1E90
	public ItemInstance GetItem(int slot)
	{
		return (slot < 0 || slot >= this._activeItems.Length) ? null : this._activeItems[slot];
	}

	// Token: 0x06001A52 RID: 6738 RVA: 0x000B3CB8 File Offset: 0x000B1EB8
	public ItemInstance GetItem(eItemSlot slot)
	{
		return this.GetItem((int)slot);
	}

	// Token: 0x06001A53 RID: 6739 RVA: 0x000B3CC4 File Offset: 0x000B1EC4
	public void MarkInventoryChanged()
	{
		if (this.ItemInventoryChangedEvent != null)
		{
			this.ItemInventoryChangedEvent();
		}
	}

	// Token: 0x06001A54 RID: 6740 RVA: 0x000B3CDC File Offset: 0x000B1EDC
	public void PowerUpItem(ItemInstance item, IEnumerable<ItemInstance> sacrifices)
	{
		this.UpdateThenExecute(delegate
		{
			this._equipmentAPI.PowerUp(CharacterManager.Instance.CurrentCharacter.Id, item, sacrifices, delegate(eResponseCode response, ItemInstance newItem, long newGoldValue)
			{
				if (response.CheckAndShowModal(null))
				{
					UnityEngine.Debug.LogWarning("AppRatingManager substitute needed!");
					EventManager.instance.Raise(new FuseOrPowerUpSpiritEvent());
					this.OnItemPowerUp(newItem);
				}
				else if (this.ResponseFailureEvent != null)
				{
					this.ResponseFailureEvent();
				}
			});
		});
	}

	// Token: 0x06001A55 RID: 6741 RVA: 0x000B3D18 File Offset: 0x000B1F18
	public void EvolveItem(ItemInstance item)
	{
		if (!item.CanEvolve)
		{
			DebugSystem.LogError("Attempting to evolve an item that can not be evolved!");
			return;
		}
		this.UpdateThenExecute(delegate
		{
			List<ItemInstance> items = this._characterRecord.EquipmentRecord.GetItems(item.Model.evolutionIngredients, new List<int>
			{
				item.UID
			});
			this._equipmentAPI.Evolve(CharacterManager.Instance.CurrentCharacter.Id, item, items, delegate(eResponseCode response, ItemInstance newItem, long newGoldValue)
			{
				if (response.CheckAndShowModal(null))
				{
					if (newItem != null)
					{
						this.UpdateEquipment();
						UnityEngine.Debug.LogWarning("AppRatingManager substitute needed!");
						EventManager.instance.Raise(new FuseOrPowerUpSpiritEvent());
						if (this._characterRecord.CustomizationRecord.IsGearLocked(item))
						{
							this._characterRecord.CustomizationRecord.LockGear(newItem);
						}
						if (item.Model.IsFragment)
						{
							this._characterRecord.EquipmentRecord.MarkItemAsNew(newItem);
						}
						this.OnItemEvolve(newItem);
					}
				}
				else if (this.ResponseFailureEvent != null)
				{
					this.ResponseFailureEvent();
				}
			});
		});
	}

	// Token: 0x06001A56 RID: 6742 RVA: 0x000B3D68 File Offset: 0x000B1F68
	public void MultiUpgradeItem(List<ItemInstance> items, List<List<ItemInstance>> ingredients)
	{
		this.UpdateThenExecute(delegate
		{
			this._equipmentAPI.MultiEvolve(CharacterManager.Instance.CurrentCharacter.Id, items, ingredients, delegate(eResponseCode response, IEnumerable<ItemInstance> newItems, long newGoldValue)
			{
				if (response.CheckAndShowModal(null))
				{
					this.UpdateEquipment();
					this.OnItemsEvolve((List<ItemInstance>)newItems);
				}
				else if (this.ResponseFailureEvent != null)
				{
					this.ResponseFailureEvent();
				}
			});
		});
	}

	// Token: 0x06001A57 RID: 6743 RVA: 0x000B3DA4 File Offset: 0x000B1FA4
	public void SalvageItems(List<ItemInstance> items, System.Action<bool> onComplete)
	{
		this.IsSelling = true;
		this.UpdateThenExecute(delegate
		{
			if (this == null)
			{
				this.IsSelling = false;
				return;
			}
			this._equipmentAPI.Salvage(CharacterManager.Instance.CurrentCharacter.Id, items, delegate(eResponseCode response, List<GearInstance> results)
			{
				this.IsSelling = false;
				if (this == null)
				{
					return;
				}
				bool flag = response.CheckAndShowModal(null);
				if (flag)
				{
					EventManager.instance.Raise(new SalvageItemEvent());
					FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_Inventory_SellItem, true);
					GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_GearListModal", UIHierarchyHelper.eUIType.None, null, false);
					gameObject.GetComponent<GearListModal>().Show(results);
					this.MarkInventoryChanged();
				}
				else if (this.ResponseFailureEvent != null)
				{
					this.ResponseFailureEvent();
				}
				if (onComplete != null)
				{
					onComplete(flag);
				}
			});
		});
	}

	// Token: 0x06001A58 RID: 6744 RVA: 0x000B3DE8 File Offset: 0x000B1FE8
	public void SellItems(List<ItemInstance> items, System.Action<bool> onComplete)
	{
		this.IsSelling = true;
		this.UpdateThenExecute(delegate
		{
			if (this == null)
			{
				this.IsSelling = false;
				return;
			}
			this._equipmentAPI.Sell(CharacterManager.Instance.CurrentCharacter.Id, items, delegate(eResponseCode response, long newGoldValue)
			{
				this.IsSelling = false;
				if (this == null)
				{
					return;
				}
				bool flag = response.CheckAndShowModal(null);
				if (flag)
				{
					EventManager.instance.Raise(new SellItemEvent());
					FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_Inventory_SellItem, true);
					this.MarkInventoryChanged();
				}
				else if (this.ResponseFailureEvent != null)
				{
					this.ResponseFailureEvent();
				}
				if (onComplete != null)
				{
					onComplete(flag);
				}
			});
		});
	}

	// Token: 0x06001A59 RID: 6745 RVA: 0x000B3E2C File Offset: 0x000B202C
	private void UpdateThenExecute(System.Action action)
	{
		if (action == null)
		{
			return;
		}
		if (CharacterManager.Instance.CurrentCharacter.EquipmentRecord.IsDirty)
		{
			CharacterManager.Instance.CurrentCharacter.EquipmentRecord.Update(delegate(eResponseCode response)
			{
				action();
			}, false);
		}
		else
		{
			action();
		}
	}

	// Token: 0x06001A5A RID: 6746 RVA: 0x000B3E9C File Offset: 0x000B209C
	public void BuyItemSlots(System.Action<eResponseCode, int, int> callback = null)
	{
		this._equipmentAPI.BuySlots(CharacterManager.Instance.CurrentCharacter.Id, delegate(eResponseCode responseCode, int maxItems, int hardCurrency)
		{
			DungeonTelemetryManager dungeonTelemetryManager = DungeonTelemetryManager.Current();
			if (dungeonTelemetryManager != null)
			{
				dungeonTelemetryManager.CountItemInventoryPurchase();
			}
			callback(responseCode, maxItems, hardCurrency);
		});
	}

	// Token: 0x06001A5B RID: 6747 RVA: 0x000B3EDC File Offset: 0x000B20DC
	private void OnItemSetChanged()
	{
		this.ActivateSet();
		CharacterUtils.SetupEquipment(this._equipmentSwapSystem, this._characterRecord);
		if (this.ItemSetSwitchedEvent != null)
		{
			this.ItemSetSwitchedEvent();
		}
	}

	// Token: 0x06001A5C RID: 6748 RVA: 0x000B3F0C File Offset: 0x000B210C
	private void ActivateSet()
	{
		ItemSet set = this._remoteItemSet ?? this._characterRecord.EquipmentRecord.GetCurrentItemSet();
		ItemInventoryComponent.EachItemSlot(delegate(eItemSlot slot)
		{
			ItemInstance item = this.GetItem((int)slot);
			ItemInstance item2 = set.GetItem((int)slot);
			if ((item != null && !item.IsEqual(item2)) || (item == null && item2 != null))
			{
				this.ActivateItem(slot, item2);
			}
		});
	}

	// Token: 0x06001A5D RID: 6749 RVA: 0x000B3F5C File Offset: 0x000B215C
	public List<ItemInstance> GetItemsOfModel(ItemModel model)
	{
		return this.GetItemInventory().FindAll((ItemInstance i) => i != null && i.Model != null && i.Model == model);
	}

	// Token: 0x06001A5E RID: 6750 RVA: 0x000B3F90 File Offset: 0x000B2190
	public ItemInstance GetMaxLevelItemOfModel(ItemModel model)
	{
		int num = 0;
		return this.GetMaxLevelItemOfModel(model, ref num);
	}

	// Token: 0x06001A5F RID: 6751 RVA: 0x000B3FA8 File Offset: 0x000B21A8
	public ItemInstance GetMaxLevelItemOfModel(ItemModel model, ref int level)
	{
		ItemInstance itemInstance = null;
		List<ItemInstance> itemInventory = this.GetItemInventory();
		for (int i = 0; i < itemInventory.Count; i++)
		{
			if (itemInventory[i].Model == model && itemInventory[i].PowerUpLevel > level)
			{
				itemInstance = itemInventory[i];
				level = itemInstance.PowerUpLevel;
			}
		}
		return itemInstance;
	}

	// Token: 0x06001A60 RID: 6752 RVA: 0x000B4010 File Offset: 0x000B2210
	private void OnItemActivated(ItemInstance item, eItemSlot slot)
	{
		if (this.ItemActivatedEvent != null)
		{
			this.ItemActivatedEvent(item, slot);
		}
	}

	// Token: 0x06001A61 RID: 6753 RVA: 0x000B402C File Offset: 0x000B222C
	private void OnItemDeactivated(ItemInstance item, eItemSlot slot)
	{
		if (this.ItemDeactivatedEvent != null)
		{
			this.ItemDeactivatedEvent(item, slot);
		}
	}

	// Token: 0x06001A62 RID: 6754 RVA: 0x000B4048 File Offset: 0x000B2248
	private void OnItemPowerUp(ItemInstance newItem)
	{
		if (newItem.IsEquippedInCurrentSet)
		{
			this.ActivateItem(newItem.Model.slot, newItem);
		}
		if (this.ItemPowerUpEvent != null)
		{
			this.ItemPowerUpEvent(newItem);
		}
		if (this.ItemInventoryChangedEvent != null)
		{
			this.ItemInventoryChangedEvent();
		}
	}

	// Token: 0x06001A63 RID: 6755 RVA: 0x000B40A0 File Offset: 0x000B22A0
	private void OnItemEvolve(ItemInstance newItem)
	{
		if (newItem.IsEquippedInCurrentSet)
		{
			this.ActivateItem(newItem.Model.slot, newItem);
		}
		if (this.ItemEvolveEvent != null)
		{
			this.ItemEvolveEvent(newItem);
		}
		if (this.ItemInventoryChangedEvent != null)
		{
			this.ItemInventoryChangedEvent();
		}
	}

	// Token: 0x06001A64 RID: 6756 RVA: 0x000B40F8 File Offset: 0x000B22F8
	private void OnItemsEvolve(List<ItemInstance> newItems)
	{
		for (int i = 0; i < newItems.Count; i++)
		{
			if (newItems[i].IsEquippedInCurrentSet)
			{
				this.ActivateItem(newItems[i].Model.slot, newItems[i]);
			}
		}
		if (this.MultiItemEvolveEvent != null)
		{
			this.MultiItemEvolveEvent(newItems);
		}
		if (this.ItemInventoryChangedEvent != null)
		{
			this.ItemInventoryChangedEvent();
		}
	}

	// Token: 0x06001A65 RID: 6757 RVA: 0x000B4178 File Offset: 0x000B2378
	private void OnItemsLoad()
	{
		DebugSystem.Log("Items loaded, re-initializing", LogType.Log);
		this.ActivateSet();
	}

	// Token: 0x06001A66 RID: 6758 RVA: 0x000B418C File Offset: 0x000B238C
	public int GetReplacedMetaPower(ItemInstance current, ItemInstance replaced)
	{
		StatsComponent component = base.GetComponent<StatsComponent>();
		if (component == null)
		{
			return 0;
		}
		eItemSlot slot;
		if (current != null)
		{
			slot = current.Model.slot;
		}
		else
		{
			slot = replaced.Model.slot;
		}
		this.ApplyBonuses(slot, replaced);
		int currentMetaPower = component.GetCurrentMetaPower(eDamageType.None, 1);
		this.ApplyBonuses(slot, current);
		return currentMetaPower;
	}

	// Token: 0x06001A67 RID: 6759 RVA: 0x000B41EC File Offset: 0x000B23EC
	public int GetReplacedMetaPower(ItemInstance current, ItemInstance replaced, out int offense, out int defense)
	{
		StatsComponent component = base.GetComponent<StatsComponent>();
		if (component == null)
		{
			offense = 0;
			defense = 0;
			return 0;
		}
		eItemSlot slot;
		if (current != null)
		{
			slot = current.Model.slot;
		}
		else
		{
			slot = replaced.Model.slot;
		}
		this.ApplyBonuses(slot, replaced);
		int currentMetaPower = component.GetCurrentMetaPower(eDamageType.None, 1);
		offense = component.GetCurrentOffense(eElement.None);
		defense = component.GetCurrentDefense(eDamageType.None, false);
		this.ApplyBonuses(slot, current);
		return currentMetaPower;
	}

	// Token: 0x06001A68 RID: 6760 RVA: 0x000B4268 File Offset: 0x000B2468
	public void ApplyBonuses(eItemSlot slot, ItemInstance item)
	{
		StatsComponent component = base.GetComponent<StatsComponent>();
		if (component == null)
		{
			return;
		}
		List<StatModifier> list = null;
		this._statModifiersBySlot.TryGetValue(slot, out list);
		if (list != null)
		{
			foreach (StatModifier modifier in list)
			{
				component.RemoveModifier(modifier);
			}
			this._statModifiersBySlot[slot] = null;
		}
		if (item != null)
		{
			list = item.GetCombinedModifiers(list);
			foreach (StatModifier modifier2 in list)
			{
				component.AddModifier(modifier2);
			}
			this._statModifiersBySlot[slot] = list;
		}
	}

	// Token: 0x06001A69 RID: 6761 RVA: 0x000B4370 File Offset: 0x000B2570
	public void RemoveBonuses(ItemInstance item)
	{
		StatsComponent component = base.GetComponent<StatsComponent>();
		if (component == null)
		{
			return;
		}
		List<StatModifier> list = null;
		this._statModifiersBySlot.TryGetValue(item.Model.slot, out list);
		if (list != null)
		{
			foreach (StatModifier modifier in list)
			{
				component.RemoveModifier(modifier);
			}
		}
		this._statModifiersBySlot[item.Model.slot] = null;
	}

	// Token: 0x06001A6A RID: 6762 RVA: 0x000B4420 File Offset: 0x000B2620
	public void ValidateItemInstances()
	{
		ItemInventoryComponent.EachItemSlot(delegate(eItemSlot slot)
		{
			ItemInstance item = this.GetItem((int)slot);
			ItemInstance equippedItemBySlot = this._characterRecord.EquipmentRecord.GetEquippedItemBySlot(slot);
			if (item == null)
			{
				return;
			}
			if (!item.IsEqual(equippedItemBySlot))
			{
				this.OnItemEquipped(slot, equippedItemBySlot);
			}
		});
	}

	// Token: 0x06001A6B RID: 6763 RVA: 0x000B4434 File Offset: 0x000B2634
	public void EachActiveItem(System.Action<int, ItemInstance> action)
	{
		int num = 0;
		foreach (ItemInstance arg in this._activeItems)
		{
			action(num, arg);
			num++;
		}
	}

	// Token: 0x06001A6C RID: 6764 RVA: 0x000B4470 File Offset: 0x000B2670
	public static void EachItemSlot(System.Action<eItemSlot> action)
	{
		if (action == null)
		{
			return;
		}
		foreach (object obj in Enum.GetValues(typeof(eItemSlot)))
		{
			eItemSlot eItemSlot = (eItemSlot)((int)obj);
			if (eItemSlot != eItemSlot.Invalid)
			{
				if (eItemSlot >= eItemSlot.CodeEnd)
				{
					break;
				}
				action(eItemSlot);
			}
		}
	}

	// Token: 0x06001A6D RID: 6765 RVA: 0x000B4508 File Offset: 0x000B2708
	private void OnDestroy()
	{
		if (this._characterRecord != null)
		{
			this._characterRecord.CustomizationRecord.onHideHelmChange -= this.SetHideHelm;
			this._characterRecord.CustomizationRecord.onHideBackpackChange -= this.SetHideBackpack;
		}
	}

	// Token: 0x06001A6E RID: 6766 RVA: 0x000B4558 File Offset: 0x000B2758
	public bool HasSeenItem(ItemModel itemModel)
	{
		return this._characterRecord != null && this._characterRecord.EquipmentRecord.HasSeenItem(itemModel);
	}

	// Token: 0x06001A6F RID: 6767 RVA: 0x000B4578 File Offset: 0x000B2778
	public void MarkItemAsSeen(ItemModel itemModel)
	{
		if (this._characterRecord == null)
		{
			return;
		}
		this._characterRecord.EquipmentRecord.MarkItemAsSeen(itemModel);
	}

	// Token: 0x06001A70 RID: 6768 RVA: 0x000B4598 File Offset: 0x000B2798
	public void ClearLootedItems()
	{
		this._tempInventory = new List<ItemInstance>();
	}

	// Token: 0x040014D6 RID: 5334
	public const int DefaultMaxItems = 10;

	// Token: 0x040014D7 RID: 5335
	private ReplicationView _viewRPC;

	// Token: 0x040014D8 RID: 5336
	private CharacterRecord _characterRecord;

	// Token: 0x040014D9 RID: 5337
	private eGender _gender;

	// Token: 0x040014DA RID: 5338
	private eClass _class;

	// Token: 0x040014DB RID: 5339
	private EquipmentSwapSystem _equipmentSwapSystem;

	// Token: 0x040014DC RID: 5340
	private ItemInstance _defaultWeapon;

	// Token: 0x040014DD RID: 5341
	private List<ItemInstance> _dungeonItems;

	// Token: 0x040014DE RID: 5342
	private EquipmentAPI _equipmentAPI;

	// Token: 0x040014DF RID: 5343
	private ItemInstance[] _activeItems;

	// Token: 0x040014E0 RID: 5344
	private Dictionary<eItemSlot, List<StatModifier>> _statModifiersBySlot = new Dictionary<eItemSlot, List<StatModifier>>();

	// Token: 0x040014E1 RID: 5345
	private List<ItemInstance> _tempInventory;

	// Token: 0x040014E2 RID: 5346
	public int numWeapons;

	// Token: 0x040014E3 RID: 5347
	public int numComponents;

	// Token: 0x040014E4 RID: 5348
	public int numGear;

	// Token: 0x040014E5 RID: 5349
	private ItemSet _remoteItemSet;

	// Token: 0x040014E6 RID: 5350
	private ArmorySetModel _remoteVanitySet;

	// Token: 0x02000B68 RID: 2920
	// (Invoke) Token: 0x060058DC RID: 22748
	public delegate void OnDyeChange(DyeModel inDyeData, DyeModel.eType inType);
}

using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A5B RID: 2651
[Tutorial("Reward Icon", "SelectRewardIcon", "EditRewardIcon", true, -1, null)]
public class RewardIcon : MonoBehaviour
{
	// Token: 0x140000DE RID: 222
	// (add) Token: 0x06005119 RID: 20761 RVA: 0x001A0F5C File Offset: 0x0019F15C
	// (remove) Token: 0x0600511A RID: 20762 RVA: 0x001A0F78 File Offset: 0x0019F178
	public event System.Action OnTapEvent;

	// Token: 0x17000D0C RID: 3340
	// (get) Token: 0x0600511B RID: 20763 RVA: 0x001A0F94 File Offset: 0x0019F194
	// (set) Token: 0x0600511C RID: 20764 RVA: 0x001A0F9C File Offset: 0x0019F19C
	public GearModel Model { get; private set; }

	// Token: 0x0600511D RID: 20765 RVA: 0x001A0FA8 File Offset: 0x0019F1A8
	public static RewardIcon Create(GameObject parent, GearModel gear)
	{
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/General/UI_GenericReward_Icon");
		RewardIcon component = NGUITools.AddChild(parent, gameObject).GetComponent<RewardIcon>();
		component.SetGearModel(gear, 1);
		Assets.Unload(gameObject);
		return component;
	}

	// Token: 0x0600511E RID: 20766 RVA: 0x001A0FE0 File Offset: 0x0019F1E0
	public static RewardIcon Create(GameObject parent, GearInstance gear)
	{
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/General/UI_GenericReward_Icon");
		RewardIcon component = NGUITools.AddChild(parent, gameObject).GetComponent<RewardIcon>();
		component.SetGearInstance(gear, 1);
		Assets.Unload(gameObject);
		return component;
	}

	// Token: 0x0600511F RID: 20767 RVA: 0x001A1018 File Offset: 0x0019F218
	public static RewardIcon Create(GameObject parent, RedeemerItem redeemer, bool showQuantity = false, bool isNew = false)
	{
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/General/UI_GenericReward_Icon");
		RewardIcon component = NGUITools.AddChild(parent, gameObject).GetComponent<RewardIcon>();
		component.showQuantity = showQuantity;
		component.SetRedeemer(redeemer, isNew);
		Assets.Unload(gameObject);
		return component;
	}

	// Token: 0x06005120 RID: 20768 RVA: 0x001A1054 File Offset: 0x0019F254
	public void SetRedeemer(RedeemerItem redeemer, bool isNew = false)
	{
		this.Model = null;
		if (this._boxCollider != null)
		{
			this._boxCollider.enabled = true;
		}
		if (this._inventoryItem != null)
		{
			this._inventoryItem.gameObject.SetActive(false);
		}
		if (this._spiritItem != null)
		{
			this._spiritItem.gameObject.SetActive(false);
		}
		if (this._stackedDisplay != null)
		{
			this._stackedDisplay.Hide();
		}
		this.icon.SetTexture(string.Empty, string.Empty);
		this.prizeType = redeemer.GetPrizeType();
		GearInstance prizeGearInstance = redeemer.GetPrizeGearInstance();
		if (prizeGearInstance != null)
		{
			if (prizeGearInstance is ItemInstance)
			{
				(prizeGearInstance as ItemInstance).IsNewInDungeon = isNew;
			}
			this.SetGearInstance(prizeGearInstance, redeemer.Quantity);
		}
		else
		{
			GearModel prizeGear = redeemer.GetPrizeGear();
			if (prizeGear != null)
			{
				this.SetGearModel(prizeGear, redeemer.Quantity);
			}
			else if (this.prizeType == PrizeData.PrizeType.LootList)
			{
				bool flag = true;
				LootListServerData.DisplayInformation lootList = redeemer.GetLootList();
				eItemRarity eItemRarity = (lootList != null) ? lootList.itemRarity : eItemRarity.Common;
				this.icon.SetLootList(lootList);
				this.icon.OnPressEvent += this.OnIconPress;
				if (eItemRarity == eItemRarity.Invalid)
				{
					LootSubListServerData lootListItems = redeemer.GetLootListItems();
					List<ItemModel> items = lootListItems.Items;
					bool flag2 = true;
					Color? color = null;
					for (int i = 0; i < items.Count; i++)
					{
						if (flag)
						{
							if (eItemRarity == eItemRarity.Invalid)
							{
								eItemRarity = items[i].rarity;
							}
							else if (eItemRarity != items[i].rarity && items[i].rarity != eItemRarity.Invalid)
							{
								flag = false;
							}
						}
						if (flag2)
						{
							if (color == null)
							{
								color = new Color?(items[i].TierColor);
							}
							else if (color.Value != items[i].TierColor)
							{
								flag2 = false;
							}
						}
					}
					if (!flag)
					{
						if (flag2 && color != null)
						{
							this.SetQuantity(color.Value, "SWK_Frame_Stacking", redeemer.Quantity);
						}
						else
						{
							this.SetQuantity(Color.white, "SWK_Frame_Stacking", redeemer.Quantity);
						}
					}
				}
				if (flag)
				{
					this.SetQuantity(eItemRarity, redeemer.Quantity);
				}
			}
			else
			{
				this.icon.SetRedeemer(redeemer);
				this.Model = this.icon.Model;
				this.SetQuantity(GearUtils.GetItemRarity(this.Model), redeemer.Quantity);
			}
		}
		if (this.nameLabel != null)
		{
			this.nameLabel.LiteralText = redeemer.GetLocalizedPrizeName();
		}
	}

	// Token: 0x06005121 RID: 20769 RVA: 0x001A134C File Offset: 0x0019F54C
	public void SetGearModel(GearModel gear, int quantity = 1)
	{
		if (gear is ItemModel)
		{
			this.SetGearInstance(new ItemInstance(gear as ItemModel), quantity);
		}
		else if (gear is SpiritModel)
		{
			this.SetGearInstance(new SpiritInstance(gear as SpiritModel), quantity);
		}
		else
		{
			this.icon.SetModel(gear, quantity);
			this.Model = gear;
			this.SetQuantity(GearUtils.GetItemRarity(this.Model), quantity);
		}
	}

	// Token: 0x06005122 RID: 20770 RVA: 0x001A13C4 File Offset: 0x0019F5C4
	private void SetGearInstance(GearInstance gear, int quantity = 1)
	{
		this.icon.SetSprite(string.Empty, null);
		if (gear is ItemInstance)
		{
			GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_InventoryItem_Container");
			if (this._inventoryItem == null)
			{
				this._inventoryItem = NGUITools.AddChild(base.gameObject, gameObject).GetComponent<InventoryItemController>();
			}
			this._inventoryItem.gameObject.SetActive(true);
			this._inventoryItem.SetGearInstance(eGearDisplayMode.Reward, gear as ItemInstance);
			this._inventoryItem.OnPressEvent += this.OnPressHandler;
			Assets.Unload(gameObject);
		}
		else
		{
			GameObject gameObject2 = Assets.Load<GameObject>("UIPrefabs/Crew/UI_CrewItem_Container");
			if (this._spiritItem == null)
			{
				this._spiritItem = NGUITools.AddChild(base.gameObject, gameObject2).GetComponent<SpiritItemController>();
			}
			this._spiritItem.gameObject.SetActive(true);
			this._spiritItem.SetGearInstance(eGearDisplayMode.Reward, gear as SpiritInstance);
			this._spiritItem.OnPressEvent += this.OnPressHandler;
			Assets.Unload(gameObject2);
		}
		this.Model = gear.GearModel;
		this.SetQuantity(GearUtils.GetItemRarity(this.Model), quantity);
		if (this._boxCollider == null)
		{
			this._boxCollider = this.icon.GetComponent<BoxCollider>();
		}
		if (this._boxCollider != null)
		{
			this._boxCollider.enabled = false;
		}
	}

	// Token: 0x06005123 RID: 20771 RVA: 0x001A153C File Offset: 0x0019F73C
	public void ChangeDisplayMode(eGearDisplayMode mode)
	{
		if (this._inventoryItem != null)
		{
			this._inventoryItem.SetDisplayMode(mode, false);
		}
		if (this._spiritItem != null)
		{
			this._spiritItem.SetDisplayMode(mode, false);
		}
	}

	// Token: 0x06005124 RID: 20772 RVA: 0x001A1588 File Offset: 0x0019F788
	private void OnIconPress(bool isPress)
	{
		this.OnPressHandler(isPress, false);
	}

	// Token: 0x06005125 RID: 20773 RVA: 0x001A1594 File Offset: 0x0019F794
	private void OnPressHandler(bool isPress, bool wasDragged)
	{
		if (this.OnTapEvent != null && !isPress && !wasDragged)
		{
			this.OnTapEvent();
		}
	}

	// Token: 0x06005126 RID: 20774 RVA: 0x001A15C4 File Offset: 0x0019F7C4
	private void TryCreateStackedDisplay()
	{
		if (this._inventoryItem != null)
		{
			this._stackedDisplay = this._inventoryItem.GetStackedDisplay();
		}
		else if (this._stackedDisplay == null)
		{
			this._stackedDisplay = StackedDisplay.CreateStackedDisplay(base.gameObject, this.stackedNumberContainer, this.stackedNumberLabel, this.stackedNumberFrame);
		}
	}

	// Token: 0x06005127 RID: 20775 RVA: 0x001A162C File Offset: 0x0019F82C
	private void HideQuantity()
	{
		if (this._stackedDisplay != null)
		{
			this._stackedDisplay.Hide();
		}
		if (this.quantityLabel != null)
		{
			this.quantityLabel.LiteralText = string.Empty;
		}
	}

	// Token: 0x06005128 RID: 20776 RVA: 0x001A166C File Offset: 0x0019F86C
	private void SetQuantity(eItemRarity rarity, int number)
	{
		this.HideQuantity();
		if (this.showQuantity)
		{
			if (rarity != eItemRarity.Invalid)
			{
				this.TryCreateStackedDisplay();
				this._stackedDisplay.SetStackedNumber(rarity, number);
			}
			else if (this.quantityLabel != null)
			{
				this.quantityLabel.SetLiteralText(number.ToString());
			}
		}
	}

	// Token: 0x06005129 RID: 20777 RVA: 0x001A16CC File Offset: 0x0019F8CC
	private void SetQuantity(Color frameColor, string frameSprite, int number)
	{
		this.HideQuantity();
		if (this.showQuantity)
		{
			this.TryCreateStackedDisplay();
			this._stackedDisplay.SetStackedNumber(frameColor, frameSprite, number);
		}
	}

	// Token: 0x040055B9 RID: 21945
	public UILabel quantityLabel;

	// Token: 0x040055BA RID: 21946
	public UILabel nameLabel;

	// Token: 0x040055BB RID: 21947
	public FusionIcon icon;

	// Token: 0x040055BC RID: 21948
	public bool showQuantity;

	// Token: 0x040055BD RID: 21949
	public PrizeData.PrizeType prizeType;

	// Token: 0x040055BE RID: 21950
	private InventoryItemController _inventoryItem;

	// Token: 0x040055BF RID: 21951
	private SpiritItemController _spiritItem;

	// Token: 0x040055C0 RID: 21952
	private BoxCollider _boxCollider;

	// Token: 0x040055C1 RID: 21953
	public GameObject stackedNumberContainer;

	// Token: 0x040055C2 RID: 21954
	public UILabel stackedNumberLabel;

	// Token: 0x040055C3 RID: 21955
	public UISprite stackedNumberFrame;

	// Token: 0x040055C4 RID: 21956
	private StackedDisplay _stackedDisplay;
}

using System;
using UnityEngine;

// Token: 0x020009F4 RID: 2548
public class ItemIconUI : GearIconUI
{
	// Token: 0x17000CB2 RID: 3250
	// (get) Token: 0x06004DB5 RID: 19893 RVA: 0x0018F910 File Offset: 0x0018DB10
	// (set) Token: 0x06004DB6 RID: 19894 RVA: 0x0018F918 File Offset: 0x0018DB18
	public override GearInstance Gear
	{
		get
		{
			return this._model;
		}
		protected set
		{
			this._model = (value as ItemInstance);
		}
	}

	// Token: 0x06004DB7 RID: 19895 RVA: 0x0018F928 File Offset: 0x0018DB28
	public void SetItem(ItemInstance item, bool isRelicReveal = false, int quantity = 1)
	{
		this._itemController = this.itemPlaceholder.GetGameObject().GetComponent<InventoryItemController>();
		this._itemController.SetGearInstance(base.DisplayMode, item);
		if (base.DisplayMode != eGearDisplayMode.GachaReveal)
		{
			this._itemController.ShowGreenBanner();
		}
		bool flag = quantity > 1;
		this.amountLabel.gameObject.SetActive(flag);
		if (flag)
		{
			this.amountLabel.LiteralText = quantity.ToString();
		}
		base.IsRelicRevealIcon = isRelicReveal;
		UnityEngine.Object.Destroy(this._itemController.GetComponent<FusionDragDropItem>());
		if (base.IsRelicRevealIcon)
		{
			if (item.Model.itemType == eItemType.Equipment)
			{
				if (item.Model.slot == eItemSlot.Weapon)
				{
					this.relicTexture.LoadMainTexture(UIConstants.GetValidVisualRarityPath("Bundles/UI/UI_Containers/Icon_Crate_Weapons_0{0}.png", item.Model.DisplayRarity));
				}
				else
				{
					this.relicTexture.LoadMainTexture(UIConstants.GetValidVisualRarityPath("Bundles/UI/UI_Containers/Icon_Crate_Gear_0{0}.png", item.Model.DisplayRarity));
				}
			}
			else
			{
				this.relicTexture.LoadMainTexture(UIConstants.GetValidVisualRarityPath("Bundles/UI/UI_Containers/Icon_Crate_Component_0{0}.png", item.Model.DisplayRarity));
			}
			this._itemController.gameObject.SetActive(false);
		}
		this.Gear = item;
	}

	// Token: 0x06004DB8 RID: 19896 RVA: 0x0018FA68 File Offset: 0x0018DC68
	protected override void CreateFlipFX()
	{
		this.PlayGreenPop();
	}

	// Token: 0x06004DB9 RID: 19897 RVA: 0x0018FA70 File Offset: 0x0018DC70
	public void PlayGreenPop()
	{
		if (!string.IsNullOrEmpty(this.greenVFX.fileName) && this._itemController.newBanner != null && this._itemController.newBanner.activeInHierarchy)
		{
			GameObject gameObject = this.greenVFX.Value as GameObject;
			if (gameObject != null)
			{
				this._flipFX = NGUITools.AddChild(this._itemController.newBanner.gameObject.GetComponentInChildren<UISprite>().gameObject, gameObject);
				GameUtils.ChangeChildrenLayers(this._flipFX, "ParticleFX");
			}
		}
	}

	// Token: 0x06004DBA RID: 19898 RVA: 0x0018FB10 File Offset: 0x0018DD10
	protected override void OnRevealEnds()
	{
		base.OnRevealEnds();
		if (this._flipFX != null)
		{
			UnityEngine.Object.Destroy(this._flipFX);
		}
	}

	// Token: 0x06004DBB RID: 19899 RVA: 0x0018FB40 File Offset: 0x0018DD40
	private void Awake()
	{
		base.DisplayMode = eGearDisplayMode.Other;
	}

	// Token: 0x06004DBC RID: 19900 RVA: 0x0018FB4C File Offset: 0x0018DD4C
	public override void ForceReveal()
	{
		base.ForceReveal();
		if (base.IsRelicRevealIcon)
		{
			this._itemController.gameObject.SetActive(true);
		}
	}

	// Token: 0x04005205 RID: 20997
	public UIPrefabPlaceholder itemPlaceholder;

	// Token: 0x04005206 RID: 20998
	private ItemInstance _model;

	// Token: 0x04005207 RID: 20999
	private GameObject _flipFX;

	// Token: 0x04005208 RID: 21000
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference greenVFX;

	// Token: 0x04005209 RID: 21001
	public UILabel amountLabel;

	// Token: 0x0400520A RID: 21002
	private InventoryItemController _itemController;
}

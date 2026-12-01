using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200077B RID: 1915
public class MerchantItemController : MerchantItemBase
{
	// Token: 0x17000785 RID: 1925
	// (get) Token: 0x06003806 RID: 14342 RVA: 0x0013C440 File Offset: 0x0013A640
	// (set) Token: 0x06003807 RID: 14343 RVA: 0x0013C448 File Offset: 0x0013A648
	public bool IsSelected
	{
		get
		{
			return this._isSelected;
		}
		set
		{
			this._isSelected = value;
			this.selectionContainer.SetActive(this._isSelected);
		}
	}

	// Token: 0x06003808 RID: 14344 RVA: 0x0013C464 File Offset: 0x0013A664
	public void Setup(MerchantItem item, Action<MerchantItem> onSelection = null)
	{
		base.Setup(item);
		this.onSelection = onSelection;
	}

	// Token: 0x06003809 RID: 14345 RVA: 0x0013C474 File Offset: 0x0013A674
	public void OnSelected()
	{
		if (this.onSelection != null)
		{
			this.onSelection(base.Item);
		}
	}

	// Token: 0x0600380A RID: 14346 RVA: 0x0013C494 File Offset: 0x0013A694
	protected override void RenderItemDetails()
	{
		this.itemTypeLabel.text = base.Item.Type;
		this.itemName.LiteralText = base.Item.LocalizedTitle;
		this.costContainer.SetActive(!base.Item.OwnItem);
		if (base.Item.Item is AbilityModel)
		{
			return;
		}
		if (base.Item.UseBasicTexture)
		{
			this.iconLocator.SetActive(false);
			this.basicIcon.gameObject.SetActive(true);
			this.basicIcon.SetTexture(base.Item.Image, string.Empty);
			Collider component = this.basicIcon.GetComponent<Collider>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
		else
		{
			this.iconLocator.SetActive(true);
			this.basicIcon.gameObject.SetActive(false);
			if (!this._itemIcon)
			{
				this._itemIcon = RewardIcon.Create(this.iconLocator, base.Item.Redeemer, false, false);
				this._itemIcon.OnTapEvent += this.OnSelected;
			}
		}
		GameStoreManager manager = Hub.Instance.GetManager<GameStoreManager>();
		GameStoreReceipt gameStoreReceipt;
		if (manager.GameStoreReceipts.TryGetValue(base.Item.StoreItem.Name, out gameStoreReceipt))
		{
			bool flag = !gameStoreReceipt.IsItemPurchasable() && !gameStoreReceipt.IsExhausted;
			this.availableIn.gameObject.SetActive(flag);
			this.alreadyOwned.gameObject.SetActive(!flag && base.Item.OwnItem);
			if (this.availableIn.gameObject.activeSelf)
			{
				this.availableIn.SetExpiration(string.Empty, gameStoreReceipt.NextGrowthTime, "ID_UI_AVAILABLE");
				UICountdown uicountdown = this.availableIn;
				uicountdown.onExpired = (Action)Delegate.Combine(uicountdown.onExpired, new Action(delegate()
				{
					this.availableIn.gameObject.SetActive(false);
					this.alreadyOwned.gameObject.SetActive(base.Item.OwnItem);
				}));
			}
		}
		else
		{
			this.alreadyOwned.gameObject.SetActive(base.Item.OwnItem);
			this.availableIn.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600380B RID: 14347 RVA: 0x0013C6CC File Offset: 0x0013A8CC
	protected override void RenderPricing()
	{
		base.RenderPricing();
		this.newTagContainer.SetActive(base.Item.IsNew);
	}

	// Token: 0x0600380C RID: 14348 RVA: 0x0013C6F8 File Offset: 0x0013A8F8
	protected virtual void OnDestroy()
	{
		this.onSelection = null;
	}

	// Token: 0x040040F3 RID: 16627
	public GameObject iconLocator;

	// Token: 0x040040F4 RID: 16628
	public FusionIcon basicIcon;

	// Token: 0x040040F5 RID: 16629
	public UILabel itemName;

	// Token: 0x040040F6 RID: 16630
	public UILabel itemTypeLabel;

	// Token: 0x040040F7 RID: 16631
	public GameObject selectionContainer;

	// Token: 0x040040F8 RID: 16632
	public GameObject newTagContainer;

	// Token: 0x040040F9 RID: 16633
	public UILabel alreadyOwned;

	// Token: 0x040040FA RID: 16634
	public UICountdown availableIn;

	// Token: 0x040040FB RID: 16635
	private RewardIcon _itemIcon;

	// Token: 0x040040FC RID: 16636
	private Action<MerchantItem> onSelection;

	// Token: 0x040040FD RID: 16637
	private bool _isSelected;
}

using System;
using System.Collections;
using System.Collections.Generic;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x020004B5 RID: 1205
	public class Offer : Dot.IDotListItem
	{
		// Token: 0x06001E3F RID: 7743 RVA: 0x0007F378 File Offset: 0x0007D578
		public Offer(Hashtable data = null)
		{
			this.OfferName = string.Empty;
			this.OfferExpireTime = -1;
			this.OfferType = string.Empty;
			this.OfferTitle = string.Empty;
			this.OfferTitleSub = string.Empty;
			this.OfferDesc = string.Empty;
			this.Locations = new List<string>();
			this.Priority = 9999;
			this._offerCost = string.Empty;
			this.Purchased = false;
			this._imageBanner = string.Empty;
			this._imageBannerS3 = false;
			this._imageSmall = string.Empty;
			this._imageSmallS3 = false;
			if (data != null)
			{
				this.OfferName = Dot.String("item_name", data, string.Empty);
				this.OfferType = Dot.String("item_category", data, string.Empty);
				this.OfferTitle = Dot.String("item_title", data, string.Empty);
				this.OfferTitleSub = Dot.String("item_title_sub", data, string.Empty);
				this.OfferDesc = Dot.String("item_desc", data, string.Empty);
				this.Locations = Dot.Array("locations", data, Dot.EmptyArray).ToList<string>();
				this.FeaturedItems = Dot.List<RedeemerItem>("featured", data, null, false);
				this.Priority = Dot.Integer("priority", data, 9999);
				this.OfferExpireTime = Dot.Integer("exp", data, -1);
				this._offerCost = Dot.String("item_cost", data, string.Empty);
				this.Purchased = Dot.Bool("purchased", data, false);
				this._imageBanner = Dot.String("item_banner", data, string.Empty);
				this._imageBannerS3 = Dot.Bool("item_banners3", data, false);
				this._imageSmall = Dot.String("item_sm_img", data, string.Empty);
				this._imageSmallS3 = Dot.Bool("item_sm_imgs3", data, false);
			}
			if (this.FeaturedItems == null)
			{
				this.FeaturedItems = new List<RedeemerItem>();
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x0007F570 File Offset: 0x0007D770
		private bool IsActive
		{
			get
			{
				if (this.Purchased)
				{
					return false;
				}
				if (this.OfferExpireTime < 0)
				{
					return false;
				}
				if (this.OfferExpireTime == 0)
				{
					return true;
				}
				int now = Time.Now;
				return this.OfferExpireTime > now;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06001E41 RID: 7745 RVA: 0x0007F5BC File Offset: 0x0007D7BC
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.OfferName) && this.IsActive;
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x0007F5D8 File Offset: 0x0007D7D8
		// (set) Token: 0x06001E43 RID: 7747 RVA: 0x0007F5E0 File Offset: 0x0007D7E0
		public string OfferName { get; private set; }

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06001E44 RID: 7748 RVA: 0x0007F5EC File Offset: 0x0007D7EC
		// (set) Token: 0x06001E45 RID: 7749 RVA: 0x0007F5F4 File Offset: 0x0007D7F4
		public int OfferExpireTime { get; private set; }

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06001E46 RID: 7750 RVA: 0x0007F600 File Offset: 0x0007D800
		// (set) Token: 0x06001E47 RID: 7751 RVA: 0x0007F608 File Offset: 0x0007D808
		public string OfferType { get; private set; }

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06001E48 RID: 7752 RVA: 0x0007F614 File Offset: 0x0007D814
		// (set) Token: 0x06001E49 RID: 7753 RVA: 0x0007F61C File Offset: 0x0007D81C
		public string OfferTitle { get; private set; }

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06001E4A RID: 7754 RVA: 0x0007F628 File Offset: 0x0007D828
		// (set) Token: 0x06001E4B RID: 7755 RVA: 0x0007F630 File Offset: 0x0007D830
		public string OfferTitleSub { get; private set; }

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06001E4C RID: 7756 RVA: 0x0007F63C File Offset: 0x0007D83C
		// (set) Token: 0x06001E4D RID: 7757 RVA: 0x0007F644 File Offset: 0x0007D844
		public string OfferDesc { get; private set; }

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001E4E RID: 7758 RVA: 0x0007F650 File Offset: 0x0007D850
		// (set) Token: 0x06001E4F RID: 7759 RVA: 0x0007F658 File Offset: 0x0007D858
		public List<string> Locations { get; private set; }

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06001E50 RID: 7760 RVA: 0x0007F664 File Offset: 0x0007D864
		// (set) Token: 0x06001E51 RID: 7761 RVA: 0x0007F66C File Offset: 0x0007D86C
		public List<RedeemerItem> FeaturedItems { get; private set; }

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06001E52 RID: 7762 RVA: 0x0007F678 File Offset: 0x0007D878
		// (set) Token: 0x06001E53 RID: 7763 RVA: 0x0007F680 File Offset: 0x0007D880
		public int Priority { get; private set; }

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06001E54 RID: 7764 RVA: 0x0007F68C File Offset: 0x0007D88C
		public string BannerPath
		{
			get
			{
				if (!this._imageBannerS3)
				{
					return this._imageBanner;
				}
				return Uri.Combine(Hub.Instance.OffersManager.cdn, this._imageBanner);
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06001E55 RID: 7765 RVA: 0x0007F6C8 File Offset: 0x0007D8C8
		public string SmallImgPath
		{
			get
			{
				if (!this._imageSmallS3)
				{
					return this._imageSmall;
				}
				return Uri.Combine(Hub.Instance.OffersManager.cdn, this._imageSmall);
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001E56 RID: 7766 RVA: 0x0007F704 File Offset: 0x0007D904
		public List<GameStorePricing> GamestorePricing
		{
			get
			{
				if (!(this.OfferType == "Gamestore"))
				{
					return null;
				}
				GameStoreItem item = Hub.Instance.GameStoreManager.GetItem(this._offerCost);
				if (item == null)
				{
					return null;
				}
				return item.Pricings;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001E57 RID: 7767 RVA: 0x0007F74C File Offset: 0x0007D94C
		public Item IAPCost
		{
			get
			{
				if (this.OfferType == "IAP")
				{
					Item[] payouts = Hub.Instance.PaymentsManager.Payouts;
					foreach (Item item in payouts)
					{
						if (item.productId == this._offerCost)
						{
							return item;
						}
					}
				}
				return null;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001E58 RID: 7768 RVA: 0x0007F7B4 File Offset: 0x0007D9B4
		public List<RedeemerItem> OfferedItems
		{
			get
			{
				List<RedeemerItem> list = new List<RedeemerItem>();
				if (this.OfferType == "Gamestore")
				{
					GameStoreItem item = Hub.Instance.GameStoreManager.GetItem(this._offerCost);
					list.AddRange(item.Redeemers);
				}
				else if (this.OfferType == "IAP")
				{
					Item[] payouts = Hub.Instance.PaymentsManager.Payouts;
					foreach (Item item2 in payouts)
					{
						if (item2.productId == this._offerCost)
						{
							list.AddRange(item2.redeemers);
							break;
						}
					}
				}
				return list;
			}
		}

		// Token: 0x040013E4 RID: 5092
		public bool DisplayOffer;

		// Token: 0x040013E5 RID: 5093
		public bool Purchased;

		// Token: 0x040013E6 RID: 5094
		private string _imageBanner;

		// Token: 0x040013E7 RID: 5095
		private bool _imageBannerS3;

		// Token: 0x040013E8 RID: 5096
		private string _imageSmall;

		// Token: 0x040013E9 RID: 5097
		private bool _imageSmallS3;

		// Token: 0x040013EA RID: 5098
		private string _offerCost;
	}
}

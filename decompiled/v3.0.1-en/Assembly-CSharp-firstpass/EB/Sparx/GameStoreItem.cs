using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000498 RID: 1176
	public class GameStoreItem
	{
		// Token: 0x06001D43 RID: 7491 RVA: 0x0007BEF0 File Offset: 0x0007A0F0
		public GameStoreItem(string cdn, List<GameStoreTag> tags, Hashtable data = null, string versionId = null, string category = null)
		{
			this.GiftTypes = new List<string>();
			this.Replacements = null;
			if (data != null)
			{
				this.Source = data;
				this.Enabled = ((Dot.Find("e", data) == null) ? Dot.Bool("enabled", data, true) : Dot.Bool("e", data, true));
				this.VersionID = ((versionId == null) ? Dot.String("version_id", data, string.Empty) : versionId);
				if (string.IsNullOrEmpty(this.VersionID))
				{
					this.VersionID = Dot.String("version_id", data, string.Empty);
				}
				this.Name = Dot.String("n", data, string.Empty);
				if (string.IsNullOrEmpty(this.Name))
				{
					this.Name = Dot.String("name", data, string.Empty);
				}
				this.Category = ((category == null) ? Dot.String("category", data, string.Empty) : category);
				if (string.IsNullOrEmpty(this.Category))
				{
					this.Category = Dot.String("category", data, string.Empty);
				}
				this.Title = Dot.String("t", data, string.Empty);
				if (string.IsNullOrEmpty(this.Title))
				{
					this.Title = Dot.String("title", data, string.Empty);
				}
				this.Description = Dot.String("d", data, string.Empty);
				if (string.IsNullOrEmpty(this.Description))
				{
					this.Description = Dot.String("desc", data, string.Empty);
				}
				this.Image = Dot.String("i", data, string.Empty);
				if (string.IsNullOrEmpty(this.Image))
				{
					this.Image = Dot.String("image", data, string.Empty);
				}
				this.FeaturedImage = Dot.String("fi", data, string.Empty);
				if (string.IsNullOrEmpty(this.FeaturedImage))
				{
					this.FeaturedImage = Dot.String("featuredimg", data, string.Empty);
				}
				this.ImageS3 = ((Dot.Find("i3", data) == null) ? Dot.Bool("images3", data, false) : Dot.Bool("i3", data, false));
				if (this.ImageS3)
				{
					this.Image = Uri.Combine(cdn, this.Image);
				}
				this.FeaturedS3 = ((Dot.Find("fi3", data) == null) ? Dot.Bool("featureds3", data, false) : Dot.Bool("fi3", data, false));
				if (this.FeaturedS3)
				{
					this.FeaturedImage = Uri.Combine(cdn, this.FeaturedImage);
				}
				this.Redeemers = Dot.List<RedeemerItem>("r", data, null, false);
				if (this.Redeemers == null)
				{
					this.Redeemers = Hub.Instance.RedeemerManager.CreateOrFind("redeemers", data, new List<RedeemerItem>());
				}
				this.Pricings = Dot.List<GameStorePricing, List<GameStoreTag>>("p", data, tags, null, false);
				if (this.Pricings == null)
				{
					this.Pricings = Dot.List<GameStorePricing, List<GameStoreTag>>("pricings", data, tags, new List<GameStorePricing>(), false);
				}
				List<GameStorePricing> list = Dot.List<GameStorePricing, List<GameStoreTag>>("rp", data, tags, null, true);
				if (list == null)
				{
					list = Dot.List<GameStorePricing, List<GameStoreTag>>("replacements", data, tags, new List<GameStorePricing>(), true);
				}
				if (list.Count > 0)
				{
					this.Replacements = new Dictionary<string, GameStorePricing>();
					foreach (GameStorePricing gameStorePricing in list)
					{
						this.Replacements[gameStorePricing.PricingID] = gameStorePricing;
					}
				}
				this.MaxPurchasable = ((Dot.Find("mp", data) == null) ? Dot.Integer("maxpurchasable", data, 0) : Dot.Integer("mp", data, 0));
				this.VerifyRedeem = ((Dot.Find("vr", data) == null) ? Dot.Bool("verifyredeem", data, false) : Dot.Bool("vr", data, false));
				ArrayList arrayList = Dot.Array("gift", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						string item = (string)obj;
						this.GiftTypes.Add(item);
					}
				}
				this.InventoryMax = Dot.Integer("invmax", data, 0);
			}
			else
			{
				this.Source = new Hashtable();
				this.Enabled = false;
				this.VersionID = string.Empty;
				this.Name = string.Empty;
				this.Category = string.Empty;
				this.Title = string.Empty;
				this.Description = string.Empty;
				this.Image = string.Empty;
				this.ImageS3 = false;
				this.Redeemers = null;
				this.Pricings = null;
				this.MaxPurchasable = 0;
				this.VerifyRedeem = false;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06001D44 RID: 7492 RVA: 0x0007C438 File Offset: 0x0007A638
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.VersionID) && !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x0007C468 File Offset: 0x0007A668
		public bool Verify()
		{
			if (!this.VerifyRedeem)
			{
				return true;
			}
			bool flag = true;
			for (int i = 0; i < this.Redeemers.Count; i++)
			{
				if (!flag)
				{
					break;
				}
				RedeemerItem item = this.Redeemers[i];
				flag = Hub.Instance.RedeemerManager.DoVerifyRedeem(item);
			}
			return flag;
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x0007C4CC File Offset: 0x0007A6CC
		public Hashtable toHashTable()
		{
			return new Hashtable
			{
				{
					"version_id",
					this.VersionID
				},
				{
					"item_name",
					this.Name
				}
			};
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x0007C504 File Offset: 0x0007A704
		public override string ToString()
		{
			List<GameStorePricing> pricings = this.Pricings;
			return string.Format("{0} - Pricings:{1} Replacements:{2}", this.Name, (pricings.Count != 1) ? pricings.Count.ToString() : pricings[0].ToString(), this.Replacements.Count);
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x0007C564 File Offset: 0x0007A764
		// (set) Token: 0x06001D49 RID: 7497 RVA: 0x0007C56C File Offset: 0x0007A76C
		public Hashtable Source { get; private set; }

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001D4A RID: 7498 RVA: 0x0007C578 File Offset: 0x0007A778
		// (set) Token: 0x06001D4B RID: 7499 RVA: 0x0007C580 File Offset: 0x0007A780
		public bool Enabled { get; private set; }

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06001D4C RID: 7500 RVA: 0x0007C58C File Offset: 0x0007A78C
		// (set) Token: 0x06001D4D RID: 7501 RVA: 0x0007C594 File Offset: 0x0007A794
		public string VersionID { get; private set; }

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06001D4E RID: 7502 RVA: 0x0007C5A0 File Offset: 0x0007A7A0
		// (set) Token: 0x06001D4F RID: 7503 RVA: 0x0007C5A8 File Offset: 0x0007A7A8
		public string Name { get; private set; }

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06001D50 RID: 7504 RVA: 0x0007C5B4 File Offset: 0x0007A7B4
		// (set) Token: 0x06001D51 RID: 7505 RVA: 0x0007C5BC File Offset: 0x0007A7BC
		public string Category { get; private set; }

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06001D52 RID: 7506 RVA: 0x0007C5C8 File Offset: 0x0007A7C8
		// (set) Token: 0x06001D53 RID: 7507 RVA: 0x0007C5D0 File Offset: 0x0007A7D0
		public string Title { get; private set; }

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x0007C5DC File Offset: 0x0007A7DC
		// (set) Token: 0x06001D55 RID: 7509 RVA: 0x0007C5E4 File Offset: 0x0007A7E4
		public string Description { get; private set; }

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06001D56 RID: 7510 RVA: 0x0007C5F0 File Offset: 0x0007A7F0
		// (set) Token: 0x06001D57 RID: 7511 RVA: 0x0007C5F8 File Offset: 0x0007A7F8
		public string Image { get; private set; }

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x0007C604 File Offset: 0x0007A804
		// (set) Token: 0x06001D59 RID: 7513 RVA: 0x0007C60C File Offset: 0x0007A80C
		public string FeaturedImage { get; private set; }

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06001D5A RID: 7514 RVA: 0x0007C618 File Offset: 0x0007A818
		// (set) Token: 0x06001D5B RID: 7515 RVA: 0x0007C620 File Offset: 0x0007A820
		public bool ImageS3 { get; private set; }

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001D5C RID: 7516 RVA: 0x0007C62C File Offset: 0x0007A82C
		// (set) Token: 0x06001D5D RID: 7517 RVA: 0x0007C634 File Offset: 0x0007A834
		public bool FeaturedS3 { get; private set; }

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001D5E RID: 7518 RVA: 0x0007C640 File Offset: 0x0007A840
		// (set) Token: 0x06001D5F RID: 7519 RVA: 0x0007C648 File Offset: 0x0007A848
		public List<RedeemerItem> Redeemers { get; private set; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001D60 RID: 7520 RVA: 0x0007C654 File Offset: 0x0007A854
		// (set) Token: 0x06001D61 RID: 7521 RVA: 0x0007C65C File Offset: 0x0007A85C
		public List<GameStorePricing> Pricings { get; private set; }

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06001D62 RID: 7522 RVA: 0x0007C668 File Offset: 0x0007A868
		// (set) Token: 0x06001D63 RID: 7523 RVA: 0x0007C670 File Offset: 0x0007A870
		private Dictionary<string, GameStorePricing> Replacements { get; set; }

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06001D64 RID: 7524 RVA: 0x0007C67C File Offset: 0x0007A87C
		// (set) Token: 0x06001D65 RID: 7525 RVA: 0x0007C684 File Offset: 0x0007A884
		public int MaxPurchasable { get; private set; }

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06001D66 RID: 7526 RVA: 0x0007C690 File Offset: 0x0007A890
		// (set) Token: 0x06001D67 RID: 7527 RVA: 0x0007C698 File Offset: 0x0007A898
		public bool VerifyRedeem { get; private set; }

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06001D68 RID: 7528 RVA: 0x0007C6A4 File Offset: 0x0007A8A4
		// (set) Token: 0x06001D69 RID: 7529 RVA: 0x0007C6AC File Offset: 0x0007A8AC
		public List<string> GiftTypes { get; private set; }

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06001D6A RID: 7530 RVA: 0x0007C6B8 File Offset: 0x0007A8B8
		// (set) Token: 0x06001D6B RID: 7531 RVA: 0x0007C6C0 File Offset: 0x0007A8C0
		public int InventoryMax { get; private set; }
	}
}

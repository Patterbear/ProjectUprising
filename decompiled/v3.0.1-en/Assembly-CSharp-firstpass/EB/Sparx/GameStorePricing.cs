using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000499 RID: 1177
	public class GameStorePricing : Dot.IDotListItem
	{
		// Token: 0x06001D6C RID: 7532 RVA: 0x0007C6CC File Offset: 0x0007A8CC
		public GameStorePricing(List<GameStoreTag> tags, Hashtable data = null)
		{
			if (data != null)
			{
				this.VersionID = Dot.String("version_id", data, string.Empty);
				this.SetID = Dot.String("si", data, string.Empty);
				this.PricingID = Dot.String("pi", data, string.Empty);
				this.Bonus = Hub.Instance.RedeemerManager.CreateOrFind("u", data, new List<RedeemerItem>());
				this.BonusOnly = Dot.Bool("bo", data, false);
				this.Buy = Hub.Instance.RedeemerManager.CreateOrFind("b", data, new List<RedeemerItem>());
				this.Sell = Hub.Instance.RedeemerManager.CreateOrFind("s", data, new List<RedeemerItem>());
				this.Sale = Hub.Instance.RedeemerManager.CreateOrFind("a", data, new List<RedeemerItem>());
				this._gift = Dot.List<RedeemerItem>("g", data, new List<RedeemerItem>(), false);
				this.ExpiryTime = Dot.Integer("x", data, -1);
				this.Tags = new List<GameStoreTag>();
				List<string> list = Dot.StringList("t", data, null);
				if (list != null)
				{
					string pricingTag;
					foreach (string pricingTag2 in list)
					{
						pricingTag = pricingTag2;
						GameStoreTag gameStoreTag = tags.Find((GameStoreTag candidate) => candidate.Name == pricingTag);
						if (gameStoreTag != null)
						{
							this.Tags.Add(gameStoreTag);
						}
					}
				}
			}
			else
			{
				this.VersionID = string.Empty;
				this.SetID = string.Empty;
				this.PricingID = string.Empty;
				this.Bonus = null;
				this.BonusOnly = false;
				this.Buy = null;
				this.Sell = null;
				this.Sale = null;
				this._gift = null;
				this.ExpiryTime = -1;
				this.Tags = null;
			}
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x0007C8DC File Offset: 0x0007AADC
		public bool HasTagByName(string name)
		{
			foreach (GameStoreTag gameStoreTag in this.Tags)
			{
				if (gameStoreTag.Name == name)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x0007C958 File Offset: 0x0007AB58
		public string GetTabName()
		{
			string result = string.Empty;
			foreach (GameStoreTag gameStoreTag in this.Tags)
			{
				if (gameStoreTag.Name.StartsWith("tab_"))
				{
					result = gameStoreTag.Name.ToLower().Replace("_", "/");
					break;
				}
			}
			return result;
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06001D6F RID: 7535 RVA: 0x0007C9F4 File Offset: 0x0007ABF4
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.SetID) && !string.IsNullOrEmpty(this.PricingID);
			}
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x0007CA24 File Offset: 0x0007AC24
		public Hashtable toHashTable()
		{
			return new Hashtable
			{
				{
					"version_id",
					this.VersionID
				},
				{
					"set_id",
					this.SetID
				},
				{
					"pricing_id",
					this.PricingID
				}
			};
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001D71 RID: 7537 RVA: 0x0007CA6C File Offset: 0x0007AC6C
		// (set) Token: 0x06001D72 RID: 7538 RVA: 0x0007CA74 File Offset: 0x0007AC74
		public string SetID { get; set; }

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x0007CA80 File Offset: 0x0007AC80
		// (set) Token: 0x06001D74 RID: 7540 RVA: 0x0007CA88 File Offset: 0x0007AC88
		public string PricingID { get; private set; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001D75 RID: 7541 RVA: 0x0007CA94 File Offset: 0x0007AC94
		// (set) Token: 0x06001D76 RID: 7542 RVA: 0x0007CA9C File Offset: 0x0007AC9C
		public List<RedeemerItem> Bonus { get; private set; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x0007CAA8 File Offset: 0x0007ACA8
		// (set) Token: 0x06001D78 RID: 7544 RVA: 0x0007CAB0 File Offset: 0x0007ACB0
		public bool BonusOnly { get; private set; }

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001D79 RID: 7545 RVA: 0x0007CABC File Offset: 0x0007ACBC
		// (set) Token: 0x06001D7A RID: 7546 RVA: 0x0007CAC4 File Offset: 0x0007ACC4
		public List<RedeemerItem> Buy { get; private set; }

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06001D7B RID: 7547 RVA: 0x0007CAD0 File Offset: 0x0007ACD0
		// (set) Token: 0x06001D7C RID: 7548 RVA: 0x0007CAD8 File Offset: 0x0007ACD8
		public List<RedeemerItem> Sell { get; private set; }

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06001D7D RID: 7549 RVA: 0x0007CAE4 File Offset: 0x0007ACE4
		// (set) Token: 0x06001D7E RID: 7550 RVA: 0x0007CAEC File Offset: 0x0007ACEC
		public List<RedeemerItem> Sale { get; private set; }

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06001D7F RID: 7551 RVA: 0x0007CAF8 File Offset: 0x0007ACF8
		// (set) Token: 0x06001D80 RID: 7552 RVA: 0x0007CB00 File Offset: 0x0007AD00
		public List<GameStoreTag> Tags { get; private set; }

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001D81 RID: 7553 RVA: 0x0007CB0C File Offset: 0x0007AD0C
		public List<RedeemerItem> Gift
		{
			get
			{
				if (this._gift != null && this._gift.Count > 0)
				{
					return this._gift;
				}
				if (this.Sale != null && this.Sale.Count > 0)
				{
					return this.Sale;
				}
				return this.Buy;
			}
		}

		// Token: 0x06001D82 RID: 7554 RVA: 0x0007CB68 File Offset: 0x0007AD68
		public override string ToString()
		{
			List<string> list = new List<string>();
			foreach (RedeemerItem redeemerItem in this.Gift)
			{
				list.Add(redeemerItem.ToString());
			}
			return string.Format("{0} - Expiry:{1}, Gifts:[{2}]", this.PricingID, this.ExpiryTime, string.Join(",", list.ToArray()));
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001D83 RID: 7555 RVA: 0x0007CC04 File Offset: 0x0007AE04
		// (set) Token: 0x06001D84 RID: 7556 RVA: 0x0007CC0C File Offset: 0x0007AE0C
		public int ExpiryTime { get; private set; }

		// Token: 0x04001387 RID: 4999
		public string VersionID;

		// Token: 0x04001388 RID: 5000
		private List<RedeemerItem> _gift;
	}
}

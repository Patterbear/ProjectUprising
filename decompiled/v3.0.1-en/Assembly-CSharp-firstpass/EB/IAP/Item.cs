using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;

namespace EB.IAP
{
	// Token: 0x020003F4 RID: 1012
	public class Item
	{
		// Token: 0x0600187C RID: 6268 RVA: 0x000677BC File Offset: 0x000659BC
		public Item(string trkId, Hashtable data, string cdn)
		{
			this.index = Item.TotalItemCount++;
			this.source = data;
			this.CDN = cdn;
			this.cost = Dot.Single("cost", data, 0f);
			this.cents = this.cost * 100f;
			this.value = Dot.Integer("numOfIGC", data, 0);
			this.localizedCost = Dot.String("coststring", data, string.Empty);
			this.productId = Dot.String("thirdPartyId", data, string.Empty);
			this.type = ItemType.Consumable;
			this.show = Dot.Bool("show", data, false);
			this.payoutId = Dot.Integer("payoutid", data, 0);
			this.metadata = Dot.Object("metadata", data, Dot.EmptyObject);
			this.locStrings = Dot.Object("locStrings", data, Dot.EmptyObject);
			this.bonusCurrency = Dot.Integer("igcBonus", data, 0);
			this.localizedTitle = Dot.Loc("longName", data, string.Empty);
			this.longName = Dot.Loc("longName", data, string.Empty);
			this.localizedDesc = Dot.Loc("description", data, string.Empty);
			this.includesBonus = Dot.Bool("includesBonus", data, true);
			this.useExtendedPurchaseComplete = Dot.Bool("extended_purchase_complete", data, false);
			Hashtable data2 = Dot.Object("epci", data, null);
			this.extendedPurchaseCompleteInfo = new Item.ExtendedPurchaseCompleteInfo(cdn, data2);
			this.endTime = Dot.Integer("endtime", data, -1);
			this.image = Dot.Loc("i", data, string.Empty);
			this.imageS3 = Dot.Bool("is3", data, false);
			if (!string.IsNullOrEmpty(this.image) && this.imageS3 && !string.IsNullOrEmpty(cdn))
			{
				this.image = cdn + "/" + this.image;
			}
			this.smallImage = Dot.Loc("si", data, string.Empty);
			this.smallImageS3 = Dot.Bool("sis3", data, false);
			if (!string.IsNullOrEmpty(this.smallImage) && this.smallImageS3 && !string.IsNullOrEmpty(cdn))
			{
				this.smallImage = cdn + "/" + this.smallImage;
			}
			this.detailsImage = Dot.String("di", data, string.Empty);
			this.detailsImageS3 = Dot.Bool("dis3", data, false);
			if (!string.IsNullOrEmpty(this.detailsImage) && this.detailsImageS3 && !string.IsNullOrEmpty(cdn))
			{
				this.detailsImage = cdn + "/" + this.detailsImage;
			}
			ArrayList arrayList = Dot.Array("redeemers", data, Dot.EmptyArray);
			foreach (object obj in arrayList)
			{
				Hashtable hashtable = obj as Hashtable;
				if (hashtable != null)
				{
					RedeemerItem redeemerItem = new RedeemerItem(hashtable);
					if (redeemerItem.IsValid)
					{
						this.redeemers.Add(redeemerItem);
					}
				}
			}
			this.developerPayload = trkId + "@=>@" + Dot.String("payoutid", data, string.Empty);
			this.longDesc = Dot.String("ldsc", data, string.Empty);
			this.shortDesc = Dot.String("sdsc", data, string.Empty);
			this.longDescBullets = Dot.StringList("ldscb", data, Dot.EmptyStringList);
			this.alerts = Dot.StringList("alerts", data, Dot.EmptyStringList);
			this.buttonDesc = Dot.String("bdsc", data, string.Empty);
			this.tabs = Dot.StringList("tabs", data, Dot.EmptyStringList);
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x0600187E RID: 6270 RVA: 0x00067CAC File Offset: 0x00065EAC
		// (set) Token: 0x0600187F RID: 6271 RVA: 0x00067CB4 File Offset: 0x00065EB4
		public int index { get; private set; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06001880 RID: 6272 RVA: 0x00067CC0 File Offset: 0x00065EC0
		public bool Expires
		{
			get
			{
				return this.endTime > 0;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06001881 RID: 6273 RVA: 0x00067CCC File Offset: 0x00065ECC
		public int SecondsRemaining
		{
			get
			{
				int result = -1;
				if (this.Expires)
				{
					result = this.endTime - Time.Now;
				}
				return result;
			}
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x00067CF4 File Offset: 0x00065EF4
		public bool ContainsRedeemer(RedeemerItem item)
		{
			foreach (RedeemerItem redeemerItem in this.redeemers)
			{
				if (redeemerItem.IsSameItem(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x00067D6C File Offset: 0x00065F6C
		public override string ToString()
		{
			return string.Format("{0}:{1} Visible:{2} Image:{3}", new object[]
			{
				this.payoutId,
				this.productId,
				this.show,
				this.image
			});
		}

		// Token: 0x04001036 RID: 4150
		public Hashtable source;

		// Token: 0x04001037 RID: 4151
		public string CDN = string.Empty;

		// Token: 0x04001038 RID: 4152
		public string productId = string.Empty;

		// Token: 0x04001039 RID: 4153
		public int payoutId;

		// Token: 0x0400103A RID: 4154
		public float cost;

		// Token: 0x0400103B RID: 4155
		public float cents;

		// Token: 0x0400103C RID: 4156
		public string localizedCost = string.Empty;

		// Token: 0x0400103D RID: 4157
		public bool valid;

		// Token: 0x0400103E RID: 4158
		public bool show = true;

		// Token: 0x0400103F RID: 4159
		public ItemType type;

		// Token: 0x04001040 RID: 4160
		public int value;

		// Token: 0x04001041 RID: 4161
		public Hashtable metadata;

		// Token: 0x04001042 RID: 4162
		public Hashtable locStrings;

		// Token: 0x04001043 RID: 4163
		public string currencyCode = string.Empty;

		// Token: 0x04001044 RID: 4164
		public string localizedTitle = string.Empty;

		// Token: 0x04001045 RID: 4165
		public string longName = string.Empty;

		// Token: 0x04001046 RID: 4166
		public string localizedDesc = string.Empty;

		// Token: 0x04001047 RID: 4167
		public string developerPayload = string.Empty;

		// Token: 0x04001048 RID: 4168
		public int bonusCurrency;

		// Token: 0x04001049 RID: 4169
		public bool includesBonus = true;

		// Token: 0x0400104A RID: 4170
		public int endTime = -1;

		// Token: 0x0400104B RID: 4171
		public string image = string.Empty;

		// Token: 0x0400104C RID: 4172
		public bool imageS3;

		// Token: 0x0400104D RID: 4173
		public string smallImage = string.Empty;

		// Token: 0x0400104E RID: 4174
		public bool smallImageS3;

		// Token: 0x0400104F RID: 4175
		public string detailsImage = string.Empty;

		// Token: 0x04001050 RID: 4176
		public bool detailsImageS3;

		// Token: 0x04001051 RID: 4177
		public List<RedeemerItem> redeemers = new List<RedeemerItem>();

		// Token: 0x04001052 RID: 4178
		public bool useExtendedPurchaseComplete;

		// Token: 0x04001053 RID: 4179
		public Item.ExtendedPurchaseCompleteInfo extendedPurchaseCompleteInfo = new Item.ExtendedPurchaseCompleteInfo(string.Empty, null);

		// Token: 0x04001054 RID: 4180
		public string longDesc = string.Empty;

		// Token: 0x04001055 RID: 4181
		public string shortDesc = string.Empty;

		// Token: 0x04001056 RID: 4182
		public List<string> longDescBullets = new List<string>();

		// Token: 0x04001057 RID: 4183
		public List<string> alerts = new List<string>();

		// Token: 0x04001058 RID: 4184
		public string buttonDesc = string.Empty;

		// Token: 0x04001059 RID: 4185
		public List<string> tabs = new List<string>();

		// Token: 0x0400105A RID: 4186
		private static int TotalItemCount;

		// Token: 0x020003F5 RID: 1013
		public class ExtendedPurchaseCompleteInfo
		{
			// Token: 0x06001884 RID: 6276 RVA: 0x00067DB8 File Offset: 0x00065FB8
			public ExtendedPurchaseCompleteInfo(string cdn = "", Hashtable data = null)
			{
				this.TitleFormat = "{0}";
				this.RedeemersLabel = string.Empty;
				this.Reminders = null;
				this.Hints = null;
				this.Alerts = null;
				this.CallToAction = string.Empty;
				this.CallToActionText = string.Empty;
				if (data != null)
				{
					this.TitleFormat = Dot.String("title", data, this.TitleFormat);
					this.RedeemersLabel = Dot.String("rlabel", data, this.RedeemersLabel);
					this.Reminders = Dot.StringList("reminders", data, this.Reminders);
					this.Hints = Dot.List<ImageWithDescription, string>("hints", data, cdn, this.Hints, false);
					this.Alerts = Dot.StringList("alerts", data, this.Alerts);
					this.CallToAction = Dot.String("cta", data, this.CallToAction);
					this.CallToActionText = Dot.String("cta_txt", data, this.CallToActionText);
				}
				if (this.Reminders == null)
				{
					this.Reminders = Dot.EmptyStringList;
				}
				if (this.Hints == null)
				{
					this.Hints = new List<ImageWithDescription>();
				}
				if (this.Alerts == null)
				{
					this.Alerts = Dot.EmptyStringList;
				}
			}

			// Token: 0x06001885 RID: 6277 RVA: 0x00067EF8 File Offset: 0x000660F8
			public override string ToString()
			{
				return string.Format("Title:{0} Label:{1} Reminders:{2} Hints:{3} Alerts:{4} CTA:{5} CTA Text:{6}", new object[]
				{
					this.TitleFormat,
					this.RedeemersLabel,
					this.Reminders.Count,
					this.Hints.Count,
					this.Alerts.Count,
					this.CallToAction,
					this.CallToActionText
				});
			}

			// Token: 0x06001886 RID: 6278 RVA: 0x00067F74 File Offset: 0x00066174
			public string GetTitle(Item item)
			{
				if (string.IsNullOrEmpty(item.localizedTitle))
				{
					return string.Empty;
				}
				if (string.IsNullOrEmpty(this.TitleFormat))
				{
					return item.localizedTitle;
				}
				return string.Format(this.TitleFormat, item.localizedTitle);
			}

			// Token: 0x170002A0 RID: 672
			// (get) Token: 0x06001887 RID: 6279 RVA: 0x00067FC0 File Offset: 0x000661C0
			// (set) Token: 0x06001888 RID: 6280 RVA: 0x00067FC8 File Offset: 0x000661C8
			private string TitleFormat { get; set; }

			// Token: 0x170002A1 RID: 673
			// (get) Token: 0x06001889 RID: 6281 RVA: 0x00067FD4 File Offset: 0x000661D4
			// (set) Token: 0x0600188A RID: 6282 RVA: 0x00067FDC File Offset: 0x000661DC
			public string RedeemersLabel { get; private set; }

			// Token: 0x170002A2 RID: 674
			// (get) Token: 0x0600188B RID: 6283 RVA: 0x00067FE8 File Offset: 0x000661E8
			// (set) Token: 0x0600188C RID: 6284 RVA: 0x00067FF0 File Offset: 0x000661F0
			public List<string> Reminders { get; private set; }

			// Token: 0x170002A3 RID: 675
			// (get) Token: 0x0600188D RID: 6285 RVA: 0x00067FFC File Offset: 0x000661FC
			// (set) Token: 0x0600188E RID: 6286 RVA: 0x00068004 File Offset: 0x00066204
			public List<ImageWithDescription> Hints { get; private set; }

			// Token: 0x170002A4 RID: 676
			// (get) Token: 0x0600188F RID: 6287 RVA: 0x00068010 File Offset: 0x00066210
			// (set) Token: 0x06001890 RID: 6288 RVA: 0x00068018 File Offset: 0x00066218
			public List<string> Alerts { get; private set; }

			// Token: 0x170002A5 RID: 677
			// (get) Token: 0x06001891 RID: 6289 RVA: 0x00068024 File Offset: 0x00066224
			// (set) Token: 0x06001892 RID: 6290 RVA: 0x0006802C File Offset: 0x0006622C
			public string CallToAction { get; set; }

			// Token: 0x170002A6 RID: 678
			// (get) Token: 0x06001893 RID: 6291 RVA: 0x00068038 File Offset: 0x00066238
			// (set) Token: 0x06001894 RID: 6292 RVA: 0x00068040 File Offset: 0x00066240
			public string CallToActionText { get; set; }
		}
	}
}

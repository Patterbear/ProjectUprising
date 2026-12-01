using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EB.IAP;

namespace EB.Sparx
{
	// Token: 0x02000577 RID: 1399
	public class OffersManager : SubSystem, PaymentsListener
	{
		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x060025D6 RID: 9686 RVA: 0x0009AD7C File Offset: 0x00098F7C
		public Dictionary<string, Offer> Offers
		{
			get
			{
				return this._offers;
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x060025D7 RID: 9687 RVA: 0x0009AD84 File Offset: 0x00098F84
		private List<Offer> _sortedOffers
		{
			get
			{
				Offer[] array = new Offer[this._offers.Count];
				this._offers.Values.CopyTo(array, 0);
				List<Offer> list = new List<Offer>(array);
				if (this._orderType == "Priority")
				{
					list = (from o in list
					orderby o.Priority
					select o).ToList<Offer>();
				}
				return list;
			}
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x0009ADFC File Offset: 0x00098FFC
		public List<Offer> GetOffers(string location)
		{
			List<Offer> sortedOffers = this._sortedOffers;
			if (location == null)
			{
				return sortedOffers;
			}
			List<Offer> list = new List<Offer>();
			foreach (Offer offer in sortedOffers)
			{
				if ((offer.Locations.Count == 0 || offer.Locations.Contains(location)) && offer.IsValid)
				{
					list.Add(offer);
				}
			}
			return list;
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x0009AEA0 File Offset: 0x000990A0
		public List<Offer> GetImmediateOffers(string location)
		{
			List<Offer> offers = this.GetOffers(location);
			List<Offer> list = new List<Offer>();
			foreach (Offer offer in offers)
			{
				if (offer.DisplayOffer)
				{
					list.Add(offer);
					offer.DisplayOffer = false;
				}
			}
			return list;
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x060025DA RID: 9690 RVA: 0x0009AF24 File Offset: 0x00099124
		// (set) Token: 0x060025DB RID: 9691 RVA: 0x0009AF2C File Offset: 0x0009912C
		public static OffersManager Instance { get; private set; }

		// Token: 0x060025DC RID: 9692 RVA: 0x0009AF34 File Offset: 0x00099134
		public override void Initialize(Config config)
		{
			OffersManager.Instance = this;
			this._api = new OffersAPI(Hub.Instance.ApiEndPoint);
			this._offers = new Dictionary<string, Offer>();
			this._config = config.OffersConfig;
			base.Hub.URLManager.Register("/offers/:oid", delegate(URLRequest req)
			{
				string @string = req.GetString("oid", string.Empty);
				if (this._config.JumpToOffer != null && @string != null && @string.Length > 0)
				{
					this._config.JumpToOffer(@string);
				}
			}, null);
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x0009AF98 File Offset: 0x00099198
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("offers", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnOffersData(hashtable);
				base.State = SubSystemState.Connected;
				Debug.Log("OffersManager.Connect: Data retrieved via login data", new object[0]);
			}
			else
			{
				this.Fetch(delegate(bool updated)
				{
					base.State = SubSystemState.Connected;
					Debug.Log("BCGManager.Fetch: We've fetched everything!...Success", new object[0]);
				});
			}
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x0009AFFC File Offset: 0x000991FC
		public override void Disconnect(bool isLogout)
		{
			this._offers.Clear();
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x0009B00C File Offset: 0x0009920C
		public void Fetch(Action<bool> cb)
		{
			this._api.GetLoginData(delegate(string err, Hashtable offersData)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("OffersManager.Fetch: Failed with error: '{0}'", new object[]
					{
						err
					});
					this.FatalError(err);
					cb(false);
					return;
				}
				this.OnOffersData(offersData);
				cb(true);
			});
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x0009B044 File Offset: 0x00099244
		public void OnOffersData(Hashtable offersData)
		{
			this._offers.Clear();
			this.cdn = Dot.String("cdn", offersData, string.Empty);
			this._orderType = Dot.String("orderType", offersData, "Random");
			ArrayList arrayList = Dot.Array("userOffers", offersData, null);
			if (arrayList == null)
			{
				return;
			}
			foreach (object obj in arrayList)
			{
				Hashtable data = (Hashtable)obj;
				Offer offer = new Offer(data);
				if (!this._offers.ContainsKey(offer.OfferName))
				{
					this._offers.Add(offer.OfferName, offer);
				}
			}
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x0009B124 File Offset: 0x00099324
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (OffersManager.<>f__switch$map1B == null)
				{
					OffersManager.<>f__switch$map1B = new Dictionary<string, int>(2)
					{
						{
							"offer-activated",
							0
						},
						{
							"offer-purchased",
							1
						}
					};
				}
				int num;
				if (OffersManager.<>f__switch$map1B.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							Hashtable hashtable = payload as Hashtable;
							if (hashtable != null)
							{
								string key = Dot.String("name", hashtable, string.Empty);
								this._offers.Remove(key);
							}
						}
					}
					else
					{
						Hashtable hashtable2 = payload as Hashtable;
						if (hashtable2 != null)
						{
							Hashtable data = Dot.Object("result", hashtable2, null);
							Offer offer = new Offer(data);
							if (offer.OfferType == "IAP" && offer.IAPCost == null)
							{
								return;
							}
							offer.DisplayOffer = true;
							this._offers[offer.OfferName] = offer;
						}
					}
				}
			}
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x0009B234 File Offset: 0x00099434
		public Hashtable BuildTelemetryEventData(Offer offer)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["offer"] = offer.OfferName;
			hashtable["type"] = offer.OfferType;
			string text = offer.OfferType.ToLower();
			if (text != null)
			{
				if (OffersManager.<>f__switch$map1C == null)
				{
					OffersManager.<>f__switch$map1C = new Dictionary<string, int>(2)
					{
						{
							"iap",
							0
						},
						{
							"gamestore",
							1
						}
					};
				}
				int num;
				if (OffersManager.<>f__switch$map1C.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							if (offer.GamestorePricing != null && offer.GamestorePricing.Count > 0)
							{
								hashtable["gs_cost"] = offer.GamestorePricing[0].toHashTable();
							}
						}
					}
					else if (offer.IAPCost != null)
					{
						hashtable["iap_prodID"] = offer.IAPCost.productId;
						hashtable["iap_payoutID"] = offer.IAPCost.payoutId;
					}
				}
			}
			return hashtable;
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x0009B354 File Offset: 0x00099554
		public void DeclineOffer(string offerName, Action<string> cb)
		{
			Offer offer = null;
			if (!this._offers.TryGetValue(offerName, out offer))
			{
				if (cb != null)
				{
					cb("No Offer");
				}
				return;
			}
			Telemetry.Event("offer_declined", 1, this.BuildTelemetryEventData(offer));
			if (offer.OfferExpireTime != 0)
			{
				if (cb != null)
				{
					cb(null);
				}
				return;
			}
			this._api.DeclineOffer(offerName, delegate(string err, Hashtable result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					if (cb != null)
					{
						cb(err);
					}
					return;
				}
				string key = Dot.String("item_name", result, string.Empty);
				this._offers.Remove(key);
				if (cb != null)
				{
					cb(null);
				}
			});
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x0009B3F4 File Offset: 0x000995F4
		public void AcceptOffer(string offerName, Action<string, List<RedeemerItem>> cb, bool translateNSF = true)
		{
			Offer offer = null;
			if (!this._offers.TryGetValue(offerName, out offer))
			{
				if (cb != null)
				{
					cb("NoOffer", null);
				}
				return;
			}
			Telemetry.Event("offer_accepted", 1, this.BuildTelemetryEventData(offer));
			string text = offer.OfferType.ToLower();
			if (text != null)
			{
				if (OffersManager.<>f__switch$map1D == null)
				{
					OffersManager.<>f__switch$map1D = new Dictionary<string, int>(2)
					{
						{
							"iap",
							0
						},
						{
							"gamestore",
							1
						}
					};
				}
				int num;
				if (OffersManager.<>f__switch$map1D.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						this.HandleIAP(offer, translateNSF, cb);
						return;
					}
					if (num != 1)
					{
					}
				}
			}
			this.DoAccept(offer, translateNSF, cb);
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x0009B4BC File Offset: 0x000996BC
		private void DoAccept(Offer offer, bool translateNSF, Action<string, List<RedeemerItem>> cb)
		{
			this._api.AcceptOffer(offer, translateNSF, delegate(string err, Hashtable data)
			{
				if (cb != null)
				{
					try
					{
						cb(err, this.ParseResults(data));
					}
					finally
					{
					}
				}
			});
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x0009B4F8 File Offset: 0x000996F8
		private List<RedeemerItem> ParseResults(Hashtable data)
		{
			List<RedeemerItem> list = Dot.List<RedeemerItem>("redeemers", data, null, false);
			if (list == null)
			{
				list = new List<RedeemerItem>();
				RedeemerItem redeemerItem = new RedeemerItem(data);
				if (redeemerItem.IsValid)
				{
					list.Add(redeemerItem);
				}
			}
			return list;
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x0009B53C File Offset: 0x0009973C
		private void HandleIAP(Offer offer, bool translateNSF, Action<string, List<RedeemerItem>> cb)
		{
			if (offer.IAPCost == null)
			{
				if (cb != null)
				{
					cb("NoCost", null);
				}
				return;
			}
			this.DoAccept(offer, translateNSF, null);
			Hub.Instance.PaymentsManager.PurchaseOffer(offer.IAPCost);
			if (cb != null)
			{
				cb(null, null);
			}
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x0009B594 File Offset: 0x00099794
		public void OnOffersFetched()
		{
			foreach (KeyValuePair<string, Offer> keyValuePair in this._offers)
			{
				Offer value = keyValuePair.Value;
				if (value.OfferType == "IAP" && value.IAPCost == null)
				{
					this._offers.Remove(keyValuePair.Key);
				}
			}
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x0009B630 File Offset: 0x00099830
		public void OnOfferPurchaseFailed(string error)
		{
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x0009B634 File Offset: 0x00099834
		public void OnOfferPurchaseSuceeded(Item item, List<RedeemerItem> redeems)
		{
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x0009B638 File Offset: 0x00099838
		public void OnOfferPurchaseCanceled()
		{
		}

		// Token: 0x0400176C RID: 5996
		private OffersAPI _api;

		// Token: 0x0400176D RID: 5997
		private OffersConfig _config;

		// Token: 0x0400176E RID: 5998
		private Dictionary<string, Offer> _offers;

		// Token: 0x0400176F RID: 5999
		private string _orderType;

		// Token: 0x04001770 RID: 6000
		public string cdn;

		// Token: 0x04001771 RID: 6001
		private Action<string, List<RedeemerItem>> _purchaseCompleteCallback;
	}
}

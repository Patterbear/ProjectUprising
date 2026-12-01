using System;
using System.Collections;
using System.Collections.Generic;
using com.adjust.sdk;
using EB.IAP;
using MATSDK;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200057C RID: 1404
	public class PaymentsManager : SubSystem, Updatable
	{
		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x0600262B RID: 9771 RVA: 0x0009BEC8 File Offset: 0x0009A0C8
		public PaymentsConfig Config
		{
			get
			{
				return this._config;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x0600262C RID: 9772 RVA: 0x0009BED0 File Offset: 0x0009A0D0
		public PayoutSale Sale
		{
			get
			{
				return this._sale;
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x0600262D RID: 9773 RVA: 0x0009BED8 File Offset: 0x0009A0D8
		public RedeemerItem[] BonusItems
		{
			get
			{
				return this._bonusItems.ToArray();
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x0600262E RID: 9774 RVA: 0x0009BEE8 File Offset: 0x0009A0E8
		public PaymentsTab[] Tabs
		{
			get
			{
				return this._tabs.ToArray();
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x0600262F RID: 9775 RVA: 0x0009BEF8 File Offset: 0x0009A0F8
		public PaymentsTab[] VisibleTabs
		{
			get
			{
				List<PaymentsTab> list = new List<PaymentsTab>();
				for (int i = 0; i < this._tabs.Count; i++)
				{
					PaymentsTab paymentsTab = this._tabs[i];
					if (paymentsTab.HideIfEmpty)
					{
						Item[] itemsForTab = this.GetItemsForTab(paymentsTab);
						if (itemsForTab != null && itemsForTab.Length > 0)
						{
							list.Add(paymentsTab);
						}
					}
					else
					{
						list.Add(paymentsTab);
					}
				}
				return list.ToArray();
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06002630 RID: 9776 RVA: 0x0009BF70 File Offset: 0x0009A170
		public Item[] Payouts
		{
			get
			{
				return this._enumeratedPayouts.ToArray();
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06002631 RID: 9777 RVA: 0x0009BF80 File Offset: 0x0009A180
		public int LastFetchTime
		{
			get
			{
				return this._lastFetchTime;
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06002632 RID: 9778 RVA: 0x0009BF88 File Offset: 0x0009A188
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x0009BF8C File Offset: 0x0009A18C
		public bool PayoutsContainRedeemer(RedeemerItem candidate)
		{
			foreach (Item item in this._enumeratedPayouts)
			{
				if (item.ContainsRedeemer(candidate))
				{
					return true;
				}
			}
			foreach (RedeemerItem redeemerItem in this._bonusItems)
			{
				if (redeemerItem.IsSameItem(candidate))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x0009C068 File Offset: 0x0009A268
		public void AddExternalPayoutSource(PaymentsManager.IExternalPayoutSource source)
		{
			this.RemoveExternalPayoutSource(source);
			this._externalSources.Add(source);
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x0009C080 File Offset: 0x0009A280
		public void RemoveExternalPayoutSource(PaymentsManager.IExternalPayoutSource source)
		{
			this._externalSources.Remove(source);
		}

		// Token: 0x06002636 RID: 9782 RVA: 0x0009C090 File Offset: 0x0009A290
		public override void Initialize(Config config)
		{
			this._api = new PaymentsAPI(base.Hub.ApiEndPoint);
			this._config = config.PaymentsConfig;
			this._bonusItems = new List<RedeemerItem>();
			this._payouts = new List<Item>();
			this._enumeratedPayouts = new List<Item>();
			this._verify = new List<Transaction>();
			this._fetchAfter = 0;
			this._lastFetchTime = 0;
			if (this._config.Listener == null)
			{
				throw new ArgumentNullException("Missing payments listener");
			}
			Config config2 = new Config();
			Config config3 = config2;
			config3.OnEnumerate = (Action)Delegate.Combine(config3.OnEnumerate, new Action(this.OnEnumerate));
			Config config4 = config2;
			config4.Verify = (Action<Transaction>)Delegate.Combine(config4.Verify, new Action<Transaction>(this.OnVerify));
			Config config5 = config2;
			config5.OnPurchaseFailed = (Action<string>)Delegate.Combine(config5.OnPurchaseFailed, new Action<string>(this.OnPurchaseFailed));
			Config config6 = config2;
			config6.OnPurchaseCanceled = (Action)Delegate.Combine(config6.OnPurchaseCanceled, new Action(this.OnPurchaseCanceled));
			config2.PublicKey = this._config.IAPPublicKey;
			Config config7 = config2;
			config7.OnInitComplete = (Action<bool>)Delegate.Combine(config7.OnInitComplete, new Action<bool>(this.OnProviderInitComplete));
			this._iapManager = new Manager(config2);
			base.Hub.URLManager.Register("/payments/store/:tab", delegate(URLRequest req)
			{
				string @string = req.GetString("tab", string.Empty);
				PaymentsTab paymentTab = this.GetPaymentTab(@string);
				if (this._config.JumpToStore != null)
				{
					this._config.JumpToStore(paymentTab);
				}
			}, null);
			base.Hub.URLManager.Register("/payments/store", delegate(URLRequest req)
			{
				if (this._config.JumpToStore != null)
				{
					this._config.JumpToStore(null);
				}
			}, null);
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x0009C228 File Offset: 0x0009A428
		public PaymentsTab GetPaymentTab(string id)
		{
			if (!string.IsNullOrEmpty(id))
			{
				for (int i = 0; i < this._tabs.Count; i++)
				{
					PaymentsTab paymentsTab = this._tabs[i];
					if (paymentsTab.ID == id)
					{
						return paymentsTab;
					}
				}
			}
			return null;
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x0009C280 File Offset: 0x0009A480
		public Item[] GetItemsForTab(string tabId = null)
		{
			PaymentsTab paymentsTab = this.GetPaymentTab(tabId);
			if (paymentsTab == null)
			{
				paymentsTab = PaymentsTab.kDefaultPaymentsTab;
			}
			return this.GetItemsForTab(paymentsTab);
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x0009C2A8 File Offset: 0x0009A4A8
		public Item[] GetItemsForTab(PaymentsTab tab)
		{
			List<Item> list = new List<Item>();
			for (int i = 0; i < this._enumeratedPayouts.Count; i++)
			{
				Item item = this._enumeratedPayouts[i];
				if (!string.IsNullOrEmpty(tab.ID) && item.tabs.Count > 0 && !item.tabs.Contains(tab.ID))
				{
					item = null;
				}
				if (item != null && !item.show && !tab.ShowInvisible)
				{
					item = null;
				}
				if (item != null)
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x0009C350 File Offset: 0x0009A550
		private void OnProviderInitComplete(bool success)
		{
			if (success)
			{
				this._iapManager.CheckPromoEligible(delegate(string result)
				{
					if (result != "true" && result != "false")
					{
						Debug.LogWarning("PaymentsManager: error checking for promo eligibility - " + result, new object[0]);
						return;
					}
					this._promoEligible = new bool?(result == "true");
					if (base.State == SubSystemState.Connected)
					{
						PaymentsAPI api = this._api;
						bool? promoEligible = this._promoEligible;
						api.FlagPromoEligible(promoEligible.Value, delegate(string err, Hashtable response)
						{
							if (!string.IsNullOrEmpty(err))
							{
								Debug.LogError("PaymentsManager: Error flagging promo eligible - " + err, new object[0]);
								return;
							}
							if (Dot.Find("data.payoutSets.0", response) != null)
							{
								this.OnFetchedPayouts(-1, err, response);
							}
						});
					}
				});
			}
			else
			{
				Debug.LogError("PaymentsManager: Error setting up GoogleIAPProvider", new object[0]);
			}
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x0009C390 File Offset: 0x0009A590
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
			this._sale = null;
			this._bonusItems.Clear();
			this._payouts.Clear();
			this._enumeratedPayouts.Clear();
			this.FetchPayouts();
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x0009C3D4 File Offset: 0x0009A5D4
		public void Update()
		{
			int now = Time.Now;
			if (this._verify.Count > 0 && !string.IsNullOrEmpty(this._externalId) && this._enumerated)
			{
				Transaction transaction = null;
				for (int i = 0; i < this._verify.Count; i++)
				{
					Transaction transaction2 = this._verify[i];
					if (now >= transaction2.delayUntil)
					{
						this._verify.RemoveAt(i);
						transaction = transaction2;
						break;
					}
				}
				if (transaction != null)
				{
					this.VerifyPayout(transaction);
				}
			}
			if (this._fetchAfter > 0 && now >= this._fetchAfter)
			{
				this.FetchPayouts();
			}
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x0009C488 File Offset: 0x0009A688
		private void VerifyPayout(Transaction transaction)
		{
			Item payout = this._payouts.Find((Item obj) => obj.productId == transaction.productId);
			if (payout == null)
			{
				Debug.LogError("Failed to verify receipt! Cant find payout", new object[0]);
				this._verify.Add(transaction);
				return;
			}
			Hashtable hashtable = new Hashtable();
			hashtable["cents"] = payout.cents;
			hashtable["currency"] = payout.currencyCode;
			hashtable["externalTrkid"] = this._externalId;
			hashtable["payoutid"] = payout.payoutId;
			hashtable["platform"] = transaction.platform;
			hashtable["transaction-id"] = transaction.transactionId;
			hashtable["attempt"] = transaction.attempt;
			hashtable["response-data"] = transaction.payload;
			hashtable["response-signature"] = transaction.signature;
			this._api.VerifyPayout(this._iapManager.ProviderName, hashtable, delegate(string err, Hashtable res)
			{
				this.OnVerifyPayout(payout, transaction, err, res);
			});
		}

		// Token: 0x0600263E RID: 9790 RVA: 0x0009C5EC File Offset: 0x0009A7EC
		private void OnVerifyPayout(Item item, Transaction t, string err, Hashtable data)
		{
			int num = Dot.Integer("delay", data, 0);
			if (!string.IsNullOrEmpty(err))
			{
				Debug.LogError("Fatal: failed to verify payout", new object[0]);
				this._config.Listener.OnOfferPurchaseFailed(err);
				t.delayUntil = num;
				t.attempt = Dot.Integer("attempt", data, 0);
				if (!Dot.Bool("noreadd", data, false))
				{
					this._verify.Add(t);
				}
				if (this._config.FetchPayoutsOnError)
				{
					this.FetchPayouts();
				}
				return;
			}
			if (num <= 0)
			{
				this.FetchPayouts();
			}
			else
			{
				this._fetchAfter = num;
			}
			this._iapManager.Complete(t);
			if (!Dot.Bool("success", data, false))
			{
				this._config.Listener.OnOfferPurchaseFailed("ID_SPARX_ERROR_UNKNOWN");
				return;
			}
			List<RedeemerItem> list = Dot.List<RedeemerItem>("redeems", data, null, false);
			if (list == null)
			{
				list = item.redeemers;
			}
			Coroutines.Run(this.HandlePurchsedSuceeded(item, list));
			if (!Debug.isDebugBuild)
			{
				try
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary["productId"] = item.productId;
					dictionary["payoutId"] = item.payoutId;
					FB.AppEvents.LogPurchase(item.cents / 100f, item.currencyCode, dictionary);
				}
				catch (Exception ex)
				{
					Debug.LogError("[PaymentsManager] FB Exception: " + ex.StackTrace + " : " + ex.Message, new object[0]);
				}
			}
			if (base.Hub.LoginManager.MATEnabled)
			{
				try
				{
					MATBinding.SetUserId(base.Hub.LoginManager.LocalUserId.ToString());
					MATEvent matEvent = new MATEvent
					{
						name = "purchase",
						revenue = new double?((double)(item.cents / 100f)),
						currencyCode = item.currencyCode,
						receipt = t.payload,
						advertiserRefId = t.transactionId
					};
					MATBinding.MeasureEvent(matEvent);
				}
				catch (Exception ex2)
				{
					Debug.LogError("[PaymentsManager] Mat Exception: " + ex2.StackTrace + " : " + ex2.Message, new object[0]);
				}
			}
			try
			{
				string text = Dot.String("revenue", base.Hub.LoginManager.AdjustEvent, string.Empty);
				if (!string.IsNullOrEmpty(text))
				{
					AdjustEvent adjustEvent = new AdjustEvent(text);
					adjustEvent.setRevenue((double)item.cents / 100.0, item.currencyCode);
					Adjust.trackEvent(adjustEvent);
				}
			}
			catch (Exception ex3)
			{
				Debug.LogError("[PaymentsManager] Adjust Exception: " + ex3.StackTrace + " : " + ex3.Message, new object[0]);
			}
		}

		// Token: 0x0600263F RID: 9791 RVA: 0x0009C920 File Offset: 0x0009AB20
		private IEnumerator HandlePurchsedSuceeded(Item item, List<RedeemerItem> redeems)
		{
			if (base.Hub.InventoryManager != null)
			{
				int id = base.Hub.InventoryManager.Sync();
				yield return base.Hub.InventoryManager.Wait(id);
			}
			if (base.Hub.WalletManager != null)
			{
				base.Hub.WalletManager.Fetch();
			}
			this._config.Listener.OnOfferPurchaseSuceeded(item, redeems);
			yield break;
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x0009C958 File Offset: 0x0009AB58
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x0009C95C File Offset: 0x0009AB5C
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (PaymentsManager.<>f__switch$map1E == null)
				{
					PaymentsManager.<>f__switch$map1E = new Dictionary<string, int>(3)
					{
						{
							"offers",
							0
						},
						{
							"payouts",
							0
						},
						{
							"visiblity",
							1
						}
					};
				}
				int num;
				if (PaymentsManager.<>f__switch$map1E.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							Hashtable hashtable = payload as Hashtable;
							if (hashtable != null)
							{
								ArrayList arrayList = Dot.Array("updates", hashtable, null);
								if (arrayList != null)
								{
									for (int i = 0; i < arrayList.Count; i++)
									{
										Hashtable hashtable2 = arrayList[i] as Hashtable;
										if (hashtable2 != null)
										{
											int payoutId = Dot.Integer("pid", hashtable2, -1);
											if (payoutId > 0)
											{
												Item item = this._enumeratedPayouts.Find((Item obj) => obj.payoutId == payoutId);
												if (item != null)
												{
													bool show = Dot.Bool("show", hashtable2, false);
													item.show = show;
													this._config.Listener.OnOffersFetched();
												}
											}
										}
									}
								}
							}
						}
					}
					else
					{
						this.FetchPayouts();
					}
				}
			}
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x0009CAA8 File Offset: 0x0009ACA8
		public void FetchPayouts()
		{
			this._fetchAfter = 0;
			this._lastFetchTime = 0;
			int index = PaymentsManager.FetchIndex++;
			this._api.FetchPayouts(this._iapManager.ProviderName, this._promoEligible, delegate(string err, Hashtable data)
			{
				this.OnFetchedPayouts(index, err, data);
			});
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x0009CB0C File Offset: 0x0009AD0C
		private void OnFetchedPayouts(int index, string err, Hashtable data)
		{
			if (!string.IsNullOrEmpty(err))
			{
				Debug.LogError("Failed to get payout: " + err, new object[0]);
				base.FatalError(err);
				return;
			}
			this._promoEligible = null;
			string cdn = Dot.String("cdn", data, string.Empty);
			this._externalId = Dot.String("externalTrkid", data, this._externalId);
			this._sale = null;
			this._bonusItems.Clear();
			this._payouts.Clear();
			this._enumerated = false;
			Hashtable providerData = Dot.Object("provider_data", data, Dot.EmptyObject);
			this._tabs = Dot.List<PaymentsTab>("data.tabs", data, null, false);
			if (this._tabs == null)
			{
				this._tabs = new List<PaymentsTab>();
			}
			object obj = Dot.Find("data.payoutSets.0", data);
			if (obj != null)
			{
				Hashtable hashtable = Dot.Object("sale", obj, null);
				if (hashtable != null)
				{
					this._sale = new PayoutSale(hashtable, cdn);
				}
				ArrayList arrayList = Dot.Array("redeemers", obj, Dot.EmptyArray);
				foreach (object obj2 in arrayList)
				{
					Hashtable hashtable2 = obj2 as Hashtable;
					if (hashtable2 != null)
					{
						RedeemerItem redeemerItem = new RedeemerItem(hashtable2);
						if (redeemerItem.IsValid)
						{
							this._bonusItems.Add(redeemerItem);
						}
					}
				}
				ArrayList arrayList2 = Dot.Array("payouts", obj, Dot.EmptyArray);
				foreach (object obj3 in arrayList2)
				{
					Hashtable data2 = (Hashtable)obj3;
					Item item = new Item(this._externalId, data2, cdn);
					this._payouts.Add(item);
				}
			}
			this._iapManager.Enumerate(providerData, this._payouts);
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x0009CD4C File Offset: 0x0009AF4C
		public void PurchaseOffer(Item item)
		{
			this._api.CheckPayout(this._iapManager.ProviderName, this._externalId, item.payoutId, delegate(string err, Hashtable result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					if (err != null)
					{
						if (PaymentsManager.<>f__switch$map20 == null)
						{
							PaymentsManager.<>f__switch$map20 = new Dictionary<string, int>(2)
							{
								{
									"expired-payout",
									0
								},
								{
									"expired-set",
									0
								}
							};
						}
						int num;
						if (PaymentsManager.<>f__switch$map20.TryGetValue(err, out num))
						{
							if (num == 0)
							{
								this._config.Listener.OnOfferPurchaseFailed("ID_SPARX_ERROR_PAYOUT_EXPIRED");
								if (result != null)
								{
									this.OnFetchedPayouts(-1, null, result);
								}
								goto IL_B1;
							}
						}
					}
					this._config.Listener.OnOfferPurchaseFailed("ID_SPARX_ERROR_UNKNOWN");
					IL_B1:;
				}
				else if (this._iapManager != null)
				{
					this._iapManager.PurchaseItem(item);
				}
				else
				{
					this._config.Listener.OnOfferPurchaseFailed("ID_SPARX_ERROR_MUST_BE_LOGGED_IN");
				}
			});
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x0009CDA0 File Offset: 0x0009AFA0
		private void OnEnumerate()
		{
			this._payouts.RemoveAll((Item obj) => !obj.valid);
			this._enumeratedPayouts.Clear();
			foreach (Item item in this._payouts)
			{
				this._enumeratedPayouts.Add(item);
			}
			Debug.Log("IAP OnEnumerate: " + this._enumeratedPayouts.Count, new object[0]);
			this._enumerated = true;
			this._iapManager.ReadyForReceipts();
			this._config.Listener.OnOffersFetched();
			for (int i = 0; i < this._externalSources.Count; i++)
			{
				PaymentsManager.IExternalPayoutSource externalPayoutSource = this._externalSources[i];
				externalPayoutSource.OnPayouts(this._enumeratedPayouts);
			}
		}

		// Token: 0x06002646 RID: 9798 RVA: 0x0009CEBC File Offset: 0x0009B0BC
		private void OnVerify(Transaction transaction)
		{
			Debug.Log("IAP Verify", new object[0]);
			this._verify.Add(transaction);
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x0009CEDC File Offset: 0x0009B0DC
		private void OnPurchaseFailed(string error)
		{
			Debug.Log("Purchase failed! " + error, new object[0]);
			this._config.Listener.OnOfferPurchaseFailed(error);
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x0009CF08 File Offset: 0x0009B108
		private void OnPurchaseCanceled()
		{
			Debug.Log("OnPurchaseCancled", new object[0]);
			this._config.Listener.OnOfferPurchaseCanceled();
		}

		// Token: 0x04001794 RID: 6036
		private bool _walletApiEnabled;

		// Token: 0x04001795 RID: 6037
		private PaymentsConfig _config;

		// Token: 0x04001796 RID: 6038
		private PaymentsAPI _api;

		// Token: 0x04001797 RID: 6039
		private Manager _iapManager;

		// Token: 0x04001798 RID: 6040
		private PayoutSale _sale;

		// Token: 0x04001799 RID: 6041
		private List<PaymentsTab> _tabs;

		// Token: 0x0400179A RID: 6042
		private string _initialTab;

		// Token: 0x0400179B RID: 6043
		private List<RedeemerItem> _bonusItems;

		// Token: 0x0400179C RID: 6044
		private List<Item> _payouts;

		// Token: 0x0400179D RID: 6045
		private List<Item> _enumeratedPayouts;

		// Token: 0x0400179E RID: 6046
		private List<Transaction> _verify;

		// Token: 0x0400179F RID: 6047
		private int _fetchAfter;

		// Token: 0x040017A0 RID: 6048
		private int _lastFetchTime;

		// Token: 0x040017A1 RID: 6049
		private string _externalId = string.Empty;

		// Token: 0x040017A2 RID: 6050
		private bool _enumerated;

		// Token: 0x040017A3 RID: 6051
		private bool? _promoEligible;

		// Token: 0x040017A4 RID: 6052
		private List<PaymentsManager.IExternalPayoutSource> _externalSources = new List<PaymentsManager.IExternalPayoutSource>();

		// Token: 0x040017A5 RID: 6053
		private static int FetchIndex;

		// Token: 0x0200057D RID: 1405
		public interface IExternalPayoutSource
		{
			// Token: 0x0600264E RID: 9806
			void OnPayouts(List<Item> payouts);
		}
	}
}

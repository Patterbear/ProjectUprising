using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.IAP.Internal
{
	// Token: 0x020003F9 RID: 1017
	public class GoogleProvider : MonoBehaviour, Provider
	{
		// Token: 0x060018A6 RID: 6310 RVA: 0x0006823C File Offset: 0x0006643C
		public static GoogleProvider Create(Config config)
		{
			GoogleProvider._config = config;
			GameObject gameObject = new GameObject("iap_plugin_android");
			return gameObject.AddComponent<IAPGoogleProvider>();
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x00068260 File Offset: 0x00066460
		private void Awake()
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			this._class = new AndroidJavaClass("com.explodingbarrel.iap.Manager");
			this._Run("Init", delegate
			{
				this._class.CallStatic("Init", new object[]
				{
					GoogleProvider._config.PublicKey,
					true
				});
			});
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x000682A0 File Offset: 0x000664A0
		private void _Run(string name, Action action)
		{
			this._jobs.Enqueue(new GoogleProvider.Job
			{
				Name = name,
				Fn = action
			});
			this._RunNext();
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x000682D8 File Offset: 0x000664D8
		private void _Done()
		{
			Debug.Log("[GoogleIAP] job {0} done", new object[]
			{
				this._jobName
			});
			this._running = false;
			this._RunNext();
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x0006830C File Offset: 0x0006650C
		private void _RunNext()
		{
			if (this._running)
			{
				Debug.Log("[GoogleIAP] Already running a IAP job, waiting for {0}", new object[]
				{
					this._jobName
				});
				return;
			}
			if (this._jobs.Count > 0)
			{
				GoogleProvider.Job job = this._jobs.Dequeue();
				this._running = true;
				this._jobName = job.Name;
				Debug.Log("[GoogleIAP] Running job {0}", new object[]
				{
					job.Name
				});
				job.Fn();
			}
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x00068398 File Offset: 0x00066598
		public void PurchaseItem(Item item)
		{
			this._Run("PurchaseItem", delegate
			{
				if (!this._supported)
				{
					this.OnItemPurchaseFailed("ID_SPARX_IAP_GOOGLE_ERROR_ACCOUNT");
					return;
				}
				string text = "inapp";
				if (item.type == ItemType.Subscription)
				{
					text = "subs";
				}
				Debug.Log("[GoogleIAP] PurchaseItem: {0}", new object[]
				{
					item.productId
				});
				this._class.CallStatic("PurchaseItem", new object[]
				{
					item.productId,
					text,
					item.developerPayload
				});
			});
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x000683D0 File Offset: 0x000665D0
		public void CheckPromoEligible(Action<string> callback)
		{
			this._checkPromoCallback = callback;
			this._class.CallStatic("CheckPromoEligible", new object[0]);
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x000683F0 File Offset: 0x000665F0
		public void Enumerate(Hashtable providerData, List<Item> items)
		{
			this._providerData = providerData;
			this._Run("Enumerate", delegate
			{
				this._items = items;
				List<string> list = ArrayUtils.Map<Item, string>(items, (Item item) => item.productId);
				string text = ArrayUtils.Join(list, ',');
				this._class.CallStatic("Enumerate", new object[]
				{
					text
				});
			});
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x00068430 File Offset: 0x00066630
		public void ReadyForReceipts()
		{
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x00068434 File Offset: 0x00066634
		public void Complete(Transaction transaction)
		{
			this._Run("Transaction", delegate
			{
				this._complete = transaction;
				this._class.CallStatic("CompletePurchase", new object[]
				{
					this._complete.payload,
					this._complete.signature
				});
			});
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x0006846C File Offset: 0x0006666C
		private void OnInitComplete(string result)
		{
			Debug.Log("[GoogleIAP] OnInitComplete: {0}", new object[]
			{
				result
			});
			if (GoogleProvider._config.OnInitComplete != null)
			{
				bool obj = result == "true";
				GoogleProvider._config.OnInitComplete(obj);
			}
			this._Done();
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x000684C0 File Offset: 0x000666C0
		private void OnIAPUnsupported()
		{
			Debug.Log("[GoogleIAP] OnIAPUnsupported", new object[0]);
			this._supported = false;
			if (this._items != null)
			{
				foreach (Item item in this._items)
				{
					item.valid = true;
				}
			}
			if (GoogleProvider._config.OnEnumerate != null)
			{
				GoogleProvider._config.OnEnumerate();
			}
			this._Done();
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x0006856C File Offset: 0x0006676C
		private void OnIAPSuppored(string skuDetails)
		{
			Debug.Log("[GoogleIAP] OnIAPSuppored: {0}", new object[]
			{
				skuDetails
			});
			this._supported = true;
			if (this._items != null && !string.IsNullOrEmpty(skuDetails))
			{
				ArrayList arrayList = JSON.Parse(skuDetails) as ArrayList;
				foreach (Item item in this._items)
				{
					item.valid = false;
					foreach (object obj in arrayList)
					{
						if (Dot.String("productId", obj, string.Empty) == item.productId)
						{
							item.valid = true;
							item.localizedCost = Dot.String("price", obj, string.Empty);
							string text = Dot.String("price_currency_code", obj, string.Empty);
							float num = Dot.Single("price_amount_micros", obj, 0f);
							if (num > 0f && !string.IsNullOrEmpty(text))
							{
								item.currencyCode = text;
								item.cents = num / 10000f;
							}
							else
							{
								item.currencyCode = string.Empty;
								item.cents = item.cost * 100f;
							}
							break;
						}
					}
				}
			}
			if (GoogleProvider._config.OnEnumerate != null)
			{
				GoogleProvider._config.OnEnumerate();
			}
			this._Done();
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x00068740 File Offset: 0x00066940
		private void OnPurchasesUpdated(string data)
		{
			Debug.Log("[GoogleIAP] OnPurchasesUpdated: {0}", new object[]
			{
				data
			});
			if (this._items != null)
			{
				this.Enumerate(this._providerData, this._items);
			}
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x00068774 File Offset: 0x00066974
		private void OnItemPurchaseComplete(string ignore)
		{
			Debug.Log("[GoogleIAP] OnItemPurchaseComplete: {0}", new object[]
			{
				ignore
			});
			if (GoogleProvider._config.OnCompleted != null)
			{
				GoogleProvider._config.OnCompleted(this._complete);
			}
			this._Done();
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x000687C0 File Offset: 0x000669C0
		private void OnItemPurchaseCanceled(string ignore)
		{
			Debug.Log("[GoogleIAP] OnItemPurchaseCanceled: {0}", new object[]
			{
				ignore
			});
			if (GoogleProvider._config.OnPurchaseCanceled != null)
			{
				GoogleProvider._config.OnPurchaseCanceled();
			}
			this._Done();
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x00068808 File Offset: 0x00066A08
		private void OnItemPurchaseFailed(string error)
		{
			Debug.Log("[GoogleIAP] OnItemPurchaseFailed: {0}", new object[]
			{
				error
			});
			if (GoogleProvider._config.OnPurchaseFailed != null)
			{
				GoogleProvider._config.OnPurchaseFailed(error);
			}
			this._Done();
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x00068844 File Offset: 0x00066A44
		private void OnItemPurchased(string jsonParts)
		{
			Debug.Log("[GoogleIAP] OnItemPurchased: {0}", new object[]
			{
				jsonParts
			});
			string[] array = jsonParts.Split(new char[]
			{
				'|'
			});
			string text = array[0];
			string signature = array[1];
			object obj = JSON.Parse(text);
			Transaction transaction = new Transaction();
			transaction.transactionId = Dot.String("orderId", obj, string.Empty);
			transaction.signature = signature;
			transaction.payload = text;
			transaction.productId = Dot.String("productId", obj, string.Empty);
			if (GoogleProvider._config.Verify != null)
			{
				GoogleProvider._config.Verify(transaction);
			}
			else
			{
				this.Complete(transaction);
			}
			this._Done();
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x00068900 File Offset: 0x00066B00
		private void OnCheckPromoComplete(string result)
		{
			Debug.Log("[GoogleIAP] Check promo eligible: " + result, new object[0]);
			if (this._checkPromoCallback != null)
			{
				this._checkPromoCallback(result);
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x00068930 File Offset: 0x00066B30
		public string Name
		{
			get
			{
				return "googleapp";
			}
		}

		// Token: 0x0400106C RID: 4204
		private static Config _config;

		// Token: 0x0400106D RID: 4205
		private Queue<GoogleProvider.Job> _jobs = new Queue<GoogleProvider.Job>();

		// Token: 0x0400106E RID: 4206
		private string _jobName = string.Empty;

		// Token: 0x0400106F RID: 4207
		private bool _running;

		// Token: 0x04001070 RID: 4208
		private Hashtable _providerData = new Hashtable();

		// Token: 0x04001071 RID: 4209
		private AndroidJavaClass _class;

		// Token: 0x04001072 RID: 4210
		private List<Item> _items;

		// Token: 0x04001073 RID: 4211
		private Transaction _complete;

		// Token: 0x04001074 RID: 4212
		private bool _supported;

		// Token: 0x04001075 RID: 4213
		private Action<string> _checkPromoCallback;

		// Token: 0x020003FA RID: 1018
		private struct Job
		{
			// Token: 0x04001076 RID: 4214
			public string Name;

			// Token: 0x04001077 RID: 4215
			public Action Fn;
		}
	}
}

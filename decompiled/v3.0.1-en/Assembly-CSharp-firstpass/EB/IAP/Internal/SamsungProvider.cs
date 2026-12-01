using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.IAP.Internal
{
	// Token: 0x020003FE RID: 1022
	internal class SamsungProvider : MonoBehaviour, Provider
	{
		// Token: 0x060018C4 RID: 6340 RVA: 0x00068A34 File Offset: 0x00066C34
		public static void SamsungProviderLog(object message, params object[] args)
		{
			Debug.Log(message, args);
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x00068A40 File Offset: 0x00066C40
		public static SamsungProvider Create(Config config)
		{
			SamsungProvider.SamsungProviderLog("IAPSamsungProvider Create", new object[0]);
			SamsungProvider._config = config;
			GameObject gameObject = new GameObject("iap_plugin_samsung");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			return gameObject.AddComponent<IAPSamsungProvider>();
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x00068A7C File Offset: 0x00066C7C
		private void Awake()
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x00068A8C File Offset: 0x00066C8C
		private void Update()
		{
			if (!this._processedLaunchReceipts && this._readyForReceipts)
			{
				Hashtable pendingPurchaseReceipts = SamsungProvider._config.ReceiptPersistance.GetPendingPurchaseReceipts();
				SamsungProvider.SamsungProviderLog("IAPSamsungProvider Send Launch Receipts {0}", new object[]
				{
					pendingPurchaseReceipts.Count
				});
				if (pendingPurchaseReceipts.Count > 0)
				{
					List<Transaction> list = new List<Transaction>();
					IDictionaryEnumerator enumerator = pendingPurchaseReceipts.GetEnumerator();
					while (enumerator.MoveNext())
					{
						string json = (string)enumerator.Value;
						object obj = JSON.Parse(json);
						list.Add(new Transaction
						{
							transactionId = Dot.String("transactionId", obj, string.Empty),
							productId = Dot.String("productId", obj, string.Empty),
							payload = Dot.String("payload", obj, string.Empty)
						});
					}
					for (int i = 0; i < list.Count; i++)
					{
						Transaction transaction = list[i];
						SamsungProvider.SamsungProviderLog("IAPSamsungProvider Launch Receipt {0}", new object[]
						{
							transaction
						});
						if (SamsungProvider._config.Verify != null)
						{
							SamsungProvider._config.Verify(transaction);
						}
						else
						{
							this.Complete(transaction);
						}
					}
				}
				this._processedLaunchReceipts = true;
			}
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x00068BE0 File Offset: 0x00066DE0
		public void PurchaseItem(Item item)
		{
			if (!this._supported)
			{
				this.OnItemPurchaseFailed("ID_SPARX_IAP_SAMSUNG_ERROR_ACCOUNT");
				return;
			}
			SamsungProvider.SamsungProviderLog("IAPSamsungProvider PurchaseItem: {0}", new object[]
			{
				item.productId
			});
			string text = "consumable";
			if (item.type == ItemType.Subscription)
			{
				text = "subscription";
			}
			this._samsungIAPManagerClass.CallStatic("PurchaseItem", new object[]
			{
				item.productId,
				text,
				item.developerPayload,
				this.showSuccessDialog
			});
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x00068C70 File Offset: 0x00066E70
		private void OnItemPurchaseFailed(string error)
		{
			SamsungProvider.SamsungProviderLog("IAPSamsungProvider OnItemPurchaseFailed: {0}", new object[]
			{
				error
			});
			if (SamsungProvider._config.OnPurchaseFailed != null)
			{
				SamsungProvider._config.OnPurchaseFailed(error);
			}
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x00068CA8 File Offset: 0x00066EA8
		private void OnItemPurchased(string json)
		{
			SamsungProvider.SamsungProviderLog("IAPSamsungProvider OnItemPurchased: {0}", new object[]
			{
				json
			});
			object obj = JSON.Parse(json);
			Transaction transaction = new Transaction();
			transaction.transactionId = Dot.String("transactionId", obj, string.Empty);
			transaction.productId = Dot.String("productId", obj, string.Empty);
			transaction.payload = Dot.String("payload", obj, string.Empty);
			if (SamsungProvider._config.ReceiptPersistance != null)
			{
				SamsungProvider.SamsungProviderLog("IAPSamsungProvider.OnItemPurchased: AddPendingPurchaseReceipt {0}", new object[]
				{
					transaction.transactionId
				});
				SamsungProvider._config.ReceiptPersistance.AddPendingPurchaseReceipt(transaction.transactionId, json);
			}
			else
			{
				SamsungProvider.SamsungProviderLog("IAPSamsungProvider.OnItemPurchased: No Receipt Persistance", new object[0]);
			}
			Hashtable hashtable = new Hashtable();
			hashtable["source"] = json;
			hashtable["provider"] = "IAPSamsungProvider";
			hashtable["transactionId"] = transaction.transactionId;
			hashtable["payload"] = transaction.payload;
			hashtable["productId"] = transaction.productId;
			if (!this._readyForReceipts)
			{
				Telemetry.Event("iap/complete_not_ready", 1, hashtable);
			}
			else
			{
				Telemetry.Event("iap/complete", 1, hashtable);
				if (SamsungProvider._config.Verify != null)
				{
					SamsungProvider._config.Verify(transaction);
				}
				else
				{
					this.Complete(transaction);
				}
			}
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x00068E14 File Offset: 0x00067014
		public void Enumerate(Hashtable providerData, List<Item> items)
		{
			if (!this._init)
			{
				this.mode = Dot.String("iapmode", providerData, this.mode);
				this.enumerateWindow = Dot.Integer("enumerate_window", providerData, this.enumerateWindow);
				this.showSuccessDialog = Dot.Bool("show_success", providerData, this.showSuccessDialog);
				SamsungProvider.SamsungProviderLog("IAPSamsungProvider Init {0} Window {1} ShowSuccess {2}", new object[]
				{
					this.mode,
					this.enumerateWindow,
					this.showSuccessDialog
				});
				this._samsungIAPManagerClass = new AndroidJavaClass("com.kabam.android.iap.samsung.SamsungIAPManager");
				this._samsungIAPManagerClass.CallStatic("Init", new object[]
				{
					this.mode
				});
				this._init = true;
			}
			SamsungProvider.SamsungProviderLog("IAPSamsungProvider Enumerate Items: {0}", new object[]
			{
				items.Count
			});
			this._items = items;
			List<string> list = ArrayUtils.Map<Item, string>(items, (Item item) => item.productId);
			string text = ArrayUtils.Join(list, ',');
			this._samsungIAPManagerClass.CallStatic("Enumerate", new object[]
			{
				text,
				this.enumerateWindow
			});
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x00068F58 File Offset: 0x00067158
		private void OnIAPSuppored(string skuDetails)
		{
			SamsungProvider.SamsungProviderLog("IAPSamsungProvider OnIAPSuppored: {0}", new object[]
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
						string a = Dot.String("mItemId", obj, string.Empty);
						if (a == item.productId)
						{
							item.valid = true;
							item.localizedCost = Dot.String("mItemPriceString", obj, string.Empty);
							string text = Dot.String("mCurrencyCode", obj, string.Empty);
							float num = Dot.Single("mItemPrice", obj, 0f);
							if (num > 0f && !string.IsNullOrEmpty(text))
							{
								item.currencyCode = text;
								item.cents = num * 100f;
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
			if (SamsungProvider._config.OnEnumerate != null)
			{
				SamsungProvider._config.OnEnumerate();
			}
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x00069128 File Offset: 0x00067328
		private void OnIAPUnsupported()
		{
			SamsungProvider.SamsungProviderLog("IAPSamsungProvider OnIAPUnsupported", new object[0]);
			this._supported = false;
			if (this._items != null)
			{
				foreach (Item item in this._items)
				{
					item.valid = true;
				}
			}
			if (SamsungProvider._config.OnEnumerate != null)
			{
				SamsungProvider._config.OnEnumerate();
			}
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x000691D0 File Offset: 0x000673D0
		private IEnumerator FetchEditorProviderPayouts()
		{
			yield return new WaitForSeconds(3f);
			SamsungProvider.SamsungProviderLog("IAPSamsungProvider FetchPayouts Complete", new object[0]);
			this.OnIAPUnsupported();
			yield break;
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x000691EC File Offset: 0x000673EC
		public void ReadyForReceipts()
		{
			SamsungProvider.SamsungProviderLog("IAPSamsungProvider ReadyForReceipts", new object[0]);
			this._readyForReceipts = true;
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x00069208 File Offset: 0x00067408
		public void Complete(Transaction transaction)
		{
			SamsungProvider.SamsungProviderLog("IAPSamsungProvider.Complete: {0}", new object[]
			{
				transaction.transactionId
			});
			if (SamsungProvider._config.ReceiptPersistance != null)
			{
				SamsungProvider._config.ReceiptPersistance.RemovePendingPurchaseReceipt(transaction.transactionId);
			}
			else
			{
				SamsungProvider.SamsungProviderLog("IAPSamsungProvider.Complete: NO RECEIPT PERSISTANCE!!", new object[0]);
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060018D1 RID: 6353 RVA: 0x00069268 File Offset: 0x00067468
		public string Name
		{
			get
			{
				return "samsung";
			}
		}

		// Token: 0x04001079 RID: 4217
		private static Config _config;

		// Token: 0x0400107A RID: 4218
		private bool _init;

		// Token: 0x0400107B RID: 4219
		private bool _readyForReceipts;

		// Token: 0x0400107C RID: 4220
		private bool _processedLaunchReceipts;

		// Token: 0x0400107D RID: 4221
		private bool _supported;

		// Token: 0x0400107E RID: 4222
		private List<Item> _items;

		// Token: 0x0400107F RID: 4223
		private string mode = "production";

		// Token: 0x04001080 RID: 4224
		private int enumerateWindow = 50;

		// Token: 0x04001081 RID: 4225
		private bool showSuccessDialog = true;

		// Token: 0x04001082 RID: 4226
		private AndroidJavaClass _samsungIAPManagerClass;
	}
}

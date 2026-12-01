using System;
using System.Collections.Generic;
using com.amazon.device.iap.cpt.json;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000033 RID: 51
	public sealed class PurchaseReceipt : Jsonable
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00007634 File Offset: 0x00005834
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x0000763C File Offset: 0x0000583C
		public string ReceiptId { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00007648 File Offset: 0x00005848
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00007650 File Offset: 0x00005850
		public long CancelDate { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000765C File Offset: 0x0000585C
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00007664 File Offset: 0x00005864
		public long PurchaseDate { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00007670 File Offset: 0x00005870
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00007678 File Offset: 0x00005878
		public string Sku { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00007684 File Offset: 0x00005884
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x0000768C File Offset: 0x0000588C
		public string ProductType { get; set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00007698 File Offset: 0x00005898
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x000076A0 File Offset: 0x000058A0
		public string RequestId { get; set; }

		// Token: 0x060001D4 RID: 468 RVA: 0x000076AC File Offset: 0x000058AC
		public string ToJson()
		{
			string result;
			try
			{
				Dictionary<string, object> objectDictionary = this.GetObjectDictionary();
				result = Json.Serialize(objectDictionary);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while Jsoning", inner);
			}
			return result;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00007700 File Offset: 0x00005900
		public override Dictionary<string, object> GetObjectDictionary()
		{
			Dictionary<string, object> result;
			try
			{
				result = new Dictionary<string, object>
				{
					{
						"receiptId",
						this.ReceiptId
					},
					{
						"cancelDate",
						this.CancelDate
					},
					{
						"purchaseDate",
						this.PurchaseDate
					},
					{
						"sku",
						this.Sku
					},
					{
						"productType",
						this.ProductType
					},
					{
						"requestId",
						this.RequestId
					}
				};
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while getting object dictionary", inner);
			}
			return result;
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x000077C0 File Offset: 0x000059C0
		public static PurchaseReceipt CreateFromDictionary(Dictionary<string, object> jsonMap)
		{
			PurchaseReceipt result;
			try
			{
				if (jsonMap == null)
				{
					result = null;
				}
				else
				{
					PurchaseReceipt purchaseReceipt = new PurchaseReceipt();
					if (jsonMap.ContainsKey("receiptId"))
					{
						purchaseReceipt.ReceiptId = (string)jsonMap["receiptId"];
					}
					if (jsonMap.ContainsKey("requestId"))
					{
						purchaseReceipt.RequestId = (string)jsonMap["requestId"];
					}
					if (jsonMap.ContainsKey("cancelDate"))
					{
						purchaseReceipt.CancelDate = (long)jsonMap["cancelDate"];
					}
					if (jsonMap.ContainsKey("purchaseDate"))
					{
						purchaseReceipt.PurchaseDate = (long)jsonMap["purchaseDate"];
					}
					if (jsonMap.ContainsKey("sku"))
					{
						purchaseReceipt.Sku = (string)jsonMap["sku"];
					}
					if (jsonMap.ContainsKey("productType"))
					{
						purchaseReceipt.ProductType = (string)jsonMap["productType"];
					}
					result = purchaseReceipt;
				}
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while creating Object from dicionary", inner);
			}
			return result;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00007900 File Offset: 0x00005B00
		public static PurchaseReceipt CreateFromJson(string jsonMessage)
		{
			PurchaseReceipt result;
			try
			{
				Dictionary<string, object> jsonMap = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				Jsonable.CheckForErrors(jsonMap);
				result = PurchaseReceipt.CreateFromDictionary(jsonMap);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while UnJsoning", inner);
			}
			return result;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00007960 File Offset: 0x00005B60
		public static Dictionary<string, PurchaseReceipt> MapFromJson(Dictionary<string, object> jsonMap)
		{
			Dictionary<string, PurchaseReceipt> dictionary = new Dictionary<string, PurchaseReceipt>();
			foreach (KeyValuePair<string, object> keyValuePair in jsonMap)
			{
				PurchaseReceipt value = PurchaseReceipt.CreateFromDictionary(keyValuePair.Value as Dictionary<string, object>);
				dictionary.Add(keyValuePair.Key, value);
			}
			return dictionary;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000079E4 File Offset: 0x00005BE4
		public static List<PurchaseReceipt> ListFromJson(List<object> array)
		{
			List<PurchaseReceipt> list = new List<PurchaseReceipt>();
			foreach (object obj in array)
			{
				list.Add(PurchaseReceipt.CreateFromDictionary(obj as Dictionary<string, object>));
			}
			return list;
		}
	}
}

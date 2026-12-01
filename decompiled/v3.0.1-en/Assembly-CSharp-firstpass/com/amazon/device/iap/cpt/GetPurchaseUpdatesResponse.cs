using System;
using System.Collections.Generic;
using com.amazon.device.iap.cpt.json;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x0200002B RID: 43
	public sealed class GetPurchaseUpdatesResponse : Jsonable
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000173 RID: 371 RVA: 0x0000675C File Offset: 0x0000495C
		// (set) Token: 0x06000174 RID: 372 RVA: 0x00006764 File Offset: 0x00004964
		public string RequestId { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00006770 File Offset: 0x00004970
		// (set) Token: 0x06000176 RID: 374 RVA: 0x00006778 File Offset: 0x00004978
		public AmazonUserData AmazonUserData { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00006784 File Offset: 0x00004984
		// (set) Token: 0x06000178 RID: 376 RVA: 0x0000678C File Offset: 0x0000498C
		public List<PurchaseReceipt> Receipts { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00006798 File Offset: 0x00004998
		// (set) Token: 0x0600017A RID: 378 RVA: 0x000067A0 File Offset: 0x000049A0
		public string Status { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600017B RID: 379 RVA: 0x000067AC File Offset: 0x000049AC
		// (set) Token: 0x0600017C RID: 380 RVA: 0x000067B4 File Offset: 0x000049B4
		public bool HasMore { get; set; }

		// Token: 0x0600017D RID: 381 RVA: 0x000067C0 File Offset: 0x000049C0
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

		// Token: 0x0600017E RID: 382 RVA: 0x00006814 File Offset: 0x00004A14
		public override Dictionary<string, object> GetObjectDictionary()
		{
			Dictionary<string, object> result;
			try
			{
				result = new Dictionary<string, object>
				{
					{
						"requestId",
						this.RequestId
					},
					{
						"amazonUserData",
						(this.AmazonUserData == null) ? null : this.AmazonUserData.GetObjectDictionary()
					},
					{
						"receipts",
						(this.Receipts == null) ? null : Jsonable.unrollObjectIntoList<PurchaseReceipt>(this.Receipts)
					},
					{
						"status",
						this.Status
					},
					{
						"hasMore",
						this.HasMore
					}
				};
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while getting object dictionary", inner);
			}
			return result;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000068E8 File Offset: 0x00004AE8
		public static GetPurchaseUpdatesResponse CreateFromDictionary(Dictionary<string, object> jsonMap)
		{
			GetPurchaseUpdatesResponse result;
			try
			{
				if (jsonMap == null)
				{
					result = null;
				}
				else
				{
					GetPurchaseUpdatesResponse getPurchaseUpdatesResponse = new GetPurchaseUpdatesResponse();
					if (jsonMap.ContainsKey("requestId"))
					{
						getPurchaseUpdatesResponse.RequestId = (string)jsonMap["requestId"];
					}
					if (jsonMap.ContainsKey("amazonUserData"))
					{
						getPurchaseUpdatesResponse.AmazonUserData = AmazonUserData.CreateFromDictionary(jsonMap["amazonUserData"] as Dictionary<string, object>);
					}
					if (jsonMap.ContainsKey("receipts"))
					{
						getPurchaseUpdatesResponse.Receipts = PurchaseReceipt.ListFromJson(jsonMap["receipts"] as List<object>);
					}
					if (jsonMap.ContainsKey("status"))
					{
						getPurchaseUpdatesResponse.Status = (string)jsonMap["status"];
					}
					if (jsonMap.ContainsKey("hasMore"))
					{
						getPurchaseUpdatesResponse.HasMore = (bool)jsonMap["hasMore"];
					}
					result = getPurchaseUpdatesResponse;
				}
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while creating Object from dicionary", inner);
			}
			return result;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00006A0C File Offset: 0x00004C0C
		public static GetPurchaseUpdatesResponse CreateFromJson(string jsonMessage)
		{
			GetPurchaseUpdatesResponse result;
			try
			{
				Dictionary<string, object> jsonMap = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				Jsonable.CheckForErrors(jsonMap);
				result = GetPurchaseUpdatesResponse.CreateFromDictionary(jsonMap);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while UnJsoning", inner);
			}
			return result;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00006A6C File Offset: 0x00004C6C
		public static Dictionary<string, GetPurchaseUpdatesResponse> MapFromJson(Dictionary<string, object> jsonMap)
		{
			Dictionary<string, GetPurchaseUpdatesResponse> dictionary = new Dictionary<string, GetPurchaseUpdatesResponse>();
			foreach (KeyValuePair<string, object> keyValuePair in jsonMap)
			{
				GetPurchaseUpdatesResponse value = GetPurchaseUpdatesResponse.CreateFromDictionary(keyValuePair.Value as Dictionary<string, object>);
				dictionary.Add(keyValuePair.Key, value);
			}
			return dictionary;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00006AF0 File Offset: 0x00004CF0
		public static List<GetPurchaseUpdatesResponse> ListFromJson(List<object> array)
		{
			List<GetPurchaseUpdatesResponse> list = new List<GetPurchaseUpdatesResponse>();
			foreach (object obj in array)
			{
				list.Add(GetPurchaseUpdatesResponse.CreateFromDictionary(obj as Dictionary<string, object>));
			}
			return list;
		}
	}
}

using System;
using System.Collections.Generic;
using com.amazon.device.iap.cpt.json;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000034 RID: 52
	public sealed class PurchaseResponse : Jsonable
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001DB RID: 475 RVA: 0x00007A60 File Offset: 0x00005C60
		// (set) Token: 0x060001DC RID: 476 RVA: 0x00007A68 File Offset: 0x00005C68
		public string RequestId { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00007A74 File Offset: 0x00005C74
		// (set) Token: 0x060001DE RID: 478 RVA: 0x00007A7C File Offset: 0x00005C7C
		public AmazonUserData AmazonUserData { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001DF RID: 479 RVA: 0x00007A88 File Offset: 0x00005C88
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x00007A90 File Offset: 0x00005C90
		public PurchaseReceipt PurchaseReceipt { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x00007A9C File Offset: 0x00005C9C
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x00007AA4 File Offset: 0x00005CA4
		public string Status { get; set; }

		// Token: 0x060001E3 RID: 483 RVA: 0x00007AB0 File Offset: 0x00005CB0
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

		// Token: 0x060001E4 RID: 484 RVA: 0x00007B04 File Offset: 0x00005D04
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
						"purchaseReceipt",
						(this.PurchaseReceipt == null) ? null : this.PurchaseReceipt.GetObjectDictionary()
					},
					{
						"status",
						this.Status
					}
				};
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while getting object dictionary", inner);
			}
			return result;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00007BC4 File Offset: 0x00005DC4
		public static PurchaseResponse CreateFromDictionary(Dictionary<string, object> jsonMap)
		{
			PurchaseResponse result;
			try
			{
				if (jsonMap == null)
				{
					result = null;
				}
				else
				{
					PurchaseResponse purchaseResponse = new PurchaseResponse();
					if (jsonMap.ContainsKey("requestId"))
					{
						purchaseResponse.RequestId = (string)jsonMap["requestId"];
					}
					if (jsonMap.ContainsKey("amazonUserData"))
					{
						purchaseResponse.AmazonUserData = AmazonUserData.CreateFromDictionary(jsonMap["amazonUserData"] as Dictionary<string, object>);
					}
					if (jsonMap.ContainsKey("purchaseReceipt"))
					{
						purchaseResponse.PurchaseReceipt = PurchaseReceipt.CreateFromDictionary(jsonMap["purchaseReceipt"] as Dictionary<string, object>);
					}
					if (jsonMap.ContainsKey("status"))
					{
						purchaseResponse.Status = (string)jsonMap["status"];
					}
					result = purchaseResponse;
				}
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while creating Object from dicionary", inner);
			}
			return result;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00007CC4 File Offset: 0x00005EC4
		public static PurchaseResponse CreateFromJson(string jsonMessage)
		{
			PurchaseResponse result;
			try
			{
				Dictionary<string, object> jsonMap = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				Jsonable.CheckForErrors(jsonMap);
				result = PurchaseResponse.CreateFromDictionary(jsonMap);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while UnJsoning", inner);
			}
			return result;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00007D24 File Offset: 0x00005F24
		public static Dictionary<string, PurchaseResponse> MapFromJson(Dictionary<string, object> jsonMap)
		{
			Dictionary<string, PurchaseResponse> dictionary = new Dictionary<string, PurchaseResponse>();
			foreach (KeyValuePair<string, object> keyValuePair in jsonMap)
			{
				PurchaseResponse value = PurchaseResponse.CreateFromDictionary(keyValuePair.Value as Dictionary<string, object>);
				dictionary.Add(keyValuePair.Key, value);
			}
			return dictionary;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00007DA8 File Offset: 0x00005FA8
		public static List<PurchaseResponse> ListFromJson(List<object> array)
		{
			List<PurchaseResponse> list = new List<PurchaseResponse>();
			foreach (object obj in array)
			{
				list.Add(PurchaseResponse.CreateFromDictionary(obj as Dictionary<string, object>));
			}
			return list;
		}
	}
}

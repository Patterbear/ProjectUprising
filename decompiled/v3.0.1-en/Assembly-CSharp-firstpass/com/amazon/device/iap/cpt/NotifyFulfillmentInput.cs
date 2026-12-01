using System;
using System.Collections.Generic;
using com.amazon.device.iap.cpt.json;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000031 RID: 49
	public sealed class NotifyFulfillmentInput : Jsonable
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00006F20 File Offset: 0x00005120
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00006F28 File Offset: 0x00005128
		public string ReceiptId { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00006F34 File Offset: 0x00005134
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00006F3C File Offset: 0x0000513C
		public string FulfillmentResult { get; set; }

		// Token: 0x060001AE RID: 430 RVA: 0x00006F48 File Offset: 0x00005148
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

		// Token: 0x060001AF RID: 431 RVA: 0x00006F9C File Offset: 0x0000519C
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
						"fulfillmentResult",
						this.FulfillmentResult
					}
				};
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while getting object dictionary", inner);
			}
			return result;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000700C File Offset: 0x0000520C
		public static NotifyFulfillmentInput CreateFromDictionary(Dictionary<string, object> jsonMap)
		{
			NotifyFulfillmentInput result;
			try
			{
				if (jsonMap == null)
				{
					result = null;
				}
				else
				{
					NotifyFulfillmentInput notifyFulfillmentInput = new NotifyFulfillmentInput();
					if (jsonMap.ContainsKey("receiptId"))
					{
						notifyFulfillmentInput.ReceiptId = (string)jsonMap["receiptId"];
					}
					if (jsonMap.ContainsKey("fulfillmentResult"))
					{
						notifyFulfillmentInput.FulfillmentResult = (string)jsonMap["fulfillmentResult"];
					}
					result = notifyFulfillmentInput;
				}
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while creating Object from dicionary", inner);
			}
			return result;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000070B4 File Offset: 0x000052B4
		public static NotifyFulfillmentInput CreateFromJson(string jsonMessage)
		{
			NotifyFulfillmentInput result;
			try
			{
				Dictionary<string, object> jsonMap = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				Jsonable.CheckForErrors(jsonMap);
				result = NotifyFulfillmentInput.CreateFromDictionary(jsonMap);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while UnJsoning", inner);
			}
			return result;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00007114 File Offset: 0x00005314
		public static Dictionary<string, NotifyFulfillmentInput> MapFromJson(Dictionary<string, object> jsonMap)
		{
			Dictionary<string, NotifyFulfillmentInput> dictionary = new Dictionary<string, NotifyFulfillmentInput>();
			foreach (KeyValuePair<string, object> keyValuePair in jsonMap)
			{
				NotifyFulfillmentInput value = NotifyFulfillmentInput.CreateFromDictionary(keyValuePair.Value as Dictionary<string, object>);
				dictionary.Add(keyValuePair.Key, value);
			}
			return dictionary;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00007198 File Offset: 0x00005398
		public static List<NotifyFulfillmentInput> ListFromJson(List<object> array)
		{
			List<NotifyFulfillmentInput> list = new List<NotifyFulfillmentInput>();
			foreach (object obj in array)
			{
				list.Add(NotifyFulfillmentInput.CreateFromDictionary(obj as Dictionary<string, object>));
			}
			return list;
		}
	}
}

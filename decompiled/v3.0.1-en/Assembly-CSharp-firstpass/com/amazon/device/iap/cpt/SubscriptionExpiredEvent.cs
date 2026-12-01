using System;
using System.Collections.Generic;
using com.amazon.device.iap.cpt.json;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x0200003A RID: 58
	public sealed class SubscriptionExpiredEvent : Jsonable
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000213 RID: 531 RVA: 0x00008930 File Offset: 0x00006B30
		// (set) Token: 0x06000214 RID: 532 RVA: 0x00008938 File Offset: 0x00006B38
		public string Sku { get; set; }

		// Token: 0x06000215 RID: 533 RVA: 0x00008944 File Offset: 0x00006B44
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

		// Token: 0x06000216 RID: 534 RVA: 0x00008998 File Offset: 0x00006B98
		public override Dictionary<string, object> GetObjectDictionary()
		{
			Dictionary<string, object> result;
			try
			{
				result = new Dictionary<string, object>
				{
					{
						"sku",
						this.Sku
					}
				};
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while getting object dictionary", inner);
			}
			return result;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x000089F8 File Offset: 0x00006BF8
		public static SubscriptionExpiredEvent CreateFromDictionary(Dictionary<string, object> jsonMap)
		{
			SubscriptionExpiredEvent result;
			try
			{
				if (jsonMap == null)
				{
					result = null;
				}
				else
				{
					SubscriptionExpiredEvent subscriptionExpiredEvent = new SubscriptionExpiredEvent();
					if (jsonMap.ContainsKey("sku"))
					{
						subscriptionExpiredEvent.Sku = (string)jsonMap["sku"];
					}
					result = subscriptionExpiredEvent;
				}
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while creating Object from dicionary", inner);
			}
			return result;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00008A7C File Offset: 0x00006C7C
		public static SubscriptionExpiredEvent CreateFromJson(string jsonMessage)
		{
			SubscriptionExpiredEvent result;
			try
			{
				Dictionary<string, object> jsonMap = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				Jsonable.CheckForErrors(jsonMap);
				result = SubscriptionExpiredEvent.CreateFromDictionary(jsonMap);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while UnJsoning", inner);
			}
			return result;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00008ADC File Offset: 0x00006CDC
		public static Dictionary<string, SubscriptionExpiredEvent> MapFromJson(Dictionary<string, object> jsonMap)
		{
			Dictionary<string, SubscriptionExpiredEvent> dictionary = new Dictionary<string, SubscriptionExpiredEvent>();
			foreach (KeyValuePair<string, object> keyValuePair in jsonMap)
			{
				SubscriptionExpiredEvent value = SubscriptionExpiredEvent.CreateFromDictionary(keyValuePair.Value as Dictionary<string, object>);
				dictionary.Add(keyValuePair.Key, value);
			}
			return dictionary;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00008B60 File Offset: 0x00006D60
		public static List<SubscriptionExpiredEvent> ListFromJson(List<object> array)
		{
			List<SubscriptionExpiredEvent> list = new List<SubscriptionExpiredEvent>();
			foreach (object obj in array)
			{
				list.Add(SubscriptionExpiredEvent.CreateFromDictionary(obj as Dictionary<string, object>));
			}
			return list;
		}
	}
}

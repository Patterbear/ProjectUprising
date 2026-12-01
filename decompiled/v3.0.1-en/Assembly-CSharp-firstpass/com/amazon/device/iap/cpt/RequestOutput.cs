using System;
using System.Collections.Generic;
using com.amazon.device.iap.cpt.json;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000036 RID: 54
	public sealed class RequestOutput : Jsonable
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00007E50 File Offset: 0x00006050
		// (set) Token: 0x060001EF RID: 495 RVA: 0x00007E58 File Offset: 0x00006058
		public string RequestId { get; set; }

		// Token: 0x060001F0 RID: 496 RVA: 0x00007E64 File Offset: 0x00006064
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

		// Token: 0x060001F1 RID: 497 RVA: 0x00007EB8 File Offset: 0x000060B8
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
					}
				};
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while getting object dictionary", inner);
			}
			return result;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00007F18 File Offset: 0x00006118
		public static RequestOutput CreateFromDictionary(Dictionary<string, object> jsonMap)
		{
			RequestOutput result;
			try
			{
				if (jsonMap == null)
				{
					result = null;
				}
				else
				{
					RequestOutput requestOutput = new RequestOutput();
					if (jsonMap.ContainsKey("requestId"))
					{
						requestOutput.RequestId = (string)jsonMap["requestId"];
					}
					result = requestOutput;
				}
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while creating Object from dicionary", inner);
			}
			return result;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00007F9C File Offset: 0x0000619C
		public static RequestOutput CreateFromJson(string jsonMessage)
		{
			RequestOutput result;
			try
			{
				Dictionary<string, object> jsonMap = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				Jsonable.CheckForErrors(jsonMap);
				result = RequestOutput.CreateFromDictionary(jsonMap);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while UnJsoning", inner);
			}
			return result;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00007FFC File Offset: 0x000061FC
		public static Dictionary<string, RequestOutput> MapFromJson(Dictionary<string, object> jsonMap)
		{
			Dictionary<string, RequestOutput> dictionary = new Dictionary<string, RequestOutput>();
			foreach (KeyValuePair<string, object> keyValuePair in jsonMap)
			{
				RequestOutput value = RequestOutput.CreateFromDictionary(keyValuePair.Value as Dictionary<string, object>);
				dictionary.Add(keyValuePair.Key, value);
			}
			return dictionary;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00008080 File Offset: 0x00006280
		public static List<RequestOutput> ListFromJson(List<object> array)
		{
			List<RequestOutput> list = new List<RequestOutput>();
			foreach (object obj in array)
			{
				list.Add(RequestOutput.CreateFromDictionary(obj as Dictionary<string, object>));
			}
			return list;
		}
	}
}

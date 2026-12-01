using System;
using System.Collections.Generic;
using com.amazon.device.iap.cpt.json;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x0200002D RID: 45
	public sealed class GetUserDataResponse : Jsonable
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00006B98 File Offset: 0x00004D98
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00006BA0 File Offset: 0x00004DA0
		public string RequestId { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00006BAC File Offset: 0x00004DAC
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00006BB4 File Offset: 0x00004DB4
		public AmazonUserData AmazonUserData { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00006BC0 File Offset: 0x00004DC0
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00006BC8 File Offset: 0x00004DC8
		public string Status { get; set; }

		// Token: 0x0600018E RID: 398 RVA: 0x00006BD4 File Offset: 0x00004DD4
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

		// Token: 0x0600018F RID: 399 RVA: 0x00006C28 File Offset: 0x00004E28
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

		// Token: 0x06000190 RID: 400 RVA: 0x00006CC0 File Offset: 0x00004EC0
		public static GetUserDataResponse CreateFromDictionary(Dictionary<string, object> jsonMap)
		{
			GetUserDataResponse result;
			try
			{
				if (jsonMap == null)
				{
					result = null;
				}
				else
				{
					GetUserDataResponse getUserDataResponse = new GetUserDataResponse();
					if (jsonMap.ContainsKey("requestId"))
					{
						getUserDataResponse.RequestId = (string)jsonMap["requestId"];
					}
					if (jsonMap.ContainsKey("amazonUserData"))
					{
						getUserDataResponse.AmazonUserData = AmazonUserData.CreateFromDictionary(jsonMap["amazonUserData"] as Dictionary<string, object>);
					}
					if (jsonMap.ContainsKey("status"))
					{
						getUserDataResponse.Status = (string)jsonMap["status"];
					}
					result = getUserDataResponse;
				}
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while creating Object from dicionary", inner);
			}
			return result;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00006D94 File Offset: 0x00004F94
		public static GetUserDataResponse CreateFromJson(string jsonMessage)
		{
			GetUserDataResponse result;
			try
			{
				Dictionary<string, object> jsonMap = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				Jsonable.CheckForErrors(jsonMap);
				result = GetUserDataResponse.CreateFromDictionary(jsonMap);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while UnJsoning", inner);
			}
			return result;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00006DF4 File Offset: 0x00004FF4
		public static Dictionary<string, GetUserDataResponse> MapFromJson(Dictionary<string, object> jsonMap)
		{
			Dictionary<string, GetUserDataResponse> dictionary = new Dictionary<string, GetUserDataResponse>();
			foreach (KeyValuePair<string, object> keyValuePair in jsonMap)
			{
				GetUserDataResponse value = GetUserDataResponse.CreateFromDictionary(keyValuePair.Value as Dictionary<string, object>);
				dictionary.Add(keyValuePair.Key, value);
			}
			return dictionary;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00006E78 File Offset: 0x00005078
		public static List<GetUserDataResponse> ListFromJson(List<object> array)
		{
			List<GetUserDataResponse> list = new List<GetUserDataResponse>();
			foreach (object obj in array)
			{
				list.Add(GetUserDataResponse.CreateFromDictionary(obj as Dictionary<string, object>));
			}
			return list;
		}
	}
}

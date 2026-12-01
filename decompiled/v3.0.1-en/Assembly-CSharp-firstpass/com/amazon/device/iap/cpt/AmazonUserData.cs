using System;
using System.Collections.Generic;
using com.amazon.device.iap.cpt.json;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000028 RID: 40
	public sealed class AmazonUserData : Jsonable
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00006068 File Offset: 0x00004268
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00006070 File Offset: 0x00004270
		public string UserId { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000156 RID: 342 RVA: 0x0000607C File Offset: 0x0000427C
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00006084 File Offset: 0x00004284
		public string Marketplace { get; set; }

		// Token: 0x06000158 RID: 344 RVA: 0x00006090 File Offset: 0x00004290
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

		// Token: 0x06000159 RID: 345 RVA: 0x000060E4 File Offset: 0x000042E4
		public override Dictionary<string, object> GetObjectDictionary()
		{
			Dictionary<string, object> result;
			try
			{
				result = new Dictionary<string, object>
				{
					{
						"userId",
						this.UserId
					},
					{
						"marketplace",
						this.Marketplace
					}
				};
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while getting object dictionary", inner);
			}
			return result;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00006154 File Offset: 0x00004354
		public static AmazonUserData CreateFromDictionary(Dictionary<string, object> jsonMap)
		{
			AmazonUserData result;
			try
			{
				if (jsonMap == null)
				{
					result = null;
				}
				else
				{
					AmazonUserData amazonUserData = new AmazonUserData();
					if (jsonMap.ContainsKey("userId"))
					{
						amazonUserData.UserId = (string)jsonMap["userId"];
					}
					if (jsonMap.ContainsKey("marketplace"))
					{
						amazonUserData.Marketplace = (string)jsonMap["marketplace"];
					}
					result = amazonUserData;
				}
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while creating Object from dicionary", inner);
			}
			return result;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000061FC File Offset: 0x000043FC
		public static AmazonUserData CreateFromJson(string jsonMessage)
		{
			AmazonUserData result;
			try
			{
				Dictionary<string, object> jsonMap = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				Jsonable.CheckForErrors(jsonMap);
				result = AmazonUserData.CreateFromDictionary(jsonMap);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while UnJsoning", inner);
			}
			return result;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000625C File Offset: 0x0000445C
		public static Dictionary<string, AmazonUserData> MapFromJson(Dictionary<string, object> jsonMap)
		{
			Dictionary<string, AmazonUserData> dictionary = new Dictionary<string, AmazonUserData>();
			foreach (KeyValuePair<string, object> keyValuePair in jsonMap)
			{
				AmazonUserData value = AmazonUserData.CreateFromDictionary(keyValuePair.Value as Dictionary<string, object>);
				dictionary.Add(keyValuePair.Key, value);
			}
			return dictionary;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000062E0 File Offset: 0x000044E0
		public static List<AmazonUserData> ListFromJson(List<object> array)
		{
			List<AmazonUserData> list = new List<AmazonUserData>();
			foreach (object obj in array)
			{
				list.Add(AmazonUserData.CreateFromDictionary(obj as Dictionary<string, object>));
			}
			return list;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using com.amazon.device.iap.cpt.json;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000029 RID: 41
	public sealed class GetProductDataResponse : Jsonable
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000635C File Offset: 0x0000455C
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00006364 File Offset: 0x00004564
		public string RequestId { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00006370 File Offset: 0x00004570
		// (set) Token: 0x06000162 RID: 354 RVA: 0x00006378 File Offset: 0x00004578
		public Dictionary<string, ProductData> ProductDataMap { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00006384 File Offset: 0x00004584
		// (set) Token: 0x06000164 RID: 356 RVA: 0x0000638C File Offset: 0x0000458C
		public List<string> UnavailableSkus { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00006398 File Offset: 0x00004598
		// (set) Token: 0x06000166 RID: 358 RVA: 0x000063A0 File Offset: 0x000045A0
		public string Status { get; set; }

		// Token: 0x06000167 RID: 359 RVA: 0x000063AC File Offset: 0x000045AC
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

		// Token: 0x06000168 RID: 360 RVA: 0x00006400 File Offset: 0x00004600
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
						"productDataMap",
						(this.ProductDataMap == null) ? null : Jsonable.unrollObjectIntoMap<ProductData>(this.ProductDataMap)
					},
					{
						"unavailableSkus",
						this.UnavailableSkus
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

		// Token: 0x06000169 RID: 361 RVA: 0x000064A8 File Offset: 0x000046A8
		public static GetProductDataResponse CreateFromDictionary(Dictionary<string, object> jsonMap)
		{
			GetProductDataResponse result;
			try
			{
				if (jsonMap == null)
				{
					result = null;
				}
				else
				{
					GetProductDataResponse getProductDataResponse = new GetProductDataResponse();
					if (jsonMap.ContainsKey("requestId"))
					{
						getProductDataResponse.RequestId = (string)jsonMap["requestId"];
					}
					if (jsonMap.ContainsKey("productDataMap"))
					{
						getProductDataResponse.ProductDataMap = ProductData.MapFromJson(jsonMap["productDataMap"] as Dictionary<string, object>);
					}
					if (jsonMap.ContainsKey("unavailableSkus"))
					{
						getProductDataResponse.UnavailableSkus = (from element in (List<object>)jsonMap["unavailableSkus"]
						select (string)element).ToList<string>();
					}
					if (jsonMap.ContainsKey("status"))
					{
						getProductDataResponse.Status = (string)jsonMap["status"];
					}
					result = getProductDataResponse;
				}
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while creating Object from dicionary", inner);
			}
			return result;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000065C8 File Offset: 0x000047C8
		public static GetProductDataResponse CreateFromJson(string jsonMessage)
		{
			GetProductDataResponse result;
			try
			{
				Dictionary<string, object> jsonMap = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				Jsonable.CheckForErrors(jsonMap);
				result = GetProductDataResponse.CreateFromDictionary(jsonMap);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while UnJsoning", inner);
			}
			return result;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00006628 File Offset: 0x00004828
		public static Dictionary<string, GetProductDataResponse> MapFromJson(Dictionary<string, object> jsonMap)
		{
			Dictionary<string, GetProductDataResponse> dictionary = new Dictionary<string, GetProductDataResponse>();
			foreach (KeyValuePair<string, object> keyValuePair in jsonMap)
			{
				GetProductDataResponse value = GetProductDataResponse.CreateFromDictionary(keyValuePair.Value as Dictionary<string, object>);
				dictionary.Add(keyValuePair.Key, value);
			}
			return dictionary;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000066AC File Offset: 0x000048AC
		public static List<GetProductDataResponse> ListFromJson(List<object> array)
		{
			List<GetProductDataResponse> list = new List<GetProductDataResponse>();
			foreach (object obj in array)
			{
				list.Add(GetProductDataResponse.CreateFromDictionary(obj as Dictionary<string, object>));
			}
			return list;
		}
	}
}

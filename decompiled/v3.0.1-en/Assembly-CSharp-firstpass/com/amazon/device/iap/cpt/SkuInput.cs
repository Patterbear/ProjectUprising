using System;
using System.Collections.Generic;
using com.amazon.device.iap.cpt.json;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000038 RID: 56
	public sealed class SkuInput : Jsonable
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000200 RID: 512 RVA: 0x000083AC File Offset: 0x000065AC
		// (set) Token: 0x06000201 RID: 513 RVA: 0x000083B4 File Offset: 0x000065B4
		public string Sku { get; set; }

		// Token: 0x06000202 RID: 514 RVA: 0x000083C0 File Offset: 0x000065C0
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

		// Token: 0x06000203 RID: 515 RVA: 0x00008414 File Offset: 0x00006614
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

		// Token: 0x06000204 RID: 516 RVA: 0x00008474 File Offset: 0x00006674
		public static SkuInput CreateFromDictionary(Dictionary<string, object> jsonMap)
		{
			SkuInput result;
			try
			{
				if (jsonMap == null)
				{
					result = null;
				}
				else
				{
					SkuInput skuInput = new SkuInput();
					if (jsonMap.ContainsKey("sku"))
					{
						skuInput.Sku = (string)jsonMap["sku"];
					}
					result = skuInput;
				}
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while creating Object from dicionary", inner);
			}
			return result;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x000084F8 File Offset: 0x000066F8
		public static SkuInput CreateFromJson(string jsonMessage)
		{
			SkuInput result;
			try
			{
				Dictionary<string, object> jsonMap = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				Jsonable.CheckForErrors(jsonMap);
				result = SkuInput.CreateFromDictionary(jsonMap);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while UnJsoning", inner);
			}
			return result;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00008558 File Offset: 0x00006758
		public static Dictionary<string, SkuInput> MapFromJson(Dictionary<string, object> jsonMap)
		{
			Dictionary<string, SkuInput> dictionary = new Dictionary<string, SkuInput>();
			foreach (KeyValuePair<string, object> keyValuePair in jsonMap)
			{
				SkuInput value = SkuInput.CreateFromDictionary(keyValuePair.Value as Dictionary<string, object>);
				dictionary.Add(keyValuePair.Key, value);
			}
			return dictionary;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x000085DC File Offset: 0x000067DC
		public static List<SkuInput> ListFromJson(List<object> array)
		{
			List<SkuInput> list = new List<SkuInput>();
			foreach (object obj in array)
			{
				list.Add(SkuInput.CreateFromDictionary(obj as Dictionary<string, object>));
			}
			return list;
		}
	}
}

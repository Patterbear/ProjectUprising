using System;
using System.Collections.Generic;
using System.Linq;
using com.amazon.device.iap.cpt.json;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000039 RID: 57
	public sealed class SkusInput : Jsonable
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000209 RID: 521 RVA: 0x00008658 File Offset: 0x00006858
		// (set) Token: 0x0600020A RID: 522 RVA: 0x00008660 File Offset: 0x00006860
		public List<string> Skus { get; set; }

		// Token: 0x0600020B RID: 523 RVA: 0x0000866C File Offset: 0x0000686C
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

		// Token: 0x0600020C RID: 524 RVA: 0x000086C0 File Offset: 0x000068C0
		public override Dictionary<string, object> GetObjectDictionary()
		{
			Dictionary<string, object> result;
			try
			{
				result = new Dictionary<string, object>
				{
					{
						"skus",
						this.Skus
					}
				};
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while getting object dictionary", inner);
			}
			return result;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00008720 File Offset: 0x00006920
		public static SkusInput CreateFromDictionary(Dictionary<string, object> jsonMap)
		{
			SkusInput result;
			try
			{
				if (jsonMap == null)
				{
					result = null;
				}
				else
				{
					SkusInput skusInput = new SkusInput();
					if (jsonMap.ContainsKey("skus"))
					{
						skusInput.Skus = (from element in (List<object>)jsonMap["skus"]
						select (string)element).ToList<string>();
					}
					result = skusInput;
				}
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while creating Object from dicionary", inner);
			}
			return result;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x000087C8 File Offset: 0x000069C8
		public static SkusInput CreateFromJson(string jsonMessage)
		{
			SkusInput result;
			try
			{
				Dictionary<string, object> jsonMap = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				Jsonable.CheckForErrors(jsonMap);
				result = SkusInput.CreateFromDictionary(jsonMap);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while UnJsoning", inner);
			}
			return result;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00008828 File Offset: 0x00006A28
		public static Dictionary<string, SkusInput> MapFromJson(Dictionary<string, object> jsonMap)
		{
			Dictionary<string, SkusInput> dictionary = new Dictionary<string, SkusInput>();
			foreach (KeyValuePair<string, object> keyValuePair in jsonMap)
			{
				SkusInput value = SkusInput.CreateFromDictionary(keyValuePair.Value as Dictionary<string, object>);
				dictionary.Add(keyValuePair.Key, value);
			}
			return dictionary;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x000088AC File Offset: 0x00006AAC
		public static List<SkusInput> ListFromJson(List<object> array)
		{
			List<SkusInput> list = new List<SkusInput>();
			foreach (object obj in array)
			{
				list.Add(SkusInput.CreateFromDictionary(obj as Dictionary<string, object>));
			}
			return list;
		}
	}
}

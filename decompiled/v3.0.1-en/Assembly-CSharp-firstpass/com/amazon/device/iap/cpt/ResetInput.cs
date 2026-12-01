using System;
using System.Collections.Generic;
using com.amazon.device.iap.cpt.json;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000037 RID: 55
	public sealed class ResetInput : Jsonable
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x000080FC File Offset: 0x000062FC
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x00008104 File Offset: 0x00006304
		public bool Reset { get; set; }

		// Token: 0x060001F9 RID: 505 RVA: 0x00008110 File Offset: 0x00006310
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

		// Token: 0x060001FA RID: 506 RVA: 0x00008164 File Offset: 0x00006364
		public override Dictionary<string, object> GetObjectDictionary()
		{
			Dictionary<string, object> result;
			try
			{
				result = new Dictionary<string, object>
				{
					{
						"reset",
						this.Reset
					}
				};
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while getting object dictionary", inner);
			}
			return result;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000081C8 File Offset: 0x000063C8
		public static ResetInput CreateFromDictionary(Dictionary<string, object> jsonMap)
		{
			ResetInput result;
			try
			{
				if (jsonMap == null)
				{
					result = null;
				}
				else
				{
					ResetInput resetInput = new ResetInput();
					if (jsonMap.ContainsKey("reset"))
					{
						resetInput.Reset = (bool)jsonMap["reset"];
					}
					result = resetInput;
				}
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while creating Object from dicionary", inner);
			}
			return result;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000824C File Offset: 0x0000644C
		public static ResetInput CreateFromJson(string jsonMessage)
		{
			ResetInput result;
			try
			{
				Dictionary<string, object> jsonMap = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				Jsonable.CheckForErrors(jsonMap);
				result = ResetInput.CreateFromDictionary(jsonMap);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while UnJsoning", inner);
			}
			return result;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x000082AC File Offset: 0x000064AC
		public static Dictionary<string, ResetInput> MapFromJson(Dictionary<string, object> jsonMap)
		{
			Dictionary<string, ResetInput> dictionary = new Dictionary<string, ResetInput>();
			foreach (KeyValuePair<string, object> keyValuePair in jsonMap)
			{
				ResetInput value = ResetInput.CreateFromDictionary(keyValuePair.Value as Dictionary<string, object>);
				dictionary.Add(keyValuePair.Key, value);
			}
			return dictionary;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00008330 File Offset: 0x00006530
		public static List<ResetInput> ListFromJson(List<object> array)
		{
			List<ResetInput> list = new List<ResetInput>();
			foreach (object obj in array)
			{
				list.Add(ResetInput.CreateFromDictionary(obj as Dictionary<string, object>));
			}
			return list;
		}
	}
}

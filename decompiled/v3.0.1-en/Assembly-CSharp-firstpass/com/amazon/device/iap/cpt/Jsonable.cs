using System;
using System.Collections.Generic;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x0200001E RID: 30
	public abstract class Jsonable
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x0000507C File Offset: 0x0000327C
		public static Dictionary<string, object> unrollObjectIntoMap<T>(Dictionary<string, T> obj) where T : Jsonable
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (KeyValuePair<string, T> keyValuePair in obj)
			{
				dictionary.Add(keyValuePair.Key, keyValuePair.Value.GetObjectDictionary());
			}
			return dictionary;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000050FC File Offset: 0x000032FC
		public static List<object> unrollObjectIntoList<T>(List<T> obj) where T : Jsonable
		{
			List<object> list = new List<object>();
			foreach (T t in obj)
			{
				Jsonable jsonable = t;
				list.Add(jsonable.GetObjectDictionary());
			}
			return list;
		}

		// Token: 0x060000E6 RID: 230
		public abstract Dictionary<string, object> GetObjectDictionary();

		// Token: 0x060000E7 RID: 231 RVA: 0x00005170 File Offset: 0x00003370
		public static void CheckForErrors(Dictionary<string, object> jsonMap)
		{
			object obj;
			if (jsonMap.TryGetValue("error", out obj))
			{
				throw new AmazonException(obj as string);
			}
		}
	}
}

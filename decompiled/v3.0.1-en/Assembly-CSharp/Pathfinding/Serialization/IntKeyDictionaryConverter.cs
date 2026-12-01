using System;
using System.Collections.Generic;
using Pathfinding.Serialization.JsonFx;

namespace Pathfinding.Serialization
{
	// Token: 0x02000042 RID: 66
	public class IntKeyDictionaryConverter : JsonConverter
	{
		// Token: 0x06000319 RID: 793 RVA: 0x00017244 File Offset: 0x00015444
		public override bool CanConvert(Type type)
		{
			return type == typeof(Dictionary<int, int>) || type == typeof(SortedDictionary<int, int>);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00017274 File Offset: 0x00015474
		public override object ReadJson(Type type, Dictionary<string, object> values)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (KeyValuePair<string, object> keyValuePair in values)
			{
				dictionary.Add(Convert.ToInt32(keyValuePair.Key), Convert.ToInt32(keyValuePair.Value));
			}
			return dictionary;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x000172F4 File Offset: 0x000154F4
		public override Dictionary<string, object> WriteJson(Type type, object value)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Dictionary<int, int> dictionary2 = (Dictionary<int, int>)value;
			foreach (KeyValuePair<int, int> keyValuePair in dictionary2)
			{
				dictionary.Add(keyValuePair.Key.ToString(), keyValuePair.Value);
			}
			return dictionary;
		}
	}
}

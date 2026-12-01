using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x0200023E RID: 574
	public static class ObjectPool
	{
		// Token: 0x06000A6B RID: 2667 RVA: 0x00023D20 File Offset: 0x00021F20
		public static T Get<T>()
		{
			if (ObjectPool.poolDictionary.ContainsKey(typeof(T)))
			{
				List<T> list = ObjectPool.poolDictionary[typeof(T)] as List<T>;
				if (list.Count > 0)
				{
					T result = list[0];
					list.RemoveAt(0);
					return result;
				}
			}
			return (T)((object)TaskUtility.CreateInstance(typeof(T)));
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x00023D94 File Offset: 0x00021F94
		public static void Return<T>(T obj)
		{
			if (obj == null)
			{
				return;
			}
			if (ObjectPool.poolDictionary.ContainsKey(typeof(T)))
			{
				List<T> list = ObjectPool.poolDictionary[typeof(T)] as List<T>;
				list.Add(obj);
			}
			else
			{
				List<T> list2 = new List<T>();
				list2.Add(obj);
				ObjectPool.poolDictionary.Add(typeof(T), list2);
			}
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00023E10 File Offset: 0x00022010
		public static void Clear()
		{
			ObjectPool.poolDictionary.Clear();
		}

		// Token: 0x040007BE RID: 1982
		private static Dictionary<Type, object> poolDictionary = new Dictionary<Type, object>();
	}
}

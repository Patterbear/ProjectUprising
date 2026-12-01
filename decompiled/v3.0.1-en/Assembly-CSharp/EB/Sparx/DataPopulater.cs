using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000875 RID: 2165
	public static class DataPopulater
	{
		// Token: 0x06003F73 RID: 16243 RVA: 0x001540A8 File Offset: 0x001522A8
		public static void PopulateDataWithHashTableList<T, U>(Hashtable source, string tableName, U u, Action<List<T>, object, U> callback)
		{
			ArrayList arrayList = Dot.Array(tableName, source, null);
			if (arrayList != null && arrayList.Count > 0)
			{
				List<T> obj = new List<T>();
				for (int i = 0; i < arrayList.Count; i++)
				{
					callback(obj, arrayList[i], u);
				}
			}
		}

		// Token: 0x06003F74 RID: 16244 RVA: 0x001540FC File Offset: 0x001522FC
		public static void PopulateDataWithHashTableDict<T, U>(Hashtable source, string tableName, U u, Action<List<T>, DictionaryEntry, U> callback)
		{
			Hashtable hashtable = Dot.Object(tableName, source, null);
			if (hashtable != null && hashtable.Count > 0)
			{
				List<T> obj = new List<T>();
				foreach (object obj2 in hashtable)
				{
					DictionaryEntry obj3 = (DictionaryEntry)obj2;
					callback(obj, obj3, u);
				}
			}
		}
	}
}

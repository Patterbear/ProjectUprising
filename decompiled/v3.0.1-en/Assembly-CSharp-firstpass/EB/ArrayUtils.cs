using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EB
{
	// Token: 0x02000330 RID: 816
	public static class ArrayUtils
	{
		// Token: 0x0600131A RID: 4890 RVA: 0x0004ED30 File Offset: 0x0004CF30
		public static string Join(object list, char separator)
		{
			StringBuilder stringBuilder = StringBuilderPool.Acquire();
			bool flag = false;
			IEnumerator enumerator = AOT.GetEnumerator(list);
			if (enumerator != null)
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					if (obj != null)
					{
						if (flag)
						{
							stringBuilder.Append(separator);
						}
						stringBuilder.Append(obj.ToString());
						flag = true;
					}
				}
			}
			return StringBuilderPool.ReleaseAndReturn(stringBuilder);
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x0004ED94 File Offset: 0x0004CF94
		public static List<T> Map<O, T>(IList<O> list, Function<T, O> pred) where T : class
		{
			List<T> list2 = new List<T>(list.Count);
			foreach (O a in list)
			{
				T t = pred(a);
				if (t != null)
				{
					list2.Add(t);
				}
			}
			return list2;
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x0004EE14 File Offset: 0x0004D014
		public static O Reduce<O, T>(IList<T> list, O start, Function<O, O, T> func)
		{
			O o = start;
			foreach (T a in list)
			{
				o = func(o, a);
			}
			return o;
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x0004EE78 File Offset: 0x0004D078
		public static List<T> ToList<T>(object array)
		{
			List<T> list = new List<T>();
			IEnumerator enumerator = AOT.GetEnumerator(array);
			if (enumerator != null)
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					list.Add((T)((object)obj));
				}
			}
			return list;
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x0004EEBC File Offset: 0x0004D0BC
		public static List<T> ToList<T>(this ArrayList arrayList)
		{
			List<T> list = new List<T>(arrayList.Count);
			foreach (object obj in arrayList)
			{
				T item = (T)((object)obj);
				list.Add(item);
			}
			return list;
		}
	}
}

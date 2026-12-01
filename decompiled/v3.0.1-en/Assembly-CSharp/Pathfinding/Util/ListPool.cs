using System;
using System.Collections.Generic;

namespace Pathfinding.Util
{
	// Token: 0x02000022 RID: 34
	public static class ListPool<T>
	{
		// Token: 0x06000197 RID: 407 RVA: 0x0000E8DC File Offset: 0x0000CADC
		public static List<T> Claim()
		{
			List<List<T>> obj = ListPool<T>.pool;
			List<T> result;
			lock (obj)
			{
				if (ListPool<T>.pool.Count > 0)
				{
					List<T> list = ListPool<T>.pool[ListPool<T>.pool.Count - 1];
					ListPool<T>.pool.RemoveAt(ListPool<T>.pool.Count - 1);
					result = list;
				}
				else
				{
					result = new List<T>();
				}
			}
			return result;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000E970 File Offset: 0x0000CB70
		public static List<T> Claim(int capacity)
		{
			List<List<T>> obj = ListPool<T>.pool;
			List<T> result;
			lock (obj)
			{
				if (ListPool<T>.pool.Count > 0)
				{
					List<T> list = null;
					int num = 0;
					while (num < ListPool<T>.pool.Count && num < 8)
					{
						list = ListPool<T>.pool[ListPool<T>.pool.Count - 1 - num];
						if (list.Capacity >= capacity)
						{
							ListPool<T>.pool.RemoveAt(ListPool<T>.pool.Count - 1 - num);
							return list;
						}
						num++;
					}
					if (list == null)
					{
						list = new List<T>(capacity);
					}
					else
					{
						list.Capacity = capacity;
						ListPool<T>.pool[ListPool<T>.pool.Count - num] = ListPool<T>.pool[ListPool<T>.pool.Count - 1];
						ListPool<T>.pool.RemoveAt(ListPool<T>.pool.Count - 1);
					}
					result = list;
				}
				else
				{
					result = new List<T>(capacity);
				}
			}
			return result;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000EA98 File Offset: 0x0000CC98
		public static void Warmup(int count, int size)
		{
			List<List<T>> obj = ListPool<T>.pool;
			lock (obj)
			{
				List<T>[] array = new List<T>[count];
				for (int i = 0; i < count; i++)
				{
					array[i] = ListPool<T>.Claim(size);
				}
				for (int j = 0; j < count; j++)
				{
					ListPool<T>.Release(array[j]);
				}
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000EB18 File Offset: 0x0000CD18
		public static void Release(List<T> list)
		{
			list.Clear();
			List<List<T>> obj = ListPool<T>.pool;
			lock (obj)
			{
				for (int i = 0; i < ListPool<T>.pool.Count; i++)
				{
					if (ListPool<T>.pool[i] == list)
					{
						throw new InvalidOperationException("The List is released even though it is in the pool");
					}
				}
				ListPool<T>.pool.Add(list);
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000EBA4 File Offset: 0x0000CDA4
		public static void Clear()
		{
			List<List<T>> obj = ListPool<T>.pool;
			lock (obj)
			{
				ListPool<T>.pool.Clear();
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000EBF0 File Offset: 0x0000CDF0
		public static int GetSize()
		{
			return ListPool<T>.pool.Count;
		}

		// Token: 0x04000143 RID: 323
		private const int MaxCapacitySearchLength = 8;

		// Token: 0x04000144 RID: 324
		private static List<List<T>> pool = new List<List<T>>();
	}
}

using System;
using System.Collections.Generic;

namespace Pathfinding.Util
{
	// Token: 0x02000028 RID: 40
	public static class ObjectPool<T> where T : class, IAstarPooledObject, new()
	{
		// Token: 0x060001D8 RID: 472 RVA: 0x000105F8 File Offset: 0x0000E7F8
		public static T Claim()
		{
			if (ObjectPool<T>.pool.Count > 0)
			{
				T result = ObjectPool<T>.pool[ObjectPool<T>.pool.Count - 1];
				ObjectPool<T>.pool.RemoveAt(ObjectPool<T>.pool.Count - 1);
				return result;
			}
			return Activator.CreateInstance<T>();
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0001064C File Offset: 0x0000E84C
		public static void Warmup(int count)
		{
			T[] array = new T[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = ObjectPool<T>.Claim();
			}
			for (int j = 0; j < count; j++)
			{
				ObjectPool<T>.Release(array[j]);
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0001069C File Offset: 0x0000E89C
		public static void Release(T obj)
		{
			for (int i = 0; i < ObjectPool<T>.pool.Count; i++)
			{
				if (ObjectPool<T>.pool[i] == obj)
				{
					throw new InvalidOperationException("The object is released even though it is in the pool. Are you releasing it twice?");
				}
			}
			obj.OnEnterPool();
			ObjectPool<T>.pool.Add(obj);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00010704 File Offset: 0x0000E904
		public static void Clear()
		{
			ObjectPool<T>.pool.Clear();
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00010710 File Offset: 0x0000E910
		public static int GetSize()
		{
			return ObjectPool<T>.pool.Count;
		}

		// Token: 0x04000166 RID: 358
		private static List<T> pool = new List<T>();
	}
}

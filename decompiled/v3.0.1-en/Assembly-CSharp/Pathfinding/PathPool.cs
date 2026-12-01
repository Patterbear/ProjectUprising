using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000029 RID: 41
	public static class PathPool<T> where T : Path, new()
	{
		// Token: 0x060001DE RID: 478 RVA: 0x00010728 File Offset: 0x0000E928
		public static void Recycle(T path)
		{
			Stack<T> obj = PathPool<T>.pool;
			lock (obj)
			{
				path.recycled = true;
				path.OnEnterPool();
				PathPool<T>.pool.Push(path);
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00010790 File Offset: 0x0000E990
		public static void Warmup(int count, int length)
		{
			ListPool<GraphNode>.Warmup(count, length);
			ListPool<Vector3>.Warmup(count, length);
			Path[] array = new Path[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = PathPool<T>.GetPath();
				array[i].Claim(array);
			}
			for (int j = 0; j < count; j++)
			{
				array[j].Release(array);
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000107F8 File Offset: 0x0000E9F8
		public static int GetTotalCreated()
		{
			return PathPool<T>.totalCreated;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00010800 File Offset: 0x0000EA00
		public static int GetSize()
		{
			return PathPool<T>.pool.Count;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0001080C File Offset: 0x0000EA0C
		public static T GetPath()
		{
			Stack<T> obj = PathPool<T>.pool;
			T result;
			lock (obj)
			{
				T t;
				if (PathPool<T>.pool.Count > 0)
				{
					t = PathPool<T>.pool.Pop();
				}
				else
				{
					t = Activator.CreateInstance<T>();
					PathPool<T>.totalCreated++;
				}
				t.recycled = false;
				t.Reset();
				result = t;
			}
			return result;
		}

		// Token: 0x04000167 RID: 359
		private static Stack<T> pool = new Stack<T>();

		// Token: 0x04000168 RID: 360
		private static int totalCreated;
	}
}

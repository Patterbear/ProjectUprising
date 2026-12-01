using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding.Util
{
	// Token: 0x0200002A RID: 42
	public static class StackPool<T>
	{
		// Token: 0x060001E4 RID: 484 RVA: 0x000108AC File Offset: 0x0000EAAC
		public static Stack<T> Claim()
		{
			if (StackPool<T>.pool.Count > 0)
			{
				Stack<T> result = StackPool<T>.pool[StackPool<T>.pool.Count - 1];
				StackPool<T>.pool.RemoveAt(StackPool<T>.pool.Count - 1);
				return result;
			}
			return new Stack<T>();
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00010900 File Offset: 0x0000EB00
		public static void Warmup(int count)
		{
			Stack<T>[] array = new Stack<T>[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = StackPool<T>.Claim();
			}
			for (int j = 0; j < count; j++)
			{
				StackPool<T>.Release(array[j]);
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00010948 File Offset: 0x0000EB48
		public static void Release(Stack<T> stack)
		{
			for (int i = 0; i < StackPool<T>.pool.Count; i++)
			{
				if (StackPool<T>.pool[i] == stack)
				{
					Debug.LogError("The Stack is released even though it is inside the pool");
				}
			}
			stack.Clear();
			StackPool<T>.pool.Add(stack);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0001099C File Offset: 0x0000EB9C
		public static void Clear()
		{
			StackPool<T>.pool.Clear();
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000109A8 File Offset: 0x0000EBA8
		public static int GetSize()
		{
			return StackPool<T>.pool.Count;
		}

		// Token: 0x04000169 RID: 361
		private static List<Stack<T>> pool = new List<Stack<T>>();
	}
}

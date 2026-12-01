using System;
using System.Collections.Generic;
using UnityEngine;

namespace ExtensionMethods
{
	// Token: 0x0200036B RID: 875
	public static class ListExtensions
	{
		// Token: 0x06001585 RID: 5509 RVA: 0x00059884 File Offset: 0x00057A84
		public static bool AddUnique<T>(this IList<T> self, T value)
		{
			bool result = false;
			if (!self.Contains(value))
			{
				self.Add(value);
				result = true;
			}
			return result;
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x000598AC File Offset: 0x00057AAC
		public static void Toggle<T>(this IList<T> self, T value)
		{
			if (self.Contains(value))
			{
				self.Remove(value);
			}
			else
			{
				self.Add(value);
			}
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x000598DC File Offset: 0x00057ADC
		public static void Shuffle<T>(this IList<T> list)
		{
			for (int i = list.Count - 1; i > 0; i--)
			{
				int index = UnityEngine.Random.Range(0, i + 1);
				T value = list[index];
				list[index] = list[i];
				list[i] = value;
			}
		}
	}
}

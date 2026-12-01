using System;
using System.Collections.Generic;

namespace GooglePlayGames.OurUtils
{
	// Token: 0x020006A9 RID: 1705
	public class Misc
	{
		// Token: 0x06002F2B RID: 12075 RVA: 0x000C655C File Offset: 0x000C475C
		public static bool BuffersAreIdentical(byte[] a, byte[] b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x000C65B0 File Offset: 0x000C47B0
		public static void CopyList<T>(List<T> destList, List<T> sourceList)
		{
			destList.Clear();
			foreach (T item in sourceList)
			{
				destList.Add(item);
			}
		}

		// Token: 0x06002F2D RID: 12077 RVA: 0x000C6618 File Offset: 0x000C4818
		public static byte[] GetSubsetBytes(byte[] array, int offset, int length)
		{
			if (offset == 0 && length == array.Length)
			{
				return array;
			}
			byte[] array2 = new byte[length];
			Array.Copy(array, offset, array2, 0, length);
			return array2;
		}
	}
}

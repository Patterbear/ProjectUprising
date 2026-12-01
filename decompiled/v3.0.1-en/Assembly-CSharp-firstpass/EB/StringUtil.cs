using System;
using System.Collections;

namespace EB
{
	// Token: 0x0200038E RID: 910
	public static class StringUtil
	{
		// Token: 0x0600167F RID: 5759 RVA: 0x0005E748 File Offset: 0x0005C948
		public static string Possesive(string value)
		{
			if (value.EndsWith("s") || value.EndsWith("S"))
			{
				return value + "'";
			}
			return value + "'s";
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x0005E78C File Offset: 0x0005C98C
		public static string SafeKey(string src)
		{
			return StringUtil.SafeKey(src, StringUtil.valid);
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x0005E79C File Offset: 0x0005C99C
		public static string SafeKey(string src, char[] validChars)
		{
			if (validChars == null)
			{
				return src;
			}
			src = src.ToLower();
			int i = 0;
			while (i < src.Length)
			{
				if (Array.IndexOf<char>(validChars, src[i]) < 0)
				{
					src = src.Remove(i, 1);
				}
				else
				{
					i++;
				}
			}
			return src;
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x0005E7F4 File Offset: 0x0005C9F4
		public static string FormatBitMask(int value, Type enumType)
		{
			ArrayList arrayList = new ArrayList();
			Array values = Enum.GetValues(enumType);
			string[] names = Enum.GetNames(enumType);
			string result = string.Empty;
			for (int i = 0; i < values.Length; i++)
			{
				int num = (int)values.GetValue(i);
				if ((value & num) != 0)
				{
					arrayList.Add(names[i]);
				}
				else if (num == 0)
				{
					result = names[i];
				}
			}
			if (arrayList.Count == 0)
			{
				return result;
			}
			return ArrayUtils.Join(arrayList, '|');
		}

		// Token: 0x04000E92 RID: 3730
		private static char[] valid = "abcdefghijklmnopqrstuvwxyz0123456789/_".ToCharArray();
	}
}

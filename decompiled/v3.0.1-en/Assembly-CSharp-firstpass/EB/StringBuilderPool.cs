using System;
using System.Collections;
using System.Text;

namespace EB
{
	// Token: 0x0200038D RID: 909
	public static class StringBuilderPool
	{
		// Token: 0x0600167B RID: 5755 RVA: 0x0005E608 File Offset: 0x0005C808
		public static StringBuilder Acquire()
		{
			StringBuilder stringBuilder = null;
			ArrayList sbs = StringBuilderPool._sbs;
			lock (sbs)
			{
				if (StringBuilderPool._sbs.Count > 0)
				{
					stringBuilder = (StringBuilderPool._sbs[StringBuilderPool._sbs.Count - 1] as StringBuilder);
					StringBuilderPool._sbs.RemoveAt(StringBuilderPool._sbs.Count - 1);
				}
			}
			if (stringBuilder == null)
			{
				stringBuilder = new StringBuilder(2048);
			}
			return stringBuilder;
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x0005E6A0 File Offset: 0x0005C8A0
		public static string ReleaseAndReturn(StringBuilder sb)
		{
			string result = sb.ToString();
			StringBuilderPool.Release(sb);
			return result;
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x0005E6BC File Offset: 0x0005C8BC
		public static void Release(StringBuilder sb)
		{
			if (sb.Capacity > 4096)
			{
				return;
			}
			sb.Length = 0;
			ArrayList sbs = StringBuilderPool._sbs;
			lock (sbs)
			{
				if (StringBuilderPool._sbs.Count < 4)
				{
					StringBuilderPool._sbs.Add(sb);
				}
			}
		}

		// Token: 0x04000E8E RID: 3726
		private const int BUILDER_CAPACITY = 2048;

		// Token: 0x04000E8F RID: 3727
		private const int MAX_CAPACITY = 4096;

		// Token: 0x04000E90 RID: 3728
		private const int MAX_BUILDERS = 4;

		// Token: 0x04000E91 RID: 3729
		private static ArrayList _sbs = new ArrayList(4);
	}
}

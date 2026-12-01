using System;
using System.Collections;
using System.Collections.Generic;
using EB;

// Token: 0x02000331 RID: 817
public static class GlobalArrayExtensions
{
	// Token: 0x0600131F RID: 4895 RVA: 0x0004EF34 File Offset: 0x0004D134
	public static List<T> ToList<T>(object array)
	{
		return ArrayUtils.ToList<T>(array);
	}

	// Token: 0x06001320 RID: 4896 RVA: 0x0004EF3C File Offset: 0x0004D13C
	public static List<T> ToList<T>(this ArrayList arrayList)
	{
		return arrayList.ToList<T>();
	}
}

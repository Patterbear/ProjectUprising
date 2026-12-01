using System;
using System.Collections.Generic;

// Token: 0x0200070D RID: 1805
public static class ListExtensions
{
	// Token: 0x06003578 RID: 13688 RVA: 0x0012D434 File Offset: 0x0012B634
	public static void RemoveRange(this List<string> list, string[] toRemove)
	{
		for (int i = 0; i < toRemove.Length; i++)
		{
			list.Remove(toRemove[i]);
		}
	}
}

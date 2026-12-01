using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B17 RID: 2839
public class UIIndexedNameSortedTable : UITable
{
	// Token: 0x060056DF RID: 22239 RVA: 0x001BFA1C File Offset: 0x001BDC1C
	protected override void Sort(List<Transform> list)
	{
		list.Sort(delegate(Transform t1, Transform t2)
		{
			int num = int.Parse(t1.name.Split(new char[]
			{
				'_'
			})[0]);
			int num2 = int.Parse(t2.name.Split(new char[]
			{
				'_'
			})[0]);
			return num2 - num;
		});
	}
}

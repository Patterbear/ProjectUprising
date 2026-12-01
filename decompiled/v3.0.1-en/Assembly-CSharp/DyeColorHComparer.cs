using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000616 RID: 1558
public class DyeColorHComparer : IComparer<Color>
{
	// Token: 0x06003286 RID: 12934 RVA: 0x00120094 File Offset: 0x0011E294
	public int Compare(Color x, Color y)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double value = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		GameUtils.RGBToHSV(x, out num, out num2, out num3);
		GameUtils.RGBToHSV(y, out value, out num4, out num5);
		return num.CompareTo(value);
	}
}

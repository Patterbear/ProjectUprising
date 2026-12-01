using System;
using System.Collections.Generic;

// Token: 0x02000617 RID: 1559
public class DyeColorVComparer : IComparer<DyeModel>
{
	// Token: 0x06003288 RID: 12936 RVA: 0x00120108 File Offset: 0x0011E308
	public int Compare(DyeModel x, DyeModel y)
	{
		double num = 0.0;
		double num2 = 0.0;
		double value = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		GameUtils.RGBToHSV(x.displayColor, out num, out num2, out value);
		GameUtils.RGBToHSV(y.displayColor, out num3, out num4, out num5);
		return num5.CompareTo(value);
	}
}

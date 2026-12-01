using System;
using BehaviorDesigner.Runtime.Tasks;

namespace BehaviorDesigner.Runtime.ObjectDrawers
{
	// Token: 0x0200023D RID: 573
	public class IntSliderAttribute : ObjectDrawerAttribute
	{
		// Token: 0x06000A69 RID: 2665 RVA: 0x00023CFC File Offset: 0x00021EFC
		public IntSliderAttribute(int min, int max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x040007BC RID: 1980
		public int min;

		// Token: 0x040007BD RID: 1981
		public int max;
	}
}

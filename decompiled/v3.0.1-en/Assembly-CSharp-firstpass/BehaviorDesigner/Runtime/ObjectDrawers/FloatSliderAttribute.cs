using System;
using BehaviorDesigner.Runtime.Tasks;

namespace BehaviorDesigner.Runtime.ObjectDrawers
{
	// Token: 0x0200023C RID: 572
	public class FloatSliderAttribute : ObjectDrawerAttribute
	{
		// Token: 0x06000A68 RID: 2664 RVA: 0x00023CE4 File Offset: 0x00021EE4
		public FloatSliderAttribute(float min, float max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x040007BA RID: 1978
		public float min;

		// Token: 0x040007BB RID: 1979
		public float max;
	}
}

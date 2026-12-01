using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000630 RID: 1584
	public class EBGradientContainer : MonoBehaviour
	{
		// Token: 0x04001B37 RID: 6967
		public Gradient ColorGradient;

		// Token: 0x04001B38 RID: 6968
		public Gradient LifeGradient;

		// Token: 0x04001B39 RID: 6969
		public Gradient DynamicLightGradient;

		// Token: 0x04001B3A RID: 6970
		public List<Gradient> EnvMultiplyGradientList = new List<Gradient>();

		// Token: 0x04001B3B RID: 6971
		public List<Gradient> EnvAddGradientList = new List<Gradient>();
	}
}

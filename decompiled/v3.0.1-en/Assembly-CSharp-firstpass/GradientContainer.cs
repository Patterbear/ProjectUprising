using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002DB RID: 731
public class GradientContainer : MonoBehaviour
{
	// Token: 0x04000C17 RID: 3095
	public Gradient ColorGradient;

	// Token: 0x04000C18 RID: 3096
	public Gradient LifeGradient;

	// Token: 0x04000C19 RID: 3097
	public Gradient DynamicLightGradient;

	// Token: 0x04000C1A RID: 3098
	public List<Gradient> EnvMultiplyGradientList = new List<Gradient>();

	// Token: 0x04000C1B RID: 3099
	public List<Gradient> EnvAddGradientList = new List<Gradient>();

	// Token: 0x04000C1C RID: 3100
	public Gradient BeamColorGradient;

	// Token: 0x04000C1D RID: 3101
	public Gradient BeamLifeGradient;
}

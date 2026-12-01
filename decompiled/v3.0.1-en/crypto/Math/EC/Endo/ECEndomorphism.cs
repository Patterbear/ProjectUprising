using System;

namespace Org.BouncyCastle.Math.EC.Endo
{
	// Token: 0x020001E5 RID: 485
	public interface ECEndomorphism
	{
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000C7F RID: 3199
		ECPointMap PointMap { get; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000C80 RID: 3200
		bool HasEfficientPointMap { get; }
	}
}

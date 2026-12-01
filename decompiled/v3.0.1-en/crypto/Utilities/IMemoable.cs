using System;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x0200021E RID: 542
	public interface IMemoable
	{
		// Token: 0x06000E07 RID: 3591
		IMemoable Copy();

		// Token: 0x06000E08 RID: 3592
		void Reset(IMemoable other);
	}
}

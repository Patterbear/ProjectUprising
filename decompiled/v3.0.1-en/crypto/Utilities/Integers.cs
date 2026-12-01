using System;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x0200021F RID: 543
	public abstract class Integers
	{
		// Token: 0x06000E09 RID: 3593 RVA: 0x0004EFE4 File Offset: 0x0004D1E4
		public static int RotateLeft(int i, int distance)
		{
			return i << distance ^ (int)((uint)i >> -distance);
		}
	}
}

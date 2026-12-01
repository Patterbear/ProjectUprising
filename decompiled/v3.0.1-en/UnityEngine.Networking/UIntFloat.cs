using System;
using System.Runtime.InteropServices;

namespace UnityEngine.Networking
{
	// Token: 0x0200005A RID: 90
	[StructLayout(2)]
	internal struct UIntFloat
	{
		// Token: 0x04000220 RID: 544
		[FieldOffset(0)]
		public float floatValue;

		// Token: 0x04000221 RID: 545
		[FieldOffset(0)]
		public uint intValue;

		// Token: 0x04000222 RID: 546
		[FieldOffset(0)]
		public double doubleValue;

		// Token: 0x04000223 RID: 547
		[FieldOffset(0)]
		public ulong longValue;
	}
}

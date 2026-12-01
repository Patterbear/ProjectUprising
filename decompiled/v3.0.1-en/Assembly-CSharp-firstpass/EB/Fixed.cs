using System;

namespace EB
{
	// Token: 0x0200035F RID: 863
	public static class Fixed
	{
		// Token: 0x06001536 RID: 5430 RVA: 0x000572B0 File Offset: 0x000554B0
		public static short ToFixed16(float value, int bits)
		{
			int num = 1 << bits;
			return (short)(value * (float)num);
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x000572CC File Offset: 0x000554CC
		public static float FromFixed16(short value, int bits)
		{
			int num = 1 << bits;
			return (float)value / (float)num;
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x000572E8 File Offset: 0x000554E8
		public static byte ToFixed8(float value, int bits)
		{
			int num = 1 << bits;
			return (byte)(value * (float)num);
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x00057304 File Offset: 0x00055504
		public static float FromFixed8(byte value, int bits)
		{
			int num = 1 << bits;
			return (float)value / (float)num;
		}
	}
}

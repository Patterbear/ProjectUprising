using System;

namespace EB
{
	// Token: 0x0200034D RID: 845
	public static class Crypto
	{
		// Token: 0x060014A9 RID: 5289 RVA: 0x00054638 File Offset: 0x00052838
		public static byte[] CreateKey(string str)
		{
			return Encoding.GetBytes(str);
		}

		// Token: 0x060014AA RID: 5290 RVA: 0x00054640 File Offset: 0x00052840
		public static byte[] RandomBytes(int length)
		{
			Random random = new Random(Time.Now);
			byte[] array = new byte[length];
			random.NextBytes(array);
			return array;
		}
	}
}

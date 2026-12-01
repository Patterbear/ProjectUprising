using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000606 RID: 1542
	public static class Nonce
	{
		// Token: 0x06002B15 RID: 11029 RVA: 0x000AD46C File Offset: 0x000AB66C
		public static string Generate()
		{
			Buffer buffer = new Buffer(12);
			buffer.WriteInt32BE(Time.Now);
			if (Nonce.device == 0)
			{
				Nonce.device = Hash.FNV32(Device.UniqueIdentifier);
			}
			buffer.WriteInt32BE(Nonce.device);
			if (Nonce.pid == 0)
			{
				Nonce.pid = (short)UnityEngine.Random.Range(1, 32767);
			}
			buffer.WriteInt16BE(Nonce.pid);
			Buffer buffer2 = buffer;
			short num = Nonce.inc;
			Nonce.inc = num + 1;
			buffer2.WriteInt16BE(num);
			return buffer.ToHexString().ToLower();
		}

		// Token: 0x04001A03 RID: 6659
		private static short inc;

		// Token: 0x04001A04 RID: 6660
		private static short pid;

		// Token: 0x04001A05 RID: 6661
		private static int device;
	}
}

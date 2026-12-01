using System;

namespace EB
{
	// Token: 0x02000361 RID: 865
	public static class Hash
	{
		// Token: 0x06001542 RID: 5442 RVA: 0x0005745C File Offset: 0x0005565C
		public static long FNV64(byte[] data, long init)
		{
			ulong num = (ulong)init;
			foreach (byte b in data)
			{
				num *= Hash.HASH_PRIME_64;
				num ^= (ulong)b;
			}
			return (long)num;
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x00057494 File Offset: 0x00055694
		public static int StringHash(string data)
		{
			return Hash.FNV32(data);
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x0005749C File Offset: 0x0005569C
		public static int FNV32(string data)
		{
			return Hash.FNV32(data, (int)Hash.HASH_INIT_32);
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x000574AC File Offset: 0x000556AC
		public static int FNV32(string data, int init)
		{
			return Hash.FNV32(Encoding.GetBytes(data), init);
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x000574BC File Offset: 0x000556BC
		public static int FNV32(byte[] data, int init)
		{
			return Hash.FNV32(data, 0, data.Length, init);
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x000574CC File Offset: 0x000556CC
		public static int FNV32(byte[] data, int offset, int count, int init)
		{
			uint num = (uint)init;
			for (int i = 0; i < count; i++)
			{
				num *= Hash.HASH_PRIME_32;
				num ^= (uint)data[i + offset];
			}
			return (int)num;
		}

		// Token: 0x04000DC3 RID: 3523
		public static ulong HASH_PRIME_64 = 1099511628211UL;

		// Token: 0x04000DC4 RID: 3524
		public static ulong HASH_INIT_64 = 14695981039346656037UL;

		// Token: 0x04000DC5 RID: 3525
		public static uint HASH_PRIME_32 = 16777619U;

		// Token: 0x04000DC6 RID: 3526
		public static uint HASH_INIT_32 = 2166136261U;
	}
}

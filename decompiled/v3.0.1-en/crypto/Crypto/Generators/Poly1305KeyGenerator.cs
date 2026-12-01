using System;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000118 RID: 280
	public class Poly1305KeyGenerator : CipherKeyGenerator
	{
		// Token: 0x0600055A RID: 1370 RVA: 0x00022C8C File Offset: 0x00020E8C
		public static void Clamp(byte[] key)
		{
			if (key.Length != 32)
			{
				throw new ArgumentException("Poly1305 key must be 256 bits.");
			}
			int num = 19;
			key[num] &= 15;
			int num2 = 23;
			key[num2] &= 15;
			int num3 = 27;
			key[num3] &= 15;
			int num4 = 31;
			key[num4] &= 15;
			int num5 = 20;
			key[num5] &= 252;
			int num6 = 24;
			key[num6] &= 252;
			int num7 = 28;
			key[num7] &= 252;
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00022D20 File Offset: 0x00020F20
		public static void CheckKey(byte[] key)
		{
			if (key.Length != 32)
			{
				throw new ArgumentException("Poly1305 key must be 256 bits.");
			}
			Poly1305KeyGenerator.checkMask(key[19], 15);
			Poly1305KeyGenerator.checkMask(key[23], 15);
			Poly1305KeyGenerator.checkMask(key[27], 15);
			Poly1305KeyGenerator.checkMask(key[31], 15);
			Poly1305KeyGenerator.checkMask(key[20], 252);
			Poly1305KeyGenerator.checkMask(key[24], 252);
			Poly1305KeyGenerator.checkMask(key[28], 252);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00022D98 File Offset: 0x00020F98
		private static void checkMask(byte b, byte mask)
		{
			if ((b & ~(mask != 0)) != 0)
			{
				throw new ArgumentException("Invalid format for r portion of Poly1305 key.");
			}
		}

		// Token: 0x0400056F RID: 1391
		private const byte R_MASK_LOW_2 = 252;

		// Token: 0x04000570 RID: 1392
		private const byte R_MASK_HIGH_4 = 15;
	}
}

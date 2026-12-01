using System;
using System.Security.Cryptography;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x02000152 RID: 338
	public class CryptoApiRandomGenerator : IRandomGenerator
	{
		// Token: 0x06000685 RID: 1669 RVA: 0x00027084 File Offset: 0x00025284
		public CryptoApiRandomGenerator() : this(new RNGCryptoServiceProvider())
		{
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00027094 File Offset: 0x00025294
		public CryptoApiRandomGenerator(RandomNumberGenerator rng)
		{
			this.rndProv = rng;
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x000270A4 File Offset: 0x000252A4
		public virtual void AddSeedMaterial(byte[] seed)
		{
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x000270A8 File Offset: 0x000252A8
		public virtual void AddSeedMaterial(long seed)
		{
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x000270AC File Offset: 0x000252AC
		public virtual void NextBytes(byte[] bytes)
		{
			this.rndProv.GetBytes(bytes);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x000270BC File Offset: 0x000252BC
		public virtual void NextBytes(byte[] bytes, int start, int len)
		{
			if (start < 0)
			{
				throw new ArgumentException("Start offset cannot be negative", "start");
			}
			if (bytes.Length < start + len)
			{
				throw new ArgumentException("Byte array too small for requested offset and length");
			}
			if (bytes.Length == len && start == 0)
			{
				this.NextBytes(bytes);
			}
			else
			{
				byte[] array = new byte[len];
				this.NextBytes(array);
				Array.Copy(array, 0, bytes, start, len);
			}
		}

		// Token: 0x04000612 RID: 1554
		private readonly RandomNumberGenerator rndProv;
	}
}

using System;
using System.Threading;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Prng;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Security
{
	// Token: 0x02000211 RID: 529
	public class SecureRandom : Random
	{
		// Token: 0x06000DC0 RID: 3520 RVA: 0x0004D384 File Offset: 0x0004B584
		public SecureRandom() : this(SecureRandom.CreatePrng("SHA256", true))
		{
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x0004D398 File Offset: 0x0004B598
		public SecureRandom(IRandomGenerator generator) : base(0)
		{
			this.generator = generator;
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0004D3E0 File Offset: 0x0004B5E0
		private static long NextCounterValue()
		{
			return Interlocked.Increment(ref SecureRandom.counter);
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x0004D3EC File Offset: 0x0004B5EC
		private static SecureRandom Master
		{
			get
			{
				return SecureRandom.master;
			}
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0004D3F4 File Offset: 0x0004B5F4
		private static DigestRandomGenerator CreatePrng(string digestName, bool autoSeed)
		{
			IDigest digest = DigestUtilities.GetDigest(digestName);
			if (digest == null)
			{
				return null;
			}
			DigestRandomGenerator digestRandomGenerator = new DigestRandomGenerator(digest);
			if (autoSeed)
			{
				digestRandomGenerator.AddSeedMaterial(SecureRandom.NextCounterValue());
				digestRandomGenerator.AddSeedMaterial(SecureRandom.GetSeed(digest.GetDigestSize()));
			}
			return digestRandomGenerator;
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0004D43C File Offset: 0x0004B63C
		public static SecureRandom GetInstance(string algorithm)
		{
			return SecureRandom.GetInstance(algorithm, true);
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x0004D448 File Offset: 0x0004B648
		public static SecureRandom GetInstance(string algorithm, bool autoSeed)
		{
			string text = Platform.ToUpperInvariant(algorithm);
			if (text.EndsWith("PRNG"))
			{
				string digestName = text.Substring(0, text.Length - "PRNG".Length);
				DigestRandomGenerator digestRandomGenerator = SecureRandom.CreatePrng(digestName, autoSeed);
				if (digestRandomGenerator != null)
				{
					return new SecureRandom(digestRandomGenerator);
				}
			}
			throw new ArgumentException("Unrecognised PRNG algorithm: " + algorithm, "algorithm");
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0004D4B0 File Offset: 0x0004B6B0
		public static byte[] GetSeed(int length)
		{
			return SecureRandom.Master.GenerateSeed(length);
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x0004D4C0 File Offset: 0x0004B6C0
		public virtual byte[] GenerateSeed(int length)
		{
			this.SetSeed(DateTime.Now.Ticks);
			byte[] array = new byte[length];
			this.NextBytes(array);
			return array;
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x0004D4F0 File Offset: 0x0004B6F0
		public virtual void SetSeed(byte[] seed)
		{
			this.generator.AddSeedMaterial(seed);
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x0004D500 File Offset: 0x0004B700
		public virtual void SetSeed(long seed)
		{
			this.generator.AddSeedMaterial(seed);
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0004D510 File Offset: 0x0004B710
		public override int Next()
		{
			int num;
			do
			{
				num = (this.NextInt() & int.MaxValue);
			}
			while (num == 2147483647);
			return num;
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0004D540 File Offset: 0x0004B740
		public override int Next(int maxValue)
		{
			if (maxValue < 2)
			{
				if (maxValue < 0)
				{
					throw new ArgumentOutOfRangeException("maxValue", "cannot be negative");
				}
				return 0;
			}
			else
			{
				if ((maxValue & -maxValue) == maxValue)
				{
					int num = this.NextInt() & int.MaxValue;
					long num2 = (long)maxValue * (long)num >> 31;
					return (int)num2;
				}
				int num3;
				int num4;
				do
				{
					num3 = (this.NextInt() & int.MaxValue);
					num4 = num3 % maxValue;
				}
				while (num3 - num4 + (maxValue - 1) < 0);
				return num4;
			}
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0004D5B0 File Offset: 0x0004B7B0
		public override int Next(int minValue, int maxValue)
		{
			if (maxValue <= minValue)
			{
				if (maxValue == minValue)
				{
					return minValue;
				}
				throw new ArgumentException("maxValue cannot be less than minValue");
			}
			else
			{
				int num = maxValue - minValue;
				if (num > 0)
				{
					return minValue + this.Next(num);
				}
				int num2;
				do
				{
					num2 = this.NextInt();
				}
				while (num2 < minValue || num2 >= maxValue);
				return num2;
			}
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0004D610 File Offset: 0x0004B810
		public override void NextBytes(byte[] buf)
		{
			this.generator.NextBytes(buf);
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0004D620 File Offset: 0x0004B820
		public override double NextDouble()
		{
			return Convert.ToDouble((ulong)this.NextLong()) / SecureRandom.DoubleScale;
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x0004D634 File Offset: 0x0004B834
		public virtual int NextInt()
		{
			byte[] array = new byte[4];
			this.NextBytes(array);
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				num = (num << 8) + (int)(array[i] & byte.MaxValue);
			}
			return num;
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0004D674 File Offset: 0x0004B874
		public virtual long NextLong()
		{
			return (long)((ulong)this.NextInt() << 32 | (ulong)this.NextInt());
		}

		// Token: 0x04000977 RID: 2423
		private static long counter = Times.NanoTime();

		// Token: 0x04000978 RID: 2424
		private static readonly SecureRandom master = new SecureRandom(new CryptoApiRandomGenerator());

		// Token: 0x04000979 RID: 2425
		protected readonly IRandomGenerator generator;

		// Token: 0x0400097A RID: 2426
		private static readonly double DoubleScale = Math.Pow(2.0, 64.0);
	}
}

using System;
using Org.BouncyCastle.Crypto;

namespace EB
{
	// Token: 0x02000349 RID: 841
	public class FNV64_Digest : IDigest
	{
		// Token: 0x06001483 RID: 5251 RVA: 0x000542E0 File Offset: 0x000524E0
		public int GetDigestSize()
		{
			return 8;
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x000542E4 File Offset: 0x000524E4
		public int GetByteLength()
		{
			return 1;
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x000542E8 File Offset: 0x000524E8
		public void Update(byte b)
		{
			this._hash *= Hash.HASH_PRIME_64;
			this._hash ^= (ulong)b;
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0005430C File Offset: 0x0005250C
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			for (int i = 0; i < length; i++)
			{
				this._hash *= Hash.HASH_PRIME_64;
				this._hash ^= (ulong)input[i + inOff];
			}
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x00054350 File Offset: 0x00052550
		public int DoFinal(byte[] output, int outOff)
		{
			byte[] bytes = BitConverter.GetBytes(this._hash);
			Array.Copy(bytes, 0, output, outOff, bytes.Length);
			return this.GetDigestSize();
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x0005437C File Offset: 0x0005257C
		public void Reset()
		{
			this._hash = Hash.HASH_INIT_64;
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06001489 RID: 5257 RVA: 0x0005438C File Offset: 0x0005258C
		public string AlgorithmName
		{
			get
			{
				return "FVN64";
			}
		}

		// Token: 0x04000D89 RID: 3465
		private ulong _hash = Hash.HASH_INIT_64;
	}
}

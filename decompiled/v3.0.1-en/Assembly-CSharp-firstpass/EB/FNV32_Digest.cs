using System;
using Org.BouncyCastle.Crypto;

namespace EB
{
	// Token: 0x0200034A RID: 842
	public class FNV32_Digest : IDigest
	{
		// Token: 0x0600148B RID: 5259 RVA: 0x000543A8 File Offset: 0x000525A8
		public int GetDigestSize()
		{
			return 4;
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x000543AC File Offset: 0x000525AC
		public int GetByteLength()
		{
			return 1;
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x000543B0 File Offset: 0x000525B0
		public void Update(byte b)
		{
			this._hash *= Hash.HASH_PRIME_32;
			this._hash ^= (uint)b;
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x000543E0 File Offset: 0x000525E0
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			for (int i = 0; i < length; i++)
			{
				this._hash *= Hash.HASH_PRIME_32;
				this._hash ^= (uint)input[i + inOff];
			}
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x00054424 File Offset: 0x00052624
		public int DoFinal(byte[] output, int outOff)
		{
			byte[] bytes = BitConverter.GetBytes(this._hash);
			Array.Copy(bytes, 0, output, outOff, bytes.Length);
			return this.GetDigestSize();
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x00054450 File Offset: 0x00052650
		public void Reset()
		{
			this._hash = Hash.HASH_INIT_32;
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06001491 RID: 5265 RVA: 0x00054460 File Offset: 0x00052660
		public string AlgorithmName
		{
			get
			{
				return "FVN32";
			}
		}

		// Token: 0x04000D8A RID: 3466
		private uint _hash = Hash.HASH_INIT_32;
	}
}

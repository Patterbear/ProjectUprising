using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;

namespace EB
{
	// Token: 0x0200034B RID: 843
	public class Digest
	{
		// Token: 0x06001492 RID: 5266 RVA: 0x00054468 File Offset: 0x00052668
		public Digest(IDigest digest)
		{
			this._digest = digest;
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06001493 RID: 5267 RVA: 0x00054478 File Offset: 0x00052678
		public IDigest Implementation
		{
			get
			{
				return this._digest;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06001494 RID: 5268 RVA: 0x00054480 File Offset: 0x00052680
		public int DigestSize
		{
			get
			{
				return this._digest.GetDigestSize();
			}
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x00054490 File Offset: 0x00052690
		public Digest Reset()
		{
			this._digest.Reset();
			return this;
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x000544A0 File Offset: 0x000526A0
		public Digest Update(byte[] data)
		{
			this.Update(data, 0, data.Length);
			return this;
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x000544B0 File Offset: 0x000526B0
		public Digest Update(byte[] data, int offset, int length)
		{
			this._digest.BlockUpdate(data, offset, length);
			return this;
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x000544C4 File Offset: 0x000526C4
		public byte[] Final()
		{
			byte[] array = new byte[this.DigestSize];
			this._digest.DoFinal(array, 0);
			return array;
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x000544EC File Offset: 0x000526EC
		public byte[] Hash(byte[] data)
		{
			this.Update(data);
			return this.Final();
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x000544FC File Offset: 0x000526FC
		public static Digest Sha1()
		{
			return new Digest(new Sha1Digest());
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x00054508 File Offset: 0x00052708
		public static Digest MD5()
		{
			return new Digest(new MD5Digest());
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x00054514 File Offset: 0x00052714
		public static Digest FNV32()
		{
			return new Digest(new FNV32_Digest());
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x00054520 File Offset: 0x00052720
		public static Digest FNV64()
		{
			return new Digest(new FNV64_Digest());
		}

		// Token: 0x04000D8B RID: 3467
		private IDigest _digest;
	}
}

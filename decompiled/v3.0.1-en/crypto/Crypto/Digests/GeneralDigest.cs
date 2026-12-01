using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020000EB RID: 235
	public abstract class GeneralDigest : IDigest, IMemoable
	{
		// Token: 0x0600033A RID: 826 RVA: 0x0000FBEC File Offset: 0x0000DDEC
		internal GeneralDigest()
		{
			this.xBuf = new byte[4];
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000FC00 File Offset: 0x0000DE00
		internal GeneralDigest(GeneralDigest t)
		{
			this.xBuf = new byte[t.xBuf.Length];
			this.CopyIn(t);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000FC24 File Offset: 0x0000DE24
		protected void CopyIn(GeneralDigest t)
		{
			Array.Copy(t.xBuf, 0, this.xBuf, 0, t.xBuf.Length);
			this.xBufOff = t.xBufOff;
			this.byteCount = t.byteCount;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000FC5C File Offset: 0x0000DE5C
		public void Update(byte input)
		{
			this.xBuf[this.xBufOff++] = input;
			if (this.xBufOff == this.xBuf.Length)
			{
				this.ProcessWord(this.xBuf, 0);
				this.xBufOff = 0;
			}
			this.byteCount += 1L;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000FCB8 File Offset: 0x0000DEB8
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			while (this.xBufOff != 0 && length > 0)
			{
				this.Update(input[inOff]);
				inOff++;
				length--;
			}
			while (length > this.xBuf.Length)
			{
				this.ProcessWord(input, inOff);
				inOff += this.xBuf.Length;
				length -= this.xBuf.Length;
				this.byteCount += (long)this.xBuf.Length;
			}
			while (length > 0)
			{
				this.Update(input[inOff]);
				inOff++;
				length--;
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000FD58 File Offset: 0x0000DF58
		public void Finish()
		{
			long bitLength = this.byteCount << 3;
			this.Update(128);
			while (this.xBufOff != 0)
			{
				this.Update(0);
			}
			this.ProcessLength(bitLength);
			this.ProcessBlock();
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000FDA0 File Offset: 0x0000DFA0
		public virtual void Reset()
		{
			this.byteCount = 0L;
			this.xBufOff = 0;
			Array.Clear(this.xBuf, 0, this.xBuf.Length);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000FDC8 File Offset: 0x0000DFC8
		public int GetByteLength()
		{
			return 64;
		}

		// Token: 0x06000342 RID: 834
		internal abstract void ProcessWord(byte[] input, int inOff);

		// Token: 0x06000343 RID: 835
		internal abstract void ProcessLength(long bitLength);

		// Token: 0x06000344 RID: 836
		internal abstract void ProcessBlock();

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000345 RID: 837
		public abstract string AlgorithmName { get; }

		// Token: 0x06000346 RID: 838
		public abstract int GetDigestSize();

		// Token: 0x06000347 RID: 839
		public abstract int DoFinal(byte[] output, int outOff);

		// Token: 0x06000348 RID: 840
		public abstract IMemoable Copy();

		// Token: 0x06000349 RID: 841
		public abstract void Reset(IMemoable t);

		// Token: 0x0400040F RID: 1039
		private const int BYTE_LENGTH = 64;

		// Token: 0x04000410 RID: 1040
		private byte[] xBuf;

		// Token: 0x04000411 RID: 1041
		private int xBufOff;

		// Token: 0x04000412 RID: 1042
		private long byteCount;
	}
}

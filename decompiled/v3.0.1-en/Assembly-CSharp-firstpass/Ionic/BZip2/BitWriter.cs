using System;
using System.IO;

namespace Ionic.BZip2
{
	// Token: 0x02000281 RID: 641
	internal class BitWriter
	{
		// Token: 0x06000CC5 RID: 3269 RVA: 0x0002CCC4 File Offset: 0x0002AEC4
		public BitWriter(Stream s)
		{
			this.output = s;
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x0002CCD4 File Offset: 0x0002AED4
		public byte RemainingBits
		{
			get
			{
				return (byte)(this.accumulator >> 32 - this.nAccumulatedBits & 255U);
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x0002CCF0 File Offset: 0x0002AEF0
		public int NumRemainingBits
		{
			get
			{
				return this.nAccumulatedBits;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0002CCF8 File Offset: 0x0002AEF8
		public int TotalBytesWrittenOut
		{
			get
			{
				return this.totalBytesWrittenOut;
			}
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x0002CD00 File Offset: 0x0002AF00
		public void Reset()
		{
			this.accumulator = 0U;
			this.nAccumulatedBits = 0;
			this.totalBytesWrittenOut = 0;
			this.output.Seek(0L, SeekOrigin.Begin);
			this.output.SetLength(0L);
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x0002CD34 File Offset: 0x0002AF34
		public void WriteBits(int nbits, uint value)
		{
			int i = this.nAccumulatedBits;
			uint num = this.accumulator;
			while (i >= 8)
			{
				this.output.WriteByte((byte)(num >> 24 & 255U));
				this.totalBytesWrittenOut++;
				num <<= 8;
				i -= 8;
			}
			this.accumulator = (num | value << 32 - i - nbits);
			this.nAccumulatedBits = i + nbits;
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x0002CDA4 File Offset: 0x0002AFA4
		public void WriteByte(byte b)
		{
			this.WriteBits(8, (uint)b);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0002CDB0 File Offset: 0x0002AFB0
		public void WriteInt(uint u)
		{
			this.WriteBits(8, u >> 24 & 255U);
			this.WriteBits(8, u >> 16 & 255U);
			this.WriteBits(8, u >> 8 & 255U);
			this.WriteBits(8, u & 255U);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0002CE00 File Offset: 0x0002B000
		public void Flush()
		{
			this.WriteBits(0, 0U);
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x0002CE0C File Offset: 0x0002B00C
		public void FinishAndPad()
		{
			this.Flush();
			if (this.NumRemainingBits > 0)
			{
				byte value = (byte)(this.accumulator >> 24 & 255U);
				this.output.WriteByte(value);
				this.totalBytesWrittenOut++;
			}
		}

		// Token: 0x04000906 RID: 2310
		private uint accumulator;

		// Token: 0x04000907 RID: 2311
		private int nAccumulatedBits;

		// Token: 0x04000908 RID: 2312
		private Stream output;

		// Token: 0x04000909 RID: 2313
		private int totalBytesWrittenOut;
	}
}

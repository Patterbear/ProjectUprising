using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace Ionic.BZip2
{
	// Token: 0x0200027F RID: 639
	public class BZip2OutputStream : Stream
	{
		// Token: 0x06000CB0 RID: 3248 RVA: 0x0002C868 File Offset: 0x0002AA68
		public BZip2OutputStream(Stream output) : this(output, BZip2.MaxBlockSize, false)
		{
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0002C878 File Offset: 0x0002AA78
		public BZip2OutputStream(Stream output, int blockSize) : this(output, blockSize, false)
		{
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0002C884 File Offset: 0x0002AA84
		public BZip2OutputStream(Stream output, bool leaveOpen) : this(output, BZip2.MaxBlockSize, leaveOpen)
		{
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0002C894 File Offset: 0x0002AA94
		public BZip2OutputStream(Stream output, int blockSize, bool leaveOpen)
		{
			if (blockSize < BZip2.MinBlockSize || blockSize > BZip2.MaxBlockSize)
			{
				string message = string.Format("blockSize={0} is out of range; must be between {1} and {2}", blockSize, BZip2.MinBlockSize, BZip2.MaxBlockSize);
				throw new ArgumentException(message, "blockSize");
			}
			this.output = output;
			if (!this.output.CanWrite)
			{
				throw new ArgumentException("The stream is not writable.", "output");
			}
			this.bw = new BitWriter(this.output);
			this.blockSize100k = blockSize;
			this.compressor = new BZip2Compressor(this.bw, blockSize);
			this.leaveOpen = leaveOpen;
			this.combinedCRC = 0U;
			this.EmitHeader();
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0002C95C File Offset: 0x0002AB5C
		public override void Close()
		{
			if (this.output != null)
			{
				Stream stream = this.output;
				this.Finish();
				if (!this.leaveOpen)
				{
					stream.Close();
				}
			}
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x0002C994 File Offset: 0x0002AB94
		public override void Flush()
		{
			if (this.output != null)
			{
				this.bw.Flush();
				this.output.Flush();
			}
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x0002C9B8 File Offset: 0x0002ABB8
		private void EmitHeader()
		{
			byte[] array = new byte[]
			{
				66,
				90,
				104,
				(byte)(48 + this.blockSize100k)
			};
			this.output.Write(array, 0, array.Length);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x0002C9F8 File Offset: 0x0002ABF8
		private void EmitTrailer()
		{
			this.bw.WriteByte(23);
			this.bw.WriteByte(114);
			this.bw.WriteByte(69);
			this.bw.WriteByte(56);
			this.bw.WriteByte(80);
			this.bw.WriteByte(144);
			this.bw.WriteInt(this.combinedCRC);
			this.bw.FinishAndPad();
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0002CA74 File Offset: 0x0002AC74
		private void Finish()
		{
			try
			{
				int totalBytesWrittenOut = this.bw.TotalBytesWrittenOut;
				this.compressor.CompressAndWrite();
				this.combinedCRC = (this.combinedCRC << 1 | this.combinedCRC >> 31);
				this.combinedCRC ^= this.compressor.Crc32;
				this.EmitTrailer();
			}
			finally
			{
				this.output = null;
				this.compressor = null;
				this.bw = null;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x0002CB08 File Offset: 0x0002AD08
		public int BlockSize
		{
			get
			{
				return this.blockSize100k;
			}
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0002CB10 File Offset: 0x0002AD10
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (offset < 0)
			{
				throw new IndexOutOfRangeException(string.Format("offset ({0}) must be > 0", offset));
			}
			if (count < 0)
			{
				throw new IndexOutOfRangeException(string.Format("count ({0}) must be > 0", count));
			}
			if (offset + count > buffer.Length)
			{
				throw new IndexOutOfRangeException(string.Format("offset({0}) count({1}) bLength({2})", offset, count, buffer.Length));
			}
			if (this.output == null)
			{
				throw new IOException("the stream is not open");
			}
			if (count == 0)
			{
				return;
			}
			int num = 0;
			int num2 = count;
			do
			{
				int num3 = this.compressor.Fill(buffer, offset, num2);
				if (num3 != num2)
				{
					int totalBytesWrittenOut = this.bw.TotalBytesWrittenOut;
					this.compressor.CompressAndWrite();
					this.combinedCRC = (this.combinedCRC << 1 | this.combinedCRC >> 31);
					this.combinedCRC ^= this.compressor.Crc32;
					offset += num3;
				}
				num2 -= num3;
				num += num3;
			}
			while (num2 > 0);
			this.totalBytesWrittenIn += num;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x0002CC28 File Offset: 0x0002AE28
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x0002CC2C File Offset: 0x0002AE2C
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000CBD RID: 3261 RVA: 0x0002CC30 File Offset: 0x0002AE30
		public override bool CanWrite
		{
			get
			{
				if (this.output == null)
				{
					throw new ObjectDisposedException("BZip2Stream");
				}
				return this.output.CanWrite;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x0002CC54 File Offset: 0x0002AE54
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x0002CC5C File Offset: 0x0002AE5C
		// (set) Token: 0x06000CC0 RID: 3264 RVA: 0x0002CC68 File Offset: 0x0002AE68
		public override long Position
		{
			get
			{
				return (long)this.totalBytesWrittenIn;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0002CC70 File Offset: 0x0002AE70
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x0002CC78 File Offset: 0x0002AE78
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0002CC80 File Offset: 0x0002AE80
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0002CC88 File Offset: 0x0002AE88
		[Conditional("Trace")]
		private void TraceOutput(BZip2OutputStream.TraceBits bits, string format, params object[] varParams)
		{
			if ((bits & this.desiredTrace) != BZip2OutputStream.TraceBits.None)
			{
				int hashCode = Thread.CurrentThread.GetHashCode();
				Console.Write("{0:000} PBOS ", hashCode);
				Console.WriteLine(format, varParams);
			}
		}

		// Token: 0x040008F9 RID: 2297
		private int totalBytesWrittenIn;

		// Token: 0x040008FA RID: 2298
		private bool leaveOpen;

		// Token: 0x040008FB RID: 2299
		private BZip2Compressor compressor;

		// Token: 0x040008FC RID: 2300
		private uint combinedCRC;

		// Token: 0x040008FD RID: 2301
		private Stream output;

		// Token: 0x040008FE RID: 2302
		private BitWriter bw;

		// Token: 0x040008FF RID: 2303
		private int blockSize100k;

		// Token: 0x04000900 RID: 2304
		private BZip2OutputStream.TraceBits desiredTrace = BZip2OutputStream.TraceBits.Crc | BZip2OutputStream.TraceBits.Write;

		// Token: 0x02000280 RID: 640
		[Flags]
		private enum TraceBits : uint
		{
			// Token: 0x04000902 RID: 2306
			None = 0U,
			// Token: 0x04000903 RID: 2307
			Crc = 1U,
			// Token: 0x04000904 RID: 2308
			Write = 2U,
			// Token: 0x04000905 RID: 2309
			All = 4294967295U
		}
	}
}

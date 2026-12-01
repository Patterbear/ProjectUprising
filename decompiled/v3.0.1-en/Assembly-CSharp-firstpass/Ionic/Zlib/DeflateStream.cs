using System;
using System.IO;

namespace Ionic.Zlib
{
	// Token: 0x020002B4 RID: 692
	public class DeflateStream : Stream
	{
		// Token: 0x06000FD0 RID: 4048 RVA: 0x0003D6B0 File Offset: 0x0003B8B0
		public DeflateStream(Stream stream, CompressionMode mode) : this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0003D6BC File Offset: 0x0003B8BC
		public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level) : this(stream, mode, level, false)
		{
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x0003D6C8 File Offset: 0x0003B8C8
		public DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen) : this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0003D6D4 File Offset: 0x0003B8D4
		public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._innerStream = stream;
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.DEFLATE, leaveOpen);
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x0003D704 File Offset: 0x0003B904
		// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x0003D714 File Offset: 0x0003B914
		public virtual FlushType FlushMode
		{
			get
			{
				return this._baseStream._flushMode;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x0003D744 File Offset: 0x0003B944
		// (set) Token: 0x06000FD7 RID: 4055 RVA: 0x0003D754 File Offset: 0x0003B954
		public int BufferSize
		{
			get
			{
				return this._baseStream._bufferSize;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				if (this._baseStream._workingBuffer != null)
				{
					throw new ZlibException("The working buffer is already set.");
				}
				if (value < 1024)
				{
					throw new ZlibException(string.Format("Don't be silly. {0} bytes?? Use a bigger buffer, at least {1}.", value, 1024));
				}
				this._baseStream._bufferSize = value;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x0003D7CC File Offset: 0x0003B9CC
		// (set) Token: 0x06000FD9 RID: 4057 RVA: 0x0003D7DC File Offset: 0x0003B9DC
		public CompressionStrategy Strategy
		{
			get
			{
				return this._baseStream.Strategy;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				this._baseStream.Strategy = value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000FDA RID: 4058 RVA: 0x0003D80C File Offset: 0x0003BA0C
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000FDB RID: 4059 RVA: 0x0003D820 File Offset: 0x0003BA20
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x0003D834 File Offset: 0x0003BA34
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed)
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
					}
					this._disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000FDD RID: 4061 RVA: 0x0003D898 File Offset: 0x0003BA98
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x0003D8CC File Offset: 0x0003BACC
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x0003D8D0 File Offset: 0x0003BAD0
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x0003D904 File Offset: 0x0003BB04
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x0003D928 File Offset: 0x0003BB28
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x0003D930 File Offset: 0x0003BB30
		// (set) Token: 0x06000FE3 RID: 4067 RVA: 0x0003D984 File Offset: 0x0003BB84
		public override long Position
		{
			get
			{
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Writer)
				{
					return this._baseStream._z.TotalBytesOut;
				}
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Reader)
				{
					return this._baseStream._z.TotalBytesIn;
				}
				return 0L;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x0003D98C File Offset: 0x0003BB8C
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			return this._baseStream.Read(buffer, offset, count);
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0003D9C0 File Offset: 0x0003BBC0
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x0003D9C8 File Offset: 0x0003BBC8
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x0003D9D0 File Offset: 0x0003BBD0
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x0003DA04 File Offset: 0x0003BC04
		public static byte[] CompressString(string s)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream compressor = new DeflateStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, compressor);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x0003DA64 File Offset: 0x0003BC64
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream compressor = new DeflateStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, compressor);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x0003DAC4 File Offset: 0x0003BCC4
		public static string UncompressString(byte[] compressed)
		{
			string result;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream decompressor = new DeflateStream(memoryStream, CompressionMode.Decompress);
				result = ZlibBaseStream.UncompressString(compressed, decompressor);
			}
			return result;
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x0003DB1C File Offset: 0x0003BD1C
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream decompressor = new DeflateStream(memoryStream, CompressionMode.Decompress);
				result = ZlibBaseStream.UncompressBuffer(compressed, decompressor);
			}
			return result;
		}

		// Token: 0x04000AD2 RID: 2770
		internal ZlibBaseStream _baseStream;

		// Token: 0x04000AD3 RID: 2771
		internal Stream _innerStream;

		// Token: 0x04000AD4 RID: 2772
		private bool _disposed;
	}
}

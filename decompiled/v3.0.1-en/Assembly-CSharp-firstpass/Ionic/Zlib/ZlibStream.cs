using System;
using System.IO;

namespace Ionic.Zlib
{
	// Token: 0x020002CF RID: 719
	public class ZlibStream : Stream
	{
		// Token: 0x06001096 RID: 4246 RVA: 0x000444FC File Offset: 0x000426FC
		public ZlibStream(Stream stream, CompressionMode mode) : this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x00044508 File Offset: 0x00042708
		public ZlibStream(Stream stream, CompressionMode mode, CompressionLevel level) : this(stream, mode, level, false)
		{
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x00044514 File Offset: 0x00042714
		public ZlibStream(Stream stream, CompressionMode mode, bool leaveOpen) : this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x06001099 RID: 4249 RVA: 0x00044520 File Offset: 0x00042720
		public ZlibStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.ZLIB, leaveOpen);
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x00044548 File Offset: 0x00042748
		// (set) Token: 0x0600109B RID: 4251 RVA: 0x00044558 File Offset: 0x00042758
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
					throw new ObjectDisposedException("ZlibStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600109C RID: 4252 RVA: 0x00044588 File Offset: 0x00042788
		// (set) Token: 0x0600109D RID: 4253 RVA: 0x00044598 File Offset: 0x00042798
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
					throw new ObjectDisposedException("ZlibStream");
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

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x00044610 File Offset: 0x00042810
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x00044624 File Offset: 0x00042824
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x00044638 File Offset: 0x00042838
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

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x0004469C File Offset: 0x0004289C
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060010A2 RID: 4258 RVA: 0x000446D0 File Offset: 0x000428D0
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x000446D4 File Offset: 0x000428D4
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x00044708 File Offset: 0x00042908
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060010A5 RID: 4261 RVA: 0x0004472C File Offset: 0x0004292C
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060010A6 RID: 4262 RVA: 0x00044734 File Offset: 0x00042934
		// (set) Token: 0x060010A7 RID: 4263 RVA: 0x00044788 File Offset: 0x00042988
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
				throw new NotSupportedException();
			}
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x00044790 File Offset: 0x00042990
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			return this._baseStream.Read(buffer, offset, count);
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x000447C4 File Offset: 0x000429C4
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x000447CC File Offset: 0x000429CC
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x000447D4 File Offset: 0x000429D4
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x00044808 File Offset: 0x00042A08
		public static byte[] CompressString(string s)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream compressor = new ZlibStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, compressor);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x00044868 File Offset: 0x00042A68
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream compressor = new ZlibStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, compressor);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x000448C8 File Offset: 0x00042AC8
		public static string UncompressString(byte[] compressed)
		{
			string result;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream decompressor = new ZlibStream(memoryStream, CompressionMode.Decompress);
				result = ZlibBaseStream.UncompressString(compressed, decompressor);
			}
			return result;
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x00044920 File Offset: 0x00042B20
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream decompressor = new ZlibStream(memoryStream, CompressionMode.Decompress);
				result = ZlibBaseStream.UncompressBuffer(compressed, decompressor);
			}
			return result;
		}

		// Token: 0x04000BF6 RID: 3062
		internal ZlibBaseStream _baseStream;

		// Token: 0x04000BF7 RID: 3063
		private bool _disposed;
	}
}

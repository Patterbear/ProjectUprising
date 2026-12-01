using System;
using System.IO;
using System.Text;

namespace Ionic.Zlib
{
	// Token: 0x020002B5 RID: 693
	public class GZipStream : Stream
	{
		// Token: 0x06000FEC RID: 4076 RVA: 0x0003DB74 File Offset: 0x0003BD74
		public GZipStream(Stream stream, CompressionMode mode) : this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x0003DB80 File Offset: 0x0003BD80
		public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level) : this(stream, mode, level, false)
		{
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x0003DB8C File Offset: 0x0003BD8C
		public GZipStream(Stream stream, CompressionMode mode, bool leaveOpen) : this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0003DB98 File Offset: 0x0003BD98
		public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.GZIP, leaveOpen);
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x0003DBF4 File Offset: 0x0003BDF4
		// (set) Token: 0x06000FF2 RID: 4082 RVA: 0x0003DBFC File Offset: 0x0003BDFC
		public string Comment
		{
			get
			{
				return this._Comment;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				this._Comment = value;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x0003DC1C File Offset: 0x0003BE1C
		// (set) Token: 0x06000FF4 RID: 4084 RVA: 0x0003DC24 File Offset: 0x0003BE24
		public string FileName
		{
			get
			{
				return this._FileName;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				this._FileName = value;
				if (this._FileName == null)
				{
					return;
				}
				if (this._FileName.IndexOf("/") != -1)
				{
					this._FileName = this._FileName.Replace("/", "\\");
				}
				if (this._FileName.EndsWith("\\"))
				{
					throw new Exception("Illegal filename");
				}
				if (this._FileName.IndexOf("\\") != -1)
				{
					this._FileName = Path.GetFileName(this._FileName);
				}
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x0003DCD4 File Offset: 0x0003BED4
		public int Crc32
		{
			get
			{
				return this._Crc32;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x0003DCDC File Offset: 0x0003BEDC
		// (set) Token: 0x06000FF7 RID: 4087 RVA: 0x0003DCEC File Offset: 0x0003BEEC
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
					throw new ObjectDisposedException("GZipStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x0003DD1C File Offset: 0x0003BF1C
		// (set) Token: 0x06000FF9 RID: 4089 RVA: 0x0003DD2C File Offset: 0x0003BF2C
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
					throw new ObjectDisposedException("GZipStream");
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

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x0003DDA4 File Offset: 0x0003BFA4
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x0003DDB8 File Offset: 0x0003BFB8
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0003DDCC File Offset: 0x0003BFCC
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed)
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
						this._Crc32 = this._baseStream.Crc32;
					}
					this._disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000FFD RID: 4093 RVA: 0x0003DE44 File Offset: 0x0003C044
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x0003DE78 File Offset: 0x0003C078
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000FFF RID: 4095 RVA: 0x0003DE7C File Offset: 0x0003C07C
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x0003DEB0 File Offset: 0x0003C0B0
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06001001 RID: 4097 RVA: 0x0003DED4 File Offset: 0x0003C0D4
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x0003DEDC File Offset: 0x0003C0DC
		// (set) Token: 0x06001003 RID: 4099 RVA: 0x0003DF44 File Offset: 0x0003C144
		public override long Position
		{
			get
			{
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Writer)
				{
					return this._baseStream._z.TotalBytesOut + (long)this._headerByteCount;
				}
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Reader)
				{
					return this._baseStream._z.TotalBytesIn + (long)this._baseStream._gzipHeaderByteCount;
				}
				return 0L;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0003DF4C File Offset: 0x0003C14C
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			int result = this._baseStream.Read(buffer, offset, count);
			if (!this._firstReadDone)
			{
				this._firstReadDone = true;
				this.FileName = this._baseStream._GzipFileName;
				this.Comment = this._baseStream._GzipComment;
			}
			return result;
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0003DFB4 File Offset: 0x0003C1B4
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x0003DFBC File Offset: 0x0003C1BC
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x0003DFC4 File Offset: 0x0003C1C4
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				if (!this._baseStream._wantCompress)
				{
					throw new InvalidOperationException();
				}
				this._headerByteCount = this.EmitHeader();
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x0003E030 File Offset: 0x0003C230
		private int EmitHeader()
		{
			byte[] array = (this.Comment != null) ? GZipStream.iso8859dash1.GetBytes(this.Comment) : null;
			byte[] array2 = (this.FileName != null) ? GZipStream.iso8859dash1.GetBytes(this.FileName) : null;
			int num = (this.Comment != null) ? (array.Length + 1) : 0;
			int num2 = (this.FileName != null) ? (array2.Length + 1) : 0;
			int num3 = 10 + num + num2;
			byte[] array3 = new byte[num3];
			int num4 = 0;
			array3[num4++] = 31;
			array3[num4++] = 139;
			array3[num4++] = 8;
			byte b = 0;
			if (this.Comment != null)
			{
				b ^= 16;
			}
			if (this.FileName != null)
			{
				b ^= 8;
			}
			array3[num4++] = b;
			if (this.LastModified == null)
			{
				this.LastModified = new DateTime?(DateTime.Now);
			}
			int value = (int)(this.LastModified.Value - GZipStream._unixEpoch).TotalSeconds;
			Array.Copy(BitConverter.GetBytes(value), 0, array3, num4, 4);
			num4 += 4;
			array3[num4++] = 0;
			array3[num4++] = byte.MaxValue;
			if (num2 != 0)
			{
				Array.Copy(array2, 0, array3, num4, num2 - 1);
				num4 += num2 - 1;
				array3[num4++] = 0;
			}
			if (num != 0)
			{
				Array.Copy(array, 0, array3, num4, num - 1);
				num4 += num - 1;
				array3[num4++] = 0;
			}
			this._baseStream._stream.Write(array3, 0, array3.Length);
			return array3.Length;
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x0003E1FC File Offset: 0x0003C3FC
		public static byte[] CompressString(string s)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream compressor = new GZipStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, compressor);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x0003E25C File Offset: 0x0003C45C
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream compressor = new GZipStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, compressor);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x0003E2BC File Offset: 0x0003C4BC
		public static string UncompressString(byte[] compressed)
		{
			string result;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream decompressor = new GZipStream(memoryStream, CompressionMode.Decompress);
				result = ZlibBaseStream.UncompressString(compressed, decompressor);
			}
			return result;
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x0003E314 File Offset: 0x0003C514
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream decompressor = new GZipStream(memoryStream, CompressionMode.Decompress);
				result = ZlibBaseStream.UncompressBuffer(compressed, decompressor);
			}
			return result;
		}

		// Token: 0x04000AD5 RID: 2773
		public DateTime? LastModified;

		// Token: 0x04000AD6 RID: 2774
		private int _headerByteCount;

		// Token: 0x04000AD7 RID: 2775
		internal ZlibBaseStream _baseStream;

		// Token: 0x04000AD8 RID: 2776
		private bool _disposed;

		// Token: 0x04000AD9 RID: 2777
		private bool _firstReadDone;

		// Token: 0x04000ADA RID: 2778
		private string _FileName;

		// Token: 0x04000ADB RID: 2779
		private string _Comment;

		// Token: 0x04000ADC RID: 2780
		private int _Crc32;

		// Token: 0x04000ADD RID: 2781
		internal static readonly DateTime _unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		// Token: 0x04000ADE RID: 2782
		internal static readonly Encoding iso8859dash1 = Encoding.GetEncoding("iso-8859-1");
	}
}

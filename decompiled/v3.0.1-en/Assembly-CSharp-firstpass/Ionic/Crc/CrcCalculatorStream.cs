using System;
using System.IO;

namespace Ionic.Crc
{
	// Token: 0x02000287 RID: 647
	public class CrcCalculatorStream : Stream, IDisposable
	{
		// Token: 0x06000D03 RID: 3331 RVA: 0x0002DE50 File Offset: 0x0002C050
		public CrcCalculatorStream(Stream stream) : this(true, CrcCalculatorStream.UnsetLengthLimit, stream, null)
		{
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0002DE60 File Offset: 0x0002C060
		public CrcCalculatorStream(Stream stream, bool leaveOpen) : this(leaveOpen, CrcCalculatorStream.UnsetLengthLimit, stream, null)
		{
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0002DE70 File Offset: 0x0002C070
		public CrcCalculatorStream(Stream stream, long length) : this(true, length, stream, null)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0002DE90 File Offset: 0x0002C090
		public CrcCalculatorStream(Stream stream, long length, bool leaveOpen) : this(leaveOpen, length, stream, null)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0002DEB0 File Offset: 0x0002C0B0
		public CrcCalculatorStream(Stream stream, long length, bool leaveOpen, CRC32 crc32) : this(leaveOpen, length, stream, crc32)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0002DED0 File Offset: 0x0002C0D0
		private CrcCalculatorStream(bool leaveOpen, long length, Stream stream, CRC32 crc32)
		{
			this._innerStream = stream;
			this._Crc32 = (crc32 ?? new CRC32());
			this._lengthLimit = length;
			this._leaveOpen = leaveOpen;
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0002DF24 File Offset: 0x0002C124
		void IDisposable.Dispose()
		{
			this.Close();
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x0002DF2C File Offset: 0x0002C12C
		public long TotalBytesSlurped
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x0002DF3C File Offset: 0x0002C13C
		public int Crc
		{
			get
			{
				return this._Crc32.Crc32Result;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x0002DF4C File Offset: 0x0002C14C
		// (set) Token: 0x06000D0E RID: 3342 RVA: 0x0002DF54 File Offset: 0x0002C154
		public bool LeaveOpen
		{
			get
			{
				return this._leaveOpen;
			}
			set
			{
				this._leaveOpen = value;
			}
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0002DF60 File Offset: 0x0002C160
		public override int Read(byte[] buffer, int offset, int count)
		{
			int count2 = count;
			if (this._lengthLimit != CrcCalculatorStream.UnsetLengthLimit)
			{
				if (this._Crc32.TotalBytesRead >= this._lengthLimit)
				{
					return 0;
				}
				long num = this._lengthLimit - this._Crc32.TotalBytesRead;
				if (num < (long)count)
				{
					count2 = (int)num;
				}
			}
			int num2 = this._innerStream.Read(buffer, offset, count2);
			if (num2 > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, num2);
			}
			return num2;
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0002DFDC File Offset: 0x0002C1DC
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (count > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, count);
			}
			this._innerStream.Write(buffer, offset, count);
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000D11 RID: 3345 RVA: 0x0002E004 File Offset: 0x0002C204
		public override bool CanRead
		{
			get
			{
				return this._innerStream.CanRead;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x0002E014 File Offset: 0x0002C214
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x0002E018 File Offset: 0x0002C218
		public override bool CanWrite
		{
			get
			{
				return this._innerStream.CanWrite;
			}
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0002E028 File Offset: 0x0002C228
		public override void Flush()
		{
			this._innerStream.Flush();
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x0002E038 File Offset: 0x0002C238
		public override long Length
		{
			get
			{
				if (this._lengthLimit == CrcCalculatorStream.UnsetLengthLimit)
				{
					return this._innerStream.Length;
				}
				return this._lengthLimit;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x0002E068 File Offset: 0x0002C268
		// (set) Token: 0x06000D17 RID: 3351 RVA: 0x0002E078 File Offset: 0x0002C278
		public override long Position
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0002E080 File Offset: 0x0002C280
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0002E088 File Offset: 0x0002C288
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0002E090 File Offset: 0x0002C290
		public override void Close()
		{
			base.Close();
			if (!this._leaveOpen)
			{
				this._innerStream.Close();
			}
		}

		// Token: 0x04000934 RID: 2356
		private static readonly long UnsetLengthLimit = -99L;

		// Token: 0x04000935 RID: 2357
		internal Stream _innerStream;

		// Token: 0x04000936 RID: 2358
		private CRC32 _Crc32;

		// Token: 0x04000937 RID: 2359
		private long _lengthLimit = -99L;

		// Token: 0x04000938 RID: 2360
		private bool _leaveOpen;
	}
}

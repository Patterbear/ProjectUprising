using System;
using System.IO;

namespace Ionic.Zip
{
	// Token: 0x0200029A RID: 666
	public class CountingStream : Stream
	{
		// Token: 0x06000D8D RID: 3469 RVA: 0x0002F010 File Offset: 0x0002D210
		public CountingStream(Stream stream)
		{
			this._s = stream;
			try
			{
				this._initialOffset = this._s.Position;
			}
			catch
			{
				this._initialOffset = 0L;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x0002F06C File Offset: 0x0002D26C
		public Stream WrappedStream
		{
			get
			{
				return this._s;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x0002F074 File Offset: 0x0002D274
		public long BytesWritten
		{
			get
			{
				return this._bytesWritten;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x0002F07C File Offset: 0x0002D27C
		public long BytesRead
		{
			get
			{
				return this._bytesRead;
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0002F084 File Offset: 0x0002D284
		public void Adjust(long delta)
		{
			this._bytesWritten -= delta;
			if (this._bytesWritten < 0L)
			{
				throw new InvalidOperationException();
			}
			if (this._s is CountingStream)
			{
				((CountingStream)this._s).Adjust(delta);
			}
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0002F0D4 File Offset: 0x0002D2D4
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = this._s.Read(buffer, offset, count);
			this._bytesRead += (long)num;
			return num;
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0002F100 File Offset: 0x0002D300
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (count == 0)
			{
				return;
			}
			this._s.Write(buffer, offset, count);
			this._bytesWritten += (long)count;
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x0002F134 File Offset: 0x0002D334
		public override bool CanRead
		{
			get
			{
				return this._s.CanRead;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x0002F144 File Offset: 0x0002D344
		public override bool CanSeek
		{
			get
			{
				return this._s.CanSeek;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0002F154 File Offset: 0x0002D354
		public override bool CanWrite
		{
			get
			{
				return this._s.CanWrite;
			}
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x0002F164 File Offset: 0x0002D364
		public override void Flush()
		{
			this._s.Flush();
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x0002F174 File Offset: 0x0002D374
		public override long Length
		{
			get
			{
				return this._s.Length;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x0002F184 File Offset: 0x0002D384
		public long ComputedPosition
		{
			get
			{
				return this._initialOffset + this._bytesWritten;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x0002F194 File Offset: 0x0002D394
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x0002F1A4 File Offset: 0x0002D3A4
		public override long Position
		{
			get
			{
				return this._s.Position;
			}
			set
			{
				this._s.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x0002F1B4 File Offset: 0x0002D3B4
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this._s.Seek(offset, origin);
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x0002F1C4 File Offset: 0x0002D3C4
		public override void SetLength(long value)
		{
			this._s.SetLength(value);
		}

		// Token: 0x0400096A RID: 2410
		private Stream _s;

		// Token: 0x0400096B RID: 2411
		private long _bytesWritten;

		// Token: 0x0400096C RID: 2412
		private long _bytesRead;

		// Token: 0x0400096D RID: 2413
		private long _initialOffset;
	}
}

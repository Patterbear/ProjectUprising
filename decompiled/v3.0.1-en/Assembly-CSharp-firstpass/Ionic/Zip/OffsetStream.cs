using System;
using System.IO;

namespace Ionic.Zip
{
	// Token: 0x02000298 RID: 664
	internal class OffsetStream : Stream, IDisposable
	{
		// Token: 0x06000D6A RID: 3434 RVA: 0x0002E640 File Offset: 0x0002C840
		public OffsetStream(Stream s)
		{
			this._originalPosition = s.Position;
			this._innerStream = s;
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0002E65C File Offset: 0x0002C85C
		void IDisposable.Dispose()
		{
			this.Close();
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0002E664 File Offset: 0x0002C864
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this._innerStream.Read(buffer, offset, count);
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0002E674 File Offset: 0x0002C874
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x0002E67C File Offset: 0x0002C87C
		public override bool CanRead
		{
			get
			{
				return this._innerStream.CanRead;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x0002E68C File Offset: 0x0002C88C
		public override bool CanSeek
		{
			get
			{
				return this._innerStream.CanSeek;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x0002E69C File Offset: 0x0002C89C
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0002E6A0 File Offset: 0x0002C8A0
		public override void Flush()
		{
			this._innerStream.Flush();
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x0002E6B0 File Offset: 0x0002C8B0
		public override long Length
		{
			get
			{
				return this._innerStream.Length;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x0002E6C0 File Offset: 0x0002C8C0
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x0002E6D4 File Offset: 0x0002C8D4
		public override long Position
		{
			get
			{
				return this._innerStream.Position - this._originalPosition;
			}
			set
			{
				this._innerStream.Position = this._originalPosition + value;
			}
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0002E6EC File Offset: 0x0002C8EC
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this._innerStream.Seek(this._originalPosition + offset, origin) - this._originalPosition;
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0002E70C File Offset: 0x0002C90C
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0002E714 File Offset: 0x0002C914
		public override void Close()
		{
			base.Close();
		}

		// Token: 0x04000966 RID: 2406
		private long _originalPosition;

		// Token: 0x04000967 RID: 2407
		private Stream _innerStream;
	}
}

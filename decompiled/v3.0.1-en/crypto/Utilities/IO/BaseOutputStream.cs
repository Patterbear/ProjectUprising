using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x02000221 RID: 545
	public abstract class BaseOutputStream : Stream
	{
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x0004F0BC File Offset: 0x0004D2BC
		public sealed override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x0004F0C0 File Offset: 0x0004D2C0
		public sealed override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x0004F0C4 File Offset: 0x0004D2C4
		public sealed override bool CanWrite
		{
			get
			{
				return !this.closed;
			}
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0004F0D0 File Offset: 0x0004D2D0
		public override void Close()
		{
			this.closed = true;
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0004F0DC File Offset: 0x0004D2DC
		public override void Flush()
		{
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x0004F0E0 File Offset: 0x0004D2E0
		public sealed override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x0004F0E8 File Offset: 0x0004D2E8
		// (set) Token: 0x06000E1F RID: 3615 RVA: 0x0004F0F0 File Offset: 0x0004D2F0
		public sealed override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0004F0F8 File Offset: 0x0004D2F8
		public sealed override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0004F100 File Offset: 0x0004D300
		public sealed override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x0004F108 File Offset: 0x0004D308
		public sealed override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x0004F110 File Offset: 0x0004D310
		public override void Write(byte[] buffer, int offset, int count)
		{
			int num = offset + count;
			for (int i = offset; i < num; i++)
			{
				this.WriteByte(buffer[i]);
			}
		}

		// Token: 0x04000984 RID: 2436
		private bool closed;
	}
}

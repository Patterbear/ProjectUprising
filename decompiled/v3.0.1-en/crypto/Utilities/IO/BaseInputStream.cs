using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x02000220 RID: 544
	public abstract class BaseInputStream : Stream
	{
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000E0B RID: 3595 RVA: 0x0004EFFC File Offset: 0x0004D1FC
		public sealed override bool CanRead
		{
			get
			{
				return !this.closed;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x0004F008 File Offset: 0x0004D208
		public sealed override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x0004F00C File Offset: 0x0004D20C
		public sealed override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0004F010 File Offset: 0x0004D210
		public override void Close()
		{
			this.closed = true;
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0004F01C File Offset: 0x0004D21C
		public sealed override void Flush()
		{
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x0004F020 File Offset: 0x0004D220
		public sealed override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x0004F028 File Offset: 0x0004D228
		// (set) Token: 0x06000E12 RID: 3602 RVA: 0x0004F030 File Offset: 0x0004D230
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

		// Token: 0x06000E13 RID: 3603 RVA: 0x0004F038 File Offset: 0x0004D238
		public override int Read(byte[] buffer, int offset, int count)
		{
			int i = offset;
			try
			{
				int num = offset + count;
				while (i < num)
				{
					int num2 = this.ReadByte();
					if (num2 == -1)
					{
						break;
					}
					buffer[i++] = (byte)num2;
				}
			}
			catch (IOException)
			{
				if (i == offset)
				{
					throw;
				}
			}
			return i - offset;
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x0004F09C File Offset: 0x0004D29C
		public sealed override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0004F0A4 File Offset: 0x0004D2A4
		public sealed override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0004F0AC File Offset: 0x0004D2AC
		public sealed override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000983 RID: 2435
		private bool closed;
	}
}

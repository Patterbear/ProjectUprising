using System;
using System.IO;
using Org.BouncyCastle.Asn1.Utilities;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x02000222 RID: 546
	public class PushbackStream : FilterStream
	{
		// Token: 0x06000E24 RID: 3620 RVA: 0x0004F13C File Offset: 0x0004D33C
		public PushbackStream(Stream s) : base(s)
		{
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0004F14C File Offset: 0x0004D34C
		public override int ReadByte()
		{
			if (this.buf != -1)
			{
				int result = this.buf;
				this.buf = -1;
				return result;
			}
			return base.ReadByte();
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x0004F17C File Offset: 0x0004D37C
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this.buf != -1 && count > 0)
			{
				buffer[offset] = (byte)this.buf;
				this.buf = -1;
				return 1;
			}
			return base.Read(buffer, offset, count);
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0004F1B0 File Offset: 0x0004D3B0
		public virtual void Unread(int b)
		{
			if (this.buf != -1)
			{
				throw new InvalidOperationException("Can only push back one byte");
			}
			this.buf = (b & 255);
		}

		// Token: 0x04000985 RID: 2437
		private int buf = -1;
	}
}

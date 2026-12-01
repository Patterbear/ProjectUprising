using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.Zlib
{
	// Token: 0x02000232 RID: 562
	public class ZOutputStream : Stream
	{
		// Token: 0x06000E8A RID: 3722 RVA: 0x000555EC File Offset: 0x000537EC
		public ZOutputStream(Stream output, ZStream z)
		{
			if (z == null)
			{
				z = new ZStream();
				z.inflateInit();
			}
			this.output = output;
			this.z = z;
			this.compress = false;
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x0005564C File Offset: 0x0005384C
		public sealed override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x00055650 File Offset: 0x00053850
		public sealed override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000E8D RID: 3725 RVA: 0x00055654 File Offset: 0x00053854
		public sealed override bool CanWrite
		{
			get
			{
				return !this.closed;
			}
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x00055660 File Offset: 0x00053860
		public override void Close()
		{
			if (this.closed)
			{
				return;
			}
			try
			{
				this.Finish();
			}
			catch (IOException)
			{
			}
			finally
			{
				this.closed = true;
				this.End();
				this.output.Close();
				this.output = null;
			}
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x000556CC File Offset: 0x000538CC
		public virtual void End()
		{
			if (this.z == null)
			{
				return;
			}
			if (this.compress)
			{
				this.z.deflateEnd();
			}
			else
			{
				this.z.inflateEnd();
			}
			this.z.free();
			this.z = null;
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x00055720 File Offset: 0x00053920
		public virtual void Finish()
		{
			for (;;)
			{
				this.z.next_out = this.buf;
				this.z.next_out_index = 0;
				this.z.avail_out = this.buf.Length;
				int num = (!this.compress) ? this.z.inflate(4) : this.z.deflate(4);
				if (num != 1 && num != 0)
				{
					break;
				}
				int num2 = this.buf.Length - this.z.avail_out;
				if (num2 > 0)
				{
					this.output.Write(this.buf, 0, num2);
				}
				if (this.z.avail_in <= 0 && this.z.avail_out != 0)
				{
					goto Block_6;
				}
			}
			throw new IOException(((!this.compress) ? "in" : "de") + "flating: " + this.z.msg);
			Block_6:
			this.Flush();
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00055820 File Offset: 0x00053A20
		public override void Flush()
		{
			this.output.Flush();
		}

		// Token: 0x17000170 RID: 368
		// (set) Token: 0x06000E92 RID: 3730 RVA: 0x00055830 File Offset: 0x00053A30
		public virtual int FlushMode
		{
			set
			{
				this.flushLevel = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x0005583C File Offset: 0x00053A3C
		public sealed override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x00055844 File Offset: 0x00053A44
		// (set) Token: 0x06000E95 RID: 3733 RVA: 0x0005584C File Offset: 0x00053A4C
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

		// Token: 0x06000E96 RID: 3734 RVA: 0x00055854 File Offset: 0x00053A54
		public sealed override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x0005585C File Offset: 0x00053A5C
		public sealed override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x00055864 File Offset: 0x00053A64
		public sealed override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x0005586C File Offset: 0x00053A6C
		public override void Write(byte[] b, int off, int len)
		{
			if (len == 0)
			{
				return;
			}
			this.z.next_in = b;
			this.z.next_in_index = off;
			this.z.avail_in = len;
			for (;;)
			{
				this.z.next_out = this.buf;
				this.z.next_out_index = 0;
				this.z.avail_out = this.buf.Length;
				int num = (!this.compress) ? this.z.inflate(this.flushLevel) : this.z.deflate(this.flushLevel);
				if (num != 0)
				{
					break;
				}
				this.output.Write(this.buf, 0, this.buf.Length - this.z.avail_out);
				if (this.z.avail_in <= 0 && this.z.avail_out != 0)
				{
					return;
				}
			}
			throw new IOException(((!this.compress) ? "in" : "de") + "flating: " + this.z.msg);
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x0005598C File Offset: 0x00053B8C
		public override void WriteByte(byte b)
		{
			this.buf1[0] = b;
			this.Write(this.buf1, 0, 1);
		}

		// Token: 0x04000AB9 RID: 2745
		private const int BufferSize = 512;

		// Token: 0x04000ABA RID: 2746
		protected ZStream z;

		// Token: 0x04000ABB RID: 2747
		protected int flushLevel = 0;

		// Token: 0x04000ABC RID: 2748
		protected byte[] buf = new byte[512];

		// Token: 0x04000ABD RID: 2749
		protected byte[] buf1 = new byte[1];

		// Token: 0x04000ABE RID: 2750
		protected bool compress;

		// Token: 0x04000ABF RID: 2751
		protected Stream output;

		// Token: 0x04000AC0 RID: 2752
		protected bool closed;
	}
}

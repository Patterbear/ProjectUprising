using System;
using System.IO;

namespace Org.BouncyCastle.Asn1.Utilities
{
	// Token: 0x020000AF RID: 175
	public class FilterStream : Stream
	{
		// Token: 0x0600023B RID: 571 RVA: 0x0000B868 File Offset: 0x00009A68
		public FilterStream(Stream s)
		{
			this.s = s;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000B878 File Offset: 0x00009A78
		public override bool CanRead
		{
			get
			{
				return this.s.CanRead;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600023D RID: 573 RVA: 0x0000B888 File Offset: 0x00009A88
		public override bool CanSeek
		{
			get
			{
				return this.s.CanSeek;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600023E RID: 574 RVA: 0x0000B898 File Offset: 0x00009A98
		public override bool CanWrite
		{
			get
			{
				return this.s.CanWrite;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0000B8A8 File Offset: 0x00009AA8
		public override long Length
		{
			get
			{
				return this.s.Length;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000B8B8 File Offset: 0x00009AB8
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000B8C8 File Offset: 0x00009AC8
		public override long Position
		{
			get
			{
				return this.s.Position;
			}
			set
			{
				this.s.Position = value;
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000B8D8 File Offset: 0x00009AD8
		public override void Close()
		{
			this.s.Close();
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000B8E8 File Offset: 0x00009AE8
		public override void Flush()
		{
			this.s.Flush();
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000B8F8 File Offset: 0x00009AF8
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.s.Seek(offset, origin);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000B908 File Offset: 0x00009B08
		public override void SetLength(long value)
		{
			this.s.SetLength(value);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000B918 File Offset: 0x00009B18
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.s.Read(buffer, offset, count);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000B928 File Offset: 0x00009B28
		public override int ReadByte()
		{
			return this.s.ReadByte();
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000B938 File Offset: 0x00009B38
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.s.Write(buffer, offset, count);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000B948 File Offset: 0x00009B48
		public override void WriteByte(byte value)
		{
			this.s.WriteByte(value);
		}

		// Token: 0x04000307 RID: 775
		protected readonly Stream s;
	}
}

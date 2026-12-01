using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000069 RID: 105
	internal class IndefiniteLengthInputStream : LimitedInputStream
	{
		// Token: 0x06000167 RID: 359 RVA: 0x00006EA8 File Offset: 0x000050A8
		internal IndefiniteLengthInputStream(Stream inStream, int limit) : base(inStream, limit)
		{
			this._lookAhead = this.RequireByte();
			this.CheckForEof();
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00006ECC File Offset: 0x000050CC
		internal void SetEofOn00(bool eofOn00)
		{
			this._eofOn00 = eofOn00;
			if (this._eofOn00)
			{
				this.CheckForEof();
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00006EE8 File Offset: 0x000050E8
		private bool CheckForEof()
		{
			if (this._lookAhead != 0)
			{
				return this._lookAhead < 0;
			}
			int num = this.RequireByte();
			if (num != 0)
			{
				throw new IOException("malformed end-of-contents marker");
			}
			this._lookAhead = -1;
			this.SetParentEofDetect(true);
			return true;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00006F34 File Offset: 0x00005134
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._eofOn00 || count <= 1)
			{
				return base.Read(buffer, offset, count);
			}
			if (this._lookAhead < 0)
			{
				return 0;
			}
			int num = this._in.Read(buffer, offset + 1, count - 1);
			if (num <= 0)
			{
				throw new EndOfStreamException();
			}
			buffer[offset] = (byte)this._lookAhead;
			this._lookAhead = this.RequireByte();
			return num + 1;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00006FA4 File Offset: 0x000051A4
		public override int ReadByte()
		{
			if (this._eofOn00 && this.CheckForEof())
			{
				return -1;
			}
			int lookAhead = this._lookAhead;
			this._lookAhead = this.RequireByte();
			return lookAhead;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00006FE0 File Offset: 0x000051E0
		private int RequireByte()
		{
			int num = this._in.ReadByte();
			if (num < 0)
			{
				throw new EndOfStreamException();
			}
			return num;
		}

		// Token: 0x0400016F RID: 367
		private int _lookAhead;

		// Token: 0x04000170 RID: 368
		private bool _eofOn00 = true;
	}
}

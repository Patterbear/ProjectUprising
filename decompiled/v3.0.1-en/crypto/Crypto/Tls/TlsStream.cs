using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020001A9 RID: 425
	internal class TlsStream : Stream
	{
		// Token: 0x060008D9 RID: 2265 RVA: 0x00030080 File Offset: 0x0002E280
		internal TlsStream(TlsProtocol handler)
		{
			this.handler = handler;
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x00030090 File Offset: 0x0002E290
		public override bool CanRead
		{
			get
			{
				return !this.handler.IsClosed;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x000300A0 File Offset: 0x0002E2A0
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x000300A4 File Offset: 0x0002E2A4
		public override bool CanWrite
		{
			get
			{
				return !this.handler.IsClosed;
			}
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x000300B4 File Offset: 0x0002E2B4
		public override void Close()
		{
			this.handler.Close();
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x000300C4 File Offset: 0x0002E2C4
		public override void Flush()
		{
			this.handler.Flush();
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x000300D4 File Offset: 0x0002E2D4
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x000300DC File Offset: 0x0002E2DC
		// (set) Token: 0x060008E1 RID: 2273 RVA: 0x000300E4 File Offset: 0x0002E2E4
		public override long Position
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

		// Token: 0x060008E2 RID: 2274 RVA: 0x000300EC File Offset: 0x0002E2EC
		public override int Read(byte[] buf, int off, int len)
		{
			return this.handler.ReadApplicationData(buf, off, len);
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x000300FC File Offset: 0x0002E2FC
		public override int ReadByte()
		{
			byte[] array = new byte[1];
			if (this.Read(array, 0, 1) <= 0)
			{
				return -1;
			}
			return (int)array[0];
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x00030124 File Offset: 0x0002E324
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0003012C File Offset: 0x0002E32C
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00030134 File Offset: 0x0002E334
		public override void Write(byte[] buf, int off, int len)
		{
			this.handler.WriteData(buf, off, len);
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00030144 File Offset: 0x0002E344
		public override void WriteByte(byte b)
		{
			this.handler.WriteData(new byte[]
			{
				b
			}, 0, 1);
		}

		// Token: 0x0400086B RID: 2155
		private readonly TlsProtocol handler;
	}
}

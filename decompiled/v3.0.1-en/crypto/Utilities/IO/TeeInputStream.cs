using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x02000224 RID: 548
	public class TeeInputStream : BaseInputStream
	{
		// Token: 0x06000E2C RID: 3628 RVA: 0x0004F280 File Offset: 0x0004D480
		public TeeInputStream(Stream input, Stream tee)
		{
			this.input = input;
			this.tee = tee;
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x0004F298 File Offset: 0x0004D498
		public override void Close()
		{
			this.input.Close();
			this.tee.Close();
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0004F2B0 File Offset: 0x0004D4B0
		public override int Read(byte[] buf, int off, int len)
		{
			int num = this.input.Read(buf, off, len);
			if (num > 0)
			{
				this.tee.Write(buf, off, num);
			}
			return num;
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x0004F2E4 File Offset: 0x0004D4E4
		public override int ReadByte()
		{
			int num = this.input.ReadByte();
			if (num >= 0)
			{
				this.tee.WriteByte((byte)num);
			}
			return num;
		}

		// Token: 0x04000987 RID: 2439
		private readonly Stream input;

		// Token: 0x04000988 RID: 2440
		private readonly Stream tee;
	}
}

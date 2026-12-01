using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200017D RID: 381
	public class Ssl3Mac : IMac
	{
		// Token: 0x060007BC RID: 1980 RVA: 0x0002B260 File Offset: 0x00029460
		public Ssl3Mac(IDigest digest)
		{
			this.digest = digest;
			if (digest.GetDigestSize() == 20)
			{
				this.padLength = 40;
			}
			else
			{
				this.padLength = 48;
			}
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0002B2B4 File Offset: 0x000294B4
		public virtual void Init(ICipherParameters parameters)
		{
			this.secret = Arrays.Clone(((KeyParameter)parameters).GetKey());
			this.Reset();
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0002B2D4 File Offset: 0x000294D4
		public virtual int GetMacSize()
		{
			return this.digest.GetDigestSize();
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0002B2E4 File Offset: 0x000294E4
		public virtual void Update(byte input)
		{
			this.digest.Update(input);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0002B2F4 File Offset: 0x000294F4
		public virtual void BlockUpdate(byte[] input, int inOff, int len)
		{
			this.digest.BlockUpdate(input, inOff, len);
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0002B304 File Offset: 0x00029504
		public virtual int DoFinal(byte[] output, int outOff)
		{
			byte[] array = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array, 0);
			this.digest.BlockUpdate(this.secret, 0, this.secret.Length);
			this.digest.BlockUpdate(Ssl3Mac.OPAD, 0, this.padLength);
			this.digest.BlockUpdate(array, 0, array.Length);
			int result = this.digest.DoFinal(output, outOff);
			this.Reset();
			return result;
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0002B388 File Offset: 0x00029588
		public virtual void Reset()
		{
			this.digest.Reset();
			this.digest.BlockUpdate(this.secret, 0, this.secret.Length);
			this.digest.BlockUpdate(Ssl3Mac.IPAD, 0, this.padLength);
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0002B3C8 File Offset: 0x000295C8
		private static byte[] GenPad(byte b, int count)
		{
			byte[] array = new byte[count];
			Arrays.Fill(array, b);
			return array;
		}

		// Token: 0x040007ED RID: 2029
		private const byte IPAD_BYTE = 54;

		// Token: 0x040007EE RID: 2030
		private const byte OPAD_BYTE = 92;

		// Token: 0x040007EF RID: 2031
		internal static readonly byte[] IPAD = Ssl3Mac.GenPad(54, 48);

		// Token: 0x040007F0 RID: 2032
		internal static readonly byte[] OPAD = Ssl3Mac.GenPad(92, 48);

		// Token: 0x040007F1 RID: 2033
		private readonly IDigest digest;

		// Token: 0x040007F2 RID: 2034
		private readonly int padLength;

		// Token: 0x040007F3 RID: 2035
		private byte[] secret;
	}
}

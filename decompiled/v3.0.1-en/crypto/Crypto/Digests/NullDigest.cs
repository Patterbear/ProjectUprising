using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020000F1 RID: 241
	public class NullDigest : IDigest
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00012AAC File Offset: 0x00010CAC
		public string AlgorithmName
		{
			get
			{
				return "NULL";
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00012AB4 File Offset: 0x00010CB4
		public int GetByteLength()
		{
			return 0;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00012AB8 File Offset: 0x00010CB8
		public int GetDigestSize()
		{
			return (int)this.bOut.Length;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00012AC8 File Offset: 0x00010CC8
		public void Update(byte b)
		{
			this.bOut.WriteByte(b);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00012AD8 File Offset: 0x00010CD8
		public void BlockUpdate(byte[] inBytes, int inOff, int len)
		{
			this.bOut.Write(inBytes, inOff, len);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00012AE8 File Offset: 0x00010CE8
		public int DoFinal(byte[] outBytes, int outOff)
		{
			byte[] array = this.bOut.ToArray();
			array.CopyTo(outBytes, outOff);
			this.Reset();
			return array.Length;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00012B14 File Offset: 0x00010D14
		public void Reset()
		{
			this.bOut.SetLength(0L);
		}

		// Token: 0x0400046A RID: 1130
		private readonly MemoryStream bOut = new MemoryStream();
	}
}

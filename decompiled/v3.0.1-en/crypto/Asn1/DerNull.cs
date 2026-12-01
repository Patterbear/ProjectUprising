using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000052 RID: 82
	public class DerNull : Asn1Null
	{
		// Token: 0x060000F7 RID: 247 RVA: 0x00005AB0 File Offset: 0x00003CB0
		protected internal DerNull(int dummy)
		{
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00005AD4 File Offset: 0x00003CD4
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(5, this.zeroBytes);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00005AE4 File Offset: 0x00003CE4
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			return asn1Object is DerNull;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00005AF0 File Offset: 0x00003CF0
		protected override int Asn1GetHashCode()
		{
			return -1;
		}

		// Token: 0x04000157 RID: 343
		public static readonly DerNull Instance = new DerNull(0);

		// Token: 0x04000158 RID: 344
		private byte[] zeroBytes = new byte[0];
	}
}

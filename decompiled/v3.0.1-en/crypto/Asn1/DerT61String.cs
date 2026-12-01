using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200005E RID: 94
	public class DerT61String : DerStringBase
	{
		// Token: 0x06000140 RID: 320 RVA: 0x000068C0 File Offset: 0x00004AC0
		public DerT61String(byte[] str) : this(Strings.FromByteArray(str))
		{
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000068D0 File Offset: 0x00004AD0
		public DerT61String(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			this.str = str;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000068F0 File Offset: 0x00004AF0
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000068F8 File Offset: 0x00004AF8
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(20, this.GetOctets());
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00006908 File Offset: 0x00004B08
		public byte[] GetOctets()
		{
			return Strings.ToByteArray(this.str);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00006918 File Offset: 0x00004B18
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerT61String derT61String = asn1Object as DerT61String;
			return derT61String != null && this.str.Equals(derT61String.str);
		}

		// Token: 0x04000164 RID: 356
		private readonly string str;
	}
}

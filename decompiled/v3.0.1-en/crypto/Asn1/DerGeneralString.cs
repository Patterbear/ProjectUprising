using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200004F RID: 79
	public class DerGeneralString : DerStringBase
	{
		// Token: 0x060000DD RID: 221 RVA: 0x000057C4 File Offset: 0x000039C4
		public DerGeneralString(byte[] str) : this(Strings.FromAsciiByteArray(str))
		{
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000057D4 File Offset: 0x000039D4
		public DerGeneralString(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			this.str = str;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000057F4 File Offset: 0x000039F4
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000057FC File Offset: 0x000039FC
		public byte[] GetOctets()
		{
			return Strings.ToAsciiByteArray(this.str);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000580C File Offset: 0x00003A0C
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(27, this.GetOctets());
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000581C File Offset: 0x00003A1C
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerGeneralString derGeneralString = asn1Object as DerGeneralString;
			return derGeneralString != null && this.str.Equals(derGeneralString.str);
		}

		// Token: 0x04000154 RID: 340
		private readonly string str;
	}
}

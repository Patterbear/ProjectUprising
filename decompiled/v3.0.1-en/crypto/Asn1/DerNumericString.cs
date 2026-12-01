using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000053 RID: 83
	public class DerNumericString : DerStringBase
	{
		// Token: 0x060000FC RID: 252 RVA: 0x00005AF4 File Offset: 0x00003CF4
		public DerNumericString(byte[] str) : this(Strings.FromAsciiByteArray(str), false)
		{
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00005B04 File Offset: 0x00003D04
		public DerNumericString(string str, bool validate)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			if (validate && !DerNumericString.IsNumericString(str))
			{
				throw new ArgumentException("string contains illegal characters", "str");
			}
			this.str = str;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00005B50 File Offset: 0x00003D50
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00005B58 File Offset: 0x00003D58
		public byte[] GetOctets()
		{
			return Strings.ToAsciiByteArray(this.str);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00005B68 File Offset: 0x00003D68
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(18, this.GetOctets());
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00005B78 File Offset: 0x00003D78
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerNumericString derNumericString = asn1Object as DerNumericString;
			return derNumericString != null && this.str.Equals(derNumericString.str);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00005BA8 File Offset: 0x00003DA8
		public static bool IsNumericString(string str)
		{
			foreach (char c in str)
			{
				if (c > '\u007f' || (c != ' ' && !char.IsDigit(c)))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000159 RID: 345
		private readonly string str;
	}
}

using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000050 RID: 80
	public class DerIA5String : DerStringBase
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x0000584C File Offset: 0x00003A4C
		public DerIA5String(byte[] str) : this(Strings.FromAsciiByteArray(str), false)
		{
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000585C File Offset: 0x00003A5C
		public DerIA5String(string str) : this(str, false)
		{
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005868 File Offset: 0x00003A68
		public DerIA5String(string str, bool validate)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			if (validate && !DerIA5String.IsIA5String(str))
			{
				throw new ArgumentException("string contains illegal characters", "str");
			}
			this.str = str;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000058B4 File Offset: 0x00003AB4
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000058BC File Offset: 0x00003ABC
		public byte[] GetOctets()
		{
			return Strings.ToAsciiByteArray(this.str);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000058CC File Offset: 0x00003ACC
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(22, this.GetOctets());
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000058DC File Offset: 0x00003ADC
		protected override int Asn1GetHashCode()
		{
			return this.str.GetHashCode();
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000058EC File Offset: 0x00003AEC
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerIA5String derIA5String = asn1Object as DerIA5String;
			return derIA5String != null && this.str.Equals(derIA5String.str);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000591C File Offset: 0x00003B1C
		public static bool IsIA5String(string str)
		{
			foreach (char c in str)
			{
				if (c > '\u007f')
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000155 RID: 341
		private readonly string str;
	}
}

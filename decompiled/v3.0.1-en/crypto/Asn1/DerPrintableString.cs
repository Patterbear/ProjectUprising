using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000058 RID: 88
	public class DerPrintableString : DerStringBase
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00006418 File Offset: 0x00004618
		public DerPrintableString(byte[] str) : this(Strings.FromAsciiByteArray(str), false)
		{
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00006428 File Offset: 0x00004628
		public DerPrintableString(string str, bool validate)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			if (validate && !DerPrintableString.IsPrintableString(str))
			{
				throw new ArgumentException("string contains illegal characters", "str");
			}
			this.str = str;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00006474 File Offset: 0x00004674
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0000647C File Offset: 0x0000467C
		public byte[] GetOctets()
		{
			return Strings.ToAsciiByteArray(this.str);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000648C File Offset: 0x0000468C
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(19, this.GetOctets());
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000649C File Offset: 0x0000469C
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerPrintableString derPrintableString = asn1Object as DerPrintableString;
			return derPrintableString != null && this.str.Equals(derPrintableString.str);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000064CC File Offset: 0x000046CC
		public static bool IsPrintableString(string str)
		{
			foreach (char c in str)
			{
				if (c > '\u007f')
				{
					return false;
				}
				if (!char.IsLetterOrDigit(c))
				{
					char c2 = c;
					switch (c2)
					{
					case ' ':
					case '\'':
					case '(':
					case ')':
					case '+':
					case ',':
					case '-':
					case '.':
					case '/':
						break;
					default:
						switch (c2)
						{
						case ':':
						case '=':
						case '?':
							goto IL_9C;
						}
						return false;
					}
					IL_9C:;
				}
			}
			return true;
		}

		// Token: 0x0400015F RID: 351
		private readonly string str;
	}
}

using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000063 RID: 99
	public class DerVisibleString : DerStringBase
	{
		// Token: 0x0600015D RID: 349 RVA: 0x00006D90 File Offset: 0x00004F90
		public DerVisibleString(byte[] str) : this(Strings.FromAsciiByteArray(str))
		{
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00006DA0 File Offset: 0x00004FA0
		public DerVisibleString(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			this.str = str;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00006DC0 File Offset: 0x00004FC0
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00006DC8 File Offset: 0x00004FC8
		public byte[] GetOctets()
		{
			return Strings.ToAsciiByteArray(this.str);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00006DD8 File Offset: 0x00004FD8
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(26, this.GetOctets());
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00006DE8 File Offset: 0x00004FE8
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerVisibleString derVisibleString = asn1Object as DerVisibleString;
			return derVisibleString != null && this.str.Equals(derVisibleString.str);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00006E18 File Offset: 0x00005018
		protected override int Asn1GetHashCode()
		{
			return this.str.GetHashCode();
		}

		// Token: 0x04000169 RID: 361
		private readonly string str;
	}
}

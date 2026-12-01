using System;
using System.Text;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000062 RID: 98
	public class DerUtf8String : DerStringBase
	{
		// Token: 0x06000158 RID: 344 RVA: 0x00006D04 File Offset: 0x00004F04
		public DerUtf8String(byte[] str) : this(Encoding.UTF8.GetString(str, 0, str.Length))
		{
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00006D1C File Offset: 0x00004F1C
		public DerUtf8String(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			this.str = str;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00006D3C File Offset: 0x00004F3C
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00006D44 File Offset: 0x00004F44
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerUtf8String derUtf8String = asn1Object as DerUtf8String;
			return derUtf8String != null && this.str.Equals(derUtf8String.str);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00006D74 File Offset: 0x00004F74
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(12, Encoding.UTF8.GetBytes(this.str));
		}

		// Token: 0x04000168 RID: 360
		private readonly string str;
	}
}

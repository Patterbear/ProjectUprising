using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000049 RID: 73
	public class DerBmpString : DerStringBase
	{
		// Token: 0x060000AC RID: 172 RVA: 0x00004CA4 File Offset: 0x00002EA4
		public DerBmpString(byte[] str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			char[] array = new char[str.Length / 2];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = (char)((int)str[2 * num] << 8 | (int)(str[2 * num + 1] & byte.MaxValue));
			}
			this.str = new string(array);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00004D0C File Offset: 0x00002F0C
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00004D14 File Offset: 0x00002F14
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerBmpString derBmpString = asn1Object as DerBmpString;
			return derBmpString != null && this.str.Equals(derBmpString.str);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00004D44 File Offset: 0x00002F44
		internal override void Encode(DerOutputStream derOut)
		{
			char[] array = this.str.ToCharArray();
			byte[] array2 = new byte[array.Length * 2];
			for (int num = 0; num != array.Length; num++)
			{
				array2[2 * num] = (byte)(array[num] >> 8);
				array2[2 * num + 1] = (byte)array[num];
			}
			derOut.WriteEncoded(30, array2);
		}

		// Token: 0x04000147 RID: 327
		private readonly string str;
	}
}

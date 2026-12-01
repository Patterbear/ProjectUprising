using System;

namespace Org.BouncyCastle.Asn1.CryptoPro
{
	// Token: 0x02000041 RID: 65
	public abstract class CryptoProObjectIdentifiers
	{
		// Token: 0x04000117 RID: 279
		public const string GostID = "1.2.643.2.2";

		// Token: 0x04000118 RID: 280
		public static readonly DerObjectIdentifier GostR3411 = new DerObjectIdentifier("1.2.643.2.2.9");

		// Token: 0x04000119 RID: 281
		public static readonly DerObjectIdentifier GostR3411Hmac = new DerObjectIdentifier("1.2.643.2.2.10");

		// Token: 0x0400011A RID: 282
		public static readonly DerObjectIdentifier GostR28147Cbc = new DerObjectIdentifier("1.2.643.2.2.21");

		// Token: 0x0400011B RID: 283
		public static readonly DerObjectIdentifier ID_Gost28147_89_CryptoPro_A_ParamSet = new DerObjectIdentifier("1.2.643.2.2.31.1");

		// Token: 0x0400011C RID: 284
		public static readonly DerObjectIdentifier GostR3410x94 = new DerObjectIdentifier("1.2.643.2.2.20");

		// Token: 0x0400011D RID: 285
		public static readonly DerObjectIdentifier GostR3410x2001 = new DerObjectIdentifier("1.2.643.2.2.19");

		// Token: 0x0400011E RID: 286
		public static readonly DerObjectIdentifier GostR3411x94WithGostR3410x94 = new DerObjectIdentifier("1.2.643.2.2.4");

		// Token: 0x0400011F RID: 287
		public static readonly DerObjectIdentifier GostR3411x94WithGostR3410x2001 = new DerObjectIdentifier("1.2.643.2.2.3");

		// Token: 0x04000120 RID: 288
		public static readonly DerObjectIdentifier GostR3411x94CryptoProParamSet = new DerObjectIdentifier("1.2.643.2.2.30.1");

		// Token: 0x04000121 RID: 289
		public static readonly DerObjectIdentifier GostR3410x94CryptoProA = new DerObjectIdentifier("1.2.643.2.2.32.2");

		// Token: 0x04000122 RID: 290
		public static readonly DerObjectIdentifier GostR3410x94CryptoProB = new DerObjectIdentifier("1.2.643.2.2.32.3");

		// Token: 0x04000123 RID: 291
		public static readonly DerObjectIdentifier GostR3410x94CryptoProC = new DerObjectIdentifier("1.2.643.2.2.32.4");

		// Token: 0x04000124 RID: 292
		public static readonly DerObjectIdentifier GostR3410x94CryptoProD = new DerObjectIdentifier("1.2.643.2.2.32.5");

		// Token: 0x04000125 RID: 293
		public static readonly DerObjectIdentifier GostR3410x94CryptoProXchA = new DerObjectIdentifier("1.2.643.2.2.33.1");

		// Token: 0x04000126 RID: 294
		public static readonly DerObjectIdentifier GostR3410x94CryptoProXchB = new DerObjectIdentifier("1.2.643.2.2.33.2");

		// Token: 0x04000127 RID: 295
		public static readonly DerObjectIdentifier GostR3410x94CryptoProXchC = new DerObjectIdentifier("1.2.643.2.2.33.3");

		// Token: 0x04000128 RID: 296
		public static readonly DerObjectIdentifier GostR3410x2001CryptoProA = new DerObjectIdentifier("1.2.643.2.2.35.1");

		// Token: 0x04000129 RID: 297
		public static readonly DerObjectIdentifier GostR3410x2001CryptoProB = new DerObjectIdentifier("1.2.643.2.2.35.2");

		// Token: 0x0400012A RID: 298
		public static readonly DerObjectIdentifier GostR3410x2001CryptoProC = new DerObjectIdentifier("1.2.643.2.2.35.3");

		// Token: 0x0400012B RID: 299
		public static readonly DerObjectIdentifier GostR3410x2001CryptoProXchA = new DerObjectIdentifier("1.2.643.2.2.36.0");

		// Token: 0x0400012C RID: 300
		public static readonly DerObjectIdentifier GostR3410x2001CryptoProXchB = new DerObjectIdentifier("1.2.643.2.2.36.1");

		// Token: 0x0400012D RID: 301
		public static readonly DerObjectIdentifier GostElSgDH3410Default = new DerObjectIdentifier("1.2.643.2.2.36.0");

		// Token: 0x0400012E RID: 302
		public static readonly DerObjectIdentifier GostElSgDH3410x1 = new DerObjectIdentifier("1.2.643.2.2.36.1");
	}
}

using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000172 RID: 370
	public abstract class NamedCurve
	{
		// Token: 0x0600076E RID: 1902 RVA: 0x0002A484 File Offset: 0x00028684
		public static bool RefersToASpecificNamedCurve(int namedCurve)
		{
			return namedCurve != 65281 && namedCurve != 65282;
		}

		// Token: 0x04000793 RID: 1939
		public const int sect163k1 = 1;

		// Token: 0x04000794 RID: 1940
		public const int sect163r1 = 2;

		// Token: 0x04000795 RID: 1941
		public const int sect163r2 = 3;

		// Token: 0x04000796 RID: 1942
		public const int sect193r1 = 4;

		// Token: 0x04000797 RID: 1943
		public const int sect193r2 = 5;

		// Token: 0x04000798 RID: 1944
		public const int sect233k1 = 6;

		// Token: 0x04000799 RID: 1945
		public const int sect233r1 = 7;

		// Token: 0x0400079A RID: 1946
		public const int sect239k1 = 8;

		// Token: 0x0400079B RID: 1947
		public const int sect283k1 = 9;

		// Token: 0x0400079C RID: 1948
		public const int sect283r1 = 10;

		// Token: 0x0400079D RID: 1949
		public const int sect409k1 = 11;

		// Token: 0x0400079E RID: 1950
		public const int sect409r1 = 12;

		// Token: 0x0400079F RID: 1951
		public const int sect571k1 = 13;

		// Token: 0x040007A0 RID: 1952
		public const int sect571r1 = 14;

		// Token: 0x040007A1 RID: 1953
		public const int secp160k1 = 15;

		// Token: 0x040007A2 RID: 1954
		public const int secp160r1 = 16;

		// Token: 0x040007A3 RID: 1955
		public const int secp160r2 = 17;

		// Token: 0x040007A4 RID: 1956
		public const int secp192k1 = 18;

		// Token: 0x040007A5 RID: 1957
		public const int secp192r1 = 19;

		// Token: 0x040007A6 RID: 1958
		public const int secp224k1 = 20;

		// Token: 0x040007A7 RID: 1959
		public const int secp224r1 = 21;

		// Token: 0x040007A8 RID: 1960
		public const int secp256k1 = 22;

		// Token: 0x040007A9 RID: 1961
		public const int secp256r1 = 23;

		// Token: 0x040007AA RID: 1962
		public const int secp384r1 = 24;

		// Token: 0x040007AB RID: 1963
		public const int secp521r1 = 25;

		// Token: 0x040007AC RID: 1964
		public const int brainpoolP256r1 = 26;

		// Token: 0x040007AD RID: 1965
		public const int brainpoolP384r1 = 27;

		// Token: 0x040007AE RID: 1966
		public const int brainpoolP512r1 = 28;

		// Token: 0x040007AF RID: 1967
		public const int arbitrary_explicit_prime_curves = 65281;

		// Token: 0x040007B0 RID: 1968
		public const int arbitrary_explicit_char2_curves = 65282;
	}
}

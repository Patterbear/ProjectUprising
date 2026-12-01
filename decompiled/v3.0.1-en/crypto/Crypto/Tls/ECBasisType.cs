using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000170 RID: 368
	public abstract class ECBasisType
	{
		// Token: 0x0600076C RID: 1900 RVA: 0x0002A464 File Offset: 0x00028664
		public static bool IsValid(byte ecBasisType)
		{
			return ecBasisType >= 1 && ecBasisType <= 2;
		}

		// Token: 0x04000788 RID: 1928
		public const byte ec_basis_trinomial = 1;

		// Token: 0x04000789 RID: 1929
		public const byte ec_basis_pentanomial = 2;
	}
}

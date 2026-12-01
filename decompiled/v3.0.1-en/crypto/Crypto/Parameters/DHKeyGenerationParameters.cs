using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000135 RID: 309
	public class DHKeyGenerationParameters : KeyGenerationParameters
	{
		// Token: 0x060005F2 RID: 1522 RVA: 0x000259E4 File Offset: 0x00023BE4
		public DHKeyGenerationParameters(SecureRandom random, DHParameters parameters) : base(random, DHKeyGenerationParameters.GetStrength(parameters))
		{
			this.parameters = parameters;
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x000259FC File Offset: 0x00023BFC
		public DHParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00025A04 File Offset: 0x00023C04
		internal static int GetStrength(DHParameters parameters)
		{
			return (parameters.L == 0) ? parameters.P.BitLength : parameters.L;
		}

		// Token: 0x040005CD RID: 1485
		private readonly DHParameters parameters;
	}
}

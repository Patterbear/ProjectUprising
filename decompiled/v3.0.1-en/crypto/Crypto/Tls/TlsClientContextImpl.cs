using System;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000187 RID: 391
	internal class TlsClientContextImpl : AbstractTlsContext, TlsClientContext, TlsContext
	{
		// Token: 0x060007ED RID: 2029 RVA: 0x0002BEF0 File Offset: 0x0002A0F0
		internal TlsClientContextImpl(SecureRandom secureRandom, SecurityParameters securityParameters) : base(secureRandom, securityParameters)
		{
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x0002BEFC File Offset: 0x0002A0FC
		public override bool IsServer
		{
			get
			{
				return false;
			}
		}
	}
}

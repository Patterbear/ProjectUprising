using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000199 RID: 409
	public class TlsFatalAlert : IOException
	{
		// Token: 0x06000862 RID: 2146 RVA: 0x0002E56C File Offset: 0x0002C76C
		public TlsFatalAlert(byte alertDescription) : this(alertDescription, null)
		{
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0002E578 File Offset: 0x0002C778
		public TlsFatalAlert(byte alertDescription, Exception alertCause) : base(Org.BouncyCastle.Crypto.Tls.AlertDescription.GetText(alertDescription), alertCause)
		{
			this.alertDescription = alertDescription;
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x0002E590 File Offset: 0x0002C790
		public virtual byte AlertDescription
		{
			get
			{
				return this.alertDescription;
			}
		}

		// Token: 0x04000830 RID: 2096
		private readonly byte alertDescription;
	}
}

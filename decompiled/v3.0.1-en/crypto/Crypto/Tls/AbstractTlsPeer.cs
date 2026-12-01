using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000160 RID: 352
	public abstract class AbstractTlsPeer : TlsPeer
	{
		// Token: 0x060006EF RID: 1775 RVA: 0x0002833C File Offset: 0x0002653C
		public virtual bool ShouldUseGmtUnixTime()
		{
			return false;
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00028340 File Offset: 0x00026540
		public virtual void NotifySecureRenegotiation(bool secureRenegotiation)
		{
			if (!secureRenegotiation)
			{
				throw new TlsFatalAlert(40);
			}
		}

		// Token: 0x060006F1 RID: 1777
		public abstract TlsCompression GetCompression();

		// Token: 0x060006F2 RID: 1778
		public abstract TlsCipher GetCipher();

		// Token: 0x060006F3 RID: 1779 RVA: 0x00028350 File Offset: 0x00026550
		public virtual void NotifyAlertRaised(byte alertLevel, byte alertDescription, string message, Exception cause)
		{
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00028354 File Offset: 0x00026554
		public virtual void NotifyAlertReceived(byte alertLevel, byte alertDescription)
		{
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00028358 File Offset: 0x00026558
		public virtual void NotifyHandshakeComplete()
		{
		}
	}
}

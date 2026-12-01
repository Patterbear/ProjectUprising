using System;

namespace Org.BouncyCastle.Security.Certificates
{
	// Token: 0x02000207 RID: 519
	[Serializable]
	public class CertificateException : GeneralSecurityException
	{
		// Token: 0x06000DAA RID: 3498 RVA: 0x0004C430 File Offset: 0x0004A630
		public CertificateException()
		{
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x0004C438 File Offset: 0x0004A638
		public CertificateException(string message) : base(message)
		{
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x0004C444 File Offset: 0x0004A644
		public CertificateException(string message, Exception exception) : base(message, exception)
		{
		}
	}
}

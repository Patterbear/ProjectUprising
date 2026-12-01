using System;
using System.IO;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000166 RID: 358
	public class CertificateStatus
	{
		// Token: 0x06000711 RID: 1809 RVA: 0x00028A60 File Offset: 0x00026C60
		public CertificateStatus(byte statusType, object response)
		{
			if (!CertificateStatus.IsCorrectType(statusType, response))
			{
				throw new ArgumentException("not an instance of the correct type", "response");
			}
			this.mStatusType = statusType;
			this.mResponse = response;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00028A94 File Offset: 0x00026C94
		public static CertificateStatus Parse(Stream input)
		{
			byte b = TlsUtilities.ReadUint8(input);
			byte b2 = b;
			if (b2 != 1)
			{
				throw new TlsFatalAlert(50);
			}
			byte[] encoding = TlsUtilities.ReadOpaque24(input);
			object instance = OcspResponse.GetInstance(TlsUtilities.ReadDerObject(encoding));
			return new CertificateStatus(b, instance);
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00028AE0 File Offset: 0x00026CE0
		protected static bool IsCorrectType(byte statusType, object response)
		{
			if (statusType != 1)
			{
				throw new ArgumentException("unsupported value", "statusType");
			}
			return response is OcspResponse;
		}

		// Token: 0x0400066A RID: 1642
		protected readonly byte mStatusType;

		// Token: 0x0400066B RID: 1643
		protected readonly object mResponse;
	}
}

using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000165 RID: 357
	public class CertificateRequest
	{
		// Token: 0x0600070D RID: 1805 RVA: 0x00028988 File Offset: 0x00026B88
		public CertificateRequest(byte[] certificateTypes, IList supportedSignatureAlgorithms, IList certificateAuthorities)
		{
			this.mCertificateTypes = certificateTypes;
			this.mSupportedSignatureAlgorithms = supportedSignatureAlgorithms;
			this.mCertificateAuthorities = certificateAuthorities;
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x000289A8 File Offset: 0x00026BA8
		public virtual byte[] CertificateTypes
		{
			get
			{
				return this.mCertificateTypes;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x000289B0 File Offset: 0x00026BB0
		public virtual IList SupportedSignatureAlgorithms
		{
			get
			{
				return this.mSupportedSignatureAlgorithms;
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x000289B8 File Offset: 0x00026BB8
		public static CertificateRequest Parse(TlsContext context, Stream input)
		{
			int num = (int)TlsUtilities.ReadUint8(input);
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = TlsUtilities.ReadUint8(input);
			}
			IList supportedSignatureAlgorithms = null;
			if (TlsUtilities.IsTlsV12(context))
			{
				supportedSignatureAlgorithms = TlsUtilities.ParseSupportedSignatureAlgorithms(false, input);
			}
			IList list = Platform.CreateArrayList();
			byte[] buffer = TlsUtilities.ReadOpaque16(input);
			MemoryStream memoryStream = new MemoryStream(buffer, false);
			while (memoryStream.Position < memoryStream.Length)
			{
				byte[] encoding = TlsUtilities.ReadOpaque16(memoryStream);
				Asn1Object obj = TlsUtilities.ReadDerObject(encoding);
				list.Add(X509Name.GetInstance(obj));
			}
			return new CertificateRequest(array, supportedSignatureAlgorithms, list);
		}

		// Token: 0x04000667 RID: 1639
		protected readonly byte[] mCertificateTypes;

		// Token: 0x04000668 RID: 1640
		protected readonly IList mSupportedSignatureAlgorithms;

		// Token: 0x04000669 RID: 1641
		protected readonly IList mCertificateAuthorities;
	}
}

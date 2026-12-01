using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000239 RID: 569
	public abstract class X509ExtensionBase : IX509Extension
	{
		// Token: 0x06000EC6 RID: 3782
		protected abstract X509Extensions GetX509Extensions();

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0005671C File Offset: 0x0005491C
		public virtual Asn1OctetString GetExtensionValue(DerObjectIdentifier oid)
		{
			X509Extensions x509Extensions = this.GetX509Extensions();
			if (x509Extensions != null)
			{
				X509Extension extension = x509Extensions.GetExtension(oid);
				if (extension != null)
				{
					return extension.Value;
				}
			}
			return null;
		}
	}
}

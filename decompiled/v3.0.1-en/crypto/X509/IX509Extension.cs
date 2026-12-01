using System;
using Org.BouncyCastle.Asn1;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000235 RID: 565
	public interface IX509Extension
	{
		// Token: 0x06000EAA RID: 3754
		Asn1OctetString GetExtensionValue(DerObjectIdentifier oid);
	}
}

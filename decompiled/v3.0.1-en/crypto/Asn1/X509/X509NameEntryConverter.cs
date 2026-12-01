using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x020000BD RID: 189
	public abstract class X509NameEntryConverter
	{
		// Token: 0x0600029F RID: 671
		public abstract Asn1Object GetConvertedValue(DerObjectIdentifier oid, string value);
	}
}

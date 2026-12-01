using System;
using Org.BouncyCastle.Asn1;

namespace Org.BouncyCastle.X509.Extension
{
	// Token: 0x02000234 RID: 564
	public class X509ExtensionUtilities
	{
		// Token: 0x06000EA9 RID: 3753 RVA: 0x00055CC4 File Offset: 0x00053EC4
		public static Asn1Object FromExtensionValue(Asn1OctetString extensionValue)
		{
			return Asn1Object.FromByteArray(extensionValue.GetOctets());
		}
	}
}

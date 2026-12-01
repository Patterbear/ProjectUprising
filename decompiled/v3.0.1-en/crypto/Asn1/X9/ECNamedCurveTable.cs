using System;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Asn1.TeleTrust;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020000C2 RID: 194
	public class ECNamedCurveTable
	{
		// Token: 0x060002B3 RID: 691 RVA: 0x0000DD30 File Offset: 0x0000BF30
		public static X9ECParameters GetByName(string name)
		{
			X9ECParameters byName = X962NamedCurves.GetByName(name);
			if (byName == null)
			{
				byName = SecNamedCurves.GetByName(name);
			}
			if (byName == null)
			{
				byName = TeleTrusTNamedCurves.GetByName(name);
			}
			if (byName == null)
			{
				byName = NistNamedCurves.GetByName(name);
			}
			return byName;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000DD6C File Offset: 0x0000BF6C
		public static X9ECParameters GetByOid(DerObjectIdentifier oid)
		{
			X9ECParameters byOid = X962NamedCurves.GetByOid(oid);
			if (byOid == null)
			{
				byOid = SecNamedCurves.GetByOid(oid);
			}
			if (byOid == null)
			{
				byOid = TeleTrusTNamedCurves.GetByOid(oid);
			}
			return byOid;
		}
	}
}

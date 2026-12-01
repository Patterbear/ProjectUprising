using System;
using System.Collections;
using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Nist
{
	// Token: 0x0200006F RID: 111
	public sealed class NistNamedCurves
	{
		// Token: 0x06000177 RID: 375 RVA: 0x00007268 File Offset: 0x00005468
		static NistNamedCurves()
		{
			NistNamedCurves.DefineCurve("B-571", SecObjectIdentifiers.SecT571r1);
			NistNamedCurves.DefineCurve("B-409", SecObjectIdentifiers.SecT409r1);
			NistNamedCurves.DefineCurve("B-283", SecObjectIdentifiers.SecT283r1);
			NistNamedCurves.DefineCurve("B-233", SecObjectIdentifiers.SecT233r1);
			NistNamedCurves.DefineCurve("B-163", SecObjectIdentifiers.SecT163r2);
			NistNamedCurves.DefineCurve("K-571", SecObjectIdentifiers.SecT571k1);
			NistNamedCurves.DefineCurve("K-409", SecObjectIdentifiers.SecT409k1);
			NistNamedCurves.DefineCurve("K-283", SecObjectIdentifiers.SecT283k1);
			NistNamedCurves.DefineCurve("K-233", SecObjectIdentifiers.SecT233k1);
			NistNamedCurves.DefineCurve("K-163", SecObjectIdentifiers.SecT163k1);
			NistNamedCurves.DefineCurve("P-521", SecObjectIdentifiers.SecP521r1);
			NistNamedCurves.DefineCurve("P-384", SecObjectIdentifiers.SecP384r1);
			NistNamedCurves.DefineCurve("P-256", SecObjectIdentifiers.SecP256r1);
			NistNamedCurves.DefineCurve("P-224", SecObjectIdentifiers.SecP224r1);
			NistNamedCurves.DefineCurve("P-192", SecObjectIdentifiers.SecP192r1);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000736C File Offset: 0x0000556C
		private static void DefineCurve(string name, DerObjectIdentifier oid)
		{
			NistNamedCurves.objIds.Add(name, oid);
			NistNamedCurves.names.Add(oid, name);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00007388 File Offset: 0x00005588
		public static X9ECParameters GetByName(string name)
		{
			DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)NistNamedCurves.objIds[Platform.ToUpperInvariant(name)];
			if (derObjectIdentifier != null)
			{
				return NistNamedCurves.GetByOid(derObjectIdentifier);
			}
			return null;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000073BC File Offset: 0x000055BC
		public static X9ECParameters GetByOid(DerObjectIdentifier oid)
		{
			return SecNamedCurves.GetByOid(oid);
		}

		// Token: 0x0400018F RID: 399
		private static readonly IDictionary objIds = Platform.CreateHashtable();

		// Token: 0x04000190 RID: 400
		private static readonly IDictionary names = Platform.CreateHashtable();
	}
}

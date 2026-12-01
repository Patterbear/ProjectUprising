using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Math.EC.Custom.Djb;
using Org.BouncyCastle.Math.EC.Custom.Sec;
using Org.BouncyCastle.Math.EC.Endo;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Crypto.EC
{
	// Token: 0x020000FF RID: 255
	public sealed class CustomNamedCurves
	{
		// Token: 0x060004A9 RID: 1193 RVA: 0x0001D514 File Offset: 0x0001B714
		static CustomNamedCurves()
		{
			CustomNamedCurves.DefineCurve("curve25519", CustomNamedCurves.Curve25519Holder.Instance);
			CustomNamedCurves.DefineCurve("secp192k1", SecObjectIdentifiers.SecP192k1, CustomNamedCurves.Secp192k1Holder.Instance);
			CustomNamedCurves.DefineCurve("secp192r1", SecObjectIdentifiers.SecP192r1, CustomNamedCurves.Secp192r1Holder.Instance);
			CustomNamedCurves.DefineCurve("secp224k1", SecObjectIdentifiers.SecP224k1, CustomNamedCurves.Secp224k1Holder.Instance);
			CustomNamedCurves.DefineCurve("secp224r1", SecObjectIdentifiers.SecP224r1, CustomNamedCurves.Secp224r1Holder.Instance);
			CustomNamedCurves.DefineCurve("secp256k1", SecObjectIdentifiers.SecP256k1, CustomNamedCurves.Secp256k1Holder.Instance);
			CustomNamedCurves.DefineCurve("secp256r1", SecObjectIdentifiers.SecP256r1, CustomNamedCurves.Secp256r1Holder.Instance);
			CustomNamedCurves.DefineCurve("secp384r1", SecObjectIdentifiers.SecP384r1, CustomNamedCurves.Secp384r1Holder.Instance);
			CustomNamedCurves.DefineCurve("secp521r1", SecObjectIdentifiers.SecP521r1, CustomNamedCurves.Secp521r1Holder.Instance);
			CustomNamedCurves.DefineCurveAlias("P-192", SecObjectIdentifiers.SecP192r1);
			CustomNamedCurves.DefineCurveAlias("P-224", SecObjectIdentifiers.SecP224r1);
			CustomNamedCurves.DefineCurveAlias("P-256", SecObjectIdentifiers.SecP256r1);
			CustomNamedCurves.DefineCurveAlias("P-384", SecObjectIdentifiers.SecP384r1);
			CustomNamedCurves.DefineCurveAlias("P-521", SecObjectIdentifiers.SecP521r1);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0001D644 File Offset: 0x0001B844
		private static ECCurve ConfigureCurve(ECCurve curve)
		{
			return curve;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0001D648 File Offset: 0x0001B848
		private static ECCurve ConfigureCurveGlv(ECCurve c, GlvTypeBParameters p)
		{
			return c.Configure().SetEndomorphism(new GlvTypeBEndomorphism(c, p)).Create();
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0001D664 File Offset: 0x0001B864
		private static void DefineCurve(string name, X9ECParametersHolder holder)
		{
			CustomNamedCurves.nameToCurve.Add(name, holder);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001D674 File Offset: 0x0001B874
		private static void DefineCurve(string name, DerObjectIdentifier oid, X9ECParametersHolder holder)
		{
			CustomNamedCurves.nameToCurve.Add(name, holder);
			CustomNamedCurves.nameToOid.Add(name, oid);
			CustomNamedCurves.oidToName.Add(oid, name);
			CustomNamedCurves.oidToCurve.Add(oid, holder);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001D6A8 File Offset: 0x0001B8A8
		private static void DefineCurveAlias(string alias, DerObjectIdentifier oid)
		{
			alias = Platform.ToLowerInvariant(alias);
			CustomNamedCurves.nameToOid.Add(alias, oid);
			CustomNamedCurves.nameToCurve.Add(alias, CustomNamedCurves.oidToCurve[oid]);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001D6D4 File Offset: 0x0001B8D4
		public static X9ECParameters GetByName(string name)
		{
			X9ECParametersHolder x9ECParametersHolder = (X9ECParametersHolder)CustomNamedCurves.nameToCurve[Platform.ToLowerInvariant(name)];
			return (x9ECParametersHolder != null) ? x9ECParametersHolder.Parameters : null;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001D70C File Offset: 0x0001B90C
		public static X9ECParameters GetByOid(DerObjectIdentifier oid)
		{
			X9ECParametersHolder x9ECParametersHolder = (X9ECParametersHolder)CustomNamedCurves.oidToCurve[oid];
			return (x9ECParametersHolder != null) ? x9ECParametersHolder.Parameters : null;
		}

		// Token: 0x040004F6 RID: 1270
		private static readonly IDictionary nameToCurve = Platform.CreateHashtable();

		// Token: 0x040004F7 RID: 1271
		private static readonly IDictionary nameToOid = Platform.CreateHashtable();

		// Token: 0x040004F8 RID: 1272
		private static readonly IDictionary oidToCurve = Platform.CreateHashtable();

		// Token: 0x040004F9 RID: 1273
		private static readonly IDictionary oidToName = Platform.CreateHashtable();

		// Token: 0x02000100 RID: 256
		internal class Curve25519Holder : X9ECParametersHolder
		{
			// Token: 0x060004B1 RID: 1201 RVA: 0x0001D73C File Offset: 0x0001B93C
			private Curve25519Holder()
			{
			}

			// Token: 0x060004B3 RID: 1203 RVA: 0x0001D750 File Offset: 0x0001B950
			protected override X9ECParameters CreateParameters()
			{
				byte[] seed = null;
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new Curve25519());
				ECPoint g = eccurve.DecodePoint(Hex.Decode("042AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAD245A20AE19A1B8A086B4E01EDD2C7748D14C923D4D7E6D7C61B229E9C5A27ECED3D9"));
				return new X9ECParameters(eccurve, g, eccurve.Order, eccurve.Cofactor, seed);
			}

			// Token: 0x040004FA RID: 1274
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.Curve25519Holder();
		}

		// Token: 0x02000101 RID: 257
		internal class Secp192k1Holder : X9ECParametersHolder
		{
			// Token: 0x060004B4 RID: 1204 RVA: 0x0001D790 File Offset: 0x0001B990
			private Secp192k1Holder()
			{
			}

			// Token: 0x060004B6 RID: 1206 RVA: 0x0001D7A4 File Offset: 0x0001B9A4
			protected override X9ECParameters CreateParameters()
			{
				byte[] seed = null;
				GlvTypeBParameters p = new GlvTypeBParameters(new BigInteger("bb85691939b869c1d087f601554b96b80cb4f55b35f433c2", 16), new BigInteger("3d84f26c12238d7b4f3d516613c1759033b1a5800175d0b1", 16), new BigInteger[]
				{
					new BigInteger("71169be7330b3038edb025f1", 16),
					new BigInteger("-b3fb3400dec5c4adceb8655c", 16)
				}, new BigInteger[]
				{
					new BigInteger("12511cfe811d0f4e6bc688b4d", 16),
					new BigInteger("71169be7330b3038edb025f1", 16)
				}, new BigInteger("71169be7330b3038edb025f1d0f9", 16), new BigInteger("b3fb3400dec5c4adceb8655d4c94", 16), 208);
				ECCurve eccurve = CustomNamedCurves.ConfigureCurveGlv(new SecP192K1Curve(), p);
				ECPoint g = eccurve.DecodePoint(Hex.Decode("04DB4FF10EC057E9AE26B07D0280B7F4341DA5D1B1EAE06C7D9B2F2F6D9C5628A7844163D015BE86344082AA88D95E2F9D"));
				return new X9ECParameters(eccurve, g, eccurve.Order, eccurve.Cofactor, seed);
			}

			// Token: 0x040004FB RID: 1275
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.Secp192k1Holder();
		}

		// Token: 0x02000102 RID: 258
		internal class Secp192r1Holder : X9ECParametersHolder
		{
			// Token: 0x060004B7 RID: 1207 RVA: 0x0001D868 File Offset: 0x0001BA68
			private Secp192r1Holder()
			{
			}

			// Token: 0x060004B9 RID: 1209 RVA: 0x0001D87C File Offset: 0x0001BA7C
			protected override X9ECParameters CreateParameters()
			{
				byte[] seed = Hex.Decode("3045AE6FC8422F64ED579528D38120EAE12196D5");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecP192R1Curve());
				ECPoint g = eccurve.DecodePoint(Hex.Decode("04188DA80EB03090F67CBF20EB43A18800F4FF0AFD82FF101207192B95FFC8DA78631011ED6B24CDD573F977A11E794811"));
				return new X9ECParameters(eccurve, g, eccurve.Order, eccurve.Cofactor, seed);
			}

			// Token: 0x040004FC RID: 1276
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.Secp192r1Holder();
		}

		// Token: 0x02000103 RID: 259
		internal class Secp224k1Holder : X9ECParametersHolder
		{
			// Token: 0x060004BA RID: 1210 RVA: 0x0001D8C4 File Offset: 0x0001BAC4
			private Secp224k1Holder()
			{
			}

			// Token: 0x060004BC RID: 1212 RVA: 0x0001D8D8 File Offset: 0x0001BAD8
			protected override X9ECParameters CreateParameters()
			{
				byte[] seed = null;
				GlvTypeBParameters p = new GlvTypeBParameters(new BigInteger("fe0e87005b4e83761908c5131d552a850b3f58b749c37cf5b84d6768", 16), new BigInteger("60dcd2104c4cbc0be6eeefc2bdd610739ec34e317f9b33046c9e4788", 16), new BigInteger[]
				{
					new BigInteger("6b8cf07d4ca75c88957d9d670591", 16),
					new BigInteger("-b8adf1378a6eb73409fa6c9c637d", 16)
				}, new BigInteger[]
				{
					new BigInteger("1243ae1b4d71613bc9f780a03690e", 16),
					new BigInteger("6b8cf07d4ca75c88957d9d670591", 16)
				}, new BigInteger("6b8cf07d4ca75c88957d9d67059037a4", 16), new BigInteger("b8adf1378a6eb73409fa6c9c637ba7f5", 16), 240);
				ECCurve eccurve = CustomNamedCurves.ConfigureCurveGlv(new SecP224K1Curve(), p);
				ECPoint g = eccurve.DecodePoint(Hex.Decode("04A1455B334DF099DF30FC28A169A467E9E47075A90F7E650EB6B7A45C7E089FED7FBA344282CAFBD6F7E319F7C0B0BD59E2CA4BDB556D61A5"));
				return new X9ECParameters(eccurve, g, eccurve.Order, eccurve.Cofactor, seed);
			}

			// Token: 0x040004FD RID: 1277
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.Secp224k1Holder();
		}

		// Token: 0x02000104 RID: 260
		internal class Secp224r1Holder : X9ECParametersHolder
		{
			// Token: 0x060004BD RID: 1213 RVA: 0x0001D99C File Offset: 0x0001BB9C
			private Secp224r1Holder()
			{
			}

			// Token: 0x060004BF RID: 1215 RVA: 0x0001D9B0 File Offset: 0x0001BBB0
			protected override X9ECParameters CreateParameters()
			{
				byte[] seed = Hex.Decode("BD71344799D5C7FCDC45B59FA3B9AB8F6A948BC5");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecP224R1Curve());
				ECPoint g = eccurve.DecodePoint(Hex.Decode("04B70E0CBD6BB4BF7F321390B94A03C1D356C21122343280D6115C1D21BD376388B5F723FB4C22DFE6CD4375A05A07476444D5819985007E34"));
				return new X9ECParameters(eccurve, g, eccurve.Order, eccurve.Cofactor, seed);
			}

			// Token: 0x040004FE RID: 1278
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.Secp224r1Holder();
		}

		// Token: 0x02000105 RID: 261
		internal class Secp256k1Holder : X9ECParametersHolder
		{
			// Token: 0x060004C0 RID: 1216 RVA: 0x0001D9F8 File Offset: 0x0001BBF8
			private Secp256k1Holder()
			{
			}

			// Token: 0x060004C2 RID: 1218 RVA: 0x0001DA0C File Offset: 0x0001BC0C
			protected override X9ECParameters CreateParameters()
			{
				byte[] seed = null;
				GlvTypeBParameters p = new GlvTypeBParameters(new BigInteger("7ae96a2b657c07106e64479eac3434e99cf0497512f58995c1396c28719501ee", 16), new BigInteger("5363ad4cc05c30e0a5261c028812645a122e22ea20816678df02967c1b23bd72", 16), new BigInteger[]
				{
					new BigInteger("3086d221a7d46bcde86c90e49284eb15", 16),
					new BigInteger("-e4437ed6010e88286f547fa90abfe4c3", 16)
				}, new BigInteger[]
				{
					new BigInteger("114ca50f7a8e2f3f657c1108d9d44cfd8", 16),
					new BigInteger("3086d221a7d46bcde86c90e49284eb15", 16)
				}, new BigInteger("3086d221a7d46bcde86c90e49284eb153dab", 16), new BigInteger("e4437ed6010e88286f547fa90abfe4c42212", 16), 272);
				ECCurve eccurve = CustomNamedCurves.ConfigureCurveGlv(new SecP256K1Curve(), p);
				ECPoint g = eccurve.DecodePoint(Hex.Decode("0479BE667EF9DCBBAC55A06295CE870B07029BFCDB2DCE28D959F2815B16F81798483ADA7726A3C4655DA4FBFC0E1108A8FD17B448A68554199C47D08FFB10D4B8"));
				return new X9ECParameters(eccurve, g, eccurve.Order, eccurve.Cofactor, seed);
			}

			// Token: 0x040004FF RID: 1279
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.Secp256k1Holder();
		}

		// Token: 0x02000106 RID: 262
		internal class Secp256r1Holder : X9ECParametersHolder
		{
			// Token: 0x060004C3 RID: 1219 RVA: 0x0001DAD0 File Offset: 0x0001BCD0
			private Secp256r1Holder()
			{
			}

			// Token: 0x060004C5 RID: 1221 RVA: 0x0001DAE4 File Offset: 0x0001BCE4
			protected override X9ECParameters CreateParameters()
			{
				byte[] seed = Hex.Decode("C49D360886E704936A6678E1139D26B7819F7E90");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecP256R1Curve());
				ECPoint g = eccurve.DecodePoint(Hex.Decode("046B17D1F2E12C4247F8BCE6E563A440F277037D812DEB33A0F4A13945D898C2964FE342E2FE1A7F9B8EE7EB4A7C0F9E162BCE33576B315ECECBB6406837BF51F5"));
				return new X9ECParameters(eccurve, g, eccurve.Order, eccurve.Cofactor, seed);
			}

			// Token: 0x04000500 RID: 1280
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.Secp256r1Holder();
		}

		// Token: 0x02000107 RID: 263
		internal class Secp384r1Holder : X9ECParametersHolder
		{
			// Token: 0x060004C6 RID: 1222 RVA: 0x0001DB2C File Offset: 0x0001BD2C
			private Secp384r1Holder()
			{
			}

			// Token: 0x060004C8 RID: 1224 RVA: 0x0001DB40 File Offset: 0x0001BD40
			protected override X9ECParameters CreateParameters()
			{
				byte[] seed = Hex.Decode("A335926AA319A27A1D00896A6773A4827ACDAC73");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecP384R1Curve());
				ECPoint g = eccurve.DecodePoint(Hex.Decode("04AA87CA22BE8B05378EB1C71EF320AD746E1D3B628BA79B9859F741E082542A385502F25DBF55296C3A545E3872760AB73617DE4A96262C6F5D9E98BF9292DC29F8F41DBD289A147CE9DA3113B5F0B8C00A60B1CE1D7E819D7A431D7C90EA0E5F"));
				return new X9ECParameters(eccurve, g, eccurve.Order, eccurve.Cofactor, seed);
			}

			// Token: 0x04000501 RID: 1281
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.Secp384r1Holder();
		}

		// Token: 0x02000108 RID: 264
		internal class Secp521r1Holder : X9ECParametersHolder
		{
			// Token: 0x060004C9 RID: 1225 RVA: 0x0001DB88 File Offset: 0x0001BD88
			private Secp521r1Holder()
			{
			}

			// Token: 0x060004CB RID: 1227 RVA: 0x0001DB9C File Offset: 0x0001BD9C
			protected override X9ECParameters CreateParameters()
			{
				byte[] seed = Hex.Decode("D09E8800291CB85396CC6717393284AAA0DA64BA");
				ECCurve eccurve = CustomNamedCurves.ConfigureCurve(new SecP521R1Curve());
				ECPoint g = eccurve.DecodePoint(Hex.Decode("0400C6858E06B70404E9CD9E3ECB662395B4429C648139053FB521F828AF606B4D3DBAA14B5E77EFE75928FE1DC127A2FFA8DE3348B3C1856A429BF97E7E31C2E5BD66011839296A789A3BC0045C8A5FB42C7D1BD998F54449579B446817AFBD17273E662C97EE72995EF42640C550B9013FAD0761353C7086A272C24088BE94769FD16650"));
				return new X9ECParameters(eccurve, g, eccurve.Order, eccurve.Cofactor, seed);
			}

			// Token: 0x04000502 RID: 1282
			internal static readonly X9ECParametersHolder Instance = new CustomNamedCurves.Secp521r1Holder();
		}
	}
}

using System;
using System.Collections;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Oiw;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Security
{
	// Token: 0x02000209 RID: 521
	public sealed class DigestUtilities
	{
		// Token: 0x06000DAF RID: 3503 RVA: 0x0004C464 File Offset: 0x0004A664
		static DigestUtilities()
		{
			((DigestUtilities.DigestAlgorithm)Enums.GetArbitraryValue(typeof(DigestUtilities.DigestAlgorithm))).ToString();
			DigestUtilities.algorithms[PkcsObjectIdentifiers.MD2.Id] = "MD2";
			DigestUtilities.algorithms[PkcsObjectIdentifiers.MD4.Id] = "MD4";
			DigestUtilities.algorithms[PkcsObjectIdentifiers.MD5.Id] = "MD5";
			DigestUtilities.algorithms["SHA1"] = "SHA-1";
			DigestUtilities.algorithms[OiwObjectIdentifiers.IdSha1.Id] = "SHA-1";
			DigestUtilities.algorithms["SHA224"] = "SHA-224";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha224.Id] = "SHA-224";
			DigestUtilities.algorithms["SHA256"] = "SHA-256";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha256.Id] = "SHA-256";
			DigestUtilities.algorithms["SHA384"] = "SHA-384";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha384.Id] = "SHA-384";
			DigestUtilities.algorithms["SHA512"] = "SHA-512";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha512.Id] = "SHA-512";
			DigestUtilities.algorithms["SHA512/224"] = "SHA-512/224";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha512_224.Id] = "SHA-512/224";
			DigestUtilities.algorithms["SHA512/256"] = "SHA-512/256";
			DigestUtilities.algorithms[NistObjectIdentifiers.IdSha512_256.Id] = "SHA-512/256";
			DigestUtilities.algorithms["RIPEMD-128"] = "RIPEMD128";
			DigestUtilities.algorithms[TeleTrusTObjectIdentifiers.RipeMD128.Id] = "RIPEMD128";
			DigestUtilities.algorithms["RIPEMD-160"] = "RIPEMD160";
			DigestUtilities.algorithms[TeleTrusTObjectIdentifiers.RipeMD160.Id] = "RIPEMD160";
			DigestUtilities.algorithms["RIPEMD-256"] = "RIPEMD256";
			DigestUtilities.algorithms[TeleTrusTObjectIdentifiers.RipeMD256.Id] = "RIPEMD256";
			DigestUtilities.algorithms["RIPEMD-320"] = "RIPEMD320";
			DigestUtilities.algorithms[CryptoProObjectIdentifiers.GostR3411.Id] = "GOST3411";
			DigestUtilities.oids["MD2"] = PkcsObjectIdentifiers.MD2;
			DigestUtilities.oids["MD4"] = PkcsObjectIdentifiers.MD4;
			DigestUtilities.oids["MD5"] = PkcsObjectIdentifiers.MD5;
			DigestUtilities.oids["SHA-1"] = OiwObjectIdentifiers.IdSha1;
			DigestUtilities.oids["SHA-224"] = NistObjectIdentifiers.IdSha224;
			DigestUtilities.oids["SHA-256"] = NistObjectIdentifiers.IdSha256;
			DigestUtilities.oids["SHA-384"] = NistObjectIdentifiers.IdSha384;
			DigestUtilities.oids["SHA-512"] = NistObjectIdentifiers.IdSha512;
			DigestUtilities.oids["SHA-512/224"] = NistObjectIdentifiers.IdSha512_224;
			DigestUtilities.oids["SHA-512/256"] = NistObjectIdentifiers.IdSha512_256;
			DigestUtilities.oids["RIPEMD128"] = TeleTrusTObjectIdentifiers.RipeMD128;
			DigestUtilities.oids["RIPEMD160"] = TeleTrusTObjectIdentifiers.RipeMD160;
			DigestUtilities.oids["RIPEMD256"] = TeleTrusTObjectIdentifiers.RipeMD256;
			DigestUtilities.oids["GOST3411"] = CryptoProObjectIdentifiers.GostR3411;
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x0004C7F8 File Offset: 0x0004A9F8
		public static IDigest GetDigest(string algorithm)
		{
			string text = Platform.ToUpperInvariant(algorithm);
			string text2 = (string)DigestUtilities.algorithms[text];
			if (text2 == null)
			{
				text2 = text;
			}
			try
			{
				switch ((DigestUtilities.DigestAlgorithm)Enums.GetEnumValue(typeof(DigestUtilities.DigestAlgorithm), text2))
				{
				case DigestUtilities.DigestAlgorithm.GOST3411:
					return new Gost3411Digest();
				case DigestUtilities.DigestAlgorithm.MD2:
					return new MD2Digest();
				case DigestUtilities.DigestAlgorithm.MD4:
					return new MD4Digest();
				case DigestUtilities.DigestAlgorithm.MD5:
					return new MD5Digest();
				case DigestUtilities.DigestAlgorithm.RIPEMD128:
					return new RipeMD128Digest();
				case DigestUtilities.DigestAlgorithm.RIPEMD160:
					return new RipeMD160Digest();
				case DigestUtilities.DigestAlgorithm.RIPEMD256:
					return new RipeMD256Digest();
				case DigestUtilities.DigestAlgorithm.RIPEMD320:
					return new RipeMD320Digest();
				case DigestUtilities.DigestAlgorithm.SHA_1:
					return new Sha1Digest();
				case DigestUtilities.DigestAlgorithm.SHA_224:
					return new Sha224Digest();
				case DigestUtilities.DigestAlgorithm.SHA_256:
					return new Sha256Digest();
				case DigestUtilities.DigestAlgorithm.SHA_384:
					return new Sha384Digest();
				case DigestUtilities.DigestAlgorithm.SHA_512:
					return new Sha512Digest();
				case DigestUtilities.DigestAlgorithm.SHA_512_224:
					return new Sha512tDigest(224);
				case DigestUtilities.DigestAlgorithm.SHA_512_256:
					return new Sha512tDigest(256);
				case DigestUtilities.DigestAlgorithm.SHA3_224:
					return new Sha3Digest(224);
				case DigestUtilities.DigestAlgorithm.SHA3_256:
					return new Sha3Digest(256);
				case DigestUtilities.DigestAlgorithm.SHA3_384:
					return new Sha3Digest(384);
				case DigestUtilities.DigestAlgorithm.SHA3_512:
					return new Sha3Digest(512);
				case DigestUtilities.DigestAlgorithm.TIGER:
					return new TigerDigest();
				case DigestUtilities.DigestAlgorithm.WHIRLPOOL:
					return new WhirlpoolDigest();
				}
			}
			catch (ArgumentException)
			{
			}
			throw new SecurityUtilityException("Digest " + text2 + " not recognised.");
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x0004C9F8 File Offset: 0x0004ABF8
		public static byte[] DoFinal(IDigest digest)
		{
			byte[] array = new byte[digest.GetDigestSize()];
			digest.DoFinal(array, 0);
			return array;
		}

		// Token: 0x0400095E RID: 2398
		private static readonly IDictionary algorithms = Platform.CreateHashtable();

		// Token: 0x0400095F RID: 2399
		private static readonly IDictionary oids = Platform.CreateHashtable();

		// Token: 0x0200020A RID: 522
		private enum DigestAlgorithm
		{
			// Token: 0x04000961 RID: 2401
			GOST3411,
			// Token: 0x04000962 RID: 2402
			MD2,
			// Token: 0x04000963 RID: 2403
			MD4,
			// Token: 0x04000964 RID: 2404
			MD5,
			// Token: 0x04000965 RID: 2405
			RIPEMD128,
			// Token: 0x04000966 RID: 2406
			RIPEMD160,
			// Token: 0x04000967 RID: 2407
			RIPEMD256,
			// Token: 0x04000968 RID: 2408
			RIPEMD320,
			// Token: 0x04000969 RID: 2409
			SHA_1,
			// Token: 0x0400096A RID: 2410
			SHA_224,
			// Token: 0x0400096B RID: 2411
			SHA_256,
			// Token: 0x0400096C RID: 2412
			SHA_384,
			// Token: 0x0400096D RID: 2413
			SHA_512,
			// Token: 0x0400096E RID: 2414
			SHA_512_224,
			// Token: 0x0400096F RID: 2415
			SHA_512_256,
			// Token: 0x04000970 RID: 2416
			SHA3_224,
			// Token: 0x04000971 RID: 2417
			SHA3_256,
			// Token: 0x04000972 RID: 2418
			SHA3_384,
			// Token: 0x04000973 RID: 2419
			SHA3_512,
			// Token: 0x04000974 RID: 2420
			TIGER,
			// Token: 0x04000975 RID: 2421
			WHIRLPOOL
		}
	}
}

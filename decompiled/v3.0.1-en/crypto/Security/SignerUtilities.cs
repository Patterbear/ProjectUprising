using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.CryptoPro;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Security
{
	// Token: 0x02000213 RID: 531
	public sealed class SignerUtilities
	{
		// Token: 0x06000DD5 RID: 3541 RVA: 0x0004D69C File Offset: 0x0004B89C
		static SignerUtilities()
		{
			SignerUtilities.algorithms["MD2WITHRSA"] = "MD2withRSA";
			SignerUtilities.algorithms["MD2WITHRSAENCRYPTION"] = "MD2withRSA";
			SignerUtilities.algorithms[PkcsObjectIdentifiers.MD2WithRsaEncryption.Id] = "MD2withRSA";
			SignerUtilities.algorithms["MD4WITHRSA"] = "MD4withRSA";
			SignerUtilities.algorithms["MD4WITHRSAENCRYPTION"] = "MD4withRSA";
			SignerUtilities.algorithms[PkcsObjectIdentifiers.MD4WithRsaEncryption.Id] = "MD4withRSA";
			SignerUtilities.algorithms["MD5WITHRSA"] = "MD5withRSA";
			SignerUtilities.algorithms["MD5WITHRSAENCRYPTION"] = "MD5withRSA";
			SignerUtilities.algorithms[PkcsObjectIdentifiers.MD5WithRsaEncryption.Id] = "MD5withRSA";
			SignerUtilities.algorithms["SHA1WITHRSA"] = "SHA-1withRSA";
			SignerUtilities.algorithms["SHA1WITHRSAENCRYPTION"] = "SHA-1withRSA";
			SignerUtilities.algorithms[PkcsObjectIdentifiers.Sha1WithRsaEncryption.Id] = "SHA-1withRSA";
			SignerUtilities.algorithms["SHA-1WITHRSA"] = "SHA-1withRSA";
			SignerUtilities.algorithms["SHA224WITHRSA"] = "SHA-224withRSA";
			SignerUtilities.algorithms["SHA224WITHRSAENCRYPTION"] = "SHA-224withRSA";
			SignerUtilities.algorithms[PkcsObjectIdentifiers.Sha224WithRsaEncryption.Id] = "SHA-224withRSA";
			SignerUtilities.algorithms["SHA-224WITHRSA"] = "SHA-224withRSA";
			SignerUtilities.algorithms["SHA256WITHRSA"] = "SHA-256withRSA";
			SignerUtilities.algorithms["SHA256WITHRSAENCRYPTION"] = "SHA-256withRSA";
			SignerUtilities.algorithms[PkcsObjectIdentifiers.Sha256WithRsaEncryption.Id] = "SHA-256withRSA";
			SignerUtilities.algorithms["SHA-256WITHRSA"] = "SHA-256withRSA";
			SignerUtilities.algorithms["SHA384WITHRSA"] = "SHA-384withRSA";
			SignerUtilities.algorithms["SHA384WITHRSAENCRYPTION"] = "SHA-384withRSA";
			SignerUtilities.algorithms[PkcsObjectIdentifiers.Sha384WithRsaEncryption.Id] = "SHA-384withRSA";
			SignerUtilities.algorithms["SHA-384WITHRSA"] = "SHA-384withRSA";
			SignerUtilities.algorithms["SHA512WITHRSA"] = "SHA-512withRSA";
			SignerUtilities.algorithms["SHA512WITHRSAENCRYPTION"] = "SHA-512withRSA";
			SignerUtilities.algorithms[PkcsObjectIdentifiers.Sha512WithRsaEncryption.Id] = "SHA-512withRSA";
			SignerUtilities.algorithms["SHA-512WITHRSA"] = "SHA-512withRSA";
			SignerUtilities.algorithms["PSSWITHRSA"] = "PSSwithRSA";
			SignerUtilities.algorithms["RSASSA-PSS"] = "PSSwithRSA";
			SignerUtilities.algorithms[PkcsObjectIdentifiers.IdRsassaPss.Id] = "PSSwithRSA";
			SignerUtilities.algorithms["RSAPSS"] = "PSSwithRSA";
			SignerUtilities.algorithms["SHA1WITHRSAANDMGF1"] = "SHA-1withRSAandMGF1";
			SignerUtilities.algorithms["SHA-1WITHRSAANDMGF1"] = "SHA-1withRSAandMGF1";
			SignerUtilities.algorithms["SHA1WITHRSA/PSS"] = "SHA-1withRSAandMGF1";
			SignerUtilities.algorithms["SHA-1WITHRSA/PSS"] = "SHA-1withRSAandMGF1";
			SignerUtilities.algorithms["SHA224WITHRSAANDMGF1"] = "SHA-224withRSAandMGF1";
			SignerUtilities.algorithms["SHA-224WITHRSAANDMGF1"] = "SHA-224withRSAandMGF1";
			SignerUtilities.algorithms["SHA224WITHRSA/PSS"] = "SHA-224withRSAandMGF1";
			SignerUtilities.algorithms["SHA-224WITHRSA/PSS"] = "SHA-224withRSAandMGF1";
			SignerUtilities.algorithms["SHA256WITHRSAANDMGF1"] = "SHA-256withRSAandMGF1";
			SignerUtilities.algorithms["SHA-256WITHRSAANDMGF1"] = "SHA-256withRSAandMGF1";
			SignerUtilities.algorithms["SHA256WITHRSA/PSS"] = "SHA-256withRSAandMGF1";
			SignerUtilities.algorithms["SHA-256WITHRSA/PSS"] = "SHA-256withRSAandMGF1";
			SignerUtilities.algorithms["SHA384WITHRSAANDMGF1"] = "SHA-384withRSAandMGF1";
			SignerUtilities.algorithms["SHA-384WITHRSAANDMGF1"] = "SHA-384withRSAandMGF1";
			SignerUtilities.algorithms["SHA384WITHRSA/PSS"] = "SHA-384withRSAandMGF1";
			SignerUtilities.algorithms["SHA-384WITHRSA/PSS"] = "SHA-384withRSAandMGF1";
			SignerUtilities.algorithms["SHA512WITHRSAANDMGF1"] = "SHA-512withRSAandMGF1";
			SignerUtilities.algorithms["SHA-512WITHRSAANDMGF1"] = "SHA-512withRSAandMGF1";
			SignerUtilities.algorithms["SHA512WITHRSA/PSS"] = "SHA-512withRSAandMGF1";
			SignerUtilities.algorithms["SHA-512WITHRSA/PSS"] = "SHA-512withRSAandMGF1";
			SignerUtilities.algorithms["RIPEMD128WITHRSA"] = "RIPEMD128withRSA";
			SignerUtilities.algorithms["RIPEMD128WITHRSAENCRYPTION"] = "RIPEMD128withRSA";
			SignerUtilities.algorithms[TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD128.Id] = "RIPEMD128withRSA";
			SignerUtilities.algorithms["RIPEMD160WITHRSA"] = "RIPEMD160withRSA";
			SignerUtilities.algorithms["RIPEMD160WITHRSAENCRYPTION"] = "RIPEMD160withRSA";
			SignerUtilities.algorithms[TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD160.Id] = "RIPEMD160withRSA";
			SignerUtilities.algorithms["RIPEMD256WITHRSA"] = "RIPEMD256withRSA";
			SignerUtilities.algorithms["RIPEMD256WITHRSAENCRYPTION"] = "RIPEMD256withRSA";
			SignerUtilities.algorithms[TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD256.Id] = "RIPEMD256withRSA";
			SignerUtilities.algorithms["NONEWITHRSA"] = "RSA";
			SignerUtilities.algorithms["RSAWITHNONE"] = "RSA";
			SignerUtilities.algorithms["RAWRSA"] = "RSA";
			SignerUtilities.algorithms["RAWRSAPSS"] = "RAWRSASSA-PSS";
			SignerUtilities.algorithms["NONEWITHRSAPSS"] = "RAWRSASSA-PSS";
			SignerUtilities.algorithms["NONEWITHRSASSA-PSS"] = "RAWRSASSA-PSS";
			SignerUtilities.algorithms["NONEWITHDSA"] = "NONEwithDSA";
			SignerUtilities.algorithms["DSAWITHNONE"] = "NONEwithDSA";
			SignerUtilities.algorithms["RAWDSA"] = "NONEwithDSA";
			SignerUtilities.algorithms["DSA"] = "SHA-1withDSA";
			SignerUtilities.algorithms["DSAWITHSHA1"] = "SHA-1withDSA";
			SignerUtilities.algorithms["DSAWITHSHA-1"] = "SHA-1withDSA";
			SignerUtilities.algorithms["SHA/DSA"] = "SHA-1withDSA";
			SignerUtilities.algorithms["SHA1/DSA"] = "SHA-1withDSA";
			SignerUtilities.algorithms["SHA-1/DSA"] = "SHA-1withDSA";
			SignerUtilities.algorithms["SHA1WITHDSA"] = "SHA-1withDSA";
			SignerUtilities.algorithms["SHA-1WITHDSA"] = "SHA-1withDSA";
			SignerUtilities.algorithms[X9ObjectIdentifiers.IdDsaWithSha1.Id] = "SHA-1withDSA";
			SignerUtilities.algorithms["DSAWITHSHA224"] = "SHA-224withDSA";
			SignerUtilities.algorithms["DSAWITHSHA-224"] = "SHA-224withDSA";
			SignerUtilities.algorithms["SHA224/DSA"] = "SHA-224withDSA";
			SignerUtilities.algorithms["SHA-224/DSA"] = "SHA-224withDSA";
			SignerUtilities.algorithms["SHA224WITHDSA"] = "SHA-224withDSA";
			SignerUtilities.algorithms["SHA-224WITHDSA"] = "SHA-224withDSA";
			SignerUtilities.algorithms[NistObjectIdentifiers.DsaWithSha224.Id] = "SHA-224withDSA";
			SignerUtilities.algorithms["DSAWITHSHA256"] = "SHA-256withDSA";
			SignerUtilities.algorithms["DSAWITHSHA-256"] = "SHA-256withDSA";
			SignerUtilities.algorithms["SHA256/DSA"] = "SHA-256withDSA";
			SignerUtilities.algorithms["SHA-256/DSA"] = "SHA-256withDSA";
			SignerUtilities.algorithms["SHA256WITHDSA"] = "SHA-256withDSA";
			SignerUtilities.algorithms["SHA-256WITHDSA"] = "SHA-256withDSA";
			SignerUtilities.algorithms[NistObjectIdentifiers.DsaWithSha256.Id] = "SHA-256withDSA";
			SignerUtilities.algorithms["DSAWITHSHA384"] = "SHA-384withDSA";
			SignerUtilities.algorithms["DSAWITHSHA-384"] = "SHA-384withDSA";
			SignerUtilities.algorithms["SHA384/DSA"] = "SHA-384withDSA";
			SignerUtilities.algorithms["SHA-384/DSA"] = "SHA-384withDSA";
			SignerUtilities.algorithms["SHA384WITHDSA"] = "SHA-384withDSA";
			SignerUtilities.algorithms["SHA-384WITHDSA"] = "SHA-384withDSA";
			SignerUtilities.algorithms[NistObjectIdentifiers.DsaWithSha384.Id] = "SHA-384withDSA";
			SignerUtilities.algorithms["DSAWITHSHA512"] = "SHA-512withDSA";
			SignerUtilities.algorithms["DSAWITHSHA-512"] = "SHA-512withDSA";
			SignerUtilities.algorithms["SHA512/DSA"] = "SHA-512withDSA";
			SignerUtilities.algorithms["SHA-512/DSA"] = "SHA-512withDSA";
			SignerUtilities.algorithms["SHA512WITHDSA"] = "SHA-512withDSA";
			SignerUtilities.algorithms["SHA-512WITHDSA"] = "SHA-512withDSA";
			SignerUtilities.algorithms[NistObjectIdentifiers.DsaWithSha512.Id] = "SHA-512withDSA";
			SignerUtilities.algorithms["NONEWITHECDSA"] = "NONEwithECDSA";
			SignerUtilities.algorithms["ECDSAWITHNONE"] = "NONEwithECDSA";
			SignerUtilities.algorithms["ECDSA"] = "SHA-1withECDSA";
			SignerUtilities.algorithms["SHA1/ECDSA"] = "SHA-1withECDSA";
			SignerUtilities.algorithms["SHA-1/ECDSA"] = "SHA-1withECDSA";
			SignerUtilities.algorithms["ECDSAWITHSHA1"] = "SHA-1withECDSA";
			SignerUtilities.algorithms["ECDSAWITHSHA-1"] = "SHA-1withECDSA";
			SignerUtilities.algorithms["SHA1WITHECDSA"] = "SHA-1withECDSA";
			SignerUtilities.algorithms["SHA-1WITHECDSA"] = "SHA-1withECDSA";
			SignerUtilities.algorithms[X9ObjectIdentifiers.ECDsaWithSha1.Id] = "SHA-1withECDSA";
			SignerUtilities.algorithms[TeleTrusTObjectIdentifiers.ECSignWithSha1.Id] = "SHA-1withECDSA";
			SignerUtilities.algorithms["SHA224/ECDSA"] = "SHA-224withECDSA";
			SignerUtilities.algorithms["SHA-224/ECDSA"] = "SHA-224withECDSA";
			SignerUtilities.algorithms["ECDSAWITHSHA224"] = "SHA-224withECDSA";
			SignerUtilities.algorithms["ECDSAWITHSHA-224"] = "SHA-224withECDSA";
			SignerUtilities.algorithms["SHA224WITHECDSA"] = "SHA-224withECDSA";
			SignerUtilities.algorithms["SHA-224WITHECDSA"] = "SHA-224withECDSA";
			SignerUtilities.algorithms[X9ObjectIdentifiers.ECDsaWithSha224.Id] = "SHA-224withECDSA";
			SignerUtilities.algorithms["SHA256/ECDSA"] = "SHA-256withECDSA";
			SignerUtilities.algorithms["SHA-256/ECDSA"] = "SHA-256withECDSA";
			SignerUtilities.algorithms["ECDSAWITHSHA256"] = "SHA-256withECDSA";
			SignerUtilities.algorithms["ECDSAWITHSHA-256"] = "SHA-256withECDSA";
			SignerUtilities.algorithms["SHA256WITHECDSA"] = "SHA-256withECDSA";
			SignerUtilities.algorithms["SHA-256WITHECDSA"] = "SHA-256withECDSA";
			SignerUtilities.algorithms[X9ObjectIdentifiers.ECDsaWithSha256.Id] = "SHA-256withECDSA";
			SignerUtilities.algorithms["SHA384/ECDSA"] = "SHA-384withECDSA";
			SignerUtilities.algorithms["SHA-384/ECDSA"] = "SHA-384withECDSA";
			SignerUtilities.algorithms["ECDSAWITHSHA384"] = "SHA-384withECDSA";
			SignerUtilities.algorithms["ECDSAWITHSHA-384"] = "SHA-384withECDSA";
			SignerUtilities.algorithms["SHA384WITHECDSA"] = "SHA-384withECDSA";
			SignerUtilities.algorithms["SHA-384WITHECDSA"] = "SHA-384withECDSA";
			SignerUtilities.algorithms[X9ObjectIdentifiers.ECDsaWithSha384.Id] = "SHA-384withECDSA";
			SignerUtilities.algorithms["SHA512/ECDSA"] = "SHA-512withECDSA";
			SignerUtilities.algorithms["SHA-512/ECDSA"] = "SHA-512withECDSA";
			SignerUtilities.algorithms["ECDSAWITHSHA512"] = "SHA-512withECDSA";
			SignerUtilities.algorithms["ECDSAWITHSHA-512"] = "SHA-512withECDSA";
			SignerUtilities.algorithms["SHA512WITHECDSA"] = "SHA-512withECDSA";
			SignerUtilities.algorithms["SHA-512WITHECDSA"] = "SHA-512withECDSA";
			SignerUtilities.algorithms[X9ObjectIdentifiers.ECDsaWithSha512.Id] = "SHA-512withECDSA";
			SignerUtilities.algorithms["RIPEMD160/ECDSA"] = "RIPEMD160withECDSA";
			SignerUtilities.algorithms["ECDSAWITHRIPEMD160"] = "RIPEMD160withECDSA";
			SignerUtilities.algorithms["RIPEMD160WITHECDSA"] = "RIPEMD160withECDSA";
			SignerUtilities.algorithms[TeleTrusTObjectIdentifiers.ECSignWithRipeMD160.Id] = "RIPEMD160withECDSA";
			SignerUtilities.algorithms["GOST-3410"] = "GOST3410";
			SignerUtilities.algorithms["GOST-3410-94"] = "GOST3410";
			SignerUtilities.algorithms["GOST3411WITHGOST3410"] = "GOST3410";
			SignerUtilities.algorithms[CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x94.Id] = "GOST3410";
			SignerUtilities.algorithms["ECGOST-3410"] = "ECGOST3410";
			SignerUtilities.algorithms["ECGOST-3410-2001"] = "ECGOST3410";
			SignerUtilities.algorithms["GOST3411WITHECGOST3410"] = "ECGOST3410";
			SignerUtilities.algorithms[CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x2001.Id] = "ECGOST3410";
			SignerUtilities.oids["MD2withRSA"] = PkcsObjectIdentifiers.MD2WithRsaEncryption;
			SignerUtilities.oids["MD4withRSA"] = PkcsObjectIdentifiers.MD4WithRsaEncryption;
			SignerUtilities.oids["MD5withRSA"] = PkcsObjectIdentifiers.MD5WithRsaEncryption;
			SignerUtilities.oids["SHA-1withRSA"] = PkcsObjectIdentifiers.Sha1WithRsaEncryption;
			SignerUtilities.oids["SHA-224withRSA"] = PkcsObjectIdentifiers.Sha224WithRsaEncryption;
			SignerUtilities.oids["SHA-256withRSA"] = PkcsObjectIdentifiers.Sha256WithRsaEncryption;
			SignerUtilities.oids["SHA-384withRSA"] = PkcsObjectIdentifiers.Sha384WithRsaEncryption;
			SignerUtilities.oids["SHA-512withRSA"] = PkcsObjectIdentifiers.Sha512WithRsaEncryption;
			SignerUtilities.oids["PSSwithRSA"] = PkcsObjectIdentifiers.IdRsassaPss;
			SignerUtilities.oids["SHA-1withRSAandMGF1"] = PkcsObjectIdentifiers.IdRsassaPss;
			SignerUtilities.oids["SHA-224withRSAandMGF1"] = PkcsObjectIdentifiers.IdRsassaPss;
			SignerUtilities.oids["SHA-256withRSAandMGF1"] = PkcsObjectIdentifiers.IdRsassaPss;
			SignerUtilities.oids["SHA-384withRSAandMGF1"] = PkcsObjectIdentifiers.IdRsassaPss;
			SignerUtilities.oids["SHA-512withRSAandMGF1"] = PkcsObjectIdentifiers.IdRsassaPss;
			SignerUtilities.oids["RIPEMD128withRSA"] = TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD128;
			SignerUtilities.oids["RIPEMD160withRSA"] = TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD160;
			SignerUtilities.oids["RIPEMD256withRSA"] = TeleTrusTObjectIdentifiers.RsaSignatureWithRipeMD256;
			SignerUtilities.oids["SHA-1withDSA"] = X9ObjectIdentifiers.IdDsaWithSha1;
			SignerUtilities.oids["SHA-1withECDSA"] = X9ObjectIdentifiers.ECDsaWithSha1;
			SignerUtilities.oids["SHA-224withECDSA"] = X9ObjectIdentifiers.ECDsaWithSha224;
			SignerUtilities.oids["SHA-256withECDSA"] = X9ObjectIdentifiers.ECDsaWithSha256;
			SignerUtilities.oids["SHA-384withECDSA"] = X9ObjectIdentifiers.ECDsaWithSha384;
			SignerUtilities.oids["SHA-512withECDSA"] = X9ObjectIdentifiers.ECDsaWithSha512;
			SignerUtilities.oids["GOST3410"] = CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x94;
			SignerUtilities.oids["ECGOST3410"] = CryptoProObjectIdentifiers.GostR3411x94WithGostR3410x2001;
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0004E5A0 File Offset: 0x0004C7A0
		public static string GetEncodingName(DerObjectIdentifier oid)
		{
			return (string)SignerUtilities.algorithms[oid.Id];
		}

		// Token: 0x0400097B RID: 2427
		internal static readonly IDictionary algorithms = Platform.CreateHashtable();

		// Token: 0x0400097C RID: 2428
		internal static readonly IDictionary oids = Platform.CreateHashtable();
	}
}

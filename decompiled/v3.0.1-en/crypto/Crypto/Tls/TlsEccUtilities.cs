using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto.Agreement;
using Org.BouncyCastle.Crypto.EC;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000193 RID: 403
	public abstract class TlsEccUtilities
	{
		// Token: 0x0600082B RID: 2091 RVA: 0x0002D6D0 File Offset: 0x0002B8D0
		public static void AddSupportedEllipticCurvesExtension(IDictionary extensions, int[] namedCurves)
		{
			extensions[10] = TlsEccUtilities.CreateSupportedEllipticCurvesExtension(namedCurves);
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0002D6E8 File Offset: 0x0002B8E8
		public static void AddSupportedPointFormatsExtension(IDictionary extensions, byte[] ecPointFormats)
		{
			extensions[11] = TlsEccUtilities.CreateSupportedPointFormatsExtension(ecPointFormats);
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0002D700 File Offset: 0x0002B900
		public static byte[] GetSupportedPointFormatsExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 11);
			return (extensionData != null) ? TlsEccUtilities.ReadSupportedPointFormatsExtension(extensionData) : null;
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0002D728 File Offset: 0x0002B928
		public static byte[] CreateSupportedEllipticCurvesExtension(int[] namedCurves)
		{
			if (namedCurves == null || namedCurves.Length < 1)
			{
				throw new TlsFatalAlert(80);
			}
			return TlsUtilities.EncodeUint16ArrayWithUint16Length(namedCurves);
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0002D748 File Offset: 0x0002B948
		public static byte[] CreateSupportedPointFormatsExtension(byte[] ecPointFormats)
		{
			if (ecPointFormats == null || !Arrays.Contains(ecPointFormats, 0))
			{
				ecPointFormats = Arrays.Append(ecPointFormats, 0);
			}
			return TlsUtilities.EncodeUint8ArrayWithUint8Length(ecPointFormats);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0002D76C File Offset: 0x0002B96C
		public static int[] ReadSupportedEllipticCurvesExtension(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			MemoryStream memoryStream = new MemoryStream(extensionData, false);
			int num = TlsUtilities.ReadUint16(memoryStream);
			if (num < 2 || (num & 1) != 0)
			{
				throw new TlsFatalAlert(50);
			}
			int[] result = TlsUtilities.ReadUint16Array(num / 2, memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			return result;
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0002D7C4 File Offset: 0x0002B9C4
		public static byte[] ReadSupportedPointFormatsExtension(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			MemoryStream memoryStream = new MemoryStream(extensionData, false);
			byte b = TlsUtilities.ReadUint8(memoryStream);
			if (b < 1)
			{
				throw new TlsFatalAlert(50);
			}
			byte[] array = TlsUtilities.ReadUint8Array((int)b, memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			if (!Arrays.Contains(array, 0))
			{
				throw new TlsFatalAlert(47);
			}
			return array;
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0002D824 File Offset: 0x0002BA24
		public static string GetNameOfNamedCurve(int namedCurve)
		{
			return (!TlsEccUtilities.IsSupportedNamedCurve(namedCurve)) ? null : TlsEccUtilities.CurveNames[namedCurve - 1];
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0002D840 File Offset: 0x0002BA40
		public static ECDomainParameters GetParametersForNamedCurve(int namedCurve)
		{
			string nameOfNamedCurve = TlsEccUtilities.GetNameOfNamedCurve(namedCurve);
			if (nameOfNamedCurve == null)
			{
				return null;
			}
			X9ECParameters byName = CustomNamedCurves.GetByName(nameOfNamedCurve);
			if (byName == null)
			{
				byName = ECNamedCurveTable.GetByName(nameOfNamedCurve);
				if (byName == null)
				{
					return null;
				}
			}
			return new ECDomainParameters(byName.Curve, byName.G, byName.N, byName.H, byName.GetSeed());
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0002D89C File Offset: 0x0002BA9C
		public static bool ContainsEccCipherSuites(int[] cipherSuites)
		{
			for (int i = 0; i < cipherSuites.Length; i++)
			{
				if (TlsEccUtilities.IsEccCipherSuite(cipherSuites[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0002D8D0 File Offset: 0x0002BAD0
		public static bool IsEccCipherSuite(int cipherSuite)
		{
			switch (cipherSuite)
			{
			case 49153:
			case 49154:
			case 49155:
			case 49156:
			case 49157:
			case 49158:
			case 49159:
			case 49160:
			case 49161:
			case 49162:
			case 49163:
			case 49164:
			case 49165:
			case 49166:
			case 49167:
			case 49168:
			case 49169:
			case 49170:
			case 49171:
			case 49172:
			case 49173:
			case 49174:
			case 49175:
			case 49176:
			case 49177:
			case 49187:
			case 49188:
			case 49189:
			case 49190:
			case 49191:
			case 49192:
			case 49193:
			case 49194:
			case 49195:
			case 49196:
			case 49197:
			case 49198:
			case 49199:
			case 49200:
			case 49201:
			case 49202:
			case 49203:
			case 49204:
			case 49205:
			case 49206:
			case 49207:
			case 49208:
			case 49209:
			case 49210:
			case 49211:
				break;
			default:
				switch (cipherSuite)
				{
				case 49266:
				case 49267:
				case 49268:
				case 49269:
				case 49270:
				case 49271:
				case 49272:
				case 49273:
				case 49286:
				case 49287:
				case 49288:
				case 49289:
				case 49290:
				case 49291:
				case 49292:
				case 49293:
					break;
				default:
					switch (cipherSuite)
					{
					case 58386:
					case 58387:
					case 58388:
					case 58389:
					case 58392:
					case 58393:
						break;
					default:
						switch (cipherSuite)
						{
						case 49324:
						case 49325:
						case 49326:
						case 49327:
							break;
						default:
							if (cipherSuite != 49306 && cipherSuite != 49307 && cipherSuite != 52243 && cipherSuite != 52244)
							{
								return false;
							}
							break;
						}
						break;
					}
					break;
				}
				break;
			}
			return true;
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0002DAD0 File Offset: 0x0002BCD0
		public static bool IsSupportedNamedCurve(int namedCurve)
		{
			return namedCurve > 0 && namedCurve <= TlsEccUtilities.CurveNames.Length;
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0002DAEC File Offset: 0x0002BCEC
		public static bool IsCompressionPreferred(byte[] ecPointFormats, byte compressionFormat)
		{
			if (ecPointFormats == null)
			{
				return false;
			}
			foreach (byte b in ecPointFormats)
			{
				if (b == 0)
				{
					return false;
				}
				if (b == compressionFormat)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0002DB2C File Offset: 0x0002BD2C
		public static byte[] SerializeECPoint(byte[] ecPointFormats, ECPoint point)
		{
			ECCurve curve = point.Curve;
			bool compressed = false;
			if (ECAlgorithms.IsFpCurve(curve))
			{
				compressed = TlsEccUtilities.IsCompressionPreferred(ecPointFormats, 1);
			}
			else if (ECAlgorithms.IsF2mCurve(curve))
			{
				compressed = TlsEccUtilities.IsCompressionPreferred(ecPointFormats, 2);
			}
			return point.GetEncoded(compressed);
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x0002DB74 File Offset: 0x0002BD74
		public static BigInteger DeserializeECFieldElement(int fieldSize, byte[] encoding)
		{
			int num = (fieldSize + 7) / 8;
			if (encoding.Length != num)
			{
				throw new TlsFatalAlert(50);
			}
			return new BigInteger(1, encoding);
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x0002DBA0 File Offset: 0x0002BDA0
		public static ECPoint DeserializeECPoint(byte[] ecPointFormats, ECCurve curve, byte[] encoding)
		{
			if (encoding == null || encoding.Length < 1)
			{
				throw new TlsFatalAlert(47);
			}
			byte b;
			switch (encoding[0])
			{
			case 2:
			case 3:
				if (ECAlgorithms.IsF2mCurve(curve))
				{
					b = 2;
				}
				else
				{
					if (!ECAlgorithms.IsFpCurve(curve))
					{
						throw new TlsFatalAlert(47);
					}
					b = 1;
				}
				goto IL_86;
			case 4:
				b = 0;
				goto IL_86;
			}
			throw new TlsFatalAlert(47);
			IL_86:
			if (b != 0 && (ecPointFormats == null || !Arrays.Contains(ecPointFormats, b)))
			{
				throw new TlsFatalAlert(47);
			}
			return curve.DecodePoint(encoding);
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0002DC5C File Offset: 0x0002BE5C
		public static ECPublicKeyParameters DeserializeECPublicKey(byte[] ecPointFormats, ECDomainParameters curve_params, byte[] encoding)
		{
			ECPublicKeyParameters result;
			try
			{
				ECPoint q = TlsEccUtilities.DeserializeECPoint(ecPointFormats, curve_params.Curve, encoding);
				result = new ECPublicKeyParameters(q, curve_params);
			}
			catch (Exception alertCause)
			{
				throw new TlsFatalAlert(47, alertCause);
			}
			return result;
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0002DCAC File Offset: 0x0002BEAC
		public static byte[] CalculateECDHBasicAgreement(ECPublicKeyParameters publicKey, ECPrivateKeyParameters privateKey)
		{
			ECDHBasicAgreement ecdhbasicAgreement = new ECDHBasicAgreement();
			ecdhbasicAgreement.Init(privateKey);
			BigInteger n = ecdhbasicAgreement.CalculateAgreement(publicKey);
			return BigIntegers.AsUnsignedByteArray(ecdhbasicAgreement.GetFieldSize(), n);
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x0002DCDC File Offset: 0x0002BEDC
		public static AsymmetricCipherKeyPair GenerateECKeyPair(SecureRandom random, ECDomainParameters ecParams)
		{
			ECKeyPairGenerator eckeyPairGenerator = new ECKeyPairGenerator();
			eckeyPairGenerator.Init(new ECKeyGenerationParameters(ecParams, random));
			return eckeyPairGenerator.GenerateKeyPair();
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x0002DD04 File Offset: 0x0002BF04
		public static ECPrivateKeyParameters GenerateEphemeralClientKeyExchange(SecureRandom random, byte[] ecPointFormats, ECDomainParameters ecParams, Stream output)
		{
			AsymmetricCipherKeyPair asymmetricCipherKeyPair = TlsEccUtilities.GenerateECKeyPair(random, ecParams);
			ECPublicKeyParameters ecpublicKeyParameters = (ECPublicKeyParameters)asymmetricCipherKeyPair.Public;
			TlsEccUtilities.WriteECPoint(ecPointFormats, ecpublicKeyParameters.Q, output);
			return (ECPrivateKeyParameters)asymmetricCipherKeyPair.Private;
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0002DD40 File Offset: 0x0002BF40
		public static ECPublicKeyParameters ValidateECPublicKey(ECPublicKeyParameters key)
		{
			return key;
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0002DD44 File Offset: 0x0002BF44
		public static int ReadECExponent(int fieldSize, Stream input)
		{
			BigInteger bigInteger = TlsEccUtilities.ReadECParameter(input);
			if (bigInteger.BitLength < 32)
			{
				int intValue = bigInteger.IntValue;
				if (intValue > 0 && intValue < fieldSize)
				{
					return intValue;
				}
			}
			throw new TlsFatalAlert(47);
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0002DD84 File Offset: 0x0002BF84
		public static BigInteger ReadECFieldElement(int fieldSize, Stream input)
		{
			return TlsEccUtilities.DeserializeECFieldElement(fieldSize, TlsUtilities.ReadOpaque8(input));
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0002DD94 File Offset: 0x0002BF94
		public static BigInteger ReadECParameter(Stream input)
		{
			return new BigInteger(1, TlsUtilities.ReadOpaque8(input));
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0002DDA4 File Offset: 0x0002BFA4
		public static ECDomainParameters ReadECParameters(int[] namedCurves, byte[] ecPointFormats, Stream input)
		{
			ECDomainParameters result;
			try
			{
				switch (TlsUtilities.ReadUint8(input))
				{
				case 1:
				{
					TlsEccUtilities.CheckNamedCurve(namedCurves, 65281);
					BigInteger bigInteger = TlsEccUtilities.ReadECParameter(input);
					BigInteger a = TlsEccUtilities.ReadECFieldElement(bigInteger.BitLength, input);
					BigInteger b = TlsEccUtilities.ReadECFieldElement(bigInteger.BitLength, input);
					byte[] encoding = TlsUtilities.ReadOpaque8(input);
					BigInteger bigInteger2 = TlsEccUtilities.ReadECParameter(input);
					BigInteger bigInteger3 = TlsEccUtilities.ReadECParameter(input);
					ECCurve curve = new FpCurve(bigInteger, a, b, bigInteger2, bigInteger3);
					ECPoint g = TlsEccUtilities.DeserializeECPoint(ecPointFormats, curve, encoding);
					result = new ECDomainParameters(curve, g, bigInteger2, bigInteger3);
					break;
				}
				case 2:
				{
					TlsEccUtilities.CheckNamedCurve(namedCurves, 65282);
					int num = TlsUtilities.ReadUint16(input);
					byte b2 = TlsUtilities.ReadUint8(input);
					if (!ECBasisType.IsValid(b2))
					{
						throw new TlsFatalAlert(47);
					}
					int num2 = TlsEccUtilities.ReadECExponent(num, input);
					int k = -1;
					int k2 = -1;
					if (b2 == 2)
					{
						k = TlsEccUtilities.ReadECExponent(num, input);
						k2 = TlsEccUtilities.ReadECExponent(num, input);
					}
					BigInteger a2 = TlsEccUtilities.ReadECFieldElement(num, input);
					BigInteger b3 = TlsEccUtilities.ReadECFieldElement(num, input);
					byte[] encoding2 = TlsUtilities.ReadOpaque8(input);
					BigInteger bigInteger4 = TlsEccUtilities.ReadECParameter(input);
					BigInteger bigInteger5 = TlsEccUtilities.ReadECParameter(input);
					ECCurve curve2 = (b2 != 2) ? new F2mCurve(num, num2, a2, b3, bigInteger4, bigInteger5) : new F2mCurve(num, num2, k, k2, a2, b3, bigInteger4, bigInteger5);
					ECPoint g2 = TlsEccUtilities.DeserializeECPoint(ecPointFormats, curve2, encoding2);
					result = new ECDomainParameters(curve2, g2, bigInteger4, bigInteger5);
					break;
				}
				case 3:
				{
					int namedCurve = TlsUtilities.ReadUint16(input);
					if (!NamedCurve.RefersToASpecificNamedCurve(namedCurve))
					{
						throw new TlsFatalAlert(47);
					}
					TlsEccUtilities.CheckNamedCurve(namedCurves, namedCurve);
					result = TlsEccUtilities.GetParametersForNamedCurve(namedCurve);
					break;
				}
				default:
					throw new TlsFatalAlert(47);
				}
			}
			catch (Exception alertCause)
			{
				throw new TlsFatalAlert(47, alertCause);
			}
			return result;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0002DF94 File Offset: 0x0002C194
		private static void CheckNamedCurve(int[] namedCurves, int namedCurve)
		{
			if (namedCurves != null && !Arrays.Contains(namedCurves, namedCurve))
			{
				throw new TlsFatalAlert(47);
			}
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x0002DFB0 File Offset: 0x0002C1B0
		public static void WriteECPoint(byte[] ecPointFormats, ECPoint point, Stream output)
		{
			TlsUtilities.WriteOpaque8(TlsEccUtilities.SerializeECPoint(ecPointFormats, point), output);
		}

		// Token: 0x04000826 RID: 2086
		private static readonly string[] CurveNames = new string[]
		{
			"sect163k1",
			"sect163r1",
			"sect163r2",
			"sect193r1",
			"sect193r2",
			"sect233k1",
			"sect233r1",
			"sect239k1",
			"sect283k1",
			"sect283r1",
			"sect409k1",
			"sect409r1",
			"sect571k1",
			"sect571r1",
			"secp160k1",
			"secp160r1",
			"secp160r2",
			"secp192k1",
			"secp192r1",
			"secp224k1",
			"secp224r1",
			"secp256k1",
			"secp256r1",
			"secp384r1",
			"secp521r1",
			"brainpoolP256r1",
			"brainpoolP384r1",
			"brainpoolP512r1"
		};
	}
}

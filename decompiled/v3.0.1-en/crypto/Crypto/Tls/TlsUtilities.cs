using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Date;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020001AB RID: 427
	public abstract class TlsUtilities
	{
		// Token: 0x060008EF RID: 2287 RVA: 0x00030470 File Offset: 0x0002E670
		public static void CheckUint8(int i)
		{
			if (!TlsUtilities.IsValidUint8(i))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x00030488 File Offset: 0x0002E688
		public static void CheckUint16(int i)
		{
			if (!TlsUtilities.IsValidUint16(i))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x000304A0 File Offset: 0x0002E6A0
		public static void CheckUint24(int i)
		{
			if (!TlsUtilities.IsValidUint24(i))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x000304B8 File Offset: 0x0002E6B8
		public static void CheckUint24(long i)
		{
			if (!TlsUtilities.IsValidUint24(i))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x000304D0 File Offset: 0x0002E6D0
		public static bool IsValidUint8(int i)
		{
			return (i & 255) == i;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x000304DC File Offset: 0x0002E6DC
		public static bool IsValidUint16(int i)
		{
			return (i & 65535) == i;
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x000304E8 File Offset: 0x0002E6E8
		public static bool IsValidUint24(int i)
		{
			return (i & 16777215) == i;
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x000304F4 File Offset: 0x0002E6F4
		public static bool IsValidUint24(long i)
		{
			return (i & 16777215L) == i;
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00030504 File Offset: 0x0002E704
		public static bool IsSsl(TlsContext context)
		{
			return context.ServerVersion.IsSsl;
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00030514 File Offset: 0x0002E714
		public static bool IsTlsV11(TlsContext context)
		{
			return ProtocolVersion.TLSv11.IsEqualOrEarlierVersionOf(context.ServerVersion.GetEquivalentTLSVersion());
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0003052C File Offset: 0x0002E72C
		public static bool IsTlsV12(TlsContext context)
		{
			return ProtocolVersion.TLSv12.IsEqualOrEarlierVersionOf(context.ServerVersion.GetEquivalentTLSVersion());
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00030544 File Offset: 0x0002E744
		public static void WriteUint8(byte i, Stream output)
		{
			output.WriteByte(i);
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00030550 File Offset: 0x0002E750
		public static void WriteUint8(byte i, byte[] buf, int offset)
		{
			buf[offset] = i;
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00030558 File Offset: 0x0002E758
		public static void WriteUint16(int i, Stream output)
		{
			output.WriteByte((byte)(i >> 8));
			output.WriteByte((byte)i);
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0003056C File Offset: 0x0002E76C
		public static void WriteUint16(int i, byte[] buf, int offset)
		{
			buf[offset] = (byte)(i >> 8);
			buf[offset + 1] = (byte)i;
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0003057C File Offset: 0x0002E77C
		public static void WriteUint24(int i, Stream output)
		{
			output.WriteByte((byte)(i >> 16));
			output.WriteByte((byte)(i >> 8));
			output.WriteByte((byte)i);
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0003059C File Offset: 0x0002E79C
		public static void WriteUint64(long i, byte[] buf, int offset)
		{
			buf[offset] = (byte)(i >> 56);
			buf[offset + 1] = (byte)(i >> 48);
			buf[offset + 2] = (byte)(i >> 40);
			buf[offset + 3] = (byte)(i >> 32);
			buf[offset + 4] = (byte)(i >> 24);
			buf[offset + 5] = (byte)(i >> 16);
			buf[offset + 6] = (byte)(i >> 8);
			buf[offset + 7] = (byte)i;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x000305F4 File Offset: 0x0002E7F4
		public static void WriteOpaque8(byte[] buf, Stream output)
		{
			TlsUtilities.WriteUint8((byte)buf.Length, output);
			output.Write(buf, 0, buf.Length);
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0003060C File Offset: 0x0002E80C
		public static void WriteOpaque16(byte[] buf, Stream output)
		{
			TlsUtilities.WriteUint16(buf.Length, output);
			output.Write(buf, 0, buf.Length);
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00030624 File Offset: 0x0002E824
		public static void WriteOpaque24(byte[] buf, Stream output)
		{
			TlsUtilities.WriteUint24(buf.Length, output);
			output.Write(buf, 0, buf.Length);
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0003063C File Offset: 0x0002E83C
		public static void WriteUint8Array(byte[] uints, Stream output)
		{
			output.Write(uints, 0, uints.Length);
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0003064C File Offset: 0x0002E84C
		public static void WriteUint8Array(byte[] uints, byte[] buf, int offset)
		{
			for (int i = 0; i < uints.Length; i++)
			{
				TlsUtilities.WriteUint8(uints[i], buf, offset);
				offset++;
			}
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0003067C File Offset: 0x0002E87C
		public static void WriteUint8ArrayWithUint8Length(byte[] uints, Stream output)
		{
			TlsUtilities.CheckUint8(uints.Length);
			TlsUtilities.WriteUint8((byte)uints.Length, output);
			TlsUtilities.WriteUint8Array(uints, output);
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00030698 File Offset: 0x0002E898
		public static void WriteUint8ArrayWithUint8Length(byte[] uints, byte[] buf, int offset)
		{
			TlsUtilities.CheckUint8(uints.Length);
			TlsUtilities.WriteUint8((byte)uints.Length, buf, offset);
			TlsUtilities.WriteUint8Array(uints, buf, offset + 1);
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x000306B8 File Offset: 0x0002E8B8
		public static void WriteUint16Array(int[] uints, Stream output)
		{
			for (int i = 0; i < uints.Length; i++)
			{
				TlsUtilities.WriteUint16(uints[i], output);
			}
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x000306E4 File Offset: 0x0002E8E4
		public static void WriteUint16Array(int[] uints, byte[] buf, int offset)
		{
			for (int i = 0; i < uints.Length; i++)
			{
				TlsUtilities.WriteUint16(uints[i], buf, offset);
				offset += 2;
			}
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00030714 File Offset: 0x0002E914
		public static void WriteUint16ArrayWithUint16Length(int[] uints, Stream output)
		{
			int i = 2 * uints.Length;
			TlsUtilities.CheckUint16(i);
			TlsUtilities.WriteUint16(i, output);
			TlsUtilities.WriteUint16Array(uints, output);
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0003073C File Offset: 0x0002E93C
		public static void WriteUint16ArrayWithUint16Length(int[] uints, byte[] buf, int offset)
		{
			int i = 2 * uints.Length;
			TlsUtilities.CheckUint16(i);
			TlsUtilities.WriteUint16(i, buf, offset);
			TlsUtilities.WriteUint16Array(uints, buf, offset + 2);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00030768 File Offset: 0x0002E968
		public static byte[] EncodeOpaque8(byte[] buf)
		{
			TlsUtilities.CheckUint8(buf.Length);
			return Arrays.Prepend(buf, (byte)buf.Length);
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0003077C File Offset: 0x0002E97C
		public static byte[] EncodeUint8ArrayWithUint8Length(byte[] uints)
		{
			byte[] array = new byte[1 + uints.Length];
			TlsUtilities.WriteUint8ArrayWithUint8Length(uints, array, 0);
			return array;
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x000307A0 File Offset: 0x0002E9A0
		public static byte[] EncodeUint16ArrayWithUint16Length(int[] uints)
		{
			int num = 2 * uints.Length;
			byte[] array = new byte[2 + num];
			TlsUtilities.WriteUint16ArrayWithUint16Length(uints, array, 0);
			return array;
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x000307C8 File Offset: 0x0002E9C8
		public static byte ReadUint8(Stream input)
		{
			int num = input.ReadByte();
			if (num < 0)
			{
				throw new EndOfStreamException();
			}
			return (byte)num;
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x000307EC File Offset: 0x0002E9EC
		public static byte ReadUint8(byte[] buf, int offset)
		{
			return buf[offset];
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x000307F4 File Offset: 0x0002E9F4
		public static int ReadUint16(Stream input)
		{
			int num = input.ReadByte();
			int num2 = input.ReadByte();
			if ((num | num2) < 0)
			{
				throw new EndOfStreamException();
			}
			return num << 8 | num2;
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00030824 File Offset: 0x0002EA24
		public static int ReadUint16(byte[] buf, int offset)
		{
			uint num = (uint)((uint)buf[offset] << 8);
			return (int)(num | (uint)buf[++offset]);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00030844 File Offset: 0x0002EA44
		public static int ReadUint24(Stream input)
		{
			int num = input.ReadByte();
			int num2 = input.ReadByte();
			int num3 = input.ReadByte();
			if ((num | num2 | num3) < 0)
			{
				throw new EndOfStreamException();
			}
			return num << 16 | num2 << 8 | num3;
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00030884 File Offset: 0x0002EA84
		public static int ReadUint24(byte[] buf, int offset)
		{
			uint num = (uint)((uint)buf[offset] << 16);
			num |= (uint)((uint)buf[++offset] << 8);
			return (int)(num | (uint)buf[++offset]);
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x000308B4 File Offset: 0x0002EAB4
		public static long ReadUint32(Stream input)
		{
			int num = input.ReadByte();
			int num2 = input.ReadByte();
			int num3 = input.ReadByte();
			int num4 = input.ReadByte();
			if (num4 < 0)
			{
				throw new EndOfStreamException();
			}
			return (long)((ulong)(num << 24 | num2 << 16 | num3 << 8 | num4));
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x000308FC File Offset: 0x0002EAFC
		public static byte[] ReadAllOrNothing(int length, Stream input)
		{
			if (length < 1)
			{
				return TlsUtilities.EmptyBytes;
			}
			byte[] array = new byte[length];
			int num = Streams.ReadFully(input, array);
			if (num == 0)
			{
				return null;
			}
			if (num != length)
			{
				throw new EndOfStreamException();
			}
			return array;
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x0003093C File Offset: 0x0002EB3C
		public static byte[] ReadFully(int length, Stream input)
		{
			if (length < 1)
			{
				return TlsUtilities.EmptyBytes;
			}
			byte[] array = new byte[length];
			if (length != Streams.ReadFully(input, array))
			{
				throw new EndOfStreamException();
			}
			return array;
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00030974 File Offset: 0x0002EB74
		public static void ReadFully(byte[] buf, Stream input)
		{
			if (Streams.ReadFully(input, buf, 0, buf.Length) < buf.Length)
			{
				throw new EndOfStreamException();
			}
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00030990 File Offset: 0x0002EB90
		public static byte[] ReadOpaque8(Stream input)
		{
			byte b = TlsUtilities.ReadUint8(input);
			byte[] array = new byte[(int)b];
			TlsUtilities.ReadFully(array, input);
			return array;
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x000309B4 File Offset: 0x0002EBB4
		public static byte[] ReadOpaque16(Stream input)
		{
			int num = TlsUtilities.ReadUint16(input);
			byte[] array = new byte[num];
			TlsUtilities.ReadFully(array, input);
			return array;
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x000309D8 File Offset: 0x0002EBD8
		public static byte[] ReadOpaque24(Stream input)
		{
			int length = TlsUtilities.ReadUint24(input);
			return TlsUtilities.ReadFully(length, input);
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x000309F4 File Offset: 0x0002EBF4
		public static byte[] ReadUint8Array(int count, Stream input)
		{
			byte[] array = new byte[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = TlsUtilities.ReadUint8(input);
			}
			return array;
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00030A24 File Offset: 0x0002EC24
		public static int[] ReadUint16Array(int count, Stream input)
		{
			int[] array = new int[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = TlsUtilities.ReadUint16(input);
			}
			return array;
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00030A54 File Offset: 0x0002EC54
		public static ProtocolVersion ReadVersion(byte[] buf, int offset)
		{
			return ProtocolVersion.Get((int)buf[offset], (int)buf[offset + 1]);
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00030A64 File Offset: 0x0002EC64
		public static ProtocolVersion ReadVersion(Stream input)
		{
			int major = input.ReadByte();
			int num = input.ReadByte();
			if (num < 0)
			{
				throw new EndOfStreamException();
			}
			return ProtocolVersion.Get(major, num);
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00030A94 File Offset: 0x0002EC94
		public static int ReadVersionRaw(byte[] buf, int offset)
		{
			return (int)buf[offset] << 8 | (int)buf[offset + 1];
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00030AA4 File Offset: 0x0002ECA4
		public static Asn1Object ReadAsn1Object(byte[] encoding)
		{
			Asn1InputStream asn1InputStream = new Asn1InputStream(encoding);
			Asn1Object asn1Object = asn1InputStream.ReadObject();
			if (asn1Object == null)
			{
				throw new TlsFatalAlert(50);
			}
			if (asn1InputStream.ReadObject() != null)
			{
				throw new TlsFatalAlert(50);
			}
			return asn1Object;
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00030AE4 File Offset: 0x0002ECE4
		public static Asn1Object ReadDerObject(byte[] encoding)
		{
			Asn1Object asn1Object = TlsUtilities.ReadAsn1Object(encoding);
			byte[] encoded = asn1Object.GetEncoded("DER");
			if (!Arrays.AreEqual(encoded, encoding))
			{
				throw new TlsFatalAlert(50);
			}
			return asn1Object;
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00030B1C File Offset: 0x0002ED1C
		public static void WriteGmtUnixTime(byte[] buf, int offset)
		{
			int num = (int)(DateTimeUtilities.CurrentUnixMs() / 1000L);
			buf[offset] = (byte)(num >> 24);
			buf[offset + 1] = (byte)(num >> 16);
			buf[offset + 2] = (byte)(num >> 8);
			buf[offset + 3] = (byte)num;
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00030B5C File Offset: 0x0002ED5C
		public static void WriteVersion(ProtocolVersion version, Stream output)
		{
			output.WriteByte((byte)version.MajorVersion);
			output.WriteByte((byte)version.MinorVersion);
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x00030B78 File Offset: 0x0002ED78
		public static void WriteVersion(ProtocolVersion version, byte[] buf, int offset)
		{
			buf[offset] = (byte)version.MajorVersion;
			buf[offset + 1] = (byte)version.MinorVersion;
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00030B90 File Offset: 0x0002ED90
		public static IList GetDefaultDssSignatureAlgorithms()
		{
			return TlsUtilities.VectorOfOne(new SignatureAndHashAlgorithm(2, 2));
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00030BA0 File Offset: 0x0002EDA0
		public static IList GetDefaultECDsaSignatureAlgorithms()
		{
			return TlsUtilities.VectorOfOne(new SignatureAndHashAlgorithm(2, 3));
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00030BB0 File Offset: 0x0002EDB0
		public static IList GetDefaultRsaSignatureAlgorithms()
		{
			return TlsUtilities.VectorOfOne(new SignatureAndHashAlgorithm(2, 1));
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00030BC0 File Offset: 0x0002EDC0
		public static byte[] GetExtensionData(IDictionary extensions, int extensionType)
		{
			return (extensions != null) ? ((byte[])extensions[extensionType]) : null;
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x00030BE0 File Offset: 0x0002EDE0
		public static bool HasExpectedEmptyExtensionData(IDictionary extensions, int extensionType, byte alertDescription)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, extensionType);
			if (extensionData == null)
			{
				return false;
			}
			if (extensionData.Length != 0)
			{
				throw new TlsFatalAlert(alertDescription);
			}
			return true;
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00030C10 File Offset: 0x0002EE10
		public static bool IsSignatureAlgorithmsExtensionAllowed(ProtocolVersion clientVersion)
		{
			return ProtocolVersion.TLSv12.IsEqualOrEarlierVersionOf(clientVersion.GetEquivalentTLSVersion());
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00030C24 File Offset: 0x0002EE24
		public static void AddSignatureAlgorithmsExtension(IDictionary extensions, IList supportedSignatureAlgorithms)
		{
			extensions[13] = TlsUtilities.CreateSignatureAlgorithmsExtension(supportedSignatureAlgorithms);
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x00030C3C File Offset: 0x0002EE3C
		public static byte[] CreateSignatureAlgorithmsExtension(IList supportedSignatureAlgorithms)
		{
			MemoryStream memoryStream = new MemoryStream();
			TlsUtilities.EncodeSupportedSignatureAlgorithms(supportedSignatureAlgorithms, false, memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00030C60 File Offset: 0x0002EE60
		public static void EncodeSupportedSignatureAlgorithms(IList supportedSignatureAlgorithms, bool allowAnonymous, Stream output)
		{
			if (supportedSignatureAlgorithms == null || supportedSignatureAlgorithms.Count < 1 || supportedSignatureAlgorithms.Count >= 32768)
			{
				throw new ArgumentException("must have length from 1 to (2^15 - 1)", "supportedSignatureAlgorithms");
			}
			int i = 2 * supportedSignatureAlgorithms.Count;
			TlsUtilities.CheckUint16(i);
			TlsUtilities.WriteUint16(i, output);
			IEnumerator enumerator = supportedSignatureAlgorithms.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					SignatureAndHashAlgorithm signatureAndHashAlgorithm = (SignatureAndHashAlgorithm)obj;
					if (!allowAnonymous && signatureAndHashAlgorithm.Signature == 0)
					{
						throw new ArgumentException("SignatureAlgorithm.anonymous MUST NOT appear in the signature_algorithms extension");
					}
					signatureAndHashAlgorithm.Encode(output);
				}
			}
			finally
			{
				IDisposable disposable;
				if ((disposable = (enumerator as IDisposable)) != null)
				{
					disposable.Dispose();
				}
			}
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00030D24 File Offset: 0x0002EF24
		public static IList ParseSupportedSignatureAlgorithms(bool allowAnonymous, Stream input)
		{
			int num = TlsUtilities.ReadUint16(input);
			if (num < 2 || (num & 1) != 0)
			{
				throw new TlsFatalAlert(50);
			}
			int num2 = num / 2;
			IList list = Platform.CreateArrayList(num2);
			for (int i = 0; i < num2; i++)
			{
				SignatureAndHashAlgorithm signatureAndHashAlgorithm = SignatureAndHashAlgorithm.Parse(input);
				if (!allowAnonymous && signatureAndHashAlgorithm.Signature == 0)
				{
					throw new TlsFatalAlert(47);
				}
				list.Add(signatureAndHashAlgorithm);
			}
			return list;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x00030D98 File Offset: 0x0002EF98
		public static byte[] PRF(TlsContext context, byte[] secret, string asciiLabel, byte[] seed, int size)
		{
			ProtocolVersion serverVersion = context.ServerVersion;
			if (serverVersion.IsSsl)
			{
				throw new InvalidOperationException("No PRF available for SSLv3 session");
			}
			byte[] array = Strings.ToByteArray(asciiLabel);
			byte[] array2 = TlsUtilities.Concat(array, seed);
			int prfAlgorithm = context.SecurityParameters.PrfAlgorithm;
			if (prfAlgorithm == 0)
			{
				return TlsUtilities.PRF_legacy(secret, array, array2, size);
			}
			IDigest digest = TlsUtilities.CreatePrfHash(prfAlgorithm);
			byte[] array3 = new byte[size];
			TlsUtilities.HMacHash(digest, secret, array2, array3);
			return array3;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x00030E0C File Offset: 0x0002F00C
		internal static byte[] PRF_legacy(byte[] secret, byte[] label, byte[] labelSeed, int size)
		{
			int num = (secret.Length + 1) / 2;
			byte[] array = new byte[num];
			byte[] array2 = new byte[num];
			Array.Copy(secret, 0, array, 0, num);
			Array.Copy(secret, secret.Length - num, array2, 0, num);
			byte[] array3 = new byte[size];
			byte[] array4 = new byte[size];
			TlsUtilities.HMacHash(TlsUtilities.CreateHash(1), array, labelSeed, array3);
			TlsUtilities.HMacHash(TlsUtilities.CreateHash(2), array2, labelSeed, array4);
			for (int i = 0; i < size; i++)
			{
				byte[] array5 = array3;
				int num2 = i;
				array5[num2] ^= array4[i];
			}
			return array3;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x00030E9C File Offset: 0x0002F09C
		internal static byte[] Concat(byte[] a, byte[] b)
		{
			byte[] array = new byte[a.Length + b.Length];
			Array.Copy(a, 0, array, 0, a.Length);
			Array.Copy(b, 0, array, a.Length, b.Length);
			return array;
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x00030ED4 File Offset: 0x0002F0D4
		internal static void HMacHash(IDigest digest, byte[] secret, byte[] seed, byte[] output)
		{
			HMac hmac = new HMac(digest);
			hmac.Init(new KeyParameter(secret));
			byte[] array = seed;
			int digestSize = digest.GetDigestSize();
			int num = (output.Length + digestSize - 1) / digestSize;
			byte[] array2 = new byte[hmac.GetMacSize()];
			byte[] array3 = new byte[hmac.GetMacSize()];
			for (int i = 0; i < num; i++)
			{
				hmac.BlockUpdate(array, 0, array.Length);
				hmac.DoFinal(array2, 0);
				array = array2;
				hmac.BlockUpdate(array, 0, array.Length);
				hmac.BlockUpdate(seed, 0, seed.Length);
				hmac.DoFinal(array3, 0);
				Array.Copy(array3, 0, output, digestSize * i, Math.Min(digestSize, output.Length - digestSize * i));
			}
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x00030F8C File Offset: 0x0002F18C
		internal static void ValidateKeyUsage(X509CertificateStructure c, int keyUsageBits)
		{
			X509Extensions extensions = c.TbsCertificate.Extensions;
			if (extensions != null)
			{
				X509Extension extension = extensions.GetExtension(X509Extensions.KeyUsage);
				if (extension != null)
				{
					DerBitString instance = KeyUsage.GetInstance(extension);
					int num = (int)instance.GetBytes()[0];
					if ((num & keyUsageBits) != keyUsageBits)
					{
						throw new TlsFatalAlert(46);
					}
				}
			}
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00030FE0 File Offset: 0x0002F1E0
		internal static byte[] CalculateKeyBlock(TlsContext context, int size)
		{
			SecurityParameters securityParameters = context.SecurityParameters;
			byte[] masterSecret = securityParameters.MasterSecret;
			byte[] array = TlsUtilities.Concat(securityParameters.ServerRandom, securityParameters.ClientRandom);
			if (TlsUtilities.IsSsl(context))
			{
				return TlsUtilities.CalculateKeyBlock_Ssl(masterSecret, array, size);
			}
			return TlsUtilities.PRF(context, masterSecret, "key expansion", array, size);
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x00031030 File Offset: 0x0002F230
		internal static byte[] CalculateKeyBlock_Ssl(byte[] master_secret, byte[] random, int size)
		{
			IDigest digest = TlsUtilities.CreateHash(1);
			IDigest digest2 = TlsUtilities.CreateHash(2);
			int digestSize = digest.GetDigestSize();
			byte[] array = new byte[digest2.GetDigestSize()];
			byte[] array2 = new byte[size + digestSize];
			int num = 0;
			int i = 0;
			while (i < size)
			{
				byte[] array3 = TlsUtilities.SSL3_CONST[num];
				digest2.BlockUpdate(array3, 0, array3.Length);
				digest2.BlockUpdate(master_secret, 0, master_secret.Length);
				digest2.BlockUpdate(random, 0, random.Length);
				digest2.DoFinal(array, 0);
				digest.BlockUpdate(master_secret, 0, master_secret.Length);
				digest.BlockUpdate(array, 0, array.Length);
				digest.DoFinal(array2, i);
				i += digestSize;
				num++;
			}
			return Arrays.CopyOfRange(array2, 0, size);
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x000310E8 File Offset: 0x0002F2E8
		internal static byte[] CalculateMasterSecret(TlsContext context, byte[] pre_master_secret)
		{
			SecurityParameters securityParameters = context.SecurityParameters;
			byte[] array = (!securityParameters.extendedMasterSecret) ? TlsUtilities.Concat(securityParameters.ClientRandom, securityParameters.ServerRandom) : securityParameters.SessionHash;
			if (TlsUtilities.IsSsl(context))
			{
				return TlsUtilities.CalculateMasterSecret_Ssl(pre_master_secret, array);
			}
			string asciiLabel = (!securityParameters.extendedMasterSecret) ? "master secret" : ExporterLabel.extended_master_secret;
			return TlsUtilities.PRF(context, pre_master_secret, asciiLabel, array, 48);
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x00031160 File Offset: 0x0002F360
		internal static byte[] CalculateMasterSecret_Ssl(byte[] pre_master_secret, byte[] random)
		{
			IDigest digest = TlsUtilities.CreateHash(1);
			IDigest digest2 = TlsUtilities.CreateHash(2);
			int digestSize = digest.GetDigestSize();
			byte[] array = new byte[digest2.GetDigestSize()];
			byte[] array2 = new byte[digestSize * 3];
			int num = 0;
			for (int i = 0; i < 3; i++)
			{
				byte[] array3 = TlsUtilities.SSL3_CONST[i];
				digest2.BlockUpdate(array3, 0, array3.Length);
				digest2.BlockUpdate(pre_master_secret, 0, pre_master_secret.Length);
				digest2.BlockUpdate(random, 0, random.Length);
				digest2.DoFinal(array, 0);
				digest.BlockUpdate(pre_master_secret, 0, pre_master_secret.Length);
				digest.BlockUpdate(array, 0, array.Length);
				digest.DoFinal(array2, num);
				num += digestSize;
			}
			return array2;
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x00031210 File Offset: 0x0002F410
		internal static byte[] CalculateVerifyData(TlsContext context, string asciiLabel, byte[] handshakeHash)
		{
			if (TlsUtilities.IsSsl(context))
			{
				return handshakeHash;
			}
			SecurityParameters securityParameters = context.SecurityParameters;
			byte[] masterSecret = securityParameters.MasterSecret;
			int verifyDataLength = securityParameters.VerifyDataLength;
			return TlsUtilities.PRF(context, masterSecret, asciiLabel, handshakeHash, verifyDataLength);
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0003124C File Offset: 0x0002F44C
		public static IDigest CreateHash(byte hashAlgorithm)
		{
			switch (hashAlgorithm)
			{
			case 1:
				return new MD5Digest();
			case 2:
				return new Sha1Digest();
			case 3:
				return new Sha224Digest();
			case 4:
				return new Sha256Digest();
			case 5:
				return new Sha384Digest();
			case 6:
				return new Sha512Digest();
			default:
				throw new ArgumentException("unknown HashAlgorithm", "hashAlgorithm");
			}
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x000312B4 File Offset: 0x0002F4B4
		public static IDigest CloneHash(byte hashAlgorithm, IDigest hash)
		{
			switch (hashAlgorithm)
			{
			case 1:
				return new MD5Digest((MD5Digest)hash);
			case 2:
				return new Sha1Digest((Sha1Digest)hash);
			case 3:
				return new Sha224Digest((Sha224Digest)hash);
			case 4:
				return new Sha256Digest((Sha256Digest)hash);
			case 5:
				return new Sha384Digest((Sha384Digest)hash);
			case 6:
				return new Sha512Digest((Sha512Digest)hash);
			default:
				throw new ArgumentException("unknown HashAlgorithm", "hashAlgorithm");
			}
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00031340 File Offset: 0x0002F540
		public static IDigest CreatePrfHash(int prfAlgorithm)
		{
			if (prfAlgorithm != 0)
			{
				return TlsUtilities.CreateHash(TlsUtilities.GetHashAlgorithmForPrfAlgorithm(prfAlgorithm));
			}
			return new CombinedHash();
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0003136C File Offset: 0x0002F56C
		public static byte GetHashAlgorithmForPrfAlgorithm(int prfAlgorithm)
		{
			switch (prfAlgorithm)
			{
			case 0:
				throw new ArgumentException("legacy PRF not a valid algorithm", "prfAlgorithm");
			case 1:
				return 4;
			case 2:
				return 5;
			default:
				throw new ArgumentException("unknown PrfAlgorithm", "prfAlgorithm");
			}
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x000313B8 File Offset: 0x0002F5B8
		public static DerObjectIdentifier GetOidForHashAlgorithm(byte hashAlgorithm)
		{
			switch (hashAlgorithm)
			{
			case 1:
				return PkcsObjectIdentifiers.MD5;
			case 2:
				return X509ObjectIdentifiers.IdSha1;
			case 3:
				return NistObjectIdentifiers.IdSha224;
			case 4:
				return NistObjectIdentifiers.IdSha256;
			case 5:
				return NistObjectIdentifiers.IdSha384;
			case 6:
				return NistObjectIdentifiers.IdSha512;
			default:
				throw new ArgumentException("unknown HashAlgorithm", "hashAlgorithm");
			}
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x00031420 File Offset: 0x0002F620
		internal static void TrackHashAlgorithms(TlsHandshakeHash handshakeHash, IList supportedSignatureAlgorithms)
		{
			if (supportedSignatureAlgorithms != null)
			{
				IEnumerator enumerator = supportedSignatureAlgorithms.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						SignatureAndHashAlgorithm signatureAndHashAlgorithm = (SignatureAndHashAlgorithm)obj;
						byte hash = signatureAndHashAlgorithm.Hash;
						handshakeHash.TrackHashAlgorithm(hash);
					}
				}
				finally
				{
					IDisposable disposable;
					if ((disposable = (enumerator as IDisposable)) != null)
					{
						disposable.Dispose();
					}
				}
			}
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00031490 File Offset: 0x0002F690
		private static byte[][] GenSsl3Const()
		{
			int num = 10;
			byte[][] array = new byte[num][];
			for (int i = 0; i < num; i++)
			{
				byte[] array2 = new byte[i + 1];
				Arrays.Fill(array2, (byte)(65 + i));
				array[i] = array2;
			}
			return array;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x000314D4 File Offset: 0x0002F6D4
		private static IList VectorOfOne(object obj)
		{
			IList list = Platform.CreateArrayList(1);
			list.Add(obj);
			return list;
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x000314F4 File Offset: 0x0002F6F4
		public static int GetCipherType(int ciphersuite)
		{
			int encryptionAlgorithm = TlsUtilities.GetEncryptionAlgorithm(ciphersuite);
			switch (encryptionAlgorithm)
			{
			case 1:
			case 2:
				return 0;
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 12:
			case 13:
			case 14:
				return 1;
			case 10:
			case 11:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
				break;
			default:
				switch (encryptionAlgorithm)
				{
				case 100:
				case 101:
					return 0;
				case 102:
					break;
				default:
					throw new TlsFatalAlert(80);
				}
				break;
			}
			return 2;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x00031588 File Offset: 0x0002F788
		public static int GetEncryptionAlgorithm(int ciphersuite)
		{
			switch (ciphersuite)
			{
			case 1:
				return 0;
			case 2:
			case 44:
			case 45:
			case 46:
				return 0;
			default:
				switch (ciphersuite)
				{
				case 49153:
				case 49158:
				case 49163:
				case 49168:
				case 49209:
					return 0;
				case 49154:
				case 49159:
				case 49164:
				case 49169:
				case 49174:
				case 49203:
					return 2;
				case 49155:
				case 49160:
				case 49165:
				case 49170:
				case 49178:
				case 49179:
				case 49180:
				case 49204:
					break;
				case 49156:
				case 49161:
				case 49166:
				case 49171:
				case 49181:
				case 49182:
				case 49183:
				case 49205:
					return 8;
				case 49157:
				case 49162:
				case 49167:
				case 49172:
				case 49184:
				case 49185:
				case 49186:
				case 49206:
					return 9;
				default:
					switch (ciphersuite)
					{
					case 58384:
					case 58386:
					case 58388:
					case 58390:
					case 58392:
					case 58394:
					case 58396:
					case 58398:
						return 100;
					case 58385:
					case 58387:
					case 58389:
					case 58391:
					case 58393:
					case 58395:
					case 58397:
					case 58399:
						return 101;
					default:
						switch (ciphersuite)
						{
						case 52243:
						case 52244:
						case 52245:
							return 102;
						default:
							throw new TlsFatalAlert(80);
						}
						break;
					}
					break;
				case 49187:
				case 49189:
				case 49191:
				case 49193:
				case 49207:
					return 8;
				case 49188:
				case 49190:
				case 49192:
				case 49194:
				case 49208:
					return 9;
				case 49195:
				case 49197:
				case 49199:
				case 49201:
					return 10;
				case 49196:
				case 49198:
				case 49200:
				case 49202:
					return 11;
				case 49210:
					return 0;
				case 49211:
					return 0;
				case 49266:
				case 49268:
				case 49270:
				case 49272:
				case 49300:
				case 49302:
				case 49304:
				case 49306:
					return 12;
				case 49267:
				case 49269:
				case 49271:
				case 49273:
				case 49301:
				case 49303:
				case 49305:
				case 49307:
					return 13;
				case 49274:
				case 49276:
				case 49278:
				case 49280:
				case 49282:
				case 49286:
				case 49288:
				case 49290:
				case 49292:
				case 49294:
				case 49296:
				case 49298:
					return 19;
				case 49275:
				case 49277:
				case 49279:
				case 49281:
				case 49283:
				case 49287:
				case 49289:
				case 49291:
				case 49293:
				case 49295:
				case 49297:
				case 49299:
					return 20;
				case 49308:
				case 49310:
				case 49316:
				case 49318:
				case 49324:
					return 15;
				case 49309:
				case 49311:
				case 49317:
				case 49319:
				case 49325:
					return 17;
				case 49312:
				case 49314:
				case 49320:
				case 49322:
				case 49326:
					return 16;
				case 49313:
				case 49315:
				case 49321:
				case 49323:
				case 49327:
					return 18;
				}
				break;
			case 4:
			case 24:
				return 2;
			case 5:
			case 138:
			case 142:
			case 146:
				return 2;
			case 10:
			case 13:
			case 16:
			case 19:
			case 22:
			case 139:
			case 143:
			case 147:
				break;
			case 47:
			case 48:
			case 49:
			case 50:
			case 51:
			case 140:
			case 144:
			case 148:
				return 8;
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
			case 141:
			case 145:
			case 149:
				return 9;
			case 59:
			case 176:
			case 180:
			case 184:
				return 0;
			case 60:
			case 62:
			case 63:
			case 64:
			case 103:
			case 174:
			case 178:
			case 182:
				return 8;
			case 61:
			case 104:
			case 105:
			case 106:
			case 107:
				return 9;
			case 65:
			case 66:
			case 67:
			case 68:
			case 69:
				return 12;
			case 132:
			case 133:
			case 134:
			case 135:
			case 136:
				return 13;
			case 150:
			case 151:
			case 152:
			case 153:
			case 154:
				return 14;
			case 156:
			case 158:
			case 160:
			case 162:
			case 164:
			case 168:
			case 170:
			case 172:
				return 10;
			case 157:
			case 159:
			case 161:
			case 163:
			case 165:
			case 169:
			case 171:
			case 173:
				return 11;
			case 175:
			case 179:
			case 183:
				return 9;
			case 177:
			case 181:
			case 185:
				return 0;
			case 186:
			case 187:
			case 188:
			case 189:
			case 190:
				return 12;
			case 192:
			case 193:
			case 194:
			case 195:
			case 196:
				return 13;
			}
			return 7;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00031C38 File Offset: 0x0002FE38
		public static ProtocolVersion GetMinimumVersion(int ciphersuite)
		{
			switch (ciphersuite)
			{
			case 49266:
			case 49267:
			case 49268:
			case 49269:
			case 49270:
			case 49271:
			case 49272:
			case 49273:
			case 49274:
			case 49275:
			case 49276:
			case 49277:
			case 49278:
			case 49279:
			case 49280:
			case 49281:
			case 49282:
			case 49283:
			case 49284:
			case 49285:
			case 49286:
			case 49287:
			case 49288:
			case 49289:
			case 49290:
			case 49291:
			case 49292:
			case 49293:
			case 49294:
			case 49295:
			case 49296:
			case 49297:
			case 49298:
			case 49299:
			case 49308:
			case 49309:
			case 49310:
			case 49311:
			case 49312:
			case 49313:
			case 49314:
			case 49315:
			case 49316:
			case 49317:
			case 49318:
			case 49319:
			case 49320:
			case 49321:
			case 49322:
			case 49323:
			case 49324:
			case 49325:
			case 49326:
			case 49327:
				break;
			default:
				switch (ciphersuite)
				{
				case 156:
				case 157:
				case 158:
				case 159:
				case 160:
				case 161:
				case 162:
				case 163:
				case 164:
				case 165:
				case 168:
				case 169:
				case 170:
				case 171:
				case 172:
				case 173:
				case 186:
				case 187:
				case 188:
				case 189:
				case 190:
				case 191:
				case 192:
				case 193:
				case 194:
				case 195:
				case 196:
				case 197:
					break;
				default:
					switch (ciphersuite)
					{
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
						break;
					default:
						switch (ciphersuite)
						{
						case 59:
						case 60:
						case 61:
						case 62:
						case 63:
						case 64:
							break;
						default:
							switch (ciphersuite)
							{
							case 103:
							case 104:
							case 105:
							case 106:
							case 107:
								break;
							default:
								switch (ciphersuite)
								{
								case 52243:
								case 52244:
								case 52245:
									break;
								default:
									return ProtocolVersion.SSLv3;
								}
								break;
							}
							break;
						}
						break;
					}
					break;
				}
				break;
			}
			return ProtocolVersion.TLSv12;
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00031EB4 File Offset: 0x000300B4
		public static bool IsBlockCipherSuite(int ciphersuite)
		{
			return 1 == TlsUtilities.GetCipherType(ciphersuite);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00031EC0 File Offset: 0x000300C0
		public static bool IsValidCipherSuiteForVersion(int cipherSuite, ProtocolVersion serverVersion)
		{
			return TlsUtilities.GetMinimumVersion(cipherSuite).IsEqualOrEarlierVersionOf(serverVersion.GetEquivalentTLSVersion());
		}

		// Token: 0x04000872 RID: 2162
		public static readonly byte[] EmptyBytes = new byte[0];

		// Token: 0x04000873 RID: 2163
		internal static readonly byte[] SSL_CLIENT = new byte[]
		{
			67,
			76,
			78,
			84
		};

		// Token: 0x04000874 RID: 2164
		internal static readonly byte[] SSL_SERVER = new byte[]
		{
			83,
			82,
			86,
			82
		};

		// Token: 0x04000875 RID: 2165
		internal static readonly byte[][] SSL3_CONST = TlsUtilities.GenSsl3Const();
	}
}

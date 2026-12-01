using System;
using System.IO;
using System.Text;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000054 RID: 84
	public class DerObjectIdentifier : Asn1Object
	{
		// Token: 0x06000103 RID: 259 RVA: 0x00005BF4 File Offset: 0x00003DF4
		public DerObjectIdentifier(string identifier)
		{
			if (identifier == null)
			{
				throw new ArgumentNullException("identifier");
			}
			if (!DerObjectIdentifier.IsValidIdentifier(identifier))
			{
				throw new FormatException("string " + identifier + " not an OID");
			}
			this.identifier = identifier;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00005C48 File Offset: 0x00003E48
		internal DerObjectIdentifier(DerObjectIdentifier oid, string branchID)
		{
			if (!DerObjectIdentifier.IsValidBranchID(branchID, 0))
			{
				throw new ArgumentException("string " + branchID + " not a valid OID branch", "branchID");
			}
			this.identifier = oid.Id + "." + branchID;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00005CA0 File Offset: 0x00003EA0
		internal DerObjectIdentifier(byte[] bytes)
		{
			this.identifier = DerObjectIdentifier.MakeOidStringFromBytes(bytes);
			this.body = Arrays.Clone(bytes);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00005CDC File Offset: 0x00003EDC
		public static DerObjectIdentifier GetInstance(object obj)
		{
			if (obj == null || obj is DerObjectIdentifier)
			{
				return (DerObjectIdentifier)obj;
			}
			if (obj is byte[])
			{
				return DerObjectIdentifier.FromOctetString((byte[])obj);
			}
			throw new ArgumentException("illegal object in GetInstance: " + obj.GetType().Name, "obj");
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00005D38 File Offset: 0x00003F38
		public string Id
		{
			get
			{
				return this.identifier;
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00005D40 File Offset: 0x00003F40
		public virtual DerObjectIdentifier Branch(string branchID)
		{
			return new DerObjectIdentifier(this, branchID);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00005D4C File Offset: 0x00003F4C
		private void WriteField(Stream outputStream, long fieldValue)
		{
			byte[] array = new byte[9];
			int num = 8;
			array[num] = (byte)(fieldValue & 127L);
			while (fieldValue >= 128L)
			{
				fieldValue >>= 7;
				array[--num] = (byte)((fieldValue & 127L) | 128L);
			}
			outputStream.Write(array, num, 9 - num);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00005DA4 File Offset: 0x00003FA4
		private void WriteField(Stream outputStream, BigInteger fieldValue)
		{
			int num = (fieldValue.BitLength + 6) / 7;
			if (num == 0)
			{
				outputStream.WriteByte(0);
			}
			else
			{
				BigInteger bigInteger = fieldValue;
				byte[] array = new byte[num];
				for (int i = num - 1; i >= 0; i--)
				{
					array[i] = (byte)((bigInteger.IntValue & 127) | 128);
					bigInteger = bigInteger.ShiftRight(7);
				}
				byte[] array2 = array;
				int num2 = num - 1;
				array2[num2] &= 127;
				outputStream.Write(array, 0, array.Length);
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00005E24 File Offset: 0x00004024
		private void DoOutput(MemoryStream bOut)
		{
			OidTokenizer oidTokenizer = new OidTokenizer(this.identifier);
			string text = oidTokenizer.NextToken();
			int num = int.Parse(text) * 40;
			text = oidTokenizer.NextToken();
			if (text.Length <= 18)
			{
				this.WriteField(bOut, (long)num + long.Parse(text));
			}
			else
			{
				this.WriteField(bOut, new BigInteger(text).Add(BigInteger.ValueOf((long)num)));
			}
			while (oidTokenizer.HasMoreTokens)
			{
				text = oidTokenizer.NextToken();
				if (text.Length <= 18)
				{
					this.WriteField(bOut, long.Parse(text));
				}
				else
				{
					this.WriteField(bOut, new BigInteger(text));
				}
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00005ED4 File Offset: 0x000040D4
		internal byte[] GetBody()
		{
			lock (this)
			{
				if (this.body == null)
				{
					MemoryStream memoryStream = new MemoryStream();
					this.DoOutput(memoryStream);
					this.body = memoryStream.ToArray();
				}
			}
			return this.body;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00005F30 File Offset: 0x00004130
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(6, this.GetBody());
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00005F40 File Offset: 0x00004140
		protected override int Asn1GetHashCode()
		{
			return this.identifier.GetHashCode();
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00005F50 File Offset: 0x00004150
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerObjectIdentifier derObjectIdentifier = asn1Object as DerObjectIdentifier;
			return derObjectIdentifier != null && this.identifier.Equals(derObjectIdentifier.identifier);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00005F80 File Offset: 0x00004180
		public override string ToString()
		{
			return this.identifier;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00005F88 File Offset: 0x00004188
		private static bool IsValidBranchID(string branchID, int start)
		{
			bool flag = false;
			int num = branchID.Length;
			while (--num >= start)
			{
				char c = branchID[num];
				if ('0' <= c && c <= '9')
				{
					flag = true;
				}
				else
				{
					if (c != '.')
					{
						return false;
					}
					if (!flag)
					{
						return false;
					}
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00005FE8 File Offset: 0x000041E8
		private static bool IsValidIdentifier(string identifier)
		{
			if (identifier.Length < 3 || identifier[1] != '.')
			{
				return false;
			}
			char c = identifier[0];
			return c >= '0' && c <= '2' && DerObjectIdentifier.IsValidBranchID(identifier, 2);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00006034 File Offset: 0x00004234
		private static string MakeOidStringFromBytes(byte[] bytes)
		{
			StringBuilder stringBuilder = new StringBuilder();
			long num = 0L;
			BigInteger bigInteger = null;
			bool flag = true;
			for (int num2 = 0; num2 != bytes.Length; num2++)
			{
				int num3 = (int)bytes[num2];
				if (num <= 72057594037927808L)
				{
					num += (long)(num3 & 127);
					if ((num3 & 128) == 0)
					{
						if (flag)
						{
							if (num < 40L)
							{
								stringBuilder.Append('0');
							}
							else if (num < 80L)
							{
								stringBuilder.Append('1');
								num -= 40L;
							}
							else
							{
								stringBuilder.Append('2');
								num -= 80L;
							}
							flag = false;
						}
						stringBuilder.Append('.');
						stringBuilder.Append(num);
						num = 0L;
					}
					else
					{
						num <<= 7;
					}
				}
				else
				{
					if (bigInteger == null)
					{
						bigInteger = BigInteger.ValueOf(num);
					}
					bigInteger = bigInteger.Or(BigInteger.ValueOf((long)(num3 & 127)));
					if ((num3 & 128) == 0)
					{
						if (flag)
						{
							stringBuilder.Append('2');
							bigInteger = bigInteger.Subtract(BigInteger.ValueOf(80L));
							flag = false;
						}
						stringBuilder.Append('.');
						stringBuilder.Append(bigInteger);
						bigInteger = null;
						num = 0L;
					}
					else
					{
						bigInteger = bigInteger.ShiftLeft(7);
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00006174 File Offset: 0x00004374
		internal static DerObjectIdentifier FromOctetString(byte[] enc)
		{
			int hashCode = Arrays.GetHashCode(enc);
			int num = hashCode & 1023;
			object obj = DerObjectIdentifier.cache;
			DerObjectIdentifier result;
			lock (obj)
			{
				DerObjectIdentifier derObjectIdentifier = DerObjectIdentifier.cache[num];
				if (derObjectIdentifier != null && Arrays.AreEqual(enc, derObjectIdentifier.GetBody()))
				{
					result = derObjectIdentifier;
				}
				else
				{
					result = (DerObjectIdentifier.cache[num] = new DerObjectIdentifier(enc));
				}
			}
			return result;
		}

		// Token: 0x0400015A RID: 346
		private const long LONG_LIMIT = 72057594037927808L;

		// Token: 0x0400015B RID: 347
		private readonly string identifier;

		// Token: 0x0400015C RID: 348
		private byte[] body = null;

		// Token: 0x0400015D RID: 349
		private static readonly DerObjectIdentifier[] cache = new DerObjectIdentifier[1024];
	}
}

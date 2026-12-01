using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200004B RID: 75
	public class DerEnumerated : Asn1Object
	{
		// Token: 0x060000BA RID: 186 RVA: 0x00004F18 File Offset: 0x00003118
		public DerEnumerated(int val)
		{
			this.bytes = BigInteger.ValueOf((long)val).ToByteArray();
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004F34 File Offset: 0x00003134
		public DerEnumerated(byte[] bytes)
		{
			this.bytes = bytes;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004F54 File Offset: 0x00003154
		public static DerEnumerated GetInstance(object obj)
		{
			if (obj == null || obj is DerEnumerated)
			{
				return (DerEnumerated)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + obj.GetType().Name);
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00004F88 File Offset: 0x00003188
		public BigInteger Value
		{
			get
			{
				return new BigInteger(this.bytes);
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004F98 File Offset: 0x00003198
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(10, this.bytes);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004FA8 File Offset: 0x000031A8
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerEnumerated derEnumerated = asn1Object as DerEnumerated;
			return derEnumerated != null && Arrays.AreEqual(this.bytes, derEnumerated.bytes);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004FD8 File Offset: 0x000031D8
		protected override int Asn1GetHashCode()
		{
			return Arrays.GetHashCode(this.bytes);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004FE8 File Offset: 0x000031E8
		internal static DerEnumerated FromOctetString(byte[] enc)
		{
			if (enc.Length == 0)
			{
				throw new ArgumentException("ENUMERATED has zero length", "enc");
			}
			if (enc.Length == 1)
			{
				int num = (int)enc[0];
				if (num < DerEnumerated.cache.Length)
				{
					DerEnumerated derEnumerated = DerEnumerated.cache[num];
					if (derEnumerated != null)
					{
						return derEnumerated;
					}
					return DerEnumerated.cache[num] = new DerEnumerated(Arrays.Clone(enc));
				}
			}
			return new DerEnumerated(Arrays.Clone(enc));
		}

		// Token: 0x0400014B RID: 331
		private readonly byte[] bytes;

		// Token: 0x0400014C RID: 332
		private static readonly DerEnumerated[] cache = new DerEnumerated[12];
	}
}

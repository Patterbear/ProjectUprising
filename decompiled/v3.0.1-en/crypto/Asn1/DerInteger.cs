using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000051 RID: 81
	public class DerInteger : Asn1Object
	{
		// Token: 0x060000EC RID: 236 RVA: 0x00005958 File Offset: 0x00003B58
		public DerInteger(int value)
		{
			this.bytes = BigInteger.ValueOf((long)value).ToByteArray();
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00005974 File Offset: 0x00003B74
		public DerInteger(BigInteger value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.bytes = value.ToByteArray();
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000599C File Offset: 0x00003B9C
		public DerInteger(byte[] bytes)
		{
			this.bytes = bytes;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000059AC File Offset: 0x00003BAC
		public static DerInteger GetInstance(object obj)
		{
			if (obj == null || obj is DerInteger)
			{
				return (DerInteger)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + obj.GetType().Name);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000059E0 File Offset: 0x00003BE0
		public static DerInteger GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerInteger)
			{
				return DerInteger.GetInstance(@object);
			}
			return new DerInteger(Asn1OctetString.GetInstance(@object).GetOctets());
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00005A30 File Offset: 0x00003C30
		public BigInteger Value
		{
			get
			{
				return new BigInteger(this.bytes);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00005A40 File Offset: 0x00003C40
		public BigInteger PositiveValue
		{
			get
			{
				return new BigInteger(1, this.bytes);
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00005A50 File Offset: 0x00003C50
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(2, this.bytes);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00005A60 File Offset: 0x00003C60
		protected override int Asn1GetHashCode()
		{
			return Arrays.GetHashCode(this.bytes);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00005A70 File Offset: 0x00003C70
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerInteger derInteger = asn1Object as DerInteger;
			return derInteger != null && Arrays.AreEqual(this.bytes, derInteger.bytes);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00005AA0 File Offset: 0x00003CA0
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x04000156 RID: 342
		private readonly byte[] bytes;
	}
}

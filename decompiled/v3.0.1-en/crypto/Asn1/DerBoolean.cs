using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200004A RID: 74
	public class DerBoolean : Asn1Object
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x00004D9C File Offset: 0x00002F9C
		public DerBoolean(byte[] val)
		{
			if (val.Length != 1)
			{
				throw new ArgumentException("byte value should have 1 byte in it", "val");
			}
			this.value = val[0];
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004DC8 File Offset: 0x00002FC8
		private DerBoolean(bool value)
		{
			this.value = ((!value) ? 0 : byte.MaxValue);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00004E00 File Offset: 0x00003000
		public static DerBoolean GetInstance(object obj)
		{
			if (obj == null || obj is DerBoolean)
			{
				return (DerBoolean)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + obj.GetType().Name);
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00004E34 File Offset: 0x00003034
		public bool IsTrue
		{
			get
			{
				return this.value != 0;
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004E44 File Offset: 0x00003044
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(1, new byte[]
			{
				this.value
			});
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00004E5C File Offset: 0x0000305C
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerBoolean derBoolean = asn1Object as DerBoolean;
			return derBoolean != null && this.IsTrue == derBoolean.IsTrue;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004E88 File Offset: 0x00003088
		protected override int Asn1GetHashCode()
		{
			return this.IsTrue.GetHashCode();
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00004EA4 File Offset: 0x000030A4
		public override string ToString()
		{
			return (!this.IsTrue) ? "FALSE" : "TRUE";
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004EC0 File Offset: 0x000030C0
		internal static DerBoolean FromOctetString(byte[] value)
		{
			if (value.Length != 1)
			{
				throw new ArgumentException("BOOLEAN value should have 1 byte in it", "value");
			}
			byte b = value[0];
			return (b != 0) ? ((b != byte.MaxValue) ? new DerBoolean(value) : DerBoolean.True) : DerBoolean.False;
		}

		// Token: 0x04000148 RID: 328
		private readonly byte value;

		// Token: 0x04000149 RID: 329
		public static readonly DerBoolean False = new DerBoolean(false);

		// Token: 0x0400014A RID: 330
		public static readonly DerBoolean True = new DerBoolean(true);
	}
}

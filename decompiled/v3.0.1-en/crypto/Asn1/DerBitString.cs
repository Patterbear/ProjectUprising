using System;
using System.Text;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000048 RID: 72
	public class DerBitString : DerStringBase
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x00004A88 File Offset: 0x00002C88
		public DerBitString(byte[] data, int padBits)
		{
			this.data = data;
			this.padBits = padBits;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004AA0 File Offset: 0x00002CA0
		public DerBitString(byte[] data)
		{
			this.data = data;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004ACC File Offset: 0x00002CCC
		public static DerBitString GetInstance(object obj)
		{
			if (obj == null || obj is DerBitString)
			{
				return (DerBitString)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + obj.GetType().Name);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004B00 File Offset: 0x00002D00
		public static DerBitString GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerBitString)
			{
				return DerBitString.GetInstance(@object);
			}
			return DerBitString.FromAsn1Octets(((Asn1OctetString)@object).GetOctets());
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004B3C File Offset: 0x00002D3C
		public byte[] GetBytes()
		{
			return this.data;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00004B44 File Offset: 0x00002D44
		public int PadBits
		{
			get
			{
				return this.padBits;
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004B4C File Offset: 0x00002D4C
		internal override void Encode(DerOutputStream derOut)
		{
			byte[] array = new byte[this.GetBytes().Length + 1];
			array[0] = (byte)this.PadBits;
			Array.Copy(this.GetBytes(), 0, array, 1, array.Length - 1);
			derOut.WriteEncoded(3, array);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004B90 File Offset: 0x00002D90
		protected override int Asn1GetHashCode()
		{
			return this.padBits.GetHashCode() ^ Arrays.GetHashCode(this.data);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004BB8 File Offset: 0x00002DB8
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerBitString derBitString = asn1Object as DerBitString;
			return derBitString != null && this.padBits == derBitString.padBits && Arrays.AreEqual(this.data, derBitString.data);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004BFC File Offset: 0x00002DFC
		public override string GetString()
		{
			StringBuilder stringBuilder = new StringBuilder("#");
			byte[] derEncoded = base.GetDerEncoded();
			for (int num = 0; num != derEncoded.Length; num++)
			{
				uint num2 = (uint)derEncoded[num];
				stringBuilder.Append(DerBitString.table[(int)((UIntPtr)(num2 >> 4 & 15U))]);
				stringBuilder.Append(DerBitString.table[(int)(derEncoded[num] & 15)]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004C60 File Offset: 0x00002E60
		internal static DerBitString FromAsn1Octets(byte[] octets)
		{
			if (octets.Length < 1)
			{
				throw new ArgumentException("truncated BIT STRING detected");
			}
			int num = (int)octets[0];
			byte[] array = new byte[octets.Length - 1];
			Array.Copy(octets, 1, array, 0, array.Length);
			return new DerBitString(array, num);
		}

		// Token: 0x04000144 RID: 324
		private static readonly char[] table = new char[]
		{
			'0',
			'1',
			'2',
			'3',
			'4',
			'5',
			'6',
			'7',
			'8',
			'9',
			'A',
			'B',
			'C',
			'D',
			'E',
			'F'
		};

		// Token: 0x04000145 RID: 325
		private readonly byte[] data;

		// Token: 0x04000146 RID: 326
		private readonly int padBits;
	}
}

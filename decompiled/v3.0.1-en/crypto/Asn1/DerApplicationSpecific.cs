using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000047 RID: 71
	public class DerApplicationSpecific : Asn1Object
	{
		// Token: 0x06000096 RID: 150 RVA: 0x00004818 File Offset: 0x00002A18
		internal DerApplicationSpecific(bool isConstructed, int tag, byte[] octets)
		{
			this.isConstructed = isConstructed;
			this.tag = tag;
			this.octets = octets;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004838 File Offset: 0x00002A38
		public DerApplicationSpecific(int tagNo, Asn1EncodableVector vec)
		{
			this.tag = tagNo;
			this.isConstructed = true;
			MemoryStream memoryStream = new MemoryStream();
			for (int num = 0; num != vec.Count; num++)
			{
				try
				{
					byte[] derEncoded = vec[num].GetDerEncoded();
					memoryStream.Write(derEncoded, 0, derEncoded.Length);
				}
				catch (IOException innerException)
				{
					throw new InvalidOperationException("malformed object", innerException);
				}
			}
			this.octets = memoryStream.ToArray();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000048C4 File Offset: 0x00002AC4
		public bool IsConstructed()
		{
			return this.isConstructed;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000048CC File Offset: 0x00002ACC
		public byte[] GetContents()
		{
			return this.octets;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000048D4 File Offset: 0x00002AD4
		public int ApplicationTag
		{
			get
			{
				return this.tag;
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000048DC File Offset: 0x00002ADC
		public Asn1Object GetObject(int derTagNo)
		{
			if (derTagNo >= 31)
			{
				throw new IOException("unsupported tag number");
			}
			byte[] encoded = base.GetEncoded();
			byte[] array = this.ReplaceTagNumber(derTagNo, encoded);
			if ((encoded[0] & 32) != 0)
			{
				byte[] array2 = array;
				int num = 0;
				array2[num] |= 32;
			}
			return Asn1Object.FromByteArray(array);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000492C File Offset: 0x00002B2C
		internal override void Encode(DerOutputStream derOut)
		{
			int num = 64;
			if (this.isConstructed)
			{
				num |= 32;
			}
			derOut.WriteEncoded(num, this.tag, this.octets);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004960 File Offset: 0x00002B60
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerApplicationSpecific derApplicationSpecific = asn1Object as DerApplicationSpecific;
			return derApplicationSpecific != null && (this.isConstructed == derApplicationSpecific.isConstructed && this.tag == derApplicationSpecific.tag) && Arrays.AreEqual(this.octets, derApplicationSpecific.octets);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000049B4 File Offset: 0x00002BB4
		protected override int Asn1GetHashCode()
		{
			return this.isConstructed.GetHashCode() ^ this.tag.GetHashCode() ^ Arrays.GetHashCode(this.octets);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000049EC File Offset: 0x00002BEC
		private byte[] ReplaceTagNumber(int newTag, byte[] input)
		{
			int num = (int)(input[0] & 31);
			int num2 = 1;
			if (num == 31)
			{
				num = 0;
				int num3 = (int)(input[num2++] & byte.MaxValue);
				if ((num3 & 127) == 0)
				{
					throw new InvalidOperationException("corrupted stream - invalid high tag number found");
				}
				while (num3 >= 0 && (num3 & 128) != 0)
				{
					num |= (num3 & 127);
					num <<= 7;
					num3 = (int)(input[num2++] & byte.MaxValue);
				}
				num |= (num3 & 127);
			}
			byte[] array = new byte[input.Length - num2 + 1];
			Array.Copy(input, num2, array, 1, array.Length - 1);
			array[0] = (byte)newTag;
			return array;
		}

		// Token: 0x04000141 RID: 321
		private readonly bool isConstructed;

		// Token: 0x04000142 RID: 322
		private readonly int tag;

		// Token: 0x04000143 RID: 323
		private readonly byte[] octets;
	}
}

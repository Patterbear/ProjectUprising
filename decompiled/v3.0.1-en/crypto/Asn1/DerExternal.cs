using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200004C RID: 76
	public class DerExternal : Asn1Object
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00005058 File Offset: 0x00003258
		public DerExternal(Asn1EncodableVector vector)
		{
			int num = 0;
			Asn1Object objFromVector = DerExternal.GetObjFromVector(vector, num);
			if (objFromVector is DerObjectIdentifier)
			{
				this.directReference = (DerObjectIdentifier)objFromVector;
				num++;
				objFromVector = DerExternal.GetObjFromVector(vector, num);
			}
			if (objFromVector is DerInteger)
			{
				this.indirectReference = (DerInteger)objFromVector;
				num++;
				objFromVector = DerExternal.GetObjFromVector(vector, num);
			}
			if (!(objFromVector is DerTaggedObject))
			{
				this.dataValueDescriptor = objFromVector;
				num++;
				objFromVector = DerExternal.GetObjFromVector(vector, num);
			}
			if (!(objFromVector is DerTaggedObject))
			{
				throw new InvalidOperationException("No tagged object found in vector. Structure doesn't seem to be of type External");
			}
			if (vector.Count != num + 1)
			{
				throw new ArgumentException("input vector too large", "vector");
			}
			if (!(objFromVector is DerTaggedObject))
			{
				throw new ArgumentException("No tagged object found in vector. Structure doesn't seem to be of type External", "vector");
			}
			DerTaggedObject derTaggedObject = (DerTaggedObject)objFromVector;
			this.Encoding = derTaggedObject.TagNo;
			if (this.encoding < 0 || this.encoding > 2)
			{
				throw new InvalidOperationException("invalid encoding value");
			}
			this.externalContent = derTaggedObject.GetObject();
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000516C File Offset: 0x0000336C
		internal override void Encode(DerOutputStream derOut)
		{
			MemoryStream memoryStream = new MemoryStream();
			DerExternal.WriteEncodable(memoryStream, this.directReference);
			DerExternal.WriteEncodable(memoryStream, this.indirectReference);
			DerExternal.WriteEncodable(memoryStream, this.dataValueDescriptor);
			DerExternal.WriteEncodable(memoryStream, new DerTaggedObject(8, this.externalContent));
			derOut.WriteEncoded(32, 8, memoryStream.ToArray());
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000051C4 File Offset: 0x000033C4
		protected override int Asn1GetHashCode()
		{
			int num = this.externalContent.GetHashCode();
			if (this.directReference != null)
			{
				num ^= this.directReference.GetHashCode();
			}
			if (this.indirectReference != null)
			{
				num ^= this.indirectReference.GetHashCode();
			}
			if (this.dataValueDescriptor != null)
			{
				num ^= this.dataValueDescriptor.GetHashCode();
			}
			return num;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000522C File Offset: 0x0000342C
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			if (this == asn1Object)
			{
				return true;
			}
			DerExternal derExternal = asn1Object as DerExternal;
			return derExternal != null && (object.Equals(this.directReference, derExternal.directReference) && object.Equals(this.indirectReference, derExternal.indirectReference) && object.Equals(this.dataValueDescriptor, derExternal.dataValueDescriptor)) && this.externalContent.Equals(derExternal.externalContent);
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000052A8 File Offset: 0x000034A8
		public Asn1Object DataValueDescriptor
		{
			get
			{
				return this.dataValueDescriptor;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x000052B0 File Offset: 0x000034B0
		public DerObjectIdentifier DirectReference
		{
			get
			{
				return this.directReference;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x000052B8 File Offset: 0x000034B8
		// (set) Token: 0x060000CA RID: 202 RVA: 0x000052C0 File Offset: 0x000034C0
		public int Encoding
		{
			get
			{
				return this.encoding;
			}
			set
			{
				if (this.encoding < 0 || this.encoding > 2)
				{
					throw new InvalidOperationException("invalid encoding value: " + this.encoding);
				}
				this.encoding = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000052FC File Offset: 0x000034FC
		public Asn1Object ExternalContent
		{
			get
			{
				return this.externalContent;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00005304 File Offset: 0x00003504
		public DerInteger IndirectReference
		{
			get
			{
				return this.indirectReference;
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000530C File Offset: 0x0000350C
		private static Asn1Object GetObjFromVector(Asn1EncodableVector v, int index)
		{
			if (v.Count <= index)
			{
				throw new ArgumentException("too few objects in input vector", "v");
			}
			return v[index].ToAsn1Object();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00005338 File Offset: 0x00003538
		private static void WriteEncodable(MemoryStream ms, Asn1Encodable e)
		{
			if (e != null)
			{
				byte[] derEncoded = e.GetDerEncoded();
				ms.Write(derEncoded, 0, derEncoded.Length);
			}
		}

		// Token: 0x0400014D RID: 333
		private DerObjectIdentifier directReference;

		// Token: 0x0400014E RID: 334
		private DerInteger indirectReference;

		// Token: 0x0400014F RID: 335
		private Asn1Object dataValueDescriptor;

		// Token: 0x04000150 RID: 336
		private int encoding;

		// Token: 0x04000151 RID: 337
		private Asn1Object externalContent;
	}
}

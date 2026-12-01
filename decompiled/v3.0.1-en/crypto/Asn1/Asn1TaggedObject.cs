using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000033 RID: 51
	public abstract class Asn1TaggedObject : Asn1Object, Asn1TaggedObjectParser, IAsn1Convertible
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00003540 File Offset: 0x00001740
		protected Asn1TaggedObject(int tagNo, Asn1Encodable obj)
		{
			this.explicitly = true;
			this.tagNo = tagNo;
			this.obj = obj;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003564 File Offset: 0x00001764
		protected Asn1TaggedObject(bool explicitly, int tagNo, Asn1Encodable obj)
		{
			this.explicitly = (explicitly || obj is IAsn1Choice);
			this.tagNo = tagNo;
			this.obj = obj;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000359C File Offset: 0x0000179C
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			Asn1TaggedObject asn1TaggedObject = asn1Object as Asn1TaggedObject;
			return asn1TaggedObject != null && (this.tagNo == asn1TaggedObject.tagNo && this.explicitly == asn1TaggedObject.explicitly) && object.Equals(this.GetObject(), asn1TaggedObject.GetObject());
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000035F0 File Offset: 0x000017F0
		protected override int Asn1GetHashCode()
		{
			int num = this.tagNo.GetHashCode();
			if (this.obj != null)
			{
				num ^= this.obj.GetHashCode();
			}
			return num;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003624 File Offset: 0x00001824
		public int TagNo
		{
			get
			{
				return this.tagNo;
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000362C File Offset: 0x0000182C
		public bool IsExplicit()
		{
			return this.explicitly;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003634 File Offset: 0x00001834
		public bool IsEmpty()
		{
			return false;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003638 File Offset: 0x00001838
		public Asn1Object GetObject()
		{
			if (this.obj != null)
			{
				return this.obj.ToAsn1Object();
			}
			return null;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003654 File Offset: 0x00001854
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"[",
				this.tagNo,
				"]",
				this.obj
			});
		}

		// Token: 0x04000105 RID: 261
		internal int tagNo;

		// Token: 0x04000106 RID: 262
		internal bool explicitly = true;

		// Token: 0x04000107 RID: 263
		internal Asn1Encodable obj;
	}
}

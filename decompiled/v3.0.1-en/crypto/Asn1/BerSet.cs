using System;
using System.Collections;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200003C RID: 60
	public class BerSet : DerSet
	{
		// Token: 0x06000074 RID: 116 RVA: 0x00003A30 File Offset: 0x00001C30
		public BerSet()
		{
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003A38 File Offset: 0x00001C38
		internal BerSet(Asn1EncodableVector v, bool needsSorting) : base(v, needsSorting)
		{
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003A50 File Offset: 0x00001C50
		internal override void Encode(DerOutputStream derOut)
		{
			if (derOut is Asn1OutputStream || derOut is BerOutputStream)
			{
				derOut.WriteByte(49);
				derOut.WriteByte(128);
				IEnumerator enumerator = this.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						Asn1Encodable obj2 = (Asn1Encodable)obj;
						derOut.WriteObject(obj2);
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
				derOut.WriteByte(0);
				derOut.WriteByte(0);
			}
			else
			{
				base.Encode(derOut);
			}
		}

		// Token: 0x0400010F RID: 271
		public new static readonly BerSet Empty = new BerSet();
	}
}

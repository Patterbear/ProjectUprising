using System;
using System.Collections;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200003A RID: 58
	public class BerSequence : DerSequence
	{
		// Token: 0x0600006C RID: 108 RVA: 0x0000391C File Offset: 0x00001B1C
		public BerSequence()
		{
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003924 File Offset: 0x00001B24
		public BerSequence(Asn1Encodable obj) : base(obj)
		{
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003930 File Offset: 0x00001B30
		public BerSequence(Asn1EncodableVector v) : base(v)
		{
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003948 File Offset: 0x00001B48
		public new static BerSequence FromVector(Asn1EncodableVector v)
		{
			return (v.Count >= 1) ? new BerSequence(v) : BerSequence.Empty;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003968 File Offset: 0x00001B68
		internal override void Encode(DerOutputStream derOut)
		{
			if (derOut is Asn1OutputStream || derOut is BerOutputStream)
			{
				derOut.WriteByte(48);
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

		// Token: 0x0400010D RID: 269
		public new static readonly BerSequence Empty = new BerSequence();
	}
}

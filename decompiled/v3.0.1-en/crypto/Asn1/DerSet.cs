using System;
using System.Collections;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200005B RID: 91
	public class DerSet : Asn1Set
	{
		// Token: 0x06000133 RID: 307 RVA: 0x00006728 File Offset: 0x00004928
		public DerSet() : base(0)
		{
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00006734 File Offset: 0x00004934
		public DerSet(Asn1Encodable obj) : base(1)
		{
			base.AddObject(obj);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00006744 File Offset: 0x00004944
		public DerSet(Asn1EncodableVector v) : this(v, true)
		{
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00006750 File Offset: 0x00004950
		internal DerSet(Asn1EncodableVector v, bool needsSorting) : base(v.Count)
		{
			IEnumerator enumerator = v.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Asn1Encodable obj2 = (Asn1Encodable)obj;
					base.AddObject(obj2);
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
			if (needsSorting)
			{
				base.Sort();
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000067D4 File Offset: 0x000049D4
		internal static DerSet FromVector(Asn1EncodableVector v, bool needsSorting)
		{
			return (v.Count >= 1) ? new DerSet(v, needsSorting) : DerSet.Empty;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000067F4 File Offset: 0x000049F4
		internal override void Encode(DerOutputStream derOut)
		{
			MemoryStream memoryStream = new MemoryStream();
			DerOutputStream derOutputStream = new DerOutputStream(memoryStream);
			IEnumerator enumerator = this.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Asn1Encodable obj2 = (Asn1Encodable)obj;
					derOutputStream.WriteObject(obj2);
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
			derOutputStream.Close();
			byte[] bytes = memoryStream.ToArray();
			derOut.WriteEncoded(49, bytes);
		}

		// Token: 0x04000162 RID: 354
		public static readonly DerSet Empty = new DerSet();
	}
}

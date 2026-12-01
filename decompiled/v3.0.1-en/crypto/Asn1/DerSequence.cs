using System;
using System.Collections;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000059 RID: 89
	public class DerSequence : Asn1Sequence
	{
		// Token: 0x0600012A RID: 298 RVA: 0x00006590 File Offset: 0x00004790
		public DerSequence() : base(0)
		{
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000659C File Offset: 0x0000479C
		public DerSequence(Asn1Encodable obj) : base(1)
		{
			base.AddObject(obj);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000065AC File Offset: 0x000047AC
		public DerSequence(params Asn1Encodable[] v) : base(v.Length)
		{
			foreach (Asn1Encodable obj in v)
			{
				base.AddObject(obj);
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000065E4 File Offset: 0x000047E4
		public DerSequence(Asn1EncodableVector v) : base(v.Count)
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
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000665C File Offset: 0x0000485C
		public static DerSequence FromVector(Asn1EncodableVector v)
		{
			return (v.Count >= 1) ? new DerSequence(v) : DerSequence.Empty;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000667C File Offset: 0x0000487C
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
			derOut.WriteEncoded(48, bytes);
		}

		// Token: 0x04000160 RID: 352
		public static readonly DerSequence Empty = new DerSequence();
	}
}

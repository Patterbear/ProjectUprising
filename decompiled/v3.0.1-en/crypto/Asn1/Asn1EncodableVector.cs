using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000024 RID: 36
	public class Asn1EncodableVector : IEnumerable
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002158 File Offset: 0x00000358
		public Asn1EncodableVector(params Asn1Encodable[] v)
		{
			this.Add(v);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002174 File Offset: 0x00000374
		public void Add(params Asn1Encodable[] objs)
		{
			foreach (Asn1Encodable value in objs)
			{
				this.v.Add(value);
			}
		}

		// Token: 0x17000001 RID: 1
		public Asn1Encodable this[int index]
		{
			get
			{
				return (Asn1Encodable)this.v[index];
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000021BC File Offset: 0x000003BC
		public int Count
		{
			get
			{
				return this.v.Count;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000021CC File Offset: 0x000003CC
		public IEnumerator GetEnumerator()
		{
			return this.v.GetEnumerator();
		}

		// Token: 0x040000FC RID: 252
		private IList v = Platform.CreateArrayList();
	}
}

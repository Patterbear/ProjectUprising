using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000074 RID: 116
	public class OidTokenizer
	{
		// Token: 0x06000184 RID: 388 RVA: 0x00007900 File Offset: 0x00005B00
		public OidTokenizer(string oid)
		{
			this.oid = oid;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00007910 File Offset: 0x00005B10
		public bool HasMoreTokens
		{
			get
			{
				return this.index != -1;
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00007920 File Offset: 0x00005B20
		public string NextToken()
		{
			if (this.index == -1)
			{
				return null;
			}
			int num = this.oid.IndexOf('.', this.index);
			if (num == -1)
			{
				string result = this.oid.Substring(this.index);
				this.index = -1;
				return result;
			}
			string result2 = this.oid.Substring(this.index, num - this.index);
			this.index = num + 1;
			return result2;
		}

		// Token: 0x040001BE RID: 446
		private string oid;

		// Token: 0x040001BF RID: 447
		private int index;
	}
}

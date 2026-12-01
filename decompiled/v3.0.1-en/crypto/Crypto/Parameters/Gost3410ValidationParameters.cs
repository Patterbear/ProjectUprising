using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200014B RID: 331
	public class Gost3410ValidationParameters
	{
		// Token: 0x06000669 RID: 1641 RVA: 0x00026BD4 File Offset: 0x00024DD4
		public override bool Equals(object obj)
		{
			Gost3410ValidationParameters gost3410ValidationParameters = obj as Gost3410ValidationParameters;
			return gost3410ValidationParameters != null && gost3410ValidationParameters.c == this.c && gost3410ValidationParameters.x0 == this.x0 && gost3410ValidationParameters.cL == this.cL && gost3410ValidationParameters.x0L == this.x0L;
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00026C34 File Offset: 0x00024E34
		public override int GetHashCode()
		{
			return this.c.GetHashCode() ^ this.x0.GetHashCode() ^ this.cL.GetHashCode() ^ this.x0L.GetHashCode();
		}

		// Token: 0x040005FF RID: 1535
		private int x0;

		// Token: 0x04000600 RID: 1536
		private int c;

		// Token: 0x04000601 RID: 1537
		private long x0L;

		// Token: 0x04000602 RID: 1538
		private long cL;
	}
}

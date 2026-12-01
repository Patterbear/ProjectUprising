using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200005D RID: 93
	public abstract class DerStringBase : Asn1Object, IAsn1String
	{
		// Token: 0x0600013D RID: 317
		public abstract string GetString();

		// Token: 0x0600013E RID: 318 RVA: 0x000068A8 File Offset: 0x00004AA8
		public override string ToString()
		{
			return this.GetString();
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000068B0 File Offset: 0x00004AB0
		protected override int Asn1GetHashCode()
		{
			return this.GetString().GetHashCode();
		}
	}
}

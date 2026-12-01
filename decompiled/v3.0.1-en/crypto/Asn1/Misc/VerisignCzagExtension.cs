using System;

namespace Org.BouncyCastle.Asn1.Misc
{
	// Token: 0x0200006E RID: 110
	public class VerisignCzagExtension : DerIA5String
	{
		// Token: 0x06000175 RID: 373 RVA: 0x00007244 File Offset: 0x00005444
		public VerisignCzagExtension(DerIA5String str) : base(str.GetString())
		{
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00007254 File Offset: 0x00005454
		public override string ToString()
		{
			return "VerisignCzagExtension: " + this.GetString();
		}
	}
}

using System;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020000DB RID: 219
	public class X962Parameters : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x060002FE RID: 766 RVA: 0x0000EB4C File Offset: 0x0000CD4C
		public X962Parameters(Asn1Object obj)
		{
			this._params = obj;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000EB5C File Offset: 0x0000CD5C
		public bool IsNamedCurve
		{
			get
			{
				return this._params is DerObjectIdentifier;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000300 RID: 768 RVA: 0x0000EB6C File Offset: 0x0000CD6C
		public Asn1Object Parameters
		{
			get
			{
				return this._params;
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000EB74 File Offset: 0x0000CD74
		public override Asn1Object ToAsn1Object()
		{
			return this._params;
		}

		// Token: 0x040003B4 RID: 948
		private readonly Asn1Object _params;
	}
}

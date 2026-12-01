using System;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020000DE RID: 222
	public abstract class X9ECParametersHolder
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0000F1D0 File Offset: 0x0000D3D0
		public X9ECParameters Parameters
		{
			get
			{
				if (this.parameters == null)
				{
					this.parameters = this.CreateParameters();
				}
				return this.parameters;
			}
		}

		// Token: 0x06000312 RID: 786
		protected abstract X9ECParameters CreateParameters();

		// Token: 0x040003BE RID: 958
		private X9ECParameters parameters;
	}
}

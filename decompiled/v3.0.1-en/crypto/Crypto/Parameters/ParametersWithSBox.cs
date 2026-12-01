using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200014F RID: 335
	public class ParametersWithSBox : ICipherParameters
	{
		// Token: 0x06000675 RID: 1653 RVA: 0x00026DD4 File Offset: 0x00024FD4
		public ParametersWithSBox(ICipherParameters parameters, byte[] sBox)
		{
			this.parameters = parameters;
			this.sBox = sBox;
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00026DEC File Offset: 0x00024FEC
		public byte[] GetSBox()
		{
			return this.sBox;
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x00026DF4 File Offset: 0x00024FF4
		public ICipherParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04000608 RID: 1544
		private ICipherParameters parameters;

		// Token: 0x04000609 RID: 1545
		private byte[] sBox;
	}
}

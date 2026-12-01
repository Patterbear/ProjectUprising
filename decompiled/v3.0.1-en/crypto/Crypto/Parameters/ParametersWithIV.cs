using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200014D RID: 333
	public class ParametersWithIV : ICipherParameters
	{
		// Token: 0x0600066E RID: 1646 RVA: 0x00026D20 File Offset: 0x00024F20
		public ParametersWithIV(ICipherParameters parameters, byte[] iv) : this(parameters, iv, 0, iv.Length)
		{
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00026D30 File Offset: 0x00024F30
		public ParametersWithIV(ICipherParameters parameters, byte[] iv, int ivOff, int ivLen)
		{
			if (iv == null)
			{
				throw new ArgumentNullException("iv");
			}
			this.parameters = parameters;
			this.iv = new byte[ivLen];
			Array.Copy(iv, ivOff, this.iv, 0, ivLen);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00026D70 File Offset: 0x00024F70
		public byte[] GetIV()
		{
			return (byte[])this.iv.Clone();
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00026D84 File Offset: 0x00024F84
		public ICipherParameters Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04000604 RID: 1540
		private readonly ICipherParameters parameters;

		// Token: 0x04000605 RID: 1541
		private readonly byte[] iv;
	}
}

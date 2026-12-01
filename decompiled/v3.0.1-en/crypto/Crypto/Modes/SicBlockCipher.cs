using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x02000132 RID: 306
	public class SicBlockCipher : IBlockCipher
	{
		// Token: 0x060005E6 RID: 1510 RVA: 0x000257F8 File Offset: 0x000239F8
		public SicBlockCipher(IBlockCipher cipher)
		{
			this.cipher = cipher;
			this.blockSize = cipher.GetBlockSize();
			this.IV = new byte[this.blockSize];
			this.counter = new byte[this.blockSize];
			this.counterOut = new byte[this.blockSize];
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00025854 File Offset: 0x00023A54
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (parameters is ParametersWithIV)
			{
				ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
				byte[] iv = parametersWithIV.GetIV();
				Array.Copy(iv, 0, this.IV, 0, this.IV.Length);
				this.Reset();
				if (parametersWithIV.Parameters != null)
				{
					this.cipher.Init(true, parametersWithIV.Parameters);
				}
				return;
			}
			throw new ArgumentException("SIC mode requires ParametersWithIV", "parameters");
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x000258C8 File Offset: 0x00023AC8
		public int GetBlockSize()
		{
			return this.cipher.GetBlockSize();
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x000258D8 File Offset: 0x00023AD8
		public int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			this.cipher.ProcessBlock(this.counter, 0, this.counterOut, 0);
			for (int i = 0; i < this.counterOut.Length; i++)
			{
				output[outOff + i] = (this.counterOut[i] ^ input[inOff + i]);
			}
			int num = this.counter.Length;
			while (--num >= 0)
			{
				byte[] array = this.counter;
				int num2 = num;
				if ((array[num2] += 1) != 0)
				{
					break;
				}
			}
			return this.counter.Length;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00025968 File Offset: 0x00023B68
		public void Reset()
		{
			Array.Copy(this.IV, 0, this.counter, 0, this.counter.Length);
			this.cipher.Reset();
		}

		// Token: 0x040005C4 RID: 1476
		private readonly IBlockCipher cipher;

		// Token: 0x040005C5 RID: 1477
		private readonly int blockSize;

		// Token: 0x040005C6 RID: 1478
		private readonly byte[] IV;

		// Token: 0x040005C7 RID: 1479
		private readonly byte[] counter;

		// Token: 0x040005C8 RID: 1480
		private readonly byte[] counterOut;
	}
}

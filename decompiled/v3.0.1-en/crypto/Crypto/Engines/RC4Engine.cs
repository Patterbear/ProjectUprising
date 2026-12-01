using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x02000110 RID: 272
	public class RC4Engine : IStreamCipher
	{
		// Token: 0x0600051C RID: 1308 RVA: 0x000216F8 File Offset: 0x0001F8F8
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (parameters is KeyParameter)
			{
				this.workingKey = ((KeyParameter)parameters).GetKey();
				this.SetKey(this.workingKey);
				return;
			}
			throw new ArgumentException("invalid parameter passed to RC4 init - " + parameters.GetType().ToString());
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x00021748 File Offset: 0x0001F948
		public string AlgorithmName
		{
			get
			{
				return "RC4";
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00021750 File Offset: 0x0001F950
		public void ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff)
		{
			if (inOff + length > input.Length)
			{
				throw new DataLengthException("input buffer too short");
			}
			if (outOff + length > output.Length)
			{
				throw new DataLengthException("output buffer too short");
			}
			for (int i = 0; i < length; i++)
			{
				this.x = (this.x + 1 & 255);
				this.y = ((int)this.engineState[this.x] + this.y & 255);
				byte b = this.engineState[this.x];
				this.engineState[this.x] = this.engineState[this.y];
				this.engineState[this.y] = b;
				output[i + outOff] = (input[i + inOff] ^ this.engineState[(int)(this.engineState[this.x] + this.engineState[this.y] & byte.MaxValue)]);
			}
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00021840 File Offset: 0x0001FA40
		public void Reset()
		{
			this.SetKey(this.workingKey);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00021850 File Offset: 0x0001FA50
		private void SetKey(byte[] keyBytes)
		{
			this.workingKey = keyBytes;
			this.x = 0;
			this.y = 0;
			if (this.engineState == null)
			{
				this.engineState = new byte[RC4Engine.STATE_LENGTH];
			}
			for (int i = 0; i < RC4Engine.STATE_LENGTH; i++)
			{
				this.engineState[i] = (byte)i;
			}
			int num = 0;
			int num2 = 0;
			for (int j = 0; j < RC4Engine.STATE_LENGTH; j++)
			{
				num2 = ((int)((keyBytes[num] & byte.MaxValue) + this.engineState[j]) + num2 & 255);
				byte b = this.engineState[j];
				this.engineState[j] = this.engineState[num2];
				this.engineState[num2] = b;
				num = (num + 1) % keyBytes.Length;
			}
		}

		// Token: 0x04000549 RID: 1353
		private static readonly int STATE_LENGTH = 256;

		// Token: 0x0400054A RID: 1354
		private byte[] engineState;

		// Token: 0x0400054B RID: 1355
		private int x;

		// Token: 0x0400054C RID: 1356
		private int y;

		// Token: 0x0400054D RID: 1357
		private byte[] workingKey;
	}
}

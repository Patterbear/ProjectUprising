using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x0200010D RID: 269
	public class DesEdeEngine : DesEngine
	{
		// Token: 0x06000501 RID: 1281 RVA: 0x000208F0 File Offset: 0x0001EAF0
		public override void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (!(parameters is KeyParameter))
			{
				throw new ArgumentException("invalid parameter passed to DESede init - " + parameters.GetType().ToString());
			}
			byte[] key = ((KeyParameter)parameters).GetKey();
			if (key.Length != 24 && key.Length != 16)
			{
				throw new ArgumentException("key size must be 16 or 24 bytes.");
			}
			this.forEncryption = forEncryption;
			byte[] array = new byte[8];
			Array.Copy(key, 0, array, 0, array.Length);
			this.workingKey1 = DesEngine.GenerateWorkingKey(forEncryption, array);
			byte[] array2 = new byte[8];
			Array.Copy(key, 8, array2, 0, array2.Length);
			this.workingKey2 = DesEngine.GenerateWorkingKey(!forEncryption, array2);
			if (key.Length == 24)
			{
				byte[] array3 = new byte[8];
				Array.Copy(key, 16, array3, 0, array3.Length);
				this.workingKey3 = DesEngine.GenerateWorkingKey(forEncryption, array3);
			}
			else
			{
				this.workingKey3 = this.workingKey1;
			}
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x000209D4 File Offset: 0x0001EBD4
		public override int GetBlockSize()
		{
			return 8;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000209D8 File Offset: 0x0001EBD8
		public override int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			if (this.workingKey1 == null)
			{
				throw new InvalidOperationException("DESede engine not initialised");
			}
			if (inOff + 8 > input.Length)
			{
				throw new DataLengthException("input buffer too short");
			}
			if (outOff + 8 > output.Length)
			{
				throw new DataLengthException("output buffer too short");
			}
			byte[] array = new byte[8];
			if (this.forEncryption)
			{
				DesEngine.DesFunc(this.workingKey1, input, inOff, array, 0);
				DesEngine.DesFunc(this.workingKey2, array, 0, array, 0);
				DesEngine.DesFunc(this.workingKey3, array, 0, output, outOff);
			}
			else
			{
				DesEngine.DesFunc(this.workingKey3, input, inOff, array, 0);
				DesEngine.DesFunc(this.workingKey2, array, 0, array, 0);
				DesEngine.DesFunc(this.workingKey1, array, 0, output, outOff);
			}
			return 8;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00020A9C File Offset: 0x0001EC9C
		public override void Reset()
		{
		}

		// Token: 0x04000529 RID: 1321
		private int[] workingKey1;

		// Token: 0x0400052A RID: 1322
		private int[] workingKey2;

		// Token: 0x0400052B RID: 1323
		private int[] workingKey3;

		// Token: 0x0400052C RID: 1324
		private bool forEncryption;
	}
}

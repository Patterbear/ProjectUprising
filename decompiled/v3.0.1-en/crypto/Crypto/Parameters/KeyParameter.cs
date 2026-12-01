using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x0200014C RID: 332
	public class KeyParameter : ICipherParameters
	{
		// Token: 0x0600066B RID: 1643 RVA: 0x00026C68 File Offset: 0x00024E68
		public KeyParameter(byte[] key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.key = (byte[])key.Clone();
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00026C94 File Offset: 0x00024E94
		public KeyParameter(byte[] key, int keyOff, int keyLen)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (keyOff < 0 || keyOff > key.Length)
			{
				throw new ArgumentOutOfRangeException("keyOff");
			}
			if (keyLen < 0 || keyOff + keyLen > key.Length)
			{
				throw new ArgumentOutOfRangeException("keyLen");
			}
			this.key = new byte[keyLen];
			Array.Copy(key, keyOff, this.key, 0, keyLen);
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00026D0C File Offset: 0x00024F0C
		public byte[] GetKey()
		{
			return (byte[])this.key.Clone();
		}

		// Token: 0x04000603 RID: 1539
		private readonly byte[] key;
	}
}

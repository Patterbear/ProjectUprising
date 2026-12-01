using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;

namespace EB
{
	// Token: 0x0200034C RID: 844
	public class Hmac
	{
		// Token: 0x0600149E RID: 5278 RVA: 0x0005452C File Offset: 0x0005272C
		public Hmac(Digest digest, byte[] key)
		{
			this._digest = digest;
			this._key = new KeyParameter(key);
			this._mac = new HMac(this._digest.Implementation);
			this._mac.Init(this._key);
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600149F RID: 5279 RVA: 0x0005457C File Offset: 0x0005277C
		public int DigestSize
		{
			get
			{
				return this._digest.DigestSize;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060014A0 RID: 5280 RVA: 0x0005458C File Offset: 0x0005278C
		public byte[] Key
		{
			get
			{
				return this._key.GetKey();
			}
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x0005459C File Offset: 0x0005279C
		public Hmac Reset()
		{
			this._mac.Reset();
			return this;
		}

		// Token: 0x060014A2 RID: 5282 RVA: 0x000545AC File Offset: 0x000527AC
		public Hmac Update(string data)
		{
			return this.Update(Encoding.GetBytes(data));
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x000545BC File Offset: 0x000527BC
		public Hmac Update(byte[] data)
		{
			return this.Update(data, 0, data.Length);
		}

		// Token: 0x060014A4 RID: 5284 RVA: 0x000545CC File Offset: 0x000527CC
		public Hmac Update(byte[] data, int offset, int length)
		{
			this._mac.BlockUpdate(data, offset, length);
			return this;
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x000545E0 File Offset: 0x000527E0
		public byte[] Final()
		{
			byte[] array = new byte[this.DigestSize];
			this._mac.DoFinal(array, 0);
			return array;
		}

		// Token: 0x060014A6 RID: 5286 RVA: 0x00054608 File Offset: 0x00052808
		public byte[] Hash(byte[] data)
		{
			this.Update(data);
			return this.Final();
		}

		// Token: 0x060014A7 RID: 5287 RVA: 0x00054618 File Offset: 0x00052818
		public static Hmac Sha1(byte[] key)
		{
			return new Hmac(Digest.Sha1(), key);
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x00054628 File Offset: 0x00052828
		public static Hmac MD5(byte[] key)
		{
			return new Hmac(Digest.MD5(), key);
		}

		// Token: 0x04000D8C RID: 3468
		private KeyParameter _key;

		// Token: 0x04000D8D RID: 3469
		private Digest _digest;

		// Token: 0x04000D8E RID: 3470
		private IMac _mac;
	}
}

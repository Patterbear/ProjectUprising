using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000134 RID: 308
	public class AeadParameters : ICipherParameters
	{
		// Token: 0x060005EC RID: 1516 RVA: 0x00025990 File Offset: 0x00023B90
		public AeadParameters(KeyParameter key, int macSize, byte[] nonce) : this(key, macSize, nonce, null)
		{
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0002599C File Offset: 0x00023B9C
		public AeadParameters(KeyParameter key, int macSize, byte[] nonce, byte[] associatedText)
		{
			this.key = key;
			this.nonce = nonce;
			this.macSize = macSize;
			this.associatedText = associatedText;
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x000259C4 File Offset: 0x00023BC4
		public virtual KeyParameter Key
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x000259CC File Offset: 0x00023BCC
		public virtual int MacSize
		{
			get
			{
				return this.macSize;
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x000259D4 File Offset: 0x00023BD4
		public virtual byte[] GetAssociatedText()
		{
			return this.associatedText;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x000259DC File Offset: 0x00023BDC
		public virtual byte[] GetNonce()
		{
			return this.nonce;
		}

		// Token: 0x040005C9 RID: 1481
		private readonly byte[] associatedText;

		// Token: 0x040005CA RID: 1482
		private readonly byte[] nonce;

		// Token: 0x040005CB RID: 1483
		private readonly KeyParameter key;

		// Token: 0x040005CC RID: 1484
		private readonly int macSize;
	}
}

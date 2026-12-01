using System;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020000C0 RID: 192
	public class DHPublicKey : Asn1Encodable
	{
		// Token: 0x060002AA RID: 682 RVA: 0x0000DBB4 File Offset: 0x0000BDB4
		public DHPublicKey(DerInteger y)
		{
			if (y == null)
			{
				throw new ArgumentNullException("y");
			}
			this.y = y;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000DBD4 File Offset: 0x0000BDD4
		public static DHPublicKey GetInstance(object obj)
		{
			if (obj == null || obj is DHPublicKey)
			{
				return (DHPublicKey)obj;
			}
			if (obj is DerInteger)
			{
				return new DHPublicKey((DerInteger)obj);
			}
			throw new ArgumentException("Invalid DHPublicKey: " + obj.GetType().FullName, "obj");
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000DC30 File Offset: 0x0000BE30
		public DerInteger Y
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000DC38 File Offset: 0x0000BE38
		public override Asn1Object ToAsn1Object()
		{
			return this.y;
		}

		// Token: 0x04000397 RID: 919
		private readonly DerInteger y;
	}
}

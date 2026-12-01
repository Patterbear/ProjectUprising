using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000151 RID: 337
	public class RsaPrivateCrtKeyParameters : RsaKeyParameters
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x00026F14 File Offset: 0x00025114
		public BigInteger PublicExponent
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x00026F1C File Offset: 0x0002511C
		public BigInteger P
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x00026F24 File Offset: 0x00025124
		public BigInteger Q
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x00026F2C File Offset: 0x0002512C
		public BigInteger DP
		{
			get
			{
				return this.dP;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x00026F34 File Offset: 0x00025134
		public BigInteger DQ
		{
			get
			{
				return this.dQ;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x00026F3C File Offset: 0x0002513C
		public BigInteger QInv
		{
			get
			{
				return this.qInv;
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00026F44 File Offset: 0x00025144
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			RsaPrivateCrtKeyParameters rsaPrivateCrtKeyParameters = obj as RsaPrivateCrtKeyParameters;
			return rsaPrivateCrtKeyParameters != null && (rsaPrivateCrtKeyParameters.DP.Equals(this.dP) && rsaPrivateCrtKeyParameters.DQ.Equals(this.dQ) && rsaPrivateCrtKeyParameters.Exponent.Equals(base.Exponent) && rsaPrivateCrtKeyParameters.Modulus.Equals(base.Modulus) && rsaPrivateCrtKeyParameters.P.Equals(this.p) && rsaPrivateCrtKeyParameters.Q.Equals(this.q) && rsaPrivateCrtKeyParameters.PublicExponent.Equals(this.e)) && rsaPrivateCrtKeyParameters.QInv.Equals(this.qInv);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00027018 File Offset: 0x00025218
		public override int GetHashCode()
		{
			return this.DP.GetHashCode() ^ this.DQ.GetHashCode() ^ base.Exponent.GetHashCode() ^ base.Modulus.GetHashCode() ^ this.P.GetHashCode() ^ this.Q.GetHashCode() ^ this.PublicExponent.GetHashCode() ^ this.QInv.GetHashCode();
		}

		// Token: 0x0400060C RID: 1548
		private readonly BigInteger e;

		// Token: 0x0400060D RID: 1549
		private readonly BigInteger p;

		// Token: 0x0400060E RID: 1550
		private readonly BigInteger q;

		// Token: 0x0400060F RID: 1551
		private readonly BigInteger dP;

		// Token: 0x04000610 RID: 1552
		private readonly BigInteger dQ;

		// Token: 0x04000611 RID: 1553
		private readonly BigInteger qInv;
	}
}

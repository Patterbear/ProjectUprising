using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x02000150 RID: 336
	public class RsaKeyParameters : AsymmetricKeyParameter
	{
		// Token: 0x06000678 RID: 1656 RVA: 0x00026DFC File Offset: 0x00024FFC
		public RsaKeyParameters(bool isPrivate, BigInteger modulus, BigInteger exponent) : base(isPrivate)
		{
			if (modulus == null)
			{
				throw new ArgumentNullException("modulus");
			}
			if (exponent == null)
			{
				throw new ArgumentNullException("exponent");
			}
			if (modulus.SignValue <= 0)
			{
				throw new ArgumentException("Not a valid RSA modulus", "modulus");
			}
			if (exponent.SignValue <= 0)
			{
				throw new ArgumentException("Not a valid RSA exponent", "exponent");
			}
			this.modulus = modulus;
			this.exponent = exponent;
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x00026E78 File Offset: 0x00025078
		public BigInteger Modulus
		{
			get
			{
				return this.modulus;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x00026E80 File Offset: 0x00025080
		public BigInteger Exponent
		{
			get
			{
				return this.exponent;
			}
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00026E88 File Offset: 0x00025088
		public override bool Equals(object obj)
		{
			RsaKeyParameters rsaKeyParameters = obj as RsaKeyParameters;
			return rsaKeyParameters != null && (rsaKeyParameters.IsPrivate == base.IsPrivate && rsaKeyParameters.Modulus.Equals(this.modulus)) && rsaKeyParameters.Exponent.Equals(this.exponent);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00026EE0 File Offset: 0x000250E0
		public override int GetHashCode()
		{
			return this.modulus.GetHashCode() ^ this.exponent.GetHashCode() ^ base.IsPrivate.GetHashCode();
		}

		// Token: 0x0400060A RID: 1546
		private readonly BigInteger modulus;

		// Token: 0x0400060B RID: 1547
		private readonly BigInteger exponent;
	}
}

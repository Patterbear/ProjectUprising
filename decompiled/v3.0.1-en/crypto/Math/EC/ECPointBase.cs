using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020001E3 RID: 483
	public abstract class ECPointBase : ECPoint
	{
		// Token: 0x06000C7A RID: 3194 RVA: 0x000454F8 File Offset: 0x000436F8
		protected internal ECPointBase(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression) : base(curve, x, y, withCompression)
		{
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00045508 File Offset: 0x00043708
		protected internal ECPointBase(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression) : base(curve, x, y, zs, withCompression)
		{
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00045518 File Offset: 0x00043718
		public override byte[] GetEncoded(bool compressed)
		{
			if (base.IsInfinity)
			{
				return new byte[1];
			}
			ECPoint ecpoint = this.Normalize();
			byte[] encoded = ecpoint.XCoord.GetEncoded();
			if (compressed)
			{
				byte[] array = new byte[encoded.Length + 1];
				array[0] = ((!ecpoint.CompressionYTilde) ? 2 : 3);
				Array.Copy(encoded, 0, array, 1, encoded.Length);
				return array;
			}
			byte[] encoded2 = ecpoint.YCoord.GetEncoded();
			byte[] array2 = new byte[encoded.Length + encoded2.Length + 1];
			array2[0] = 4;
			Array.Copy(encoded, 0, array2, 1, encoded.Length);
			Array.Copy(encoded2, 0, array2, encoded.Length + 1, encoded2.Length);
			return array2;
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x000455C0 File Offset: 0x000437C0
		public override ECPoint Multiply(BigInteger k)
		{
			return this.Curve.GetMultiplier().Multiply(this, k);
		}
	}
}

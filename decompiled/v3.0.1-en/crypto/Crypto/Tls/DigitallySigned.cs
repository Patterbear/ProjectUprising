using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200016F RID: 367
	public class DigitallySigned
	{
		// Token: 0x06000767 RID: 1895 RVA: 0x0002A3D4 File Offset: 0x000285D4
		public DigitallySigned(SignatureAndHashAlgorithm algorithm, byte[] signature)
		{
			if (signature == null)
			{
				throw new ArgumentNullException("signature");
			}
			this.mAlgorithm = algorithm;
			this.mSignature = signature;
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x0002A3FC File Offset: 0x000285FC
		public virtual SignatureAndHashAlgorithm Algorithm
		{
			get
			{
				return this.mAlgorithm;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x0002A404 File Offset: 0x00028604
		public virtual byte[] Signature
		{
			get
			{
				return this.mSignature;
			}
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0002A40C File Offset: 0x0002860C
		public virtual void Encode(Stream output)
		{
			if (this.mAlgorithm != null)
			{
				this.mAlgorithm.Encode(output);
			}
			TlsUtilities.WriteOpaque16(this.mSignature, output);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0002A434 File Offset: 0x00028634
		public static DigitallySigned Parse(TlsContext context, Stream input)
		{
			SignatureAndHashAlgorithm algorithm = null;
			if (TlsUtilities.IsTlsV12(context))
			{
				algorithm = SignatureAndHashAlgorithm.Parse(input);
			}
			byte[] signature = TlsUtilities.ReadOpaque16(input);
			return new DigitallySigned(algorithm, signature);
		}

		// Token: 0x04000786 RID: 1926
		protected readonly SignatureAndHashAlgorithm mAlgorithm;

		// Token: 0x04000787 RID: 1927
		protected readonly byte[] mSignature;
	}
}

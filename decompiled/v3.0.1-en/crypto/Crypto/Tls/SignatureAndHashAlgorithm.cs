using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200017A RID: 378
	public class SignatureAndHashAlgorithm
	{
		// Token: 0x060007B0 RID: 1968 RVA: 0x0002B100 File Offset: 0x00029300
		public SignatureAndHashAlgorithm(byte hash, byte signature)
		{
			if (!TlsUtilities.IsValidUint8((int)hash))
			{
				throw new ArgumentException("should be a uint8", "hash");
			}
			if (!TlsUtilities.IsValidUint8((int)signature))
			{
				throw new ArgumentException("should be a uint8", "signature");
			}
			if (signature == 0)
			{
				throw new ArgumentException("MUST NOT be \"anonymous\"", "signature");
			}
			this.mHash = hash;
			this.mSignature = signature;
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x0002B170 File Offset: 0x00029370
		public virtual byte Hash
		{
			get
			{
				return this.mHash;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0002B178 File Offset: 0x00029378
		public virtual byte Signature
		{
			get
			{
				return this.mSignature;
			}
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x0002B180 File Offset: 0x00029380
		public override bool Equals(object obj)
		{
			if (!(obj is SignatureAndHashAlgorithm))
			{
				return false;
			}
			SignatureAndHashAlgorithm signatureAndHashAlgorithm = (SignatureAndHashAlgorithm)obj;
			return signatureAndHashAlgorithm.Hash == this.Hash && signatureAndHashAlgorithm.Signature == this.Signature;
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x0002B1C4 File Offset: 0x000293C4
		public override int GetHashCode()
		{
			return (int)this.Hash << 16 | (int)this.Signature;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x0002B1D8 File Offset: 0x000293D8
		public virtual void Encode(Stream output)
		{
			TlsUtilities.WriteUint8(this.Hash, output);
			TlsUtilities.WriteUint8(this.Signature, output);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0002B1F4 File Offset: 0x000293F4
		public static SignatureAndHashAlgorithm Parse(Stream input)
		{
			byte hash = TlsUtilities.ReadUint8(input);
			byte signature = TlsUtilities.ReadUint8(input);
			return new SignatureAndHashAlgorithm(hash, signature);
		}

		// Token: 0x040007EA RID: 2026
		protected readonly byte mHash;

		// Token: 0x040007EB RID: 2027
		protected readonly byte mSignature;
	}
}

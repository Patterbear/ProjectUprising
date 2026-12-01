using System;
using System.IO;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000177 RID: 375
	public class ServerDHParams
	{
		// Token: 0x0600079E RID: 1950 RVA: 0x0002AE90 File Offset: 0x00029090
		public ServerDHParams(DHPublicKeyParameters publicKey)
		{
			if (publicKey == null)
			{
				throw new ArgumentNullException("publicKey");
			}
			this.mPublicKey = publicKey;
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x0002AEB0 File Offset: 0x000290B0
		public virtual DHPublicKeyParameters PublicKey
		{
			get
			{
				return this.mPublicKey;
			}
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0002AEB8 File Offset: 0x000290B8
		public static ServerDHParams Parse(Stream input)
		{
			BigInteger p = TlsDHUtilities.ReadDHParameter(input);
			BigInteger g = TlsDHUtilities.ReadDHParameter(input);
			BigInteger y = TlsDHUtilities.ReadDHParameter(input);
			return new ServerDHParams(TlsDHUtilities.ValidateDHPublicKey(new DHPublicKeyParameters(y, new DHParameters(p, g))));
		}

		// Token: 0x040007DD RID: 2013
		protected readonly DHPublicKeyParameters mPublicKey;
	}
}

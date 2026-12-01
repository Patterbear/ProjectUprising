using System;
using System.Threading;
using Org.BouncyCastle.Crypto.Prng;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200015E RID: 350
	internal abstract class AbstractTlsContext : TlsContext
	{
		// Token: 0x060006D6 RID: 1750 RVA: 0x000280D4 File Offset: 0x000262D4
		internal AbstractTlsContext(SecureRandom secureRandom, SecurityParameters securityParameters)
		{
			IDigest digest = TlsUtilities.CreateHash(4);
			byte[] array = new byte[digest.GetDigestSize()];
			secureRandom.NextBytes(array);
			this.mNonceRandom = new DigestRandomGenerator(digest);
			this.mNonceRandom.AddSeedMaterial(AbstractTlsContext.NextCounterValue());
			this.mNonceRandom.AddSeedMaterial(Times.NanoTime());
			this.mNonceRandom.AddSeedMaterial(array);
			this.mSecureRandom = secureRandom;
			this.mSecurityParameters = securityParameters;
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00028170 File Offset: 0x00026370
		private static long NextCounterValue()
		{
			return Interlocked.Increment(ref AbstractTlsContext.counter);
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x0002817C File Offset: 0x0002637C
		public virtual IRandomGenerator NonceRandomGenerator
		{
			get
			{
				return this.mNonceRandom;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00028184 File Offset: 0x00026384
		public virtual SecureRandom SecureRandom
		{
			get
			{
				return this.mSecureRandom;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x0002818C File Offset: 0x0002638C
		public virtual SecurityParameters SecurityParameters
		{
			get
			{
				return this.mSecurityParameters;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060006DC RID: 1756
		public abstract bool IsServer { get; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00028194 File Offset: 0x00026394
		public virtual ProtocolVersion ClientVersion
		{
			get
			{
				return this.mClientVersion;
			}
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0002819C File Offset: 0x0002639C
		internal virtual void SetClientVersion(ProtocolVersion clientVersion)
		{
			this.mClientVersion = clientVersion;
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x000281A8 File Offset: 0x000263A8
		public virtual ProtocolVersion ServerVersion
		{
			get
			{
				return this.mServerVersion;
			}
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x000281B0 File Offset: 0x000263B0
		internal virtual void SetServerVersion(ProtocolVersion serverVersion)
		{
			this.mServerVersion = serverVersion;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x000281BC File Offset: 0x000263BC
		internal virtual void SetResumableSession(TlsSession session)
		{
			this.mSession = session;
		}

		// Token: 0x04000636 RID: 1590
		private static long counter = Times.NanoTime();

		// Token: 0x04000637 RID: 1591
		private readonly IRandomGenerator mNonceRandom;

		// Token: 0x04000638 RID: 1592
		private readonly SecureRandom mSecureRandom;

		// Token: 0x04000639 RID: 1593
		private readonly SecurityParameters mSecurityParameters;

		// Token: 0x0400063A RID: 1594
		private ProtocolVersion mClientVersion = null;

		// Token: 0x0400063B RID: 1595
		private ProtocolVersion mServerVersion = null;

		// Token: 0x0400063C RID: 1596
		private TlsSession mSession = null;

		// Token: 0x0400063D RID: 1597
		private object mUserObject = null;
	}
}

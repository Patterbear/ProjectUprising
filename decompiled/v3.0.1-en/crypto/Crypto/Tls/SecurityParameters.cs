using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000176 RID: 374
	public class SecurityParameters
	{
		// Token: 0x06000796 RID: 1942 RVA: 0x0002AE38 File Offset: 0x00029038
		internal virtual void Clear()
		{
			if (this.masterSecret != null)
			{
				Arrays.Fill(this.masterSecret, 0);
				this.masterSecret = null;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x0002AE58 File Offset: 0x00029058
		public virtual int CipherSuite
		{
			get
			{
				return this.cipherSuite;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x0002AE60 File Offset: 0x00029060
		public virtual int PrfAlgorithm
		{
			get
			{
				return this.prfAlgorithm;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x0002AE68 File Offset: 0x00029068
		public virtual int VerifyDataLength
		{
			get
			{
				return this.verifyDataLength;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x0002AE70 File Offset: 0x00029070
		public virtual byte[] MasterSecret
		{
			get
			{
				return this.masterSecret;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x0002AE78 File Offset: 0x00029078
		public virtual byte[] ClientRandom
		{
			get
			{
				return this.clientRandom;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x0002AE80 File Offset: 0x00029080
		public virtual byte[] ServerRandom
		{
			get
			{
				return this.serverRandom;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x0002AE88 File Offset: 0x00029088
		public virtual byte[] SessionHash
		{
			get
			{
				return this.sessionHash;
			}
		}

		// Token: 0x040007CF RID: 1999
		internal int entity = -1;

		// Token: 0x040007D0 RID: 2000
		internal int cipherSuite = -1;

		// Token: 0x040007D1 RID: 2001
		internal byte compressionAlgorithm = 0;

		// Token: 0x040007D2 RID: 2002
		internal int prfAlgorithm = -1;

		// Token: 0x040007D3 RID: 2003
		internal int verifyDataLength = -1;

		// Token: 0x040007D4 RID: 2004
		internal byte[] masterSecret = null;

		// Token: 0x040007D5 RID: 2005
		internal byte[] clientRandom = null;

		// Token: 0x040007D6 RID: 2006
		internal byte[] serverRandom = null;

		// Token: 0x040007D7 RID: 2007
		internal byte[] sessionHash = null;

		// Token: 0x040007D8 RID: 2008
		internal byte[] pskIdentity = null;

		// Token: 0x040007D9 RID: 2009
		internal short maxFragmentLength = -1;

		// Token: 0x040007DA RID: 2010
		internal bool truncatedHMac = false;

		// Token: 0x040007DB RID: 2011
		internal bool encryptThenMac = false;

		// Token: 0x040007DC RID: 2012
		internal bool extendedMasterSecret = false;
	}
}

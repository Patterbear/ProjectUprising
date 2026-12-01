using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020001A6 RID: 422
	internal class TlsSessionImpl : TlsSession
	{
		// Token: 0x060008D0 RID: 2256 RVA: 0x0002FF40 File Offset: 0x0002E140
		internal TlsSessionImpl(byte[] sessionID, SessionParameters sessionParameters)
		{
			if (sessionID == null)
			{
				throw new ArgumentNullException("sessionID");
			}
			if (sessionID.Length < 1 || sessionID.Length > 32)
			{
				throw new ArgumentException("must have length between 1 and 32 bytes, inclusive", "sessionID");
			}
			this.mSessionID = Arrays.Clone(sessionID);
			this.mSessionParameters = sessionParameters;
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0002FF9C File Offset: 0x0002E19C
		public virtual SessionParameters ExportSessionParameters()
		{
			SessionParameters result;
			lock (this)
			{
				result = ((this.mSessionParameters != null) ? this.mSessionParameters.Copy() : null);
			}
			return result;
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x0002FFF0 File Offset: 0x0002E1F0
		public virtual byte[] SessionID
		{
			get
			{
				byte[] result;
				lock (this)
				{
					result = this.mSessionID;
				}
				return result;
			}
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00030030 File Offset: 0x0002E230
		public virtual void Invalidate()
		{
			lock (this)
			{
				if (this.mSessionParameters != null)
				{
					this.mSessionParameters.Clear();
					this.mSessionParameters = null;
				}
			}
		}

		// Token: 0x04000869 RID: 2153
		internal readonly byte[] mSessionID;

		// Token: 0x0400086A RID: 2154
		internal SessionParameters mSessionParameters;
	}
}

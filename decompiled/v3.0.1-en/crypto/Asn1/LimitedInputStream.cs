using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200006A RID: 106
	internal abstract class LimitedInputStream : BaseInputStream
	{
		// Token: 0x0600016D RID: 365 RVA: 0x00007008 File Offset: 0x00005208
		internal LimitedInputStream(Stream inStream, int limit)
		{
			this._in = inStream;
			this._limit = limit;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00007020 File Offset: 0x00005220
		internal virtual int GetRemaining()
		{
			return this._limit;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00007028 File Offset: 0x00005228
		protected virtual void SetParentEofDetect(bool on)
		{
			if (this._in is IndefiniteLengthInputStream)
			{
				((IndefiniteLengthInputStream)this._in).SetEofOn00(on);
			}
		}

		// Token: 0x04000171 RID: 369
		protected readonly Stream _in;

		// Token: 0x04000172 RID: 370
		private int _limit;
	}
}

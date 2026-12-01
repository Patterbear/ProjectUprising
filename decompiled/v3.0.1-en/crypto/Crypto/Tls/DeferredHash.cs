using System;
using System.Collections;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200016C RID: 364
	internal class DeferredHash : IDigest, TlsHandshakeHash
	{
		// Token: 0x06000750 RID: 1872 RVA: 0x00029EE4 File Offset: 0x000280E4
		internal DeferredHash()
		{
			this.mBuf = new DigestInputBuffer();
			this.mHashes = Platform.CreateHashtable();
			this.mPrfHashAlgorithm = -1;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00029F0C File Offset: 0x0002810C
		private DeferredHash(byte prfHashAlgorithm, IDigest prfHash)
		{
			this.mBuf = null;
			this.mHashes = Platform.CreateHashtable();
			this.mPrfHashAlgorithm = (int)prfHashAlgorithm;
			this.mHashes[prfHashAlgorithm] = prfHash;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00029F40 File Offset: 0x00028140
		public virtual void Init(TlsContext context)
		{
			this.mContext = context;
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00029F4C File Offset: 0x0002814C
		public virtual TlsHandshakeHash NotifyPrfDetermined()
		{
			int prfAlgorithm = this.mContext.SecurityParameters.PrfAlgorithm;
			if (prfAlgorithm == 0)
			{
				CombinedHash combinedHash = new CombinedHash();
				combinedHash.Init(this.mContext);
				this.mBuf.UpdateDigest(combinedHash);
				return combinedHash.NotifyPrfDetermined();
			}
			this.mPrfHashAlgorithm = (int)TlsUtilities.GetHashAlgorithmForPrfAlgorithm(prfAlgorithm);
			this.CheckTrackingHash((byte)this.mPrfHashAlgorithm);
			return this;
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00029FB0 File Offset: 0x000281B0
		public virtual void TrackHashAlgorithm(byte hashAlgorithm)
		{
			if (this.mBuf == null)
			{
				throw new InvalidOperationException("Too late to track more hash algorithms");
			}
			this.CheckTrackingHash(hashAlgorithm);
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00029FD0 File Offset: 0x000281D0
		public virtual void SealHashAlgorithms()
		{
			this.CheckStopBuffering();
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00029FD8 File Offset: 0x000281D8
		public virtual TlsHandshakeHash StopTracking()
		{
			byte b = (byte)this.mPrfHashAlgorithm;
			IDigest digest = TlsUtilities.CloneHash(b, (IDigest)this.mHashes[b]);
			if (this.mBuf != null)
			{
				this.mBuf.UpdateDigest(digest);
			}
			DeferredHash deferredHash = new DeferredHash(b, digest);
			deferredHash.Init(this.mContext);
			return deferredHash;
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0002A038 File Offset: 0x00028238
		public virtual IDigest ForkPrfHash()
		{
			this.CheckStopBuffering();
			byte b = (byte)this.mPrfHashAlgorithm;
			if (this.mBuf != null)
			{
				IDigest digest = TlsUtilities.CreateHash(b);
				this.mBuf.UpdateDigest(digest);
				return digest;
			}
			return TlsUtilities.CloneHash(b, (IDigest)this.mHashes[b]);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0002A090 File Offset: 0x00028290
		public virtual byte[] GetFinalHash(byte hashAlgorithm)
		{
			IDigest digest = (IDigest)this.mHashes[hashAlgorithm];
			if (digest == null)
			{
				throw new InvalidOperationException("HashAlgorithm " + hashAlgorithm + " is not being tracked");
			}
			digest = TlsUtilities.CloneHash(hashAlgorithm, digest);
			if (this.mBuf != null)
			{
				this.mBuf.UpdateDigest(digest);
			}
			return DigestUtilities.DoFinal(digest);
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x0002A0FC File Offset: 0x000282FC
		public virtual string AlgorithmName
		{
			get
			{
				throw new InvalidOperationException("Use Fork() to get a definite IDigest");
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0002A108 File Offset: 0x00028308
		public virtual int GetByteLength()
		{
			throw new InvalidOperationException("Use Fork() to get a definite IDigest");
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0002A114 File Offset: 0x00028314
		public virtual int GetDigestSize()
		{
			throw new InvalidOperationException("Use Fork() to get a definite IDigest");
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0002A120 File Offset: 0x00028320
		public virtual void Update(byte input)
		{
			if (this.mBuf != null)
			{
				this.mBuf.WriteByte(input);
				return;
			}
			IEnumerator enumerator = this.mHashes.Values.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					IDigest digest = (IDigest)obj;
					digest.Update(input);
				}
			}
			finally
			{
				IDisposable disposable;
				if ((disposable = (enumerator as IDisposable)) != null)
				{
					disposable.Dispose();
				}
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0002A1A4 File Offset: 0x000283A4
		public virtual void BlockUpdate(byte[] input, int inOff, int len)
		{
			if (this.mBuf != null)
			{
				this.mBuf.Write(input, inOff, len);
				return;
			}
			IEnumerator enumerator = this.mHashes.Values.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					IDigest digest = (IDigest)obj;
					digest.BlockUpdate(input, inOff, len);
				}
			}
			finally
			{
				IDisposable disposable;
				if ((disposable = (enumerator as IDisposable)) != null)
				{
					disposable.Dispose();
				}
			}
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0002A22C File Offset: 0x0002842C
		public virtual int DoFinal(byte[] output, int outOff)
		{
			throw new InvalidOperationException("Use Fork() to get a definite IDigest");
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x0002A238 File Offset: 0x00028438
		public virtual void Reset()
		{
			if (this.mBuf != null)
			{
				this.mBuf.SetLength(0L);
				return;
			}
			IEnumerator enumerator = this.mHashes.Values.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					IDigest digest = (IDigest)obj;
					digest.Reset();
				}
			}
			finally
			{
				IDisposable disposable;
				if ((disposable = (enumerator as IDisposable)) != null)
				{
					disposable.Dispose();
				}
			}
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x0002A2BC File Offset: 0x000284BC
		protected virtual void CheckStopBuffering()
		{
			if (this.mBuf != null && this.mHashes.Count <= 4)
			{
				IEnumerator enumerator = this.mHashes.Values.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						IDigest d = (IDigest)obj;
						this.mBuf.UpdateDigest(d);
					}
				}
				finally
				{
					IDisposable disposable;
					if ((disposable = (enumerator as IDisposable)) != null)
					{
						disposable.Dispose();
					}
				}
				this.mBuf = null;
			}
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0002A350 File Offset: 0x00028550
		protected virtual void CheckTrackingHash(byte hashAlgorithm)
		{
			if (!this.mHashes.Contains(hashAlgorithm))
			{
				IDigest value = TlsUtilities.CreateHash(hashAlgorithm);
				this.mHashes[hashAlgorithm] = value;
			}
		}

		// Token: 0x04000780 RID: 1920
		protected const int BUFFERING_HASH_LIMIT = 4;

		// Token: 0x04000781 RID: 1921
		protected TlsContext mContext;

		// Token: 0x04000782 RID: 1922
		private DigestInputBuffer mBuf;

		// Token: 0x04000783 RID: 1923
		private IDictionary mHashes;

		// Token: 0x04000784 RID: 1924
		private int mPrfHashAlgorithm;
	}
}

using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000178 RID: 376
	public sealed class SessionParameters
	{
		// Token: 0x060007A1 RID: 1953 RVA: 0x0002AEF4 File Offset: 0x000290F4
		private SessionParameters(int cipherSuite, byte compressionAlgorithm, byte[] masterSecret, Certificate peerCertificate, byte[] pskIdentity, byte[] encodedServerExtensions)
		{
			this.mCipherSuite = cipherSuite;
			this.mCompressionAlgorithm = compressionAlgorithm;
			this.mMasterSecret = Arrays.Clone(masterSecret);
			this.mPeerCertificate = peerCertificate;
			this.mPskIdentity = Arrays.Clone(pskIdentity);
			this.mEncodedServerExtensions = encodedServerExtensions;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0002AF34 File Offset: 0x00029134
		public void Clear()
		{
			if (this.mMasterSecret != null)
			{
				Arrays.Fill(this.mMasterSecret, 0);
			}
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x0002AF50 File Offset: 0x00029150
		public SessionParameters Copy()
		{
			return new SessionParameters(this.mCipherSuite, this.mCompressionAlgorithm, this.mMasterSecret, this.mPeerCertificate, this.mPskIdentity, this.mEncodedServerExtensions);
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x0002AF7C File Offset: 0x0002917C
		public int CipherSuite
		{
			get
			{
				return this.mCipherSuite;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x0002AF84 File Offset: 0x00029184
		public byte CompressionAlgorithm
		{
			get
			{
				return this.mCompressionAlgorithm;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x0002AF8C File Offset: 0x0002918C
		public byte[] MasterSecret
		{
			get
			{
				return this.mMasterSecret;
			}
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x0002AF94 File Offset: 0x00029194
		public IDictionary ReadServerExtensions()
		{
			if (this.mEncodedServerExtensions == null)
			{
				return null;
			}
			MemoryStream input = new MemoryStream(this.mEncodedServerExtensions, false);
			return TlsProtocol.ReadExtensions(input);
		}

		// Token: 0x040007DE RID: 2014
		private int mCipherSuite;

		// Token: 0x040007DF RID: 2015
		private byte mCompressionAlgorithm;

		// Token: 0x040007E0 RID: 2016
		private byte[] mMasterSecret;

		// Token: 0x040007E1 RID: 2017
		private Certificate mPeerCertificate;

		// Token: 0x040007E2 RID: 2018
		private byte[] mPskIdentity;

		// Token: 0x040007E3 RID: 2019
		private byte[] mEncodedServerExtensions;

		// Token: 0x02000179 RID: 377
		public sealed class Builder
		{
			// Token: 0x060007A9 RID: 1961 RVA: 0x0002AFF8 File Offset: 0x000291F8
			public SessionParameters Build()
			{
				this.Validate(this.mCipherSuite >= 0, "cipherSuite");
				this.Validate(this.mCompressionAlgorithm >= 0, "compressionAlgorithm");
				this.Validate(this.mMasterSecret != null, "masterSecret");
				return new SessionParameters(this.mCipherSuite, (byte)this.mCompressionAlgorithm, this.mMasterSecret, this.mPeerCertificate, this.mPskIdentity, this.mEncodedServerExtensions);
			}

			// Token: 0x060007AA RID: 1962 RVA: 0x0002B074 File Offset: 0x00029274
			public SessionParameters.Builder SetCipherSuite(int cipherSuite)
			{
				this.mCipherSuite = cipherSuite;
				return this;
			}

			// Token: 0x060007AB RID: 1963 RVA: 0x0002B080 File Offset: 0x00029280
			public SessionParameters.Builder SetCompressionAlgorithm(byte compressionAlgorithm)
			{
				this.mCompressionAlgorithm = (short)compressionAlgorithm;
				return this;
			}

			// Token: 0x060007AC RID: 1964 RVA: 0x0002B08C File Offset: 0x0002928C
			public SessionParameters.Builder SetMasterSecret(byte[] masterSecret)
			{
				this.mMasterSecret = masterSecret;
				return this;
			}

			// Token: 0x060007AD RID: 1965 RVA: 0x0002B098 File Offset: 0x00029298
			public SessionParameters.Builder SetPeerCertificate(Certificate peerCertificate)
			{
				this.mPeerCertificate = peerCertificate;
				return this;
			}

			// Token: 0x060007AE RID: 1966 RVA: 0x0002B0A4 File Offset: 0x000292A4
			public SessionParameters.Builder SetServerExtensions(IDictionary serverExtensions)
			{
				if (serverExtensions == null)
				{
					this.mEncodedServerExtensions = null;
				}
				else
				{
					MemoryStream memoryStream = new MemoryStream();
					TlsProtocol.WriteExtensions(memoryStream, serverExtensions);
					this.mEncodedServerExtensions = memoryStream.ToArray();
				}
				return this;
			}

			// Token: 0x060007AF RID: 1967 RVA: 0x0002B0E0 File Offset: 0x000292E0
			private void Validate(bool condition, string parameter)
			{
				if (!condition)
				{
					throw new InvalidOperationException("Required session parameter '" + parameter + "' not configured");
				}
			}

			// Token: 0x040007E4 RID: 2020
			private int mCipherSuite = -1;

			// Token: 0x040007E5 RID: 2021
			private short mCompressionAlgorithm = -1;

			// Token: 0x040007E6 RID: 2022
			private byte[] mMasterSecret = null;

			// Token: 0x040007E7 RID: 2023
			private Certificate mPeerCertificate = null;

			// Token: 0x040007E8 RID: 2024
			private byte[] mPskIdentity = null;

			// Token: 0x040007E9 RID: 2025
			private byte[] mEncodedServerExtensions = null;
		}
	}
}

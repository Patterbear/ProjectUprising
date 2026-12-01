using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200015D RID: 349
	public abstract class AbstractTlsClient : AbstractTlsPeer, TlsClient, TlsPeer
	{
		// Token: 0x060006BE RID: 1726 RVA: 0x00027E34 File Offset: 0x00026034
		public AbstractTlsClient() : this(new DefaultTlsCipherFactory())
		{
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00027E44 File Offset: 0x00026044
		public AbstractTlsClient(TlsCipherFactory cipherFactory)
		{
			this.mCipherFactory = cipherFactory;
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00027E54 File Offset: 0x00026054
		protected virtual bool AllowUnexpectedServerExtension(int extensionType, byte[] extensionData)
		{
			if (extensionType != 10)
			{
				return false;
			}
			TlsEccUtilities.ReadSupportedEllipticCurvesExtension(extensionData);
			return true;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00027E7C File Offset: 0x0002607C
		protected virtual void CheckForUnexpectedServerExtension(IDictionary serverExtensions, int extensionType)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(serverExtensions, extensionType);
			if (extensionData != null && !this.AllowUnexpectedServerExtension(extensionType, extensionData))
			{
				throw new TlsFatalAlert(47);
			}
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00027EAC File Offset: 0x000260AC
		public virtual void Init(TlsClientContext context)
		{
			this.mContext = context;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00027EB8 File Offset: 0x000260B8
		public virtual TlsSession GetSessionToResume()
		{
			return null;
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00027EBC File Offset: 0x000260BC
		public virtual ProtocolVersion ClientHelloRecordLayerVersion
		{
			get
			{
				return this.ClientVersion;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00027EC4 File Offset: 0x000260C4
		public virtual ProtocolVersion ClientVersion
		{
			get
			{
				return ProtocolVersion.TLSv12;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00027ECC File Offset: 0x000260CC
		public virtual bool IsFallback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00027ED0 File Offset: 0x000260D0
		public virtual IDictionary GetClientExtensions()
		{
			IDictionary dictionary = null;
			ProtocolVersion clientVersion = this.mContext.ClientVersion;
			if (TlsUtilities.IsSignatureAlgorithmsExtensionAllowed(clientVersion))
			{
				byte[] array = new byte[]
				{
					6,
					5,
					4,
					3,
					2
				};
				byte[] array2 = new byte[]
				{
					1
				};
				this.mSupportedSignatureAlgorithms = Platform.CreateArrayList();
				for (int i = 0; i < array.Length; i++)
				{
					for (int j = 0; j < array2.Length; j++)
					{
						this.mSupportedSignatureAlgorithms.Add(new SignatureAndHashAlgorithm(array[i], array2[j]));
					}
				}
				this.mSupportedSignatureAlgorithms.Add(new SignatureAndHashAlgorithm(2, 2));
				dictionary = TlsExtensionsUtilities.EnsureExtensionsInitialised(dictionary);
				TlsUtilities.AddSignatureAlgorithmsExtension(dictionary, this.mSupportedSignatureAlgorithms);
			}
			if (TlsEccUtilities.ContainsEccCipherSuites(this.GetCipherSuites()))
			{
				this.mNamedCurves = new int[]
				{
					23,
					24
				};
				this.mClientECPointFormats = new byte[]
				{
					0,
					1,
					2
				};
				dictionary = TlsExtensionsUtilities.EnsureExtensionsInitialised(dictionary);
				TlsEccUtilities.AddSupportedEllipticCurvesExtension(dictionary, this.mNamedCurves);
				TlsEccUtilities.AddSupportedPointFormatsExtension(dictionary, this.mClientECPointFormats);
			}
			return dictionary;
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00027FE8 File Offset: 0x000261E8
		public virtual ProtocolVersion MinimumVersion
		{
			get
			{
				return ProtocolVersion.TLSv10;
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00027FF0 File Offset: 0x000261F0
		public virtual void NotifyServerVersion(ProtocolVersion serverVersion)
		{
			if (!this.MinimumVersion.IsEqualOrEarlierVersionOf(serverVersion))
			{
				throw new TlsFatalAlert(70);
			}
		}

		// Token: 0x060006CA RID: 1738
		public abstract int[] GetCipherSuites();

		// Token: 0x060006CB RID: 1739 RVA: 0x0002800C File Offset: 0x0002620C
		public virtual byte[] GetCompressionMethods()
		{
			return new byte[1];
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00028014 File Offset: 0x00026214
		public virtual void NotifySessionID(byte[] sessionID)
		{
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00028018 File Offset: 0x00026218
		public virtual void NotifySelectedCipherSuite(int selectedCipherSuite)
		{
			this.mSelectedCipherSuite = selectedCipherSuite;
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00028024 File Offset: 0x00026224
		public virtual void NotifySelectedCompressionMethod(byte selectedCompressionMethod)
		{
			this.mSelectedCompressionMethod = (short)selectedCompressionMethod;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00028030 File Offset: 0x00026230
		public virtual void ProcessServerExtensions(IDictionary serverExtensions)
		{
			if (serverExtensions != null)
			{
				this.CheckForUnexpectedServerExtension(serverExtensions, 13);
				this.CheckForUnexpectedServerExtension(serverExtensions, 10);
				if (TlsEccUtilities.IsEccCipherSuite(this.mSelectedCipherSuite))
				{
					this.mServerECPointFormats = TlsEccUtilities.GetSupportedPointFormatsExtension(serverExtensions);
				}
				else
				{
					this.CheckForUnexpectedServerExtension(serverExtensions, 11);
				}
			}
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00028080 File Offset: 0x00026280
		public virtual void ProcessServerSupplementalData(IList serverSupplementalData)
		{
			if (serverSupplementalData != null)
			{
				throw new TlsFatalAlert(10);
			}
		}

		// Token: 0x060006D1 RID: 1745
		public abstract TlsKeyExchange GetKeyExchange();

		// Token: 0x060006D2 RID: 1746
		public abstract TlsAuthentication GetAuthentication();

		// Token: 0x060006D3 RID: 1747 RVA: 0x00028090 File Offset: 0x00026290
		public virtual IList GetClientSupplementalData()
		{
			return null;
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00028094 File Offset: 0x00026294
		public override TlsCompression GetCompression()
		{
			short num = this.mSelectedCompressionMethod;
			if (num == 0)
			{
				return new TlsNullCompression();
			}
			if (num != 1)
			{
				throw new TlsFatalAlert(80);
			}
			return new TlsDeflateCompression();
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x000280D0 File Offset: 0x000262D0
		public virtual void NotifyNewSessionTicket(NewSessionTicket newSessionTicket)
		{
		}

		// Token: 0x0400062E RID: 1582
		protected TlsCipherFactory mCipherFactory;

		// Token: 0x0400062F RID: 1583
		protected TlsClientContext mContext;

		// Token: 0x04000630 RID: 1584
		protected IList mSupportedSignatureAlgorithms;

		// Token: 0x04000631 RID: 1585
		protected int[] mNamedCurves;

		// Token: 0x04000632 RID: 1586
		protected byte[] mClientECPointFormats;

		// Token: 0x04000633 RID: 1587
		protected byte[] mServerECPointFormats;

		// Token: 0x04000634 RID: 1588
		protected int mSelectedCipherSuite;

		// Token: 0x04000635 RID: 1589
		protected short mSelectedCompressionMethod;
	}
}

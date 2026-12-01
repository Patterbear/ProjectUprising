using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000188 RID: 392
	public class TlsClientProtocol : TlsProtocol
	{
		// Token: 0x060007EF RID: 2031 RVA: 0x0002BF00 File Offset: 0x0002A100
		public TlsClientProtocol(Stream stream, SecureRandom secureRandom) : base(stream, secureRandom)
		{
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0002BF3C File Offset: 0x0002A13C
		public virtual void Connect(TlsClient tlsClient)
		{
			if (tlsClient == null)
			{
				throw new ArgumentNullException("tlsClient");
			}
			if (this.mTlsClient != null)
			{
				throw new InvalidOperationException("'Connect' can only be called once");
			}
			this.mTlsClient = tlsClient;
			this.mSecurityParameters = new SecurityParameters();
			this.mSecurityParameters.entity = 1;
			this.mTlsClientContext = new TlsClientContextImpl(this.mSecureRandom, this.mSecurityParameters);
			this.mSecurityParameters.clientRandom = TlsProtocol.CreateRandomBlock(tlsClient.ShouldUseGmtUnixTime(), this.mTlsClientContext.NonceRandomGenerator);
			this.mTlsClient.Init(this.mTlsClientContext);
			this.mRecordStream.Init(this.mTlsClientContext);
			TlsSession sessionToResume = tlsClient.GetSessionToResume();
			if (sessionToResume != null)
			{
				SessionParameters sessionParameters = sessionToResume.ExportSessionParameters();
				if (sessionParameters != null)
				{
					this.mTlsSession = sessionToResume;
					this.mSessionParameters = sessionParameters;
				}
			}
			this.SendClientHelloMessage();
			this.mConnectionState = 1;
			this.CompleteHandshake();
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0002C024 File Offset: 0x0002A224
		protected override void CleanupHandshake()
		{
			base.CleanupHandshake();
			this.mSelectedSessionID = null;
			this.mKeyExchange = null;
			this.mAuthentication = null;
			this.mCertificateStatus = null;
			this.mCertificateRequest = null;
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x0002C050 File Offset: 0x0002A250
		protected override TlsContext Context
		{
			get
			{
				return this.mTlsClientContext;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x0002C058 File Offset: 0x0002A258
		internal override AbstractTlsContext ContextAdmin
		{
			get
			{
				return this.mTlsClientContext;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x0002C060 File Offset: 0x0002A260
		protected override TlsPeer Peer
		{
			get
			{
				return this.mTlsClient;
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0002C068 File Offset: 0x0002A268
		protected override void HandleHandshakeMessage(byte type, byte[] data)
		{
			MemoryStream memoryStream = new MemoryStream(data, false);
			if (!this.mResumedSession)
			{
				switch (type)
				{
				case 0:
					TlsProtocol.AssertEmpty(memoryStream);
					if (this.mConnectionState == 16)
					{
						if (TlsUtilities.IsSsl(this.Context))
						{
							throw new TlsFatalAlert(40);
						}
						string message = "Renegotiation not supported";
						this.RaiseWarning(100, message);
					}
					return;
				case 2:
				{
					short mConnectionState = this.mConnectionState;
					if (mConnectionState != 1)
					{
						throw new TlsFatalAlert(10);
					}
					this.ReceiveServerHelloMessage(memoryStream);
					this.mConnectionState = 2;
					if (this.mSecurityParameters.maxFragmentLength >= 0)
					{
						int plaintextLimit = 1 << (int)(8 + this.mSecurityParameters.maxFragmentLength);
						this.mRecordStream.SetPlaintextLimit(plaintextLimit);
					}
					this.mSecurityParameters.prfAlgorithm = TlsProtocol.GetPrfAlgorithm(this.Context, this.mSecurityParameters.CipherSuite);
					this.mSecurityParameters.verifyDataLength = 12;
					this.mRecordStream.NotifyHelloComplete();
					if (this.mResumedSession)
					{
						this.mSecurityParameters.masterSecret = Arrays.Clone(this.mSessionParameters.MasterSecret);
						this.mRecordStream.SetPendingConnectionState(this.Peer.GetCompression(), this.Peer.GetCipher());
						this.SendChangeCipherSpecMessage();
					}
					else
					{
						this.InvalidateSession();
						if (this.mSelectedSessionID.Length > 0)
						{
							this.mTlsSession = new TlsSessionImpl(this.mSelectedSessionID, null);
						}
					}
					return;
				}
				case 4:
				{
					short mConnectionState = this.mConnectionState;
					if (mConnectionState != 13)
					{
						throw new TlsFatalAlert(10);
					}
					if (!this.mExpectSessionTicket)
					{
						throw new TlsFatalAlert(10);
					}
					this.InvalidateSession();
					this.ReceiveNewSessionTicketMessage(memoryStream);
					this.mConnectionState = 14;
					return;
				}
				case 11:
				{
					short mConnectionState = this.mConnectionState;
					if (mConnectionState != 2 && mConnectionState != 3)
					{
						throw new TlsFatalAlert(10);
					}
					if (this.mConnectionState == 2)
					{
						this.HandleSupplementalData(null);
					}
					this.mPeerCertificate = Certificate.Parse(memoryStream);
					TlsProtocol.AssertEmpty(memoryStream);
					if (this.mPeerCertificate == null || this.mPeerCertificate.IsEmpty)
					{
						this.mAllowCertificateStatus = false;
					}
					this.mKeyExchange.ProcessServerCertificate(this.mPeerCertificate);
					this.mAuthentication = this.mTlsClient.GetAuthentication();
					this.mAuthentication.NotifyServerCertificate(this.mPeerCertificate);
					this.mConnectionState = 4;
					return;
				}
				case 12:
					switch (this.mConnectionState)
					{
					case 2:
					case 3:
					case 4:
					case 5:
						if (this.mConnectionState < 3)
						{
							this.HandleSupplementalData(null);
						}
						if (this.mConnectionState < 4)
						{
							this.mKeyExchange.SkipServerCredentials();
							this.mAuthentication = null;
						}
						this.mKeyExchange.ProcessServerKeyExchange(memoryStream);
						TlsProtocol.AssertEmpty(memoryStream);
						this.mConnectionState = 6;
						return;
					default:
						throw new TlsFatalAlert(10);
					}
					break;
				case 13:
					switch (this.mConnectionState)
					{
					case 4:
					case 5:
					case 6:
						if (this.mConnectionState != 6)
						{
							this.mKeyExchange.SkipServerKeyExchange();
						}
						if (this.mAuthentication == null)
						{
							throw new TlsFatalAlert(40);
						}
						this.mCertificateRequest = CertificateRequest.Parse(this.Context, memoryStream);
						TlsProtocol.AssertEmpty(memoryStream);
						this.mKeyExchange.ValidateCertificateRequest(this.mCertificateRequest);
						TlsUtilities.TrackHashAlgorithms(this.mRecordStream.HandshakeHash, this.mCertificateRequest.SupportedSignatureAlgorithms);
						this.mConnectionState = 7;
						return;
					default:
						throw new TlsFatalAlert(10);
					}
					break;
				case 14:
					switch (this.mConnectionState)
					{
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
					{
						if (this.mConnectionState < 3)
						{
							this.HandleSupplementalData(null);
						}
						if (this.mConnectionState < 4)
						{
							this.mKeyExchange.SkipServerCredentials();
							this.mAuthentication = null;
						}
						if (this.mConnectionState < 6)
						{
							this.mKeyExchange.SkipServerKeyExchange();
						}
						TlsProtocol.AssertEmpty(memoryStream);
						this.mConnectionState = 8;
						this.mRecordStream.HandshakeHash.SealHashAlgorithms();
						IList clientSupplementalData = this.mTlsClient.GetClientSupplementalData();
						if (clientSupplementalData != null)
						{
							this.SendSupplementalDataMessage(clientSupplementalData);
						}
						this.mConnectionState = 9;
						TlsCredentials tlsCredentials = null;
						if (this.mCertificateRequest == null)
						{
							this.mKeyExchange.SkipClientCredentials();
						}
						else
						{
							tlsCredentials = this.mAuthentication.GetClientCredentials(this.mCertificateRequest);
							if (tlsCredentials == null)
							{
								this.mKeyExchange.SkipClientCredentials();
								this.SendCertificateMessage(Certificate.EmptyChain);
							}
							else
							{
								this.mKeyExchange.ProcessClientCredentials(tlsCredentials);
								this.SendCertificateMessage(tlsCredentials.Certificate);
							}
						}
						this.mConnectionState = 10;
						this.SendClientKeyExchangeMessage();
						this.mConnectionState = 11;
						TlsHandshakeHash tlsHandshakeHash = this.mRecordStream.PrepareToFinish();
						this.mSecurityParameters.sessionHash = TlsProtocol.GetCurrentPrfHash(this.Context, tlsHandshakeHash, null);
						TlsProtocol.EstablishMasterSecret(this.Context, this.mKeyExchange);
						this.mRecordStream.SetPendingConnectionState(this.Peer.GetCompression(), this.Peer.GetCipher());
						if (tlsCredentials != null && tlsCredentials is TlsSignerCredentials)
						{
							TlsSignerCredentials tlsSignerCredentials = (TlsSignerCredentials)tlsCredentials;
							SignatureAndHashAlgorithm signatureAndHashAlgorithm;
							byte[] hash;
							if (TlsUtilities.IsTlsV12(this.Context))
							{
								signatureAndHashAlgorithm = tlsSignerCredentials.SignatureAndHashAlgorithm;
								if (signatureAndHashAlgorithm == null)
								{
									throw new TlsFatalAlert(80);
								}
								hash = tlsHandshakeHash.GetFinalHash(signatureAndHashAlgorithm.Hash);
							}
							else
							{
								signatureAndHashAlgorithm = null;
								hash = this.mSecurityParameters.SessionHash;
							}
							byte[] signature = tlsSignerCredentials.GenerateCertificateSignature(hash);
							DigitallySigned certificateVerify = new DigitallySigned(signatureAndHashAlgorithm, signature);
							this.SendCertificateVerifyMessage(certificateVerify);
							this.mConnectionState = 12;
						}
						this.SendChangeCipherSpecMessage();
						this.SendFinishedMessage();
						this.mConnectionState = 13;
						return;
					}
					default:
						throw new TlsFatalAlert(40);
					}
					break;
				case 20:
				{
					short mConnectionState = this.mConnectionState;
					if (mConnectionState != 13 && mConnectionState != 14)
					{
						throw new TlsFatalAlert(10);
					}
					if (this.mConnectionState == 13 && this.mExpectSessionTicket)
					{
						throw new TlsFatalAlert(10);
					}
					this.ProcessFinishedMessage(memoryStream);
					this.mConnectionState = 15;
					this.mConnectionState = 16;
					return;
				}
				case 22:
				{
					short mConnectionState = this.mConnectionState;
					if (mConnectionState != 4)
					{
						throw new TlsFatalAlert(10);
					}
					if (!this.mAllowCertificateStatus)
					{
						throw new TlsFatalAlert(10);
					}
					this.mCertificateStatus = CertificateStatus.Parse(memoryStream);
					TlsProtocol.AssertEmpty(memoryStream);
					this.mConnectionState = 5;
					return;
				}
				case 23:
				{
					short mConnectionState = this.mConnectionState;
					if (mConnectionState != 2)
					{
						throw new TlsFatalAlert(10);
					}
					this.HandleSupplementalData(TlsProtocol.ReadSupplementalDataMessage(memoryStream));
					return;
				}
				}
				throw new TlsFatalAlert(10);
			}
			if (type != 20 || this.mConnectionState != 2)
			{
				throw new TlsFatalAlert(10);
			}
			this.ProcessFinishedMessage(memoryStream);
			this.mConnectionState = 15;
			this.SendFinishedMessage();
			this.mConnectionState = 13;
			this.mConnectionState = 16;
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0002C7E4 File Offset: 0x0002A9E4
		protected virtual void HandleSupplementalData(IList serverSupplementalData)
		{
			this.mTlsClient.ProcessServerSupplementalData(serverSupplementalData);
			this.mConnectionState = 3;
			this.mKeyExchange = this.mTlsClient.GetKeyExchange();
			this.mKeyExchange.Init(this.Context);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0002C81C File Offset: 0x0002AA1C
		protected virtual void ReceiveNewSessionTicketMessage(MemoryStream buf)
		{
			NewSessionTicket newSessionTicket = NewSessionTicket.Parse(buf);
			TlsProtocol.AssertEmpty(buf);
			this.mTlsClient.NotifyNewSessionTicket(newSessionTicket);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0002C844 File Offset: 0x0002AA44
		protected virtual void ReceiveServerHelloMessage(MemoryStream buf)
		{
			ProtocolVersion protocolVersion = TlsUtilities.ReadVersion(buf);
			if (protocolVersion.IsDtls)
			{
				throw new TlsFatalAlert(47);
			}
			if (!protocolVersion.Equals(this.mRecordStream.ReadVersion))
			{
				throw new TlsFatalAlert(47);
			}
			ProtocolVersion clientVersion = this.Context.ClientVersion;
			if (!protocolVersion.IsEqualOrEarlierVersionOf(clientVersion))
			{
				throw new TlsFatalAlert(47);
			}
			this.mRecordStream.SetWriteVersion(protocolVersion);
			this.ContextAdmin.SetServerVersion(protocolVersion);
			this.mTlsClient.NotifyServerVersion(protocolVersion);
			this.mSecurityParameters.serverRandom = TlsUtilities.ReadFully(32, buf);
			this.mSelectedSessionID = TlsUtilities.ReadOpaque8(buf);
			if (this.mSelectedSessionID.Length > 32)
			{
				throw new TlsFatalAlert(47);
			}
			this.mTlsClient.NotifySessionID(this.mSelectedSessionID);
			this.mResumedSession = (this.mSelectedSessionID.Length > 0 && this.mTlsSession != null && Arrays.AreEqual(this.mSelectedSessionID, this.mTlsSession.SessionID));
			int num = TlsUtilities.ReadUint16(buf);
			if (!Arrays.Contains(this.mOfferedCipherSuites, num) || num == 0 || CipherSuite.IsScsv(num) || !TlsUtilities.IsValidCipherSuiteForVersion(num, protocolVersion))
			{
				throw new TlsFatalAlert(47);
			}
			this.mTlsClient.NotifySelectedCipherSuite(num);
			byte b = TlsUtilities.ReadUint8(buf);
			if (!Arrays.Contains(this.mOfferedCompressionMethods, b))
			{
				throw new TlsFatalAlert(47);
			}
			this.mTlsClient.NotifySelectedCompressionMethod(b);
			this.mServerExtensions = TlsProtocol.ReadExtensions(buf);
			bool flag = TlsExtensionsUtilities.HasExtendedMasterSecretExtension(this.mServerExtensions);
			if (flag != this.mSecurityParameters.extendedMasterSecret)
			{
				throw new TlsFatalAlert(40);
			}
			if (this.mServerExtensions != null)
			{
				IEnumerator enumerator = this.mServerExtensions.Keys.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						int num2 = (int)obj;
						if (num2 != 65281)
						{
							if (TlsUtilities.GetExtensionData(this.mClientExtensions, num2) == null)
							{
								throw new TlsFatalAlert(110);
							}
							if (num2 != 23)
							{
								if (this.mResumedSession)
								{
								}
							}
						}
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
			byte[] extensionData = TlsUtilities.GetExtensionData(this.mServerExtensions, 65281);
			if (extensionData != null)
			{
				this.mSecureRenegotiation = true;
				if (!Arrays.ConstantTimeAreEqual(extensionData, TlsProtocol.CreateRenegotiationInfo(TlsUtilities.EmptyBytes)))
				{
					throw new TlsFatalAlert(40);
				}
			}
			this.mTlsClient.NotifySecureRenegotiation(this.mSecureRenegotiation);
			IDictionary dictionary = this.mClientExtensions;
			IDictionary dictionary2 = this.mServerExtensions;
			if (this.mResumedSession)
			{
				if (num != this.mSessionParameters.CipherSuite || b != this.mSessionParameters.CompressionAlgorithm)
				{
					throw new TlsFatalAlert(47);
				}
				dictionary = null;
				dictionary2 = this.mSessionParameters.ReadServerExtensions();
				this.mSecurityParameters.extendedMasterSecret = TlsExtensionsUtilities.HasExtendedMasterSecretExtension(dictionary2);
			}
			this.mSecurityParameters.cipherSuite = num;
			this.mSecurityParameters.compressionAlgorithm = b;
			if (dictionary2 != null)
			{
				bool flag2 = TlsExtensionsUtilities.HasEncryptThenMacExtension(dictionary2);
				if (flag2 && !TlsUtilities.IsBlockCipherSuite(num))
				{
					throw new TlsFatalAlert(47);
				}
				this.mSecurityParameters.encryptThenMac = flag2;
				this.mSecurityParameters.maxFragmentLength = this.ProcessMaxFragmentLengthExtension(dictionary, dictionary2, 47);
				this.mSecurityParameters.truncatedHMac = TlsExtensionsUtilities.HasTruncatedHMacExtension(dictionary2);
				this.mAllowCertificateStatus = (!this.mResumedSession && TlsUtilities.HasExpectedEmptyExtensionData(dictionary2, 5, 47));
				this.mExpectSessionTicket = (!this.mResumedSession && TlsUtilities.HasExpectedEmptyExtensionData(dictionary2, 35, 47));
			}
			if (dictionary != null)
			{
				this.mTlsClient.ProcessServerExtensions(dictionary2);
			}
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0002CC20 File Offset: 0x0002AE20
		protected virtual void SendCertificateVerifyMessage(DigitallySigned certificateVerify)
		{
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(15);
			certificateVerify.Encode(handshakeMessage);
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0002CC44 File Offset: 0x0002AE44
		protected virtual void SendClientHelloMessage()
		{
			this.mRecordStream.SetWriteVersion(this.mTlsClient.ClientHelloRecordLayerVersion);
			ProtocolVersion clientVersion = this.mTlsClient.ClientVersion;
			if (clientVersion.IsDtls)
			{
				throw new TlsFatalAlert(80);
			}
			this.ContextAdmin.SetClientVersion(clientVersion);
			byte[] array = TlsUtilities.EmptyBytes;
			if (this.mTlsSession != null)
			{
				array = this.mTlsSession.SessionID;
				if (array == null || array.Length > 32)
				{
					array = TlsUtilities.EmptyBytes;
				}
			}
			bool isFallback = this.mTlsClient.IsFallback;
			this.mOfferedCipherSuites = this.mTlsClient.GetCipherSuites();
			this.mOfferedCompressionMethods = this.mTlsClient.GetCompressionMethods();
			if (array.Length > 0 && this.mSessionParameters != null && (!Arrays.Contains(this.mOfferedCipherSuites, this.mSessionParameters.CipherSuite) || !Arrays.Contains(this.mOfferedCompressionMethods, this.mSessionParameters.CompressionAlgorithm)))
			{
				array = TlsUtilities.EmptyBytes;
			}
			this.mClientExtensions = this.mTlsClient.GetClientExtensions();
			this.mSecurityParameters.extendedMasterSecret = TlsExtensionsUtilities.HasExtendedMasterSecretExtension(this.mClientExtensions);
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(1);
			TlsUtilities.WriteVersion(clientVersion, handshakeMessage);
			handshakeMessage.Write(this.mSecurityParameters.ClientRandom);
			TlsUtilities.WriteOpaque8(array, handshakeMessage);
			byte[] extensionData = TlsUtilities.GetExtensionData(this.mClientExtensions, 65281);
			bool flag = null == extensionData;
			bool flag2 = !Arrays.Contains(this.mOfferedCipherSuites, 255);
			if (flag && flag2)
			{
				this.mOfferedCipherSuites = Arrays.Append(this.mOfferedCipherSuites, 255);
			}
			if (isFallback && !Arrays.Contains(this.mOfferedCipherSuites, 22016))
			{
				this.mOfferedCipherSuites = Arrays.Append(this.mOfferedCipherSuites, 22016);
			}
			TlsUtilities.WriteUint16ArrayWithUint16Length(this.mOfferedCipherSuites, handshakeMessage);
			TlsUtilities.WriteUint8ArrayWithUint8Length(this.mOfferedCompressionMethods, handshakeMessage);
			if (this.mClientExtensions != null)
			{
				TlsProtocol.WriteExtensions(handshakeMessage, this.mClientExtensions);
			}
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0002CE4C File Offset: 0x0002B04C
		protected virtual void SendClientKeyExchangeMessage()
		{
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(16);
			this.mKeyExchange.GenerateClientKeyExchange(handshakeMessage);
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x04000805 RID: 2053
		protected TlsClient mTlsClient = null;

		// Token: 0x04000806 RID: 2054
		internal TlsClientContextImpl mTlsClientContext = null;

		// Token: 0x04000807 RID: 2055
		protected byte[] mSelectedSessionID = null;

		// Token: 0x04000808 RID: 2056
		protected TlsKeyExchange mKeyExchange = null;

		// Token: 0x04000809 RID: 2057
		protected TlsAuthentication mAuthentication = null;

		// Token: 0x0400080A RID: 2058
		protected CertificateStatus mCertificateStatus = null;

		// Token: 0x0400080B RID: 2059
		protected CertificateRequest mCertificateRequest = null;
	}
}

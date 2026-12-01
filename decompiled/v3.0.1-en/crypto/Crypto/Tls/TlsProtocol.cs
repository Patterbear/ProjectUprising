using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Crypto.Prng;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020001A0 RID: 416
	public abstract class TlsProtocol
	{
		// Token: 0x0600088C RID: 2188 RVA: 0x0002E9E8 File Offset: 0x0002CBE8
		public TlsProtocol(Stream stream, SecureRandom secureRandom) : this(stream, stream, secureRandom)
		{
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0002E9F4 File Offset: 0x0002CBF4
		public TlsProtocol(Stream input, Stream output, SecureRandom secureRandom)
		{
			this.mRecordStream = new RecordStream(this, input, output);
			this.mSecureRandom = secureRandom;
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600088F RID: 2191
		protected abstract TlsContext Context { get; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000890 RID: 2192
		internal abstract AbstractTlsContext ContextAdmin { get; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000891 RID: 2193
		protected abstract TlsPeer Peer { get; }

		// Token: 0x06000892 RID: 2194 RVA: 0x0002EAE0 File Offset: 0x0002CCE0
		protected virtual void HandleChangeCipherSpecMessage()
		{
		}

		// Token: 0x06000893 RID: 2195
		protected abstract void HandleHandshakeMessage(byte type, byte[] buf);

		// Token: 0x06000894 RID: 2196 RVA: 0x0002EAE4 File Offset: 0x0002CCE4
		protected virtual void HandleWarningMessage(byte description)
		{
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0002EAE8 File Offset: 0x0002CCE8
		protected virtual void CleanupHandshake()
		{
			if (this.mExpectedVerifyData != null)
			{
				Arrays.Fill(this.mExpectedVerifyData, 0);
				this.mExpectedVerifyData = null;
			}
			this.mSecurityParameters.Clear();
			this.mPeerCertificate = null;
			this.mOfferedCipherSuites = null;
			this.mOfferedCompressionMethods = null;
			this.mClientExtensions = null;
			this.mServerExtensions = null;
			this.mResumedSession = false;
			this.mReceivedChangeCipherSpec = false;
			this.mSecureRenegotiation = false;
			this.mAllowCertificateStatus = false;
			this.mExpectSessionTicket = false;
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0002EB64 File Offset: 0x0002CD64
		protected virtual void CompleteHandshake()
		{
			try
			{
				while (this.mConnectionState != 16)
				{
					if (this.mClosed)
					{
					}
					this.SafeReadRecord();
				}
				this.mRecordStream.FinaliseHandshake();
				this.mSplitApplicationDataRecords = !TlsUtilities.IsTlsV11(this.Context);
				if (!this.mAppDataReady)
				{
					this.mAppDataReady = true;
					this.mTlsStream = new TlsStream(this);
				}
				if (this.mTlsSession != null)
				{
					if (this.mSessionParameters == null)
					{
						this.mSessionParameters = new SessionParameters.Builder().SetCipherSuite(this.mSecurityParameters.cipherSuite).SetCompressionAlgorithm(this.mSecurityParameters.compressionAlgorithm).SetMasterSecret(this.mSecurityParameters.masterSecret).SetPeerCertificate(this.mPeerCertificate).SetServerExtensions(this.mServerExtensions).Build();
						this.mTlsSession = new TlsSessionImpl(this.mTlsSession.SessionID, this.mSessionParameters);
					}
					this.ContextAdmin.SetResumableSession(this.mTlsSession);
				}
				this.Peer.NotifyHandshakeComplete();
			}
			finally
			{
				this.CleanupHandshake();
			}
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0002ECA8 File Offset: 0x0002CEA8
		protected internal void ProcessRecord(byte protocol, byte[] buf, int offset, int len)
		{
			switch (protocol)
			{
			case 20:
				this.ProcessChangeCipherSpec(buf, offset, len);
				break;
			case 21:
				this.mAlertQueue.AddData(buf, offset, len);
				this.ProcessAlert();
				break;
			case 22:
				this.mHandshakeQueue.AddData(buf, offset, len);
				this.ProcessHandshake();
				break;
			case 23:
				if (!this.mAppDataReady)
				{
					throw new TlsFatalAlert(10);
				}
				this.mApplicationDataQueue.AddData(buf, offset, len);
				this.ProcessApplicationData();
				break;
			case 24:
				if (!this.mAppDataReady)
				{
					throw new TlsFatalAlert(10);
				}
				break;
			}
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0002ED6C File Offset: 0x0002CF6C
		private void ProcessHandshake()
		{
			bool flag;
			do
			{
				flag = false;
				if (this.mHandshakeQueue.Available >= 4)
				{
					byte[] array = new byte[4];
					this.mHandshakeQueue.Read(array, 0, 4, 0);
					byte b = TlsUtilities.ReadUint8(array, 0);
					int num = TlsUtilities.ReadUint24(array, 1);
					if (this.mHandshakeQueue.Available >= num + 4)
					{
						byte[] array2 = this.mHandshakeQueue.RemoveData(num, 4);
						byte b2 = b;
						if (b2 != 0)
						{
							if (b2 != 20)
							{
							}
							if (b == 20 && this.mExpectedVerifyData == null)
							{
								this.mExpectedVerifyData = this.CreateVerifyData(!this.Context.IsServer);
							}
							this.mRecordStream.UpdateHandshakeData(array, 0, 4);
							this.mRecordStream.UpdateHandshakeData(array2, 0, num);
						}
						this.HandleHandshakeMessage(b, array2);
						flag = true;
					}
				}
			}
			while (flag);
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0002EE54 File Offset: 0x0002D054
		private void ProcessApplicationData()
		{
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0002EE58 File Offset: 0x0002D058
		private void ProcessAlert()
		{
			while (this.mAlertQueue.Available >= 2)
			{
				byte[] array = this.mAlertQueue.RemoveData(2, 0);
				byte b = array[0];
				byte b2 = array[1];
				this.Peer.NotifyAlertReceived(b, b2);
				if (b == 2)
				{
					this.InvalidateSession();
					this.mFailedWithError = true;
					this.mClosed = true;
					this.mRecordStream.SafeClose();
					throw new IOException(TlsProtocol.TLS_ERROR_MESSAGE);
				}
				if (b2 == 0)
				{
					this.HandleClose(false);
				}
				this.HandleWarningMessage(b2);
			}
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0002EEE8 File Offset: 0x0002D0E8
		private void ProcessChangeCipherSpec(byte[] buf, int off, int len)
		{
			for (int i = 0; i < len; i++)
			{
				byte b = TlsUtilities.ReadUint8(buf, off + i);
				if (b != 1)
				{
					throw new TlsFatalAlert(50);
				}
				if (this.mReceivedChangeCipherSpec || this.mAlertQueue.Available > 0 || this.mHandshakeQueue.Available > 0)
				{
					throw new TlsFatalAlert(10);
				}
				this.mRecordStream.ReceivedReadCipherSpec();
				this.mReceivedChangeCipherSpec = true;
				this.HandleChangeCipherSpecMessage();
			}
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0002EF70 File Offset: 0x0002D170
		protected internal virtual int ReadApplicationData(byte[] buf, int offset, int len)
		{
			if (len < 1)
			{
				return 0;
			}
			while (this.mApplicationDataQueue.Available == 0)
			{
				if (this.mClosed)
				{
					if (this.mFailedWithError)
					{
						throw new IOException(TlsProtocol.TLS_ERROR_MESSAGE);
					}
					return 0;
				}
				else
				{
					this.SafeReadRecord();
				}
			}
			len = Math.Min(len, this.mApplicationDataQueue.Available);
			this.mApplicationDataQueue.RemoveData(buf, offset, len, 0);
			return len;
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x0002EFEC File Offset: 0x0002D1EC
		protected virtual void SafeReadRecord()
		{
			try
			{
				if (!this.mRecordStream.ReadRecord())
				{
					throw new EndOfStreamException();
				}
			}
			catch (TlsFatalAlert tlsFatalAlert)
			{
				if (!this.mClosed)
				{
					this.FailWithError(2, tlsFatalAlert.AlertDescription, "Failed to read record", tlsFatalAlert);
				}
				throw tlsFatalAlert;
			}
			catch (Exception ex)
			{
				if (!this.mClosed)
				{
					this.FailWithError(2, 80, "Failed to read record", ex);
				}
				throw ex;
			}
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0002F07C File Offset: 0x0002D27C
		protected virtual void SafeWriteRecord(byte type, byte[] buf, int offset, int len)
		{
			try
			{
				this.mRecordStream.WriteRecord(type, buf, offset, len);
			}
			catch (TlsFatalAlert tlsFatalAlert)
			{
				if (!this.mClosed)
				{
					this.FailWithError(2, tlsFatalAlert.AlertDescription, "Failed to write record", tlsFatalAlert);
				}
				throw tlsFatalAlert;
			}
			catch (Exception ex)
			{
				if (!this.mClosed)
				{
					this.FailWithError(2, 80, "Failed to write record", ex);
				}
				throw ex;
			}
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0002F108 File Offset: 0x0002D308
		protected internal virtual void WriteData(byte[] buf, int offset, int len)
		{
			if (!this.mClosed)
			{
				while (len > 0)
				{
					if (this.mSplitApplicationDataRecords)
					{
						this.SafeWriteRecord(23, buf, offset, 1);
						offset++;
						len--;
					}
					if (len > 0)
					{
						int num = Math.Min(len, this.mRecordStream.GetPlaintextLimit());
						this.SafeWriteRecord(23, buf, offset, num);
						offset += num;
						len -= num;
					}
				}
				return;
			}
			if (this.mFailedWithError)
			{
				throw new IOException(TlsProtocol.TLS_ERROR_MESSAGE);
			}
			throw new IOException("Sorry, connection has been closed, you cannot write more data");
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0002F1A4 File Offset: 0x0002D3A4
		protected virtual void WriteHandshakeMessage(byte[] buf, int off, int len)
		{
			while (len > 0)
			{
				int num = Math.Min(len, this.mRecordStream.GetPlaintextLimit());
				this.SafeWriteRecord(22, buf, off, num);
				off += num;
				len -= num;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x0002F1E4 File Offset: 0x0002D3E4
		public virtual Stream Stream
		{
			get
			{
				return this.mTlsStream;
			}
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0002F1EC File Offset: 0x0002D3EC
		protected virtual void FailWithError(byte alertLevel, byte alertDescription, string message, Exception cause)
		{
			if (!this.mClosed)
			{
				this.mClosed = true;
				if (alertLevel == 2)
				{
					this.InvalidateSession();
					this.mFailedWithError = true;
				}
				this.RaiseAlert(alertLevel, alertDescription, message, cause);
				this.mRecordStream.SafeClose();
				if (alertLevel != 2)
				{
					return;
				}
			}
			throw new IOException(TlsProtocol.TLS_ERROR_MESSAGE);
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0002F250 File Offset: 0x0002D450
		protected virtual void InvalidateSession()
		{
			if (this.mSessionParameters != null)
			{
				this.mSessionParameters.Clear();
				this.mSessionParameters = null;
			}
			if (this.mTlsSession != null)
			{
				this.mTlsSession.Invalidate();
				this.mTlsSession = null;
			}
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0002F28C File Offset: 0x0002D48C
		protected virtual void ProcessFinishedMessage(MemoryStream buf)
		{
			byte[] b = TlsUtilities.ReadFully(this.mExpectedVerifyData.Length, buf);
			TlsProtocol.AssertEmpty(buf);
			if (!Arrays.ConstantTimeAreEqual(this.mExpectedVerifyData, b))
			{
				throw new TlsFatalAlert(51);
			}
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0002F2C8 File Offset: 0x0002D4C8
		protected virtual void RaiseAlert(byte alertLevel, byte alertDescription, string message, Exception cause)
		{
			this.Peer.NotifyAlertRaised(alertLevel, alertDescription, message, cause);
			byte[] buf = new byte[]
			{
				alertLevel,
				alertDescription
			};
			this.SafeWriteRecord(21, buf, 0, 2);
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0002F300 File Offset: 0x0002D500
		protected virtual void RaiseWarning(byte alertDescription, string message)
		{
			this.RaiseAlert(1, alertDescription, message, null);
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0002F30C File Offset: 0x0002D50C
		protected virtual void SendCertificateMessage(Certificate certificate)
		{
			if (certificate == null)
			{
				certificate = Certificate.EmptyChain;
			}
			if (certificate.IsEmpty)
			{
				TlsContext context = this.Context;
				if (!context.IsServer)
				{
					ProtocolVersion serverVersion = this.Context.ServerVersion;
					if (serverVersion.IsSsl)
					{
						string message = serverVersion.ToString() + " client didn't provide credentials";
						this.RaiseWarning(41, message);
						return;
					}
				}
			}
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(11);
			certificate.Encode(handshakeMessage);
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0002F38C File Offset: 0x0002D58C
		protected virtual void SendChangeCipherSpecMessage()
		{
			byte[] array = new byte[]
			{
				1
			};
			this.SafeWriteRecord(20, array, 0, array.Length);
			this.mRecordStream.SentWriteCipherSpec();
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0002F3BC File Offset: 0x0002D5BC
		protected virtual void SendFinishedMessage()
		{
			byte[] array = this.CreateVerifyData(this.Context.IsServer);
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(20, array.Length);
			handshakeMessage.Write(array, 0, array.Length);
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0002F3F8 File Offset: 0x0002D5F8
		protected virtual void SendSupplementalDataMessage(IList supplementalData)
		{
			TlsProtocol.HandshakeMessage handshakeMessage = new TlsProtocol.HandshakeMessage(23);
			TlsProtocol.WriteSupplementalData(handshakeMessage, supplementalData);
			handshakeMessage.WriteToRecordStream(this);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0002F41C File Offset: 0x0002D61C
		protected virtual byte[] CreateVerifyData(bool isServer)
		{
			TlsContext context = this.Context;
			string asciiLabel = (!isServer) ? "client finished" : "server finished";
			byte[] sslSender = (!isServer) ? TlsUtilities.SSL_CLIENT : TlsUtilities.SSL_SERVER;
			byte[] currentPrfHash = TlsProtocol.GetCurrentPrfHash(context, this.mRecordStream.HandshakeHash, sslSender);
			return TlsUtilities.CalculateVerifyData(context, asciiLabel, currentPrfHash);
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0002F478 File Offset: 0x0002D678
		public virtual void Close()
		{
			this.HandleClose(true);
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0002F484 File Offset: 0x0002D684
		protected virtual void HandleClose(bool user_canceled)
		{
			if (!this.mClosed)
			{
				if (user_canceled && !this.mAppDataReady)
				{
					this.RaiseWarning(90, "User canceled handshake");
				}
				this.FailWithError(1, 0, "Connection closed", null);
			}
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0002F4C4 File Offset: 0x0002D6C4
		protected internal virtual void Flush()
		{
			this.mRecordStream.Flush();
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x0002F4D4 File Offset: 0x0002D6D4
		protected internal virtual bool IsClosed
		{
			get
			{
				return this.mClosed;
			}
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0002F4E0 File Offset: 0x0002D6E0
		protected virtual short ProcessMaxFragmentLengthExtension(IDictionary clientExtensions, IDictionary serverExtensions, byte alertDescription)
		{
			short maxFragmentLengthExtension = TlsExtensionsUtilities.GetMaxFragmentLengthExtension(serverExtensions);
			if (maxFragmentLengthExtension >= 0 && !this.mResumedSession && maxFragmentLengthExtension != TlsExtensionsUtilities.GetMaxFragmentLengthExtension(clientExtensions))
			{
				throw new TlsFatalAlert(alertDescription);
			}
			return maxFragmentLengthExtension;
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0002F51C File Offset: 0x0002D71C
		protected internal static void AssertEmpty(MemoryStream buf)
		{
			if (buf.Position < buf.Length)
			{
				throw new TlsFatalAlert(50);
			}
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0002F538 File Offset: 0x0002D738
		protected internal static byte[] CreateRandomBlock(bool useGmtUnixTime, IRandomGenerator randomGenerator)
		{
			byte[] array = new byte[32];
			randomGenerator.NextBytes(array);
			if (useGmtUnixTime)
			{
				TlsUtilities.WriteGmtUnixTime(array, 0);
			}
			return array;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0002F564 File Offset: 0x0002D764
		protected internal static byte[] CreateRenegotiationInfo(byte[] renegotiated_connection)
		{
			return TlsUtilities.EncodeOpaque8(renegotiated_connection);
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0002F56C File Offset: 0x0002D76C
		protected internal static void EstablishMasterSecret(TlsContext context, TlsKeyExchange keyExchange)
		{
			byte[] array = keyExchange.GeneratePremasterSecret();
			try
			{
				context.SecurityParameters.masterSecret = TlsUtilities.CalculateMasterSecret(context, array);
			}
			finally
			{
				if (array != null)
				{
					Arrays.Fill(array, 0);
				}
			}
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x0002F5B8 File Offset: 0x0002D7B8
		protected internal static byte[] GetCurrentPrfHash(TlsContext context, TlsHandshakeHash handshakeHash, byte[] sslSender)
		{
			IDigest digest = handshakeHash.ForkPrfHash();
			if (sslSender != null && TlsUtilities.IsSsl(context))
			{
				digest.BlockUpdate(sslSender, 0, sslSender.Length);
			}
			return DigestUtilities.DoFinal(digest);
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0002F5F0 File Offset: 0x0002D7F0
		protected internal static IDictionary ReadExtensions(MemoryStream input)
		{
			if (input.Position >= input.Length)
			{
				return null;
			}
			byte[] buffer = TlsUtilities.ReadOpaque16(input);
			TlsProtocol.AssertEmpty(input);
			MemoryStream memoryStream = new MemoryStream(buffer, false);
			IDictionary dictionary = Platform.CreateHashtable();
			while (memoryStream.Position < memoryStream.Length)
			{
				int num = TlsUtilities.ReadUint16(memoryStream);
				byte[] value = TlsUtilities.ReadOpaque16(memoryStream);
				if (dictionary.Contains(num))
				{
					throw new TlsFatalAlert(47);
				}
				dictionary.Add(num, value);
			}
			return dictionary;
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0002F678 File Offset: 0x0002D878
		protected internal static IList ReadSupplementalDataMessage(MemoryStream input)
		{
			byte[] buffer = TlsUtilities.ReadOpaque24(input);
			TlsProtocol.AssertEmpty(input);
			MemoryStream memoryStream = new MemoryStream(buffer, false);
			IList list = Platform.CreateArrayList();
			while (memoryStream.Position < memoryStream.Length)
			{
				int dataType = TlsUtilities.ReadUint16(memoryStream);
				byte[] data = TlsUtilities.ReadOpaque16(memoryStream);
				list.Add(new SupplementalDataEntry(dataType, data));
			}
			return list;
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0002F6D8 File Offset: 0x0002D8D8
		protected internal static void WriteExtensions(Stream output, IDictionary extensions)
		{
			MemoryStream memoryStream = new MemoryStream();
			IEnumerator enumerator = extensions.Keys.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					int num = (int)obj;
					byte[] buf = (byte[])extensions[num];
					TlsUtilities.CheckUint16(num);
					TlsUtilities.WriteUint16(num, memoryStream);
					TlsUtilities.WriteOpaque16(buf, memoryStream);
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
			byte[] buf2 = memoryStream.ToArray();
			TlsUtilities.WriteOpaque16(buf2, output);
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0002F774 File Offset: 0x0002D974
		protected internal static void WriteSupplementalData(Stream output, IList supplementalData)
		{
			MemoryStream memoryStream = new MemoryStream();
			IEnumerator enumerator = supplementalData.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					SupplementalDataEntry supplementalDataEntry = (SupplementalDataEntry)obj;
					int dataType = supplementalDataEntry.DataType;
					TlsUtilities.CheckUint16(dataType);
					TlsUtilities.WriteUint16(dataType, memoryStream);
					TlsUtilities.WriteOpaque16(supplementalDataEntry.Data, memoryStream);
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
			byte[] buf = memoryStream.ToArray();
			TlsUtilities.WriteOpaque24(buf, output);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0002F808 File Offset: 0x0002DA08
		protected internal static int GetPrfAlgorithm(TlsContext context, int ciphersuite)
		{
			bool flag = TlsUtilities.IsTlsV12(context);
			switch (ciphersuite)
			{
			case 49187:
			case 49189:
			case 49191:
			case 49193:
			case 49195:
			case 49197:
			case 49199:
			case 49201:
			case 49266:
			case 49268:
			case 49270:
			case 49272:
			case 49274:
			case 49276:
			case 49278:
			case 49280:
			case 49282:
			case 49284:
			case 49286:
			case 49288:
			case 49290:
			case 49292:
			case 49294:
			case 49296:
			case 49298:
			case 49308:
			case 49309:
			case 49310:
			case 49311:
			case 49312:
			case 49313:
			case 49314:
			case 49315:
			case 49316:
			case 49317:
			case 49318:
			case 49319:
			case 49320:
			case 49321:
			case 49322:
			case 49323:
			case 49324:
			case 49325:
			case 49326:
			case 49327:
				break;
			case 49188:
			case 49190:
			case 49192:
			case 49194:
			case 49196:
			case 49198:
			case 49200:
			case 49202:
			case 49267:
			case 49269:
			case 49271:
			case 49273:
			case 49275:
			case 49277:
			case 49279:
			case 49281:
			case 49283:
			case 49285:
			case 49287:
			case 49289:
			case 49291:
			case 49293:
			case 49295:
			case 49297:
			case 49299:
				goto IL_368;
			default:
				switch (ciphersuite)
				{
				case 156:
				case 158:
				case 160:
				case 162:
				case 164:
				case 168:
				case 170:
				case 172:
				case 186:
				case 187:
				case 188:
				case 189:
				case 190:
				case 191:
				case 192:
				case 193:
				case 194:
				case 195:
				case 196:
				case 197:
					break;
				case 157:
				case 159:
				case 161:
				case 163:
				case 165:
				case 169:
				case 171:
				case 173:
					goto IL_368;
				default:
					switch (ciphersuite)
					{
					case 59:
					case 60:
					case 61:
					case 62:
					case 63:
					case 64:
						break;
					default:
						switch (ciphersuite)
						{
						case 103:
						case 104:
						case 105:
						case 106:
						case 107:
							break;
						default:
							switch (ciphersuite)
							{
							case 52243:
							case 52244:
							case 52245:
								break;
							default:
								if (flag)
								{
									return 1;
								}
								return 0;
							}
							break;
						}
						break;
					}
					break;
				case 175:
				case 177:
				case 179:
				case 181:
				case 183:
				case 185:
					goto IL_378;
				}
				break;
			case 49208:
			case 49211:
			case 49301:
			case 49303:
			case 49305:
			case 49307:
				goto IL_378;
			}
			if (flag)
			{
				return 1;
			}
			throw new TlsFatalAlert(47);
			IL_368:
			if (flag)
			{
				return 2;
			}
			throw new TlsFatalAlert(47);
			IL_378:
			if (flag)
			{
				return 2;
			}
			return 0;
		}

		// Token: 0x0400083A RID: 2106
		protected const short CS_START = 0;

		// Token: 0x0400083B RID: 2107
		protected const short CS_CLIENT_HELLO = 1;

		// Token: 0x0400083C RID: 2108
		protected const short CS_SERVER_HELLO = 2;

		// Token: 0x0400083D RID: 2109
		protected const short CS_SERVER_SUPPLEMENTAL_DATA = 3;

		// Token: 0x0400083E RID: 2110
		protected const short CS_SERVER_CERTIFICATE = 4;

		// Token: 0x0400083F RID: 2111
		protected const short CS_CERTIFICATE_STATUS = 5;

		// Token: 0x04000840 RID: 2112
		protected const short CS_SERVER_KEY_EXCHANGE = 6;

		// Token: 0x04000841 RID: 2113
		protected const short CS_CERTIFICATE_REQUEST = 7;

		// Token: 0x04000842 RID: 2114
		protected const short CS_SERVER_HELLO_DONE = 8;

		// Token: 0x04000843 RID: 2115
		protected const short CS_CLIENT_SUPPLEMENTAL_DATA = 9;

		// Token: 0x04000844 RID: 2116
		protected const short CS_CLIENT_CERTIFICATE = 10;

		// Token: 0x04000845 RID: 2117
		protected const short CS_CLIENT_KEY_EXCHANGE = 11;

		// Token: 0x04000846 RID: 2118
		protected const short CS_CERTIFICATE_VERIFY = 12;

		// Token: 0x04000847 RID: 2119
		protected const short CS_CLIENT_FINISHED = 13;

		// Token: 0x04000848 RID: 2120
		protected const short CS_SERVER_SESSION_TICKET = 14;

		// Token: 0x04000849 RID: 2121
		protected const short CS_SERVER_FINISHED = 15;

		// Token: 0x0400084A RID: 2122
		protected const short CS_END = 16;

		// Token: 0x0400084B RID: 2123
		private static readonly string TLS_ERROR_MESSAGE = "Internal TLS error, this could be an attack";

		// Token: 0x0400084C RID: 2124
		private ByteQueue mApplicationDataQueue = new ByteQueue();

		// Token: 0x0400084D RID: 2125
		private ByteQueue mAlertQueue = new ByteQueue(2);

		// Token: 0x0400084E RID: 2126
		private ByteQueue mHandshakeQueue = new ByteQueue();

		// Token: 0x0400084F RID: 2127
		internal RecordStream mRecordStream;

		// Token: 0x04000850 RID: 2128
		protected SecureRandom mSecureRandom;

		// Token: 0x04000851 RID: 2129
		private TlsStream mTlsStream = null;

		// Token: 0x04000852 RID: 2130
		private volatile bool mClosed = false;

		// Token: 0x04000853 RID: 2131
		private volatile bool mFailedWithError = false;

		// Token: 0x04000854 RID: 2132
		private volatile bool mAppDataReady = false;

		// Token: 0x04000855 RID: 2133
		private volatile bool mSplitApplicationDataRecords = true;

		// Token: 0x04000856 RID: 2134
		private byte[] mExpectedVerifyData = null;

		// Token: 0x04000857 RID: 2135
		protected TlsSession mTlsSession = null;

		// Token: 0x04000858 RID: 2136
		protected SessionParameters mSessionParameters = null;

		// Token: 0x04000859 RID: 2137
		protected SecurityParameters mSecurityParameters = null;

		// Token: 0x0400085A RID: 2138
		protected Certificate mPeerCertificate = null;

		// Token: 0x0400085B RID: 2139
		protected int[] mOfferedCipherSuites = null;

		// Token: 0x0400085C RID: 2140
		protected byte[] mOfferedCompressionMethods = null;

		// Token: 0x0400085D RID: 2141
		protected IDictionary mClientExtensions = null;

		// Token: 0x0400085E RID: 2142
		protected IDictionary mServerExtensions = null;

		// Token: 0x0400085F RID: 2143
		protected short mConnectionState = 0;

		// Token: 0x04000860 RID: 2144
		protected bool mResumedSession = false;

		// Token: 0x04000861 RID: 2145
		protected bool mReceivedChangeCipherSpec = false;

		// Token: 0x04000862 RID: 2146
		protected bool mSecureRenegotiation = false;

		// Token: 0x04000863 RID: 2147
		protected bool mAllowCertificateStatus = false;

		// Token: 0x04000864 RID: 2148
		protected bool mExpectSessionTicket = false;

		// Token: 0x020001A1 RID: 417
		internal class HandshakeMessage : MemoryStream
		{
			// Token: 0x060008BB RID: 2235 RVA: 0x0002FBA0 File Offset: 0x0002DDA0
			internal HandshakeMessage(byte handshakeType) : this(handshakeType, 60)
			{
			}

			// Token: 0x060008BC RID: 2236 RVA: 0x0002FBAC File Offset: 0x0002DDAC
			internal HandshakeMessage(byte handshakeType, int length) : base(length + 4)
			{
				TlsUtilities.WriteUint8(handshakeType, this);
				TlsUtilities.WriteUint24(0, this);
			}

			// Token: 0x060008BD RID: 2237 RVA: 0x0002FBC8 File Offset: 0x0002DDC8
			internal void Write(byte[] data)
			{
				this.Write(data, 0, data.Length);
			}

			// Token: 0x060008BE RID: 2238 RVA: 0x0002FBD8 File Offset: 0x0002DDD8
			internal void WriteToRecordStream(TlsProtocol protocol)
			{
				long num = this.Length - 4L;
				TlsUtilities.CheckUint24(num);
				this.Position = 1L;
				TlsUtilities.WriteUint24((int)num, this);
				protocol.WriteHandshakeMessage(this.GetBuffer(), 0, (int)this.Length);
				this.Close();
			}
		}
	}
}

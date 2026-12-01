using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000175 RID: 373
	internal class RecordStream
	{
		// Token: 0x0600077F RID: 1919 RVA: 0x0002A790 File Offset: 0x00028990
		internal RecordStream(TlsProtocol handler, Stream input, Stream output)
		{
			this.mHandler = handler;
			this.mInput = input;
			this.mOutput = output;
			this.mReadCompression = new TlsNullCompression();
			this.mWriteCompression = this.mReadCompression;
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x0002A830 File Offset: 0x00028A30
		internal virtual void Init(TlsContext context)
		{
			this.mReadCipher = new TlsNullCipher(context);
			this.mWriteCipher = this.mReadCipher;
			this.mHandshakeHash = new DeferredHash();
			this.mHandshakeHash.Init(context);
			this.SetPlaintextLimit(16384);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0002A86C File Offset: 0x00028A6C
		internal virtual int GetPlaintextLimit()
		{
			return this.mPlaintextLimit;
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x0002A874 File Offset: 0x00028A74
		internal virtual void SetPlaintextLimit(int plaintextLimit)
		{
			this.mPlaintextLimit = plaintextLimit;
			this.mCompressedLimit = this.mPlaintextLimit + 1024;
			this.mCiphertextLimit = this.mCompressedLimit + 1024;
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x0002A8A4 File Offset: 0x00028AA4
		internal virtual ProtocolVersion ReadVersion
		{
			get
			{
				return this.mReadVersion;
			}
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x0002A8AC File Offset: 0x00028AAC
		internal virtual void SetWriteVersion(ProtocolVersion writeVersion)
		{
			this.mWriteVersion = writeVersion;
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x0002A8B8 File Offset: 0x00028AB8
		internal virtual void SetPendingConnectionState(TlsCompression tlsCompression, TlsCipher tlsCipher)
		{
			this.mPendingCompression = tlsCompression;
			this.mPendingCipher = tlsCipher;
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0002A8C8 File Offset: 0x00028AC8
		internal virtual void SentWriteCipherSpec()
		{
			if (this.mPendingCompression == null || this.mPendingCipher == null)
			{
				throw new TlsFatalAlert(40);
			}
			this.mWriteCompression = this.mPendingCompression;
			this.mWriteCipher = this.mPendingCipher;
			this.mWriteSeqNo = 0L;
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x0002A908 File Offset: 0x00028B08
		internal virtual void ReceivedReadCipherSpec()
		{
			if (this.mPendingCompression == null || this.mPendingCipher == null)
			{
				throw new TlsFatalAlert(40);
			}
			this.mReadCompression = this.mPendingCompression;
			this.mReadCipher = this.mPendingCipher;
			this.mReadSeqNo = 0L;
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x0002A948 File Offset: 0x00028B48
		internal virtual void FinaliseHandshake()
		{
			if (this.mReadCompression != this.mPendingCompression || this.mWriteCompression != this.mPendingCompression || this.mReadCipher != this.mPendingCipher || this.mWriteCipher != this.mPendingCipher)
			{
				throw new TlsFatalAlert(40);
			}
			this.mPendingCompression = null;
			this.mPendingCipher = null;
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x0002A9B0 File Offset: 0x00028BB0
		internal virtual bool ReadRecord()
		{
			byte[] array = TlsUtilities.ReadAllOrNothing(5, this.mInput);
			if (array == null)
			{
				return false;
			}
			byte b = TlsUtilities.ReadUint8(array, 0);
			RecordStream.CheckType(b, 10);
			if (!this.mRestrictReadVersion)
			{
				int num = TlsUtilities.ReadVersionRaw(array, 1);
				if (((long)num & (long)((ulong)-256)) != 768L)
				{
					throw new TlsFatalAlert(47);
				}
			}
			else
			{
				ProtocolVersion protocolVersion = TlsUtilities.ReadVersion(array, 1);
				if (this.mReadVersion == null)
				{
					this.mReadVersion = protocolVersion;
				}
				else if (!protocolVersion.Equals(this.mReadVersion))
				{
					throw new TlsFatalAlert(47);
				}
			}
			int len = TlsUtilities.ReadUint16(array, 3);
			byte[] array2 = this.DecodeAndVerify(b, this.mInput, len);
			this.mHandler.ProcessRecord(b, array2, 0, array2.Length);
			return true;
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x0002AA7C File Offset: 0x00028C7C
		internal virtual byte[] DecodeAndVerify(byte type, Stream input, int len)
		{
			RecordStream.CheckLength(len, this.mCiphertextLimit, 22);
			byte[] array = TlsUtilities.ReadFully(len, input);
			TlsCipher tlsCipher = this.mReadCipher;
			long seqNo;
			this.mReadSeqNo = (seqNo = this.mReadSeqNo) + 1L;
			byte[] array2 = tlsCipher.DecodeCiphertext(seqNo, type, array, 0, array.Length);
			RecordStream.CheckLength(array2.Length, this.mCompressedLimit, 22);
			Stream stream = this.mReadCompression.Decompress(this.mBuffer);
			if (stream != this.mBuffer)
			{
				stream.Write(array2, 0, array2.Length);
				stream.Flush();
				array2 = this.GetBufferContents();
			}
			RecordStream.CheckLength(array2.Length, this.mPlaintextLimit, 30);
			if (array2.Length < 1 && type != 23)
			{
				throw new TlsFatalAlert(47);
			}
			return array2;
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0002AB34 File Offset: 0x00028D34
		internal virtual void WriteRecord(byte type, byte[] plaintext, int plaintextOffset, int plaintextLength)
		{
			if (this.mWriteVersion == null)
			{
				return;
			}
			RecordStream.CheckType(type, 80);
			RecordStream.CheckLength(plaintextLength, this.mPlaintextLimit, 80);
			if (plaintextLength < 1 && type != 23)
			{
				throw new TlsFatalAlert(80);
			}
			if (type == 22)
			{
				this.UpdateHandshakeData(plaintext, plaintextOffset, plaintextLength);
			}
			Stream stream = this.mWriteCompression.Compress(this.mBuffer);
			byte[] array;
			if (stream == this.mBuffer)
			{
				TlsCipher tlsCipher = this.mWriteCipher;
				long seqNo;
				this.mWriteSeqNo = (seqNo = this.mWriteSeqNo) + 1L;
				array = tlsCipher.EncodePlaintext(seqNo, type, plaintext, plaintextOffset, plaintextLength);
			}
			else
			{
				stream.Write(plaintext, plaintextOffset, plaintextLength);
				stream.Flush();
				byte[] bufferContents = this.GetBufferContents();
				RecordStream.CheckLength(bufferContents.Length, plaintextLength + 1024, 80);
				TlsCipher tlsCipher2 = this.mWriteCipher;
				long seqNo;
				this.mWriteSeqNo = (seqNo = this.mWriteSeqNo) + 1L;
				array = tlsCipher2.EncodePlaintext(seqNo, type, bufferContents, 0, bufferContents.Length);
			}
			RecordStream.CheckLength(array.Length, this.mCiphertextLimit, 80);
			byte[] array2 = new byte[array.Length + 5];
			TlsUtilities.WriteUint8(type, array2, 0);
			TlsUtilities.WriteVersion(this.mWriteVersion, array2, 1);
			TlsUtilities.WriteUint16(array.Length, array2, 3);
			Array.Copy(array, 0, array2, 5, array.Length);
			this.mOutput.Write(array2, 0, array2.Length);
			this.mOutput.Flush();
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x0002AC8C File Offset: 0x00028E8C
		internal virtual void NotifyHelloComplete()
		{
			this.mHandshakeHash = this.mHandshakeHash.NotifyPrfDetermined();
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x0002ACA0 File Offset: 0x00028EA0
		internal virtual TlsHandshakeHash HandshakeHash
		{
			get
			{
				return this.mHandshakeHash;
			}
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x0002ACA8 File Offset: 0x00028EA8
		internal virtual TlsHandshakeHash PrepareToFinish()
		{
			TlsHandshakeHash result = this.mHandshakeHash;
			this.mHandshakeHash = this.mHandshakeHash.StopTracking();
			return result;
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x0002ACD0 File Offset: 0x00028ED0
		internal virtual void UpdateHandshakeData(byte[] message, int offset, int len)
		{
			this.mHandshakeHash.BlockUpdate(message, offset, len);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x0002ACE0 File Offset: 0x00028EE0
		internal virtual void SafeClose()
		{
			try
			{
				this.mInput.Close();
			}
			catch (IOException)
			{
			}
			try
			{
				this.mOutput.Close();
			}
			catch (IOException)
			{
			}
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0002AD38 File Offset: 0x00028F38
		internal virtual void Flush()
		{
			this.mOutput.Flush();
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x0002AD48 File Offset: 0x00028F48
		private byte[] GetBufferContents()
		{
			byte[] result = this.mBuffer.ToArray();
			this.mBuffer.SetLength(0L);
			return result;
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0002AD70 File Offset: 0x00028F70
		private static void CheckType(byte type, byte alertDescription)
		{
			switch (type)
			{
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
				return;
			default:
				throw new TlsFatalAlert(alertDescription);
			}
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0002ADB0 File Offset: 0x00028FB0
		private static void CheckLength(int length, int limit, byte alertDescription)
		{
			if (length > limit)
			{
				throw new TlsFatalAlert(alertDescription);
			}
		}

		// Token: 0x040007BB RID: 1979
		private const int DEFAULT_PLAINTEXT_LIMIT = 16384;

		// Token: 0x040007BC RID: 1980
		private TlsProtocol mHandler;

		// Token: 0x040007BD RID: 1981
		private Stream mInput;

		// Token: 0x040007BE RID: 1982
		private Stream mOutput;

		// Token: 0x040007BF RID: 1983
		private TlsCompression mPendingCompression = null;

		// Token: 0x040007C0 RID: 1984
		private TlsCompression mReadCompression = null;

		// Token: 0x040007C1 RID: 1985
		private TlsCompression mWriteCompression = null;

		// Token: 0x040007C2 RID: 1986
		private TlsCipher mPendingCipher = null;

		// Token: 0x040007C3 RID: 1987
		private TlsCipher mReadCipher = null;

		// Token: 0x040007C4 RID: 1988
		private TlsCipher mWriteCipher = null;

		// Token: 0x040007C5 RID: 1989
		private long mReadSeqNo = 0L;

		// Token: 0x040007C6 RID: 1990
		private long mWriteSeqNo = 0L;

		// Token: 0x040007C7 RID: 1991
		private MemoryStream mBuffer = new MemoryStream();

		// Token: 0x040007C8 RID: 1992
		private TlsHandshakeHash mHandshakeHash = null;

		// Token: 0x040007C9 RID: 1993
		private ProtocolVersion mReadVersion = null;

		// Token: 0x040007CA RID: 1994
		private ProtocolVersion mWriteVersion = null;

		// Token: 0x040007CB RID: 1995
		private bool mRestrictReadVersion = true;

		// Token: 0x040007CC RID: 1996
		private int mPlaintextLimit;

		// Token: 0x040007CD RID: 1997
		private int mCompressedLimit;

		// Token: 0x040007CE RID: 1998
		private int mCiphertextLimit;
	}
}

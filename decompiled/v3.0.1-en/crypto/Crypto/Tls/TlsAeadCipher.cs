using System;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200017F RID: 383
	public class TlsAeadCipher : TlsCipher
	{
		// Token: 0x060007C8 RID: 1992 RVA: 0x0002B40C File Offset: 0x0002960C
		public TlsAeadCipher(TlsContext context, IAeadBlockCipher clientWriteCipher, IAeadBlockCipher serverWriteCipher, int cipherKeySize, int macSize)
		{
			if (!TlsUtilities.IsTlsV12(context))
			{
				throw new TlsFatalAlert(80);
			}
			this.context = context;
			this.macSize = macSize;
			this.nonce_explicit_length = 8;
			int num = 4;
			int num2 = 2 * cipherKeySize + 2 * num;
			byte[] array = TlsUtilities.CalculateKeyBlock(context, num2);
			int num3 = 0;
			KeyParameter keyParameter = new KeyParameter(array, num3, cipherKeySize);
			num3 += cipherKeySize;
			KeyParameter keyParameter2 = new KeyParameter(array, num3, cipherKeySize);
			num3 += cipherKeySize;
			byte[] array2 = Arrays.CopyOfRange(array, num3, num3 + num);
			num3 += num;
			byte[] array3 = Arrays.CopyOfRange(array, num3, num3 + num);
			num3 += num;
			if (num3 != num2)
			{
				throw new TlsFatalAlert(80);
			}
			KeyParameter key;
			KeyParameter key2;
			if (context.IsServer)
			{
				this.encryptCipher = serverWriteCipher;
				this.decryptCipher = clientWriteCipher;
				this.encryptImplicitNonce = array3;
				this.decryptImplicitNonce = array2;
				key = keyParameter2;
				key2 = keyParameter;
			}
			else
			{
				this.encryptCipher = clientWriteCipher;
				this.decryptCipher = serverWriteCipher;
				this.encryptImplicitNonce = array2;
				this.decryptImplicitNonce = array3;
				key = keyParameter;
				key2 = keyParameter2;
			}
			byte[] nonce = new byte[num + this.nonce_explicit_length];
			this.encryptCipher.Init(true, new AeadParameters(key, 8 * macSize, nonce));
			this.decryptCipher.Init(false, new AeadParameters(key2, 8 * macSize, nonce));
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0002B54C File Offset: 0x0002974C
		public virtual int GetPlaintextLimit(int ciphertextLimit)
		{
			return ciphertextLimit - this.macSize - this.nonce_explicit_length;
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0002B560 File Offset: 0x00029760
		public virtual byte[] EncodePlaintext(long seqNo, byte type, byte[] plaintext, int offset, int len)
		{
			byte[] array = new byte[this.encryptImplicitNonce.Length + this.nonce_explicit_length];
			Array.Copy(this.encryptImplicitNonce, 0, array, 0, this.encryptImplicitNonce.Length);
			TlsUtilities.WriteUint64(seqNo, array, this.encryptImplicitNonce.Length);
			int outputSize = this.encryptCipher.GetOutputSize(len);
			byte[] array2 = new byte[this.nonce_explicit_length + outputSize];
			Array.Copy(array, this.encryptImplicitNonce.Length, array2, 0, this.nonce_explicit_length);
			int num = this.nonce_explicit_length;
			byte[] additionalData = this.GetAdditionalData(seqNo, type, len);
			AeadParameters parameters = new AeadParameters(null, 8 * this.macSize, array, additionalData);
			try
			{
				this.encryptCipher.Init(true, parameters);
				num += this.encryptCipher.ProcessBytes(plaintext, offset, len, array2, num);
				num += this.encryptCipher.DoFinal(array2, num);
			}
			catch (Exception alertCause)
			{
				throw new TlsFatalAlert(80, alertCause);
			}
			if (num != array2.Length)
			{
				throw new TlsFatalAlert(80);
			}
			return array2;
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0002B67C File Offset: 0x0002987C
		public virtual byte[] DecodeCiphertext(long seqNo, byte type, byte[] ciphertext, int offset, int len)
		{
			if (this.GetPlaintextLimit(len) < 0)
			{
				throw new TlsFatalAlert(50);
			}
			byte[] array = new byte[this.decryptImplicitNonce.Length + this.nonce_explicit_length];
			Array.Copy(this.decryptImplicitNonce, 0, array, 0, this.decryptImplicitNonce.Length);
			Array.Copy(ciphertext, offset, array, this.decryptImplicitNonce.Length, this.nonce_explicit_length);
			int inOff = offset + this.nonce_explicit_length;
			int len2 = len - this.nonce_explicit_length;
			int outputSize = this.decryptCipher.GetOutputSize(len2);
			byte[] array2 = new byte[outputSize];
			int num = 0;
			byte[] additionalData = this.GetAdditionalData(seqNo, type, outputSize);
			AeadParameters parameters = new AeadParameters(null, 8 * this.macSize, array, additionalData);
			try
			{
				this.decryptCipher.Init(false, parameters);
				num += this.decryptCipher.ProcessBytes(ciphertext, inOff, len2, array2, num);
				num += this.decryptCipher.DoFinal(array2, num);
			}
			catch (Exception alertCause)
			{
				throw new TlsFatalAlert(20, alertCause);
			}
			if (num != array2.Length)
			{
				throw new TlsFatalAlert(80);
			}
			return array2;
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0002B7A0 File Offset: 0x000299A0
		protected virtual byte[] GetAdditionalData(long seqNo, byte type, int len)
		{
			byte[] array = new byte[13];
			TlsUtilities.WriteUint64(seqNo, array, 0);
			TlsUtilities.WriteUint8(type, array, 8);
			TlsUtilities.WriteVersion(this.context.ServerVersion, array, 9);
			TlsUtilities.WriteUint16(len, array, 11);
			return array;
		}

		// Token: 0x040007F6 RID: 2038
		protected readonly TlsContext context;

		// Token: 0x040007F7 RID: 2039
		protected readonly int macSize;

		// Token: 0x040007F8 RID: 2040
		protected readonly int nonce_explicit_length;

		// Token: 0x040007F9 RID: 2041
		protected readonly IAeadBlockCipher encryptCipher;

		// Token: 0x040007FA RID: 2042
		protected readonly IAeadBlockCipher decryptCipher;

		// Token: 0x040007FB RID: 2043
		protected readonly byte[] encryptImplicitNonce;

		// Token: 0x040007FC RID: 2044
		protected readonly byte[] decryptImplicitNonce;
	}
}
